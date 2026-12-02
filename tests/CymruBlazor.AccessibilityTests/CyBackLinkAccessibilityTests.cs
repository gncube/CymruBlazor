using Bunit;
using CymruBlazor.Components.Layout;
using Microsoft.AspNetCore.Components;
using Shouldly;
using Xunit;

namespace CymruBlazor.AccessibilityTests;

public sealed class CyBackLinkAccessibilityTests : AxeTestBase
{
    [Fact]
    public async Task Should_Have_No_Violations_As_Anchor()
    {
        var result = await ScanComponentAsync<CyBackLink>(p => p
            .Add(c => c.Href, "/previous")
            .Add(c => c.Label, "Back to patient search"));

        result.Violations.ShouldBeEmpty();
    }

    [Fact]
    public async Task Should_Have_No_Violations_As_Button()
    {
        var result = await ScanComponentAsync<CyBackLink>(p => p
            .Add(c => c.Label, "Back")
            .Add(c => c.OnClick, EventCallback.Factory.Create(this, () => { })));

        result.Violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Should_Have_No_Violations_In_Dark_And_High_Contrast_Themes(string theme)
    {
        var cut = Render<CyBackLink>(p => p
            .Add(c => c.Href, "/previous")
            .Add(c => c.Label, "Back"));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }
}
