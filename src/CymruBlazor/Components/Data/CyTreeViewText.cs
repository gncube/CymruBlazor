namespace CymruBlazor.Components.Data;

/// <summary>
/// Localisable phrases for <see cref="CyTreeView{TItem}"/>.
/// Unset properties keep their English defaults.
/// </summary>
public sealed record CyTreeViewText
{
    /// <summary>Default accessible label for the tree when <see cref="CyTreeView{TItem}.Label"/> is not set.</summary>
    public string TreeLabel { get; init; } = "Tree view";

    /// <summary>Accessible label for the expand toggle button.</summary>
    public string ExpandNode { get; init; } = "Expand";

    /// <summary>Accessible label for the collapse toggle button.</summary>
    public string CollapseNode { get; init; } = "Collapse";

    /// <summary>Visually hidden text announced while child nodes are loading.</summary>
    public string LoadingChildren { get; init; } = "Loading";

    /// <summary>Message shown when the tree has no items.</summary>
    public string EmptyText { get; init; } = "No items";
}
