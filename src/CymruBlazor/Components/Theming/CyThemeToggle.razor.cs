using CymruBlazor.Components.Layout;
using CymruBlazor.Contracts;
using CymruBlazor.Themes;
using Microsoft.AspNetCore.Components;

namespace CymruBlazor.Components.Theming;

/// <summary>
/// An accessible theme-switching button wired to <see cref="IThemeService"/>.
/// By default toggles between <see cref="ThemeMode.Light"/> and <see cref="ThemeMode.Dark"/>;
/// set <see cref="IncludeHighContrast"/> to cycle through Light, Dark, and High Contrast modes.
/// </summary>
public partial class CyThemeToggle : CyLayoutComponentBase, IHasDisabledState, IDisposable
{
    private static readonly CyThemeToggleText s_defaultText = new();

    [Inject]
    private IThemeService ThemeService { get; set; } = default!;

    /// <summary>
    /// Gets or sets whether to include <see cref="ThemeMode.HighContrast"/> in the toggle cycle
    /// (Light -&gt; Dark -&gt; HighContrast -&gt; Light). Defaults to <see langword="false"/>.
    /// </summary>
    [Parameter]
    public bool IncludeHighContrast { get; set; }

    /// <summary>
    /// Gets or sets whether to render an icon inside the button. Defaults to <see langword="true"/>.
    /// </summary>
    [Parameter]
    public bool ShowIcon { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to render the visible text label inside the button.
    /// Set to <see langword="false"/> for a compact icon-only header button; <c>aria-label</c> is always preserved.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    [Parameter]
    public bool ShowLabel { get; set; } = true;

    /// <summary>
    /// Gets or sets whether the toggle button is disabled.
    /// </summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>
    /// Gets or sets an explicit accessible label override.
    /// </summary>
    [Parameter]
    public string? AriaLabel { get; set; }

    /// <summary>
    /// Optional callback invoked after the theme changes via user interaction.
    /// </summary>
    [Parameter]
    public EventCallback<ThemeMode> OnThemeChanged { get; set; }

    /// <summary>
    /// Gets or sets the localized text configuration.
    /// </summary>
    [Parameter]
    public CyThemeToggleText? Text { get; set; }

    /// <summary>
    /// Gets the effective localized phrases.
    /// </summary>
    protected CyThemeToggleText EffectiveText => Text ?? s_defaultText;

    /// <summary>
    /// Gets the next theme mode that clicking the button will activate.
    /// </summary>
    protected ThemeMode NextMode => ThemeService.CurrentTheme.Mode switch
    {
        ThemeMode.Light or ThemeMode.System => ThemeMode.Dark,
        ThemeMode.Dark => IncludeHighContrast ? ThemeMode.HighContrast : ThemeMode.Light,
        ThemeMode.HighContrast => ThemeMode.Light,
        _ => ThemeMode.Dark
    };

    /// <summary>
    /// Gets the icon name representing the target theme mode.
    /// </summary>
    protected string TargetIconName => NextMode switch
    {
        ThemeMode.Dark => "moon",
        ThemeMode.HighContrast => "eye",
        _ => "sun"
    };

    /// <summary>
    /// Gets the visible label for the target theme mode.
    /// </summary>
    protected string TargetLabel => NextMode switch
    {
        ThemeMode.Dark => EffectiveText.DarkLabel,
        ThemeMode.HighContrast => EffectiveText.HighContrastLabel,
        _ => EffectiveText.LightLabel
    };

    /// <summary>
    /// Gets the accessible <c>aria-label</c> for the button.
    /// </summary>
    protected string ComputedAriaLabel => AriaLabel ?? NextMode switch
    {
        ThemeMode.Dark => EffectiveText.SwitchToDarkAriaLabel,
        ThemeMode.HighContrast => EffectiveText.SwitchToHighContrastAriaLabel,
        _ => EffectiveText.SwitchToLightAriaLabel
    };

    /// <inheritdoc />
    protected override string BaseCssClass => "cy-theme-toggle";

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        ThemeService.ThemeChanged += HandleServiceThemeChanged;
    }

    private async Task HandleClickAsync()
    {
        if (Disabled)
        {
            return;
        }

        var next = NextMode;
        await ThemeService.SetThemeAsync(next);

        if (OnThemeChanged.HasDelegate)
        {
            await OnThemeChanged.InvokeAsync(next);
        }
    }

    private void HandleServiceThemeChanged(object? sender, ThemeChangedEventArgs e)
    {
        InvokeAsync(StateHasChanged);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        ThemeService.ThemeChanged -= HandleServiceThemeChanged;
        GC.SuppressFinalize(this);
    }
}
