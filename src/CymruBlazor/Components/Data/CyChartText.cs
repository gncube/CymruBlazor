namespace CymruBlazor.Components.Data;

/// <summary>
/// Localisable phrases for <see cref="CySparkline"/> and <see cref="CyBarChart"/>.
/// Unset properties keep their English defaults.
/// </summary>
public sealed record CyChartText
{
    /// <summary>Default accessible label for a sparkline when <see cref="CySparkline.Label"/> is not set.</summary>
    public string SparklineLabel { get; init; } = "Trend sparkline";

    /// <summary>Default accessible label for a bar chart when <see cref="CyBarChart.Label"/> is not set.</summary>
    public string BarChartLabel { get; init; } = "Bar chart";

    /// <summary>Message shown when the chart has no data points.</summary>
    public string EmptyData { get; init; } = "No data available";

    /// <summary>Column header for category labels in the accessible data table.</summary>
    public string CategoryHeader { get; init; } = "Category";

    /// <summary>Column header for numeric values in the accessible data table.</summary>
    public string ValueHeader { get; init; } = "Value";
}
