namespace CymruBlazor.Components.Layout;

/// <summary>
/// Represents a selectable command or navigation entry in <see cref="CyCommandPalette"/>.
/// </summary>
/// <param name="Id">Unique identifier for the command.</param>
/// <param name="Label">Primary display label.</param>
/// <param name="Description">Optional secondary description.</param>
/// <param name="Group">Optional group heading.</param>
/// <param name="Icon">Optional built-in icon name.</param>
/// <param name="Shortcut">Optional keyboard shortcut hint (for display only).</param>
/// <param name="Href">Optional URL to navigate to when executed.</param>
/// <param name="OnExecute">Optional async callback invoked when executed.</param>
/// <param name="Disabled">Whether the command is disabled.</param>
public sealed record CyCommandPaletteItem(
    string Id,
    string Label,
    string? Description = null,
    string? Group = null,
    string? Icon = null,
    string? Shortcut = null,
    string? Href = null,
    Func<Task>? OnExecute = null,
    bool Disabled = false);
