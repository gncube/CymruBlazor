using Bunit;
using CymruBlazor.Components.Theming;
using CymruBlazor.Services;
using CymruBlazor.Themes;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace CymruBlazor.AccessibilityTests;

public sealed class CyThemeToggleAccessibilityTests : AxeTestBase
{
    public CyThemeToggleAccessibilityTests()
    {
        Services.AddSingleton<IThemeService>(new ThemeService());
    }
    [Fact]
    public async Task Should_Have_No_Violations()
    {
        var result = await ScanComponentAsync<CyThemeToggle>();
        result.Violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Should_Have_No_Violations_In_Dark_And_High_Contrast_Themes(string theme)
    {
        var cut = Render<CyThemeToggle>(p => p
            .Add(c => c.IncludeHighContrast, true));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }
}
