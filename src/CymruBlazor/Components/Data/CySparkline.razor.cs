using System.Globalization;
using CymruBlazor.Components.Core;
using CymruBlazor.Contracts;
using CymruBlazor.Enums;
using Microsoft.AspNetCore.Components;

namespace CymruBlazor.Components.Data;

/// <summary>
/// A compact, zero-JS SVG sparkline for showing trends inline or inside cards.
/// </summary>
public partial class CySparkline : CyComponentBase, IHasColour
{
    private static readonly CyChartText DefaultText = new();
    private string _polylinePoints = string.Empty;
    private string _areaPath = string.Empty;

    /// <summary>The ordered data points to plot.</summary>
    [Parameter]
    public IReadOnlyList<CyChartDataPoint>? Data { get; set; }

    /// <summary>Visual style: <see cref="CySparklineVariant.Line"/> or <see cref="CySparklineVariant.Area"/>.</summary>
    [Parameter]
    public CySparklineVariant Variant { get; set; } = CySparklineVariant.Line;

    /// <summary>Semantic colour for the stroke and optional area fill.</summary>
    [Parameter]
    public ComponentColour Colour { get; set; } = ComponentColour.Primary;

    /// <summary>ViewBox width in SVG units. Defaults to 120.</summary>
    [Parameter]
    public int Width { get; set; } = 120;

    /// <summary>ViewBox height in SVG units. Defaults to 32.</summary>
    [Parameter]
    public int Height { get; set; } = 32;

    /// <summary>Stroke width in SVG units. Defaults to 2.</summary>
    [Parameter]
    public double StrokeWidth { get; set; } = 2;

    /// <summary>Accessible label for assistive technology when <see cref="Decorative"/> is false.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Optional SVG <c>&lt;title&gt;</c> element for hover tooltip and accessible naming.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>When true, hides the sparkline from assistive technology.</summary>
    [Parameter]
    public bool Decorative { get; set; }

    /// <summary>Localisable text strings. Unset properties keep their English defaults.</summary>
    [Parameter]
    public CyChartText? Text { get; set; }

    /// <inheritdoc />
    protected override string BaseCssClass => "cy-sparkline";

    private CyChartText EffectiveText => Text ?? DefaultText;

    private bool HasData => Data is { Count: > 0 };

    private string EffectiveAriaLabel =>
        !string.IsNullOrWhiteSpace(Label)
            ? Label
            : !string.IsNullOrWhiteSpace(Title)
                ? Title
                : EffectiveText.SparklineLabel;

    private string ViewBox => string.Create(CultureInfo.InvariantCulture, $"0 0 {Width} {Height}");

    private string StrokeWidthFormatted => StrokeWidth.ToString("0.##", CultureInfo.InvariantCulture);

    /// <inheritdoc />
    protected override string BuildCssClass() =>
        CssBuilder.Empty
            .AddClass(BaseCssClass)
            .AddClass("cy-sparkline--empty", !HasData)
            .AddClass("cy-sparkline--area", Variant == CySparklineVariant.Area)
            .AddClass(ColourModifierClass)
            .AddClass(Class)
            .Build();

    private string? ColourModifierClass => Colour switch
    {
        ComponentColour.Unspecified => "cy-sparkline--primary",
        _ => $"cy-sparkline--{Colour.ToString().ToLowerInvariant()}"
    };

    /// <inheritdoc />
    protected override void OnParametersValidated()
    {
        base.OnParametersValidated();
        ComputeGeometry();
    }

    private void ComputeGeometry()
    {
        if (!HasData)
        {
            _polylinePoints = string.Empty;
            _areaPath = string.Empty;
            return;
        }

        var points = Data!;
        var pad = Math.Clamp(StrokeWidth, 1.0, Math.Min(Width, Height) / 4.0);
        var innerW = Math.Max(1.0, Width - 2 * pad);
        var innerH = Math.Max(1.0, Height - 2 * pad);

        var coords = new List<(double X, double Y)>(points.Count);

        if (points.Count == 1)
        {
            var midY = Height / 2.0;
            coords.Add((pad, midY));
            coords.Add((Width - pad, midY));
        }
        else
        {
            var min = points[0].Value;
            var max = points[0].Value;
            for (var i = 1; i < points.Count; i++)
            {
                if (points[i].Value < min) min = points[i].Value;
                if (points[i].Value > max) max = points[i].Value;
            }

            var range = max - min;
            for (var i = 0; i < points.Count; i++)
            {
                var x = pad + (i / (double)(points.Count - 1)) * innerW;
                var y = range <= 0
                    ? Height / 2.0
                    : pad + (1.0 - (points[i].Value - min) / range) * innerH;
                coords.Add((x, y));
            }
        }

        _polylinePoints = string.Join(" ", coords.Select(c =>
            string.Create(CultureInfo.InvariantCulture, $"{c.X:0.##},{c.Y:0.##}")));

        if (Variant == CySparklineVariant.Area)
        {
            var bottomY = Height - pad;
            var first = coords[0];
            var last = coords[^1];
            var lineSegments = string.Join(" ", coords.Select(c =>
                string.Create(CultureInfo.InvariantCulture, $"L {c.X:0.##} {c.Y:0.##}")));
            _areaPath = string.Create(
                CultureInfo.InvariantCulture,
                $"M {first.X:0.##} {bottomY:0.##} {lineSegments} L {last.X:0.##} {bottomY:0.##} Z");
        }
        else
        {
            _areaPath = string.Empty;
        }
    }
}
