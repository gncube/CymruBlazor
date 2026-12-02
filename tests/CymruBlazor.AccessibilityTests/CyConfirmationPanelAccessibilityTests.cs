using Bunit;
using CymruBlazor.Components.Content;
using Shouldly;
using Xunit;

namespace CymruBlazor.AccessibilityTests;

public sealed class CyConfirmationPanelAccessibilityTests : AxeTestBase
{
    [Fact]
    public async Task Should_Have_No_Violations()
    {
        var result = await ScanComponentAsync<CyConfirmationPanel>(p => p
            .Add(c => c.Heading, "Referral submitted")
            .Add(c => c.Reference, "NHS-4821-CYM")
            .AddChildContent("<p>Your GP will review the referral within 48 hours.</p>"));

        result.Violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Should_Have_No_Violations_In_Dark_And_High_Contrast_Themes(string theme)
    {
        var cut = Render<CyConfirmationPanel>(p => p
            .Add(c => c.Heading, "Referral submitted")
            .Add(c => c.Reference, "NHS-4821-CYM")
            .AddChildContent("<p>Your GP will review the referral within 48 hours.</p>"));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }
}
