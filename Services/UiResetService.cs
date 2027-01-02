using Qubic.Services;
using Qubic.Services.Features;

namespace Qubic.Net.Wallet.Services;

/// <summary>
/// Resets the first-run and customization state so the app behaves like a fresh install:
/// the first-run wizard shows again, the features review starts over, and all per-page
/// visibility choices are cleared. Intended for support and testing via a hidden route;
/// no other data (vaults, networks, theme, language) is touched.
/// </summary>
public sealed class UiResetService(QubicSettingsService settings)
{
    /// <summary>Raised after the state was wiped, so live UI can refresh.</summary>
    public event Action? OnReset;

    /// <summary>Clears mode, feature review/choices and module visibility overrides.</summary>
    public void ResetUi()
    {
        settings.RemoveCustom(UiModeService.ModeKey);
        settings.RemoveCustom("features.reviewedSet");

        // Per-module visibility choices (current format and the pre-0.9.0 legacy prefix).
        foreach (var name in Enum.GetNames<WalletModule>())
        {
            settings.RemoveCustom("module." + name);
            settings.RemoveCustom("module.simple.off." + name);
        }

        // Feature opt-ins: switch every stored choice back to off (RemoteLabels is a typed
        // setting, the rest live under "feature.*"). Unstored ones already default to off.
        settings.RemoteLabelsEnabled = false;
        foreach (var f in FeatureService.All)
        {
            if (f.Feature == WalletFeature.RemoteLabels) continue;
            if (settings.GetCustom<bool?>("feature." + f.Feature) is not null)
                settings.SetCustom("feature." + f.Feature, false);
        }

        // Derived bits of the previous experience.
        settings.ExtendedServicesConfigured = null;
        settings.SetCustom("ui.resetAt", DateTimeOffset.UtcNow.ToUnixTimeSeconds());

        OnReset?.Invoke();
    }
}
