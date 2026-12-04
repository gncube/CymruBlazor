using System.Globalization;
using CymruBlazor.Components.Core;
using CymruBlazor.Contracts;
using CymruBlazor.Enums;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace CymruBlazor.Components.Data;

/// <summary>
/// A responsive, zero-JS SVG bar chart with vertical/horizontal orientation,
/// optional gridlines, value labels, click/keyboard interaction, and a screen-reader data table.
/// </summary>
public partial class CyBarChart : CyComponentBase, IHasColour
{
    private static readonly CyChartText DefaultText = new();

    private readonly List<BarLayout> _bars = [];
    private readonly List<LineSegment> _gridlines = [];
    private LineSegment _baseline;

    /// <summary>The data points to display as bars.</summary>
    [Parameter]
    public IReadOnlyList<CyChartDataPoint>? Data { get; set; }

    /// <summary>Bar orientation. Defaults to <see cref="Orientation.Vertical"/>.</summary>
    [Parameter]
    public Orientation Orientation { get; set; } = Orientation.Vertical;

    /// <summary>Default semantic colour for bars when a point does not specify its own colour.</summary>
    [Parameter]
    public ComponentColour Colour { get; set; } = ComponentColour.Primary;

    /// <summary>Whether to render background gridlines and baseline. Defaults to true.</summary>
    [Parameter]
    public bool ShowGridlines { get; set; } = true;

    /// <summary>Whether to render numeric value labels beside each bar. Defaults to true.</summary>
    [Parameter]
    public bool ShowValueLabels { get; set; } = true;

    /// <summary>Whether to render a visually hidden accessible data table for screen readers. Defaults to true.</summary>
    [Parameter]
    public bool ShowDataTable { get; set; } = true;

    /// <summary>Accessible label for the chart region and SVG.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>ViewBox width in SVG units. Defaults to 480.</summary>
    [Parameter]
    public int Width { get; set; } = 480;

    /// <summary>ViewBox height in SVG units. Defaults to 260.</summary>
    [Parameter]
    public int Height { get; set; } = 260;

    /// <summary>Callback invoked when an interactive bar is clicked or activated via keyboard.</summary>
    [Parameter]
    public EventCallback<CyChartDataPoint> OnBarClick { get; set; }

    /// <summary>Localisable text strings. Unset properties keep their English defaults.</summary>
    [Parameter]
    public CyChartText? Text { get; set; }

    /// <inheritdoc />
    protected override string BaseCssClass => "cy-bar-chart";

    private CyChartText EffectiveText => Text ?? DefaultText;

    private bool HasData => Data is { Count: > 0 };

    private bool HasInteractiveBars =>
        OnBarClick.HasDelegate || (Data is not null && Data.Any(p => !string.IsNullOrWhiteSpace(p.Href)));

    private string EffectiveAriaLabel =>
        !string.IsNullOrWhiteSpace(Label) ? Label : EffectiveText.BarChartLabel;

    private string ViewBox => string.Create(CultureInfo.InvariantCulture, $"0 0 {Width} {Height}");

    /// <inheritdoc />
    protected override string BuildCssClass() =>
        CssBuilder.Empty
            .AddClass(BaseCssClass)
            .AddClass("cy-bar-chart--empty", !HasData)
            .AddClass("cy-bar-chart--horizontal", Orientation == Orientation.Horizontal)
            .AddClass("cy-bar-chart--vertical", Orientation == Orientation.Vertical)
            .AddClass(Class)
            .Build();

    /// <inheritdoc />
    protected override void OnParametersValidated()
    {
        base.OnParametersValidated();
        ComputeLayout();
    }

    private void ComputeLayout()
    {
        _bars.Clear();
        _gridlines.Clear();

        if (!HasData)
        {
            return;
        }

        var points = Data!;
        var minVal = Math.Min(0.0, points.Min(p => p.Value));
        var maxVal = Math.Max(0.0, points.Max(p => p.Value));
        var span = maxVal - minVal;
        if (span <= 0)
        {
            maxVal = 1.0;
            span = 1.0;
        }

        if (Orientation == Orientation.Vertical)
        {
            ComputeVerticalLayout(points, minVal, maxVal, span);
        }
        else
        {
            ComputeHorizontalLayout(points, minVal, maxVal, span);
        }
    }

    private void ComputeVerticalLayout(IReadOnlyList<CyChartDataPoint> points, double minVal, double maxVal, double span)
    {
        const double padLeft = 24;
        const double padRight = 16;
        const double padTop = 24;
        const double padBottom = 36;

        var plotW = Math.Max(10.0, Width - padLeft - padRight);
        var plotH = Math.Max(10.0, Height - padTop - padBottom);
        var zeroY = padTop + (maxVal / span) * plotH;

        _baseline = new LineSegment(padLeft, zeroY, padLeft + plotW, zeroY);

        for (var i = 0; i <= 4; i++)
        {
            var y = padTop + (i / 4.0) * plotH;
            _gridlines.Add(new LineSegment(padLeft, y, padLeft + plotW, y));
        }

        var slotW = plotW / points.Count;
        var barW = Math.Clamp(slotW * 0.62, 6.0, 56.0);

        for (var i = 0; i < points.Count; i++)
        {
            var pt = points[i];
            var centerX = padLeft + (i + 0.5) * slotW;
            var x = centerX - barW / 2.0;

            var valY = padTop + ((maxVal - pt.Value) / span) * plotH;
            var barTop = Math.Min(valY, zeroY);
            var barH = Math.Max(2.0, Math.Abs(zeroY - valY));
            if (pt.Value == 0)
            {
                barH = 2.0;
                barTop = zeroY - 1.0;
            }

            var valueLabelY = pt.Value >= 0 ? barTop - 10.0 : barTop + barH + 10.0;
            var axisLabelY = Height - padBottom / 2.0 + 2.0;

            _bars.Add(new BarLayout(
                pt,
                x,
                barTop,
                barW,
                barH,
                centerX,
                valueLabelY,
                "middle",
                centerX,
                axisLabelY,
                "middle"));
        }
    }

    private void ComputeHorizontalLayout(IReadOnlyList<CyChartDataPoint> points, double minVal, double maxVal, double span)
    {
        const double padLeft = 96;
        const double padRight = 44;
        const double padTop = 16;
        const double padBottom = 20;

        var plotW = Math.Max(10.0, Width - padLeft - padRight);
        var plotH = Math.Max(10.0, Height - padTop - padBottom);
        var zeroX = padLeft + ((-minVal) / span) * plotW;

        _baseline = new LineSegment(zeroX, padTop, zeroX, padTop + plotH);

        for (var i = 0; i <= 4; i++)
        {
            var x = padLeft + (i / 4.0) * plotW;
            _gridlines.Add(new LineSegment(x, padTop, x, padTop + plotH));
        }

        var slotH = plotH / points.Count;
        var barH = Math.Clamp(slotH * 0.62, 6.0, 36.0);

        for (var i = 0; i < points.Count; i++)
        {
            var pt = points[i];
            var centerY = padTop + (i + 0.5) * slotH;
            var y = centerY - barH / 2.0;

            var valX = padLeft + ((pt.Value - minVal) / span) * plotW;
            var barLeft = Math.Min(valX, zeroX);
            var barW = Math.Max(2.0, Math.Abs(valX - zeroX));
            if (pt.Value == 0)
            {
                barW = 2.0;
                barLeft = zeroX - 1.0;
            }

            var valueLabelX = pt.Value >= 0 ? barLeft + barW + 6.0 : barLeft - 6.0;
            var valueAnchor = pt.Value >= 0 ? "start" : "end";

            _bars.Add(new BarLayout(
                pt,
                barLeft,
                y,
                barW,
                barH,
                valueLabelX,
                centerY,
                valueAnchor,
                padLeft - 8.0,
                centerY,
                "end"));
        }
    }

    private string GetBarCssClass(CyChartDataPoint point)
    {
        var effectiveColour = point.Colour ?? Colour;
        var colourName = effectiveColour == ComponentColour.Unspecified
            ? "primary"
            : effectiveColour.ToString().ToLowerInvariant();
        return $"cy-bar-chart__bar cy-bar-chart__bar--{colourName}";
    }

    private static string GetBarAriaLabel(CyChartDataPoint point) =>
        $"{point.Label}: {FormatValue(point.Value)}";

    private static string FormatValue(double value) =>
        value.ToString("0.##", CultureInfo.CurrentCulture);

    private static string FormatSvg(double value) =>
        value.ToString("0.##", CultureInfo.InvariantCulture);

    private Task HandleBarClickAsync(CyChartDataPoint point) =>
        OnBarClick.HasDelegate ? OnBarClick.InvokeAsync(point) : Task.CompletedTask;

    private Task HandleBarKeyDownAsync(KeyboardEventArgs e, CyChartDataPoint point)
    {
        if (e.Key is "Enter" or " ")
        {
            return HandleBarClickAsync(point);
        }

        return Task.CompletedTask;
    }

    private static RenderFragment RenderSvgText(
        string cssClass,
        double x,
        double y,
        string textAnchor,
        string content) => builder =>
    {
        builder.OpenElement(0, "text");
        builder.AddAttribute(1, "class", cssClass);
        builder.AddAttribute(2, "x", FormatSvg(x));
        builder.AddAttribute(3, "y", FormatSvg(y));
        builder.AddAttribute(4, "text-anchor", textAnchor);
        builder.AddAttribute(5, "dominant-baseline", "middle");
        builder.AddAttribute(6, "aria-hidden", "true");
        builder.AddContent(7, content);
        builder.CloseElement();
    };

    private readonly record struct LineSegment(double X1, double Y1, double X2, double Y2);

    private readonly record struct BarLayout(
        CyChartDataPoint Point,
        double X,
        double Y,
        double Width,
        double Height,
        double ValueLabelX,
        double ValueLabelY,
        string ValueTextAnchor,
        double AxisLabelX,
        double AxisLabelY,
        string AxisTextAnchor);
}
