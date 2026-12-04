using Bunit;
using CymruBlazor.Components.Data;
using CymruBlazor.Enums;
using Microsoft.AspNetCore.Components.Web;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Data;

public sealed class CyBarChartTests : TestContextBase
{
    private static readonly IReadOnlyList<CyChartDataPoint> SampleData =
    [
        new("Cardiff", 42),
        new("Swansea", 28),
        new("Newport", 65),
        new("Wrexham", 19)
    ];

    [Fact]
    public void Should_Render_Vertical_Bars_And_Accessible_Data_Table()
    {
        var cut = Render<CyBarChart>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.Label, "Referrals by health board"));

        var root = cut.Find(".cy-bar-chart");
        root.ClassList.ShouldContain("cy-bar-chart--vertical");

        var svg = cut.Find("svg.cy-bar-chart__svg");
        svg.GetAttribute("role").ShouldBe("img");
        svg.GetAttribute("aria-label").ShouldBe("Referrals by health board");

        cut.FindAll("rect.cy-bar-chart__bar").Count.ShouldBe(4);

        var rows = cut.FindAll("table.u-sr-only tbody tr");
        rows.Count.ShouldBe(4);
        rows[0].TextContent.ShouldContain("Cardiff");
        rows[0].TextContent.ShouldContain("42");
    }

    [Fact]
    public void Should_Render_Horizontal_Bars_When_Orientation_Is_Horizontal()
    {
        var cut = Render<CyBarChart>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.Orientation, Orientation.Horizontal));

        cut.Find(".cy-bar-chart").ClassList.ShouldContain("cy-bar-chart--horizontal");
        cut.FindAll("rect.cy-bar-chart__bar").Count.ShouldBe(4);
    }

    [Fact]
    public void Should_Render_Gridlines_And_Value_Labels_When_Enabled()
    {
        var cut = Render<CyBarChart>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.ShowGridlines, true)
            .Add(c => c.ShowValueLabels, true));

        cut.FindAll("line.cy-bar-chart__gridline").Count.ShouldBeGreaterThan(0);
        cut.FindAll("text.cy-bar-chart__value").Count.ShouldBe(4);
    }

    [Fact]
    public void Should_Omit_Gridlines_And_Value_Labels_When_Disabled()
    {
        var cut = Render<CyBarChart>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.ShowGridlines, false)
            .Add(c => c.ShowValueLabels, false));

        cut.FindAll("line.cy-bar-chart__gridline").Count.ShouldBe(0);
        cut.FindAll("text.cy-bar-chart__value").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Invoke_OnBarClick_When_Bar_Is_Clicked_Or_Activated_By_Keyboard()
    {
        CyChartDataPoint? clicked = null;
        var cut = Render<CyBarChart>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.OnBarClick, point => clicked = point));

        var firstBar = cut.Find(".cy-bar-chart__bar-group");
        firstBar.GetAttribute("role").ShouldBe("button");
        firstBar.GetAttribute("tabindex").ShouldBe("0");

        firstBar.Click();
        clicked.ShouldNotBeNull();
        clicked!.Label.ShouldBe("Cardiff");

        clicked = null;
        cut.FindAll(".cy-bar-chart__bar-group")[2].KeyDown(new KeyboardEventArgs { Key = "Enter" });
        clicked.ShouldNotBeNull();
        clicked!.Label.ShouldBe("Newport");
    }

    [Fact]
    public void Should_Handle_Empty_Data_With_Localised_Message()
    {
        var cut = Render<CyBarChart>(p => p
            .Add(c => c.Data, Array.Empty<CyChartDataPoint>())
            .Add(c => c.Text, new CyChartText { EmptyData = "Dim data ar gael" }));

        cut.Find(".cy-bar-chart--empty").TextContent.ShouldContain("Dim data ar gael");
        cut.FindAll("rect.cy-bar-chart__bar").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Handle_Negative_And_Zero_Values_Without_NaN()
    {
        var cut = Render<CyBarChart>(p => p
            .Add(c => c.Data,
            [
                new CyChartDataPoint("Loss", -15),
                new CyChartDataPoint("Flat", 0),
                new CyChartDataPoint("Gain", 30)
            ]));

        var bars = cut.FindAll("rect.cy-bar-chart__bar");
        bars.Count.ShouldBe(3);
        foreach (var bar in bars)
        {
            bar.GetAttribute("y").ShouldNotBeNull().ShouldNotContain("NaN");
            bar.GetAttribute("height").ShouldNotBeNull().ShouldNotContain("NaN");
        }
    }
}
