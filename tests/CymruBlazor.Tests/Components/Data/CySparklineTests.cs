using Bunit;
using CymruBlazor.Components.Content;
using CymruBlazor.Components.Data;
using CymruBlazor.Enums;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Components.Data;

public sealed class CySparklineTests : TestContextBase
{
    private static readonly IReadOnlyList<CyChartDataPoint> SampleData =
    [
        new("Jan", 10),
        new("Feb", 25),
        new("Mar", 15),
        new("Apr", 40)
    ];

    [Fact]
    public void Should_Render_Svg_With_ViewBox_And_Polyline_For_Line_Variant()
    {
        var cut = Render<CySparkline>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.Label, "Monthly admissions"));

        var svg = cut.Find("svg.cy-sparkline__svg");
        svg.GetAttribute("viewBox").ShouldBe("0 0 120 32");
        svg.GetAttribute("role").ShouldBe("img");
        svg.GetAttribute("aria-label").ShouldBe("Monthly admissions");

        var polyline = cut.Find("polyline.cy-sparkline__line");
        polyline.GetAttribute("points").ShouldNotBeNullOrWhiteSpace();
        cut.FindAll("path.cy-sparkline__area").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Render_Area_Path_And_Line_For_Area_Variant()
    {
        var cut = Render<CySparkline>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.Variant, CySparklineVariant.Area));

        cut.Find("path.cy-sparkline__area").GetAttribute("d").ShouldNotBeNullOrWhiteSpace();
        cut.Find("polyline.cy-sparkline__line").GetAttribute("points").ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Should_Render_Title_Element_When_Title_Is_Provided_And_Not_Decorative()
    {
        var cut = Render<CySparkline>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.Title, "Admissions trend"));

        cut.Find("svg title").TextContent.ShouldBe("Admissions trend");
    }

    [Fact]
    public void Should_Hide_From_Assistive_Technology_When_Decorative()
    {
        var cut = Render<CySparkline>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.Decorative, true)
            .Add(c => c.Title, "Ignored title"));

        var svg = cut.Find("svg.cy-sparkline__svg");
        svg.GetAttribute("aria-hidden").ShouldBe("true");
        svg.HasAttribute("role").ShouldBeFalse();
        svg.HasAttribute("aria-label").ShouldBeFalse();
        cut.FindAll("svg title").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Handle_Empty_Data_Gracefully()
    {
        var cut = Render<CySparkline>(p => p
            .Add(c => c.Data, Array.Empty<CyChartDataPoint>()));

        cut.Find(".cy-sparkline--empty").ShouldNotBeNull();
        cut.FindAll("polyline").Count.ShouldBe(0);
    }

    [Fact]
    public void Should_Handle_Single_Data_Point_Without_NaN()
    {
        var cut = Render<CySparkline>(p => p
            .Add(c => c.Data, [new CyChartDataPoint("Only", 42)]));

        var points = cut.Find("polyline.cy-sparkline__line").GetAttribute("points")!;
        points.ShouldNotContain("NaN");
        points.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Should_Handle_Negative_And_Zero_Values_Without_NaN()
    {
        var cut = Render<CySparkline>(p => p
            .Add(c => c.Data,
            [
                new CyChartDataPoint("A", -10),
                new CyChartDataPoint("B", 0),
                new CyChartDataPoint("C", 10)
            ]));

        var points = cut.Find("polyline.cy-sparkline__line").GetAttribute("points")!;
        points.ShouldNotContain("NaN");
        var coords = points.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        coords.Length.ShouldBe(3);

        var y0 = double.Parse(coords[0].Split(',')[1], System.Globalization.CultureInfo.InvariantCulture);
        var y2 = double.Parse(coords[2].Split(',')[1], System.Globalization.CultureInfo.InvariantCulture);
        y0.ShouldBeGreaterThan(y2);
    }

    [Fact]
    public void Should_Handle_All_Zero_Values_Without_NaN()
    {
        var cut = Render<CySparkline>(p => p
            .Add(c => c.Data,
            [
                new CyChartDataPoint("A", 0),
                new CyChartDataPoint("B", 0),
                new CyChartDataPoint("C", 0)
            ]));

        var points = cut.Find("polyline.cy-sparkline__line").GetAttribute("points")!;
        points.ShouldNotContain("NaN");
    }

    [Fact]
    public void Should_Apply_Colour_Modifier_Class()
    {
        var cut = Render<CySparkline>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.Colour, ComponentColour.Success));

        cut.Find(".cy-sparkline").ClassList.ShouldContain("cy-sparkline--success");
    }

    [Fact]
    public void Should_Support_Welsh_Localisation_Via_Text_Parameter()
    {
        var cut = Render<CySparkline>(p => p
            .Add(c => c.Data, SampleData)
            .Add(c => c.Text, new CyChartText { SparklineLabel = "Llinell duedd" }));

        cut.Find("svg.cy-sparkline__svg").GetAttribute("aria-label").ShouldBe("Llinell duedd");
    }

    [Fact]
    public void Should_Render_Inside_CyStatCard_ChartContent_Slot()
    {
        var cut = Render<CyStatCard>(p => p
            .Add(c => c.Label, "Admissions")
            .Add(c => c.Value, "142")
            .Add(c => c.ChartContent, builder =>
            {
                builder.OpenComponent<CySparkline>(0);
                builder.AddAttribute(1, nameof(CySparkline.Data), SampleData);
                builder.AddAttribute(2, nameof(CySparkline.Decorative), true);
                builder.CloseComponent();
            }));

        cut.Find(".cy-stat-card__chart svg.cy-sparkline__svg").ShouldNotBeNull();
    }
}
