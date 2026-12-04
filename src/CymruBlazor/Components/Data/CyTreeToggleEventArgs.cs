namespace CymruBlazor.Components.Data;

/// <summary>
/// Event arguments raised when a tree node is expanded or collapsed.
/// </summary>
/// <typeparam name="TItem">The type of item represented by the node.</typeparam>
public sealed class CyTreeToggleEventArgs<TItem>(string key, TItem? item, bool expanded) : EventArgs
{
    /// <summary>The key of the toggled node.</summary>
    public string Key { get; } = key;

    /// <summary>The item associated with the node, if any.</summary>
    public TItem? Item { get; } = item;

    /// <summary>Whether the node is now expanded.</summary>
    public bool Expanded { get; } = expanded;
}
