using Qubic.Services;

namespace Qubic.Net.Wallet.Services;

/// <summary>How much of the wallet the user wants to see.</summary>
public enum UiMode
{
    Simple,
    Advanced,
}

/// <summary>
/// Simple vs. advanced interface mode, persisted in app settings.
/// Null until the user makes the choice: the first-run wizard shows for them;
/// users upgrading from an older version keep Advanced (their modules were all visible).
/// </summary>
public sealed class UiModeService(QubicSettingsService settings)
{
    public const string ModeKey = "ui.mode";

    /// <summary>Raised right after the mode value changed and the preset has been applied.</summary>
    public event Action? OnModeChanged;

    /// <summary>The selected mode, or null when the user has not chosen yet (first run).</summary>
    public UiMode? Current => Parse(settings.GetCustom<string>(ModeKey));

    public bool IsSimple => Current == UiMode.Simple;
    public bool IsFirstRun => Current is null;

    /// <summary>
    /// Sets the mode and persists it, then raises <see cref="OnModeChanged"/> so listeners
    /// (module visibility preset, navigation) can react. The mode value is already the new one
    /// when listeners run.
    /// </summary>
    public void SetMode(UiMode mode)
    {
        if (Current == mode) return;
        settings.SetCustom(ModeKey, mode.ToString());
        OnModeChanged?.Invoke();
    }

    private static UiMode? Parse(string? value) => value switch
    {
        nameof(UiMode.Simple) => UiMode.Simple,
        nameof(UiMode.Advanced) => UiMode.Advanced,
        _ => null,
    };
}
