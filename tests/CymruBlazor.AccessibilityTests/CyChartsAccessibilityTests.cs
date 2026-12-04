using CymruBlazor.Components.Data;
using CymruBlazor.Enums;
using Shouldly;
using Xunit;

namespace CymruBlazor.AccessibilityTests;

public sealed class CyChartsAccessibilityTests : AxeTestBase
{
    private static readonly IReadOnlyList<CyChartDataPoint> SampleData =
    [
        new("Cardiff", 42),
        new("Swansea", 28),
        new("Newport", 65),
        new("Wrexham", 19)
    ];

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Sparkline_Should_Have_No_Violations(string theme)
    {
        var cut = Render<CySparkline>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.Label, "Admissions trend")
            .Add(c => c.Variant, CySparklineVariant.Area));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task BarChart_Should_Have_No_Violations(string theme)
    {
        var cut = Render<CyBarChart>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.Label, "Referrals by health board"));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    [InlineData("high-contrast")]
    public async Task Interactive_BarChart_Should_Have_No_Violations(string theme)
    {
        var cut = Render<CyBarChart>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.Label, "Referrals by health board")
            .Add(c => c.OnBarClick, _ => { }));

        var result = await ScanMarkupAsync(cut.Markup, theme);
        result.Violations.ShouldBeEmpty();
    }
}
