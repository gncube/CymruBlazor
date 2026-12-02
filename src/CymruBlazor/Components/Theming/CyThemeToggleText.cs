namespace CymruBlazor.Components.Theming;

/// <summary>
/// Localizable text strings for <see cref="CyThemeToggle"/>.
/// </summary>
public sealed record CyThemeToggleText
{
    /// <summary>Visible label when the button will switch to Light mode. Defaults to "Light mode".</summary>
    public string LightLabel { get; init; } = "Light mode";

    /// <summary>Visible label when the button will switch to Dark mode. Defaults to "Dark mode".</summary>
    public string DarkLabel { get; init; } = "Dark mode";

    /// <summary>Visible label when the button will switch to High Contrast mode. Defaults to "High contrast".</summary>
    public string HighContrastLabel { get; init; } = "High contrast";

    /// <summary>Accessible aria-label when the button will switch to Light mode.</summary>
    public string SwitchToLightAriaLabel { get; init; } = "Switch to light mode";

    /// <summary>Accessible aria-label when the button will switch to Dark mode.</summary>
    public string SwitchToDarkAriaLabel { get; init; } = "Switch to dark mode";

    /// <summary>Accessible aria-label when the button will switch to High Contrast mode.</summary>
    public string SwitchToHighContrastAriaLabel { get; init; } = "Switch to high contrast mode";
}
