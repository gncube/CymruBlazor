using CymruBlazor.Components.Core;
using Microsoft.AspNetCore.Components;

namespace CymruBlazor.Components.Data;

/// <summary>
/// Declarative node for <see cref="CyTreeView{TItem}"/>.
/// </summary>
public partial class CyTreeNode : CyComponentBase, ITreeNodeRegistrar, IDisposable
{
    private readonly List<CyTreeNode> _children = [];

    [CascadingParameter]
    private ITreeNodeRegistrar? Parent { get; set; }

    /// <summary>Unique key identifying this node.</summary>
    [Parameter]
    public string? Key { get; set; }

    /// <summary>Display text for this node.</summary>
    [Parameter]
    public string? Text { get; set; }

    /// <summary>Optional built-in icon name.</summary>
    [Parameter]
    public string? Icon { get; set; }

    /// <summary>Whether this node is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Whether this node has children (useful for lazy loading).</summary>
    [Parameter]
    public bool HasChildren { get; set; }

    /// <summary>Optional data value associated with this node.</summary>
    [Parameter]
    public object? Value { get; set; }

    /// <summary>Optional nested <see cref="CyTreeNode"/> children.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    internal IReadOnlyList<CyTreeNode> Children => _children;

    internal string EffectiveKey => !string.IsNullOrWhiteSpace(Key) ? Key : Id;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        Parent?.RegisterChild(this);
    }

    void ITreeNodeRegistrar.RegisterChild(CyTreeNode node)
    {
        if (!_children.Contains(node))
        {
            _children.Add(node);
            Parent?.NotifyTreeChanged();
        }
    }

    void ITreeNodeRegistrar.UnregisterChild(CyTreeNode node)
    {
        if (_children.Remove(node))
        {
            Parent?.NotifyTreeChanged();
        }
    }

    void ITreeNodeRegistrar.NotifyTreeChanged() => Parent?.NotifyTreeChanged();

    /// <inheritdoc />
    public void Dispose()
    {
        Parent?.UnregisterChild(this);
        GC.SuppressFinalize(this);
    }
}
