using Bunit;
using CymruBlazor.Components.Layout;
using Shouldly;
using Xunit;

namespace CymruBlazor.AccessibilityTests;

public sealed class CyActionLinkAccessibilityTests : AxeTestBase
{
    [Fact]
    public async Task Should_Have_No_Violations()
    {
        var result = await ScanComponentAsync<CyActionLink>(p => p
            .Add(c => c.Href, "/find-pharmacy")
            .Add(c => c.Label, "Find a pharmacy near you"));

        result.Violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Should_Have_No_Violations_In_Dark_And_High_Contrast_Themes(string theme)
    {
        var cut = Render<CyActionLink>(p => p
            .Add(c => c.Href, "/find-pharmacy")
            .Add(c => c.Label, "Find a pharmacy near you")
            .Add(c => c.OpenInNewTab, true));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }
}
