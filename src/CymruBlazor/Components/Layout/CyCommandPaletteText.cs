namespace CymruBlazor.Components.Layout;

/// <summary>
/// Localisable phrases for <see cref="CyCommandPalette"/>.
/// Unset properties keep their English defaults.
/// </summary>
public sealed record CyCommandPaletteText
{
    /// <summary>Dialog title and accessible name.</summary>
    public string Title { get; init; } = "Command palette";

    /// <summary>Accessible label for the search input.</summary>
    public string SearchLabel { get; init; } = "Search commands";

    /// <summary>Placeholder text for the search input.</summary>
    public string SearchPlaceholder { get; init; } = "Type a command or search...";

    /// <summary>Message shown when no commands match the search query.</summary>
    public string EmptyResults { get; init; } = "No matching commands";

    /// <summary>Format string announced by the live region when results change.</summary>
    public string ResultsCount { get; init; } = "{0} results available";

    /// <summary>Accessible label for the dialog close button.</summary>
    public string CloseLabel { get; init; } = "Close";
}
