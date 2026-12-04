using CymruBlazor.Enums;

namespace CymruBlazor.Components.Data;

/// <summary>
/// Represents a single data point in a chart or sparkline.
/// </summary>
/// <param name="Label">The category or x-axis label for the data point.</param>
/// <param name="Value">The numeric value of the data point.</param>
/// <param name="Colour">Optional semantic colour override for this point.</param>
/// <param name="Href">Optional URL to navigate to when the data point is activated.</param>
/// <param name="Metadata">Optional arbitrary metadata associated with this data point.</param>
public sealed record CyChartDataPoint(
    string Label,
    double Value,
    ComponentColour? Colour = null,
    string? Href = null,
    object? Metadata = null);
