using Qubic.Services;

namespace Qubic.Net.Wallet.Services;

/// <summary>Optional wallet pages the user can show or hide (default: all shown).</summary>
public enum WalletModule
{
    SendMany,
    Assets,
    Qx,
    Qswap,
    Qearn,
    Msvault,
    ScAuctions,
    Voting,
    Governance,
    Ccf,
    Watchlist,
    SignVerify,
}

/// <summary>
/// Describes a toggleable page. <paramref name="SectionKey"/> groups pages under the same
/// headings used in the navigation menu. <paramref name="TitleKey"/> is a localization key for
/// the page name (reusing the nav labels); when null, <paramref name="TitleLiteral"/> is shown
/// as-is (product names that are not translated). <paramref name="DescKey"/> is the one-line description.
/// </summary>
public sealed record ModuleInfo(
    WalletModule Module,
    string Route,
    string Icon,
    string SectionKey,
    string? TitleKey,
    string? TitleLiteral,
    string DescKey);

/// <summary>
/// Shows/hides optional wallet pages. Choices are stored in app settings (not in the vault),
/// default to visible, and drive the navigation menu. Hiding a page only removes it from the
/// menu; it does not disable any background service.
///
/// In Simple mode a preset hides the extra pages. Per-module choices the user makes on top of
/// the preset are kept per mode ("off-in-simple" overlay), so a power user's Advanced layout
/// survives a round-trip through Simple mode, and anything they deliberately enabled in Simple
/// mode stays enabled after switching back to Advanced.
/// </summary>
public sealed class ModuleVisibilityService
{
    private readonly QubicSettingsService _settings;
    private readonly UiModeService _uiMode;

    public ModuleVisibilityService(QubicSettingsService settings, UiModeService uiMode)
    {
        _settings = settings;
        _uiMode = uiMode;
        // Mode switches re-render every consumer of visibility (nav menu, settings panel).
        uiMode.OnModeChanged += () => OnChanged?.Invoke();
    }

    public event Action? OnChanged;

    /// <summary>Modules hidden by the Simple-mode preset.</summary>
    public static readonly IReadOnlySet<WalletModule> SimpleHidden = new HashSet<WalletModule>
    {
        WalletModule.SendMany, WalletModule.Qx, WalletModule.Qswap, WalletModule.Qearn,
        WalletModule.Msvault, WalletModule.ScAuctions, WalletModule.Voting,
        WalletModule.Governance, WalletModule.Ccf, WalletModule.Watchlist, WalletModule.SignVerify,
    };

    private static string Key(WalletModule m) => "module." + m;
    private static string SimpleOffKey(WalletModule m) => "module.simple.off." + m;

    /// <summary>
    /// Whether the module shows in the navigation right now. An explicit user choice (overlay)
    /// wins in both modes; otherwise Simple mode applies its preset and Advanced shows everything
    /// not explicitly turned off.
    /// </summary>
    public bool IsEnabled(WalletModule m)
    {
        var overlay = _settings.GetCustom<bool?>(SimpleOffKey(m));
        if (overlay is { } chosen) return !chosen;
        if (_uiMode.IsSimple) return !SimpleHidden.Contains(m);
        return _settings.GetCustom<bool?>(Key(m)) ?? true;
    }

    /// <summary>Modules currently hidden by the Simple preset that the user has not re-enabled.</summary>
    public IEnumerable<WalletModule> SimpleHiddenModules =>
        SimpleHidden.Where(m => _uiMode.IsSimple
            && _settings.GetCustom<bool?>(SimpleOffKey(m)) is null
            && !IsEnabled(m));

    public void SetEnabled(WalletModule m, bool enabled)
    {
        if (IsEnabled(m) == enabled) return;

        if (_uiMode.IsSimple && SimpleHidden.Contains(m))
        {
            // Base setting belongs to the Simple preset; record the user's overlay instead.
            _settings.SetCustom(SimpleOffKey(m), !enabled);
        }
        else
        {
            _settings.SetCustom(Key(m), enabled);
            if (enabled) _settings.RemoveCustom(SimpleOffKey(m));
            else if (SimpleHidden.Contains(m)) _settings.SetCustom(SimpleOffKey(m), true);
        }
        OnChanged?.Invoke();
    }

    public static readonly IReadOnlyList<ModuleInfo> All =
    [
        new(WalletModule.SendMany,   "/send-many",   "bi-send-plus",        "Nav_Section_Transactions", "Nav_SendToMany", null,      "ModDesc_SendMany"),
        new(WalletModule.Assets,     "/assets",      "bi-grid-3x3-gap",     "Nav_Section_Assets",       "Nav_Assets",     null,      "ModDesc_Assets"),
        new(WalletModule.Qx,         "/qx",          "bi-shop",             "Nav_Section_Defi",         "Nav_QxTrading",  null,      "ModDesc_Qx"),
        new(WalletModule.Qswap,      "/qswap",       "bi-arrow-left-right", "Nav_Section_Defi",         null,             "QSwap",   "ModDesc_Qswap"),
        new(WalletModule.Qearn,      "/qearn",       "bi-piggy-bank",       "Nav_Section_Defi",         null,             "QEarn",   "ModDesc_Qearn"),
        new(WalletModule.Msvault,    "/msvault",     "bi-safe",             "Nav_Section_Defi",         null,             "MSVault", "ModDesc_Msvault"),
        new(WalletModule.ScAuctions, "/sc-auctions", "bi-graph-up-arrow",   "Nav_Section_Defi",         "Nav_ScAuctions", null,      "ModDesc_ScAuctions"),
        new(WalletModule.Voting,     "/voting",      "bi-chat-square-dots", "Nav_Section_Defi",         "Nav_Voting",     null,      "ModDesc_Voting"),
        new(WalletModule.Governance, "/governance",  "bi-bank",             "Nav_Section_Defi",         "Nav_Governance", null,      "ModDesc_Governance"),
        new(WalletModule.Ccf,        "/ccf",         "bi-cash-stack",       "Nav_Section_Defi",         "Nav_Ccf",        null,      "ModDesc_Ccf"),
        new(WalletModule.Watchlist,  "/watchlist",   "bi-eye",              "Nav_Section_History",      "Nav_Watchlist",  null,      "ModDesc_Watchlist"),
        new(WalletModule.SignVerify, "/sign-verify", "bi-pen",              "Nav_Section_Tools",        "Nav_SignVerify", null,      "ModDesc_SignVerify"),
    ];
}
