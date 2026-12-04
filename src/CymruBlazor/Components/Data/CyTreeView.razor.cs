using CymruBlazor.Components.Core;
using CymruBlazor.Enums;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace CymruBlazor.Components.Data;

/// <summary>
/// A WAI-ARIA tree view supporting both data-bound and declarative nodes,
/// lazy child loading, single/multiple selection, and roving-tabindex keyboard navigation.
/// </summary>
/// <typeparam name="TItem">The type of items in the tree.</typeparam>
public partial class CyTreeView<TItem> : CyComponentBase, ITreeNodeRegistrar, IAsyncDisposable
{
    private const string OverlayModulePath = "./_content/CymruBlazor/js/cymru-overlay.js";
    private static readonly CyTreeViewText DefaultText = new();

    private readonly List<CyTreeNode> _declarativeNodes = [];
    private readonly List<TreeNodeEntry> _roots = [];
    private readonly List<TreeNodeEntry> _visibleFlat = [];
    private readonly Dictionary<string, IReadOnlyList<TItem>> _lazyChildrenCache = new(StringComparer.Ordinal);
    private readonly HashSet<string> _loadingKeys = new(StringComparer.Ordinal);
    private readonly HashSet<string> _internalExpandedKeys = new(StringComparer.Ordinal);
    private readonly HashSet<string> _internalSelectedKeys = new(StringComparer.Ordinal);

    private IJSObjectReference? _overlayModule;
    private string? _focusedKey;
    private bool _pendingTreeRefresh;

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    /// <summary>Top-level items for data-bound mode.</summary>
    [Parameter]
    public IReadOnlyList<TItem>? Items { get; set; }

    /// <summary>Selector returning child items for a given item.</summary>
    [Parameter]
    public Func<TItem, IEnumerable<TItem>?>? ChildrenSelector { get; set; }

    /// <summary>Selector indicating whether an item has children (useful for lazy loading).</summary>
    [Parameter]
    public Func<TItem, bool>? HasChildrenSelector { get; set; }

    /// <summary>Async loader invoked when an expandable item without loaded children is expanded.</summary>
    [Parameter]
    public Func<TItem, Task<IEnumerable<TItem>>>? OnLoadChildren { get; set; }

    /// <summary>Selector returning a unique string key for each item.</summary>
    [Parameter]
    public Func<TItem, string>? KeySelector { get; set; }

    /// <summary>Selector returning the display text for each item.</summary>
    [Parameter]
    public Func<TItem, string>? TextSelector { get; set; }

    /// <summary>Optional selector returning an icon name for each item.</summary>
    [Parameter]
    public Func<TItem, string?>? IconSelector { get; set; }

    /// <summary>Optional selector returning whether an item is disabled.</summary>
    [Parameter]
    public Func<TItem, bool>? DisabledSelector { get; set; }

    /// <summary>Optional custom template for rendering an item's label.</summary>
    [Parameter]
    public RenderFragment<TItem>? ItemTemplate { get; set; }

    /// <summary>Declarative <see cref="CyTreeNode"/> children when not using <see cref="Items"/>.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Selection mode: <see cref="CyTreeSelectionMode.None"/>, <see cref="CyTreeSelectionMode.Single"/>, or <see cref="CyTreeSelectionMode.Multiple"/>.</summary>
    [Parameter]
    public CyTreeSelectionMode SelectionMode { get; set; } = CyTreeSelectionMode.Single;

    /// <summary>Currently selected item in <see cref="CyTreeSelectionMode.Single"/> mode.</summary>
    [Parameter]
    public TItem? SelectedItem { get; set; }

    /// <summary>Callback raised when <see cref="SelectedItem"/> changes.</summary>
    [Parameter]
    public EventCallback<TItem?> SelectedItemChanged { get; set; }

    /// <summary>Currently selected items in <see cref="CyTreeSelectionMode.Multiple"/> mode.</summary>
    [Parameter]
    public IReadOnlyList<TItem>? SelectedItems { get; set; }

    /// <summary>Callback raised when <see cref="SelectedItems"/> changes.</summary>
    [Parameter]
    public EventCallback<IReadOnlyList<TItem>> SelectedItemsChanged { get; set; }

    /// <summary>Keys of currently expanded nodes.</summary>
    [Parameter]
    public IReadOnlyCollection<string>? ExpandedKeys { get; set; }

    /// <summary>Callback raised when <see cref="ExpandedKeys"/> changes.</summary>
    [Parameter]
    public EventCallback<IReadOnlyCollection<string>> ExpandedKeysChanged { get; set; }

    /// <summary>Callback raised when a node is expanded or collapsed.</summary>
    [Parameter]
    public EventCallback<CyTreeToggleEventArgs<TItem>> OnToggle { get; set; }

    /// <summary>Accessible label for the tree.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Localisable text strings. Unset properties keep their English defaults.</summary>
    [Parameter]
    public CyTreeViewText? Text { get; set; }

    /// <inheritdoc />
    protected override string BaseCssClass => "cy-tree";

    private CyTreeViewText EffectiveText => Text ?? DefaultText;

    private string EffectiveAriaLabel =>
        !string.IsNullOrWhiteSpace(Label) ? Label : EffectiveText.TreeLabel;

    /// <inheritdoc />
    protected override string BuildCssClass() =>
        CssBuilder.Empty
            .AddClass(BaseCssClass)
            .AddClass("cy-tree--empty", _roots.Count == 0)
            .AddClass(Class)
            .Build();

    /// <inheritdoc />
    protected override void OnParametersValidated()
    {
        base.OnParametersValidated();

        if (ExpandedKeys is not null)
        {
            _internalExpandedKeys.Clear();
            foreach (var k in ExpandedKeys)
            {
                _internalExpandedKeys.Add(k);
            }
        }

        if (SelectionMode == CyTreeSelectionMode.Single && SelectedItem is not null)
        {
            _internalSelectedKeys.Clear();
            _internalSelectedKeys.Add(GetKey(SelectedItem));
        }
        else if (SelectionMode == CyTreeSelectionMode.Multiple && SelectedItems is not null)
        {
            _internalSelectedKeys.Clear();
            foreach (var item in SelectedItems)
            {
                _internalSelectedKeys.Add(GetKey(item));
            }
        }

        RebuildTree();
        RefreshCssState();
    }

    /// <inheritdoc />
    protected override void OnAfterRender(bool firstRender)
    {
        base.OnAfterRender(firstRender);
        if (_pendingTreeRefresh)
        {
            _pendingTreeRefresh = false;
            RebuildTree();
            RefreshCssState();
            StateHasChanged();
        }
    }

    void ITreeNodeRegistrar.RegisterChild(CyTreeNode node)
    {
        if (!_declarativeNodes.Contains(node))
        {
            _declarativeNodes.Add(node);
            _pendingTreeRefresh = true;
        }
    }

    void ITreeNodeRegistrar.UnregisterChild(CyTreeNode node)
    {
        if (_declarativeNodes.Remove(node))
        {
            _pendingTreeRefresh = true;
        }
    }

    void ITreeNodeRegistrar.NotifyTreeChanged()
    {
        _pendingTreeRefresh = true;
    }

    private void RebuildTree()
    {
        _roots.Clear();
        _visibleFlat.Clear();

        if (Items is not null)
        {
            BuildFromItems(Items, null, 1, _roots);
        }
        else if (_declarativeNodes.Count > 0)
        {
            BuildFromDeclarative(_declarativeNodes, null, 1, _roots);
        }

        FlattenVisible(_roots);

        if (_visibleFlat.Count == 0)
        {
            _focusedKey = null;
        }
        else if (_focusedKey is null || !_visibleFlat.Any(e => e.Key == _focusedKey))
        {
            _focusedKey = _visibleFlat[0].Key;
        }
    }

    private void BuildFromItems(IReadOnlyList<TItem> items, TreeNodeEntry? parent, int level, List<TreeNodeEntry> target)
    {
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            var key = GetKey(item);
            var text = GetText(item);
            var icon = IconSelector?.Invoke(item);
            var disabled = DisabledSelector?.Invoke(item) ?? false;

            IReadOnlyList<TItem>? rawChildren = ChildrenSelector?.Invoke(item)?.ToList();
            if ((rawChildren is null || rawChildren.Count == 0) && _lazyChildrenCache.TryGetValue(key, out var cached))
            {
                rawChildren = cached;
            }

            var hasChildren = (rawChildren is { Count: > 0 }) || (HasChildrenSelector?.Invoke(item) ?? false);
            var isExpanded = hasChildren && _internalExpandedKeys.Contains(key);
            var isSelected = _internalSelectedKeys.Contains(key);
            var isLoading = _loadingKeys.Contains(key);

            var entry = new TreeNodeEntry(
                key,
                text,
                icon,
                disabled,
                hasChildren,
                isExpanded,
                isSelected,
                isLoading,
                level,
                items.Count,
                i + 1,
                item,
                parent);

            if (isExpanded && rawChildren is { Count: > 0 })
            {
                BuildFromItems(rawChildren, entry, level + 1, entry.Children);
            }

            target.Add(entry);
        }
    }

    private void BuildFromDeclarative(IReadOnlyList<CyTreeNode> nodes, TreeNodeEntry? parent, int level, List<TreeNodeEntry> target)
    {
        for (var i = 0; i < nodes.Count; i++)
        {
            var node = nodes[i];
            var key = node.EffectiveKey;
            var hasChildren = node.Children.Count > 0 || node.HasChildren;
            var isExpanded = hasChildren && _internalExpandedKeys.Contains(key);
            var isSelected = _internalSelectedKeys.Contains(key);
            var isLoading = _loadingKeys.Contains(key);

            var entry = new TreeNodeEntry(
                key,
                node.Text ?? string.Empty,
                node.Icon,
                node.Disabled,
                hasChildren,
                isExpanded,
                isSelected,
                isLoading,
                level,
                nodes.Count,
                i + 1,
                node.Value is TItem typedItem ? typedItem : default,
                parent);

            if (isExpanded && node.Children.Count > 0)
            {
                BuildFromDeclarative(node.Children, entry, level + 1, entry.Children);
            }

            target.Add(entry);
        }
    }

    private void FlattenVisible(IReadOnlyList<TreeNodeEntry> nodes)
    {
        foreach (var node in nodes)
        {
            _visibleFlat.Add(node);
            if (node.IsExpanded && node.Children.Count > 0)
            {
                FlattenVisible(node.Children);
            }
        }
    }

    private string GetKey(TItem item) =>
        KeySelector?.Invoke(item) ?? item?.ToString() ?? string.Empty;

    private string GetText(TItem item) =>
        TextSelector?.Invoke(item) ?? item?.ToString() ?? string.Empty;

    private string GetNodeDomId(string key) => $"{Id}-node-{key}";

    private async Task HandleNodeClickAsync(TreeNodeEntry entry)
    {
        if (entry.Disabled)
        {
            return;
        }

        await SetFocusAsync(entry.Key);

        if (SelectionMode != CyTreeSelectionMode.None)
        {
            await ToggleSelectionAsync(entry);
        }
        else if (entry.IsExpandable)
        {
            await ToggleNodeAsync(entry);
        }
    }

    private async Task ToggleNodeAsync(TreeNodeEntry entry)
    {
        if (!entry.IsExpandable || entry.Disabled)
        {
            return;
        }

        var expanding = !_internalExpandedKeys.Contains(entry.Key);
        if (expanding)
        {
            _internalExpandedKeys.Add(entry.Key);

            if (entry.Item is not null &&
                OnLoadChildren is not null &&
                !_lazyChildrenCache.ContainsKey(entry.Key) &&
                (ChildrenSelector?.Invoke(entry.Item)?.Any() != true))
            {
                _loadingKeys.Add(entry.Key);
                RebuildTree();
                StateHasChanged();

                try
                {
                    var loaded = (await OnLoadChildren(entry.Item)).ToList();
                    _lazyChildrenCache[entry.Key] = loaded;
                }
                finally
                {
                    _loadingKeys.Remove(entry.Key);
                }
            }
        }
        else
        {
            _internalExpandedKeys.Remove(entry.Key);
        }

        RebuildTree();

        if (ExpandedKeysChanged.HasDelegate)
        {
            await ExpandedKeysChanged.InvokeAsync(_internalExpandedKeys.ToArray());
        }

        if (OnToggle.HasDelegate)
        {
            await OnToggle.InvokeAsync(new CyTreeToggleEventArgs<TItem>(entry.Key, entry.Item, expanding));
        }

        StateHasChanged();
    }

    private async Task ToggleSelectionAsync(TreeNodeEntry entry)
    {
        if (entry.Disabled || SelectionMode == CyTreeSelectionMode.None)
        {
            return;
        }

        if (SelectionMode == CyTreeSelectionMode.Single)
        {
            _internalSelectedKeys.Clear();
            _internalSelectedKeys.Add(entry.Key);
            RebuildTree();
            if (SelectedItemChanged.HasDelegate)
            {
                await SelectedItemChanged.InvokeAsync(entry.Item);
            }
        }
        else if (SelectionMode == CyTreeSelectionMode.Multiple)
        {
            if (!_internalSelectedKeys.Add(entry.Key))
            {
                _internalSelectedKeys.Remove(entry.Key);
            }

            RebuildTree();
            if (SelectedItemsChanged.HasDelegate)
            {
                var selectedItems = CollectAllEntries(_roots)
                    .Where(e => _internalSelectedKeys.Contains(e.Key) && e.Item is not null)
                    .Select(e => e.Item!)
                    .ToList();
                await SelectedItemsChanged.InvokeAsync(selectedItems);
            }
        }

        StateHasChanged();
    }

    private static IEnumerable<TreeNodeEntry> CollectAllEntries(IEnumerable<TreeNodeEntry> nodes)
    {
        foreach (var node in nodes)
        {
            yield return node;
            foreach (var child in CollectAllEntries(node.Children))
            {
                yield return child;
            }
        }
    }

    private async Task HandleKeyDownAsync(KeyboardEventArgs e, TreeNodeEntry entry)
    {
        var idx = _visibleFlat.FindIndex(n => n.Key == entry.Key);
        if (idx < 0)
        {
            return;
        }

        switch (e.Key)
        {
            case "ArrowDown":
                if (idx + 1 < _visibleFlat.Count)
                {
                    await SetFocusAsync(_visibleFlat[idx + 1].Key);
                }
                break;

            case "ArrowUp":
                if (idx - 1 >= 0)
                {
                    await SetFocusAsync(_visibleFlat[idx - 1].Key);
                }
                break;

            case "Home":
                if (_visibleFlat.Count > 0)
                {
                    await SetFocusAsync(_visibleFlat[0].Key);
                }
                break;

            case "End":
                if (_visibleFlat.Count > 0)
                {
                    await SetFocusAsync(_visibleFlat[^1].Key);
                }
                break;

            case "ArrowRight":
                if (entry.IsExpandable && !entry.IsExpanded)
                {
                    await ToggleNodeAsync(entry);
                }
                else if (entry.IsExpanded && entry.Children.Count > 0)
                {
                    await SetFocusAsync(entry.Children[0].Key);
                }
                break;

            case "ArrowLeft":
                if (entry.IsExpandable && entry.IsExpanded)
                {
                    await ToggleNodeAsync(entry);
                }
                else if (entry.Parent is not null)
                {
                    await SetFocusAsync(entry.Parent.Key);
                }
                break;

            case "Enter":
            case " ":
                if (SelectionMode != CyTreeSelectionMode.None)
                {
                    await ToggleSelectionAsync(entry);
                }
                else if (entry.IsExpandable)
                {
                    await ToggleNodeAsync(entry);
                }
                break;
        }
    }

    private async Task SetFocusAsync(string key)
    {
        _focusedKey = key;
        StateHasChanged();

        try
        {
            _overlayModule ??= await JSRuntime.InvokeAsync<IJSObjectReference>("import", OverlayModulePath);
            await _overlayModule.InvokeVoidAsync("focusElement", GetNodeDomId(key), true, false);
        }
        catch (JSException)
        {
            // Expected in bUnit tests without JS overlay module loaded.
        }
        catch (InvalidOperationException)
        {
            // Expected during prerendering.
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_overlayModule is not null)
        {
            try
            {
                await _overlayModule.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // Ignore disconnected circuits.
            }
        }

        GC.SuppressFinalize(this);
    }

    private sealed class TreeNodeEntry
    {
        public TreeNodeEntry(
            string key,
            string text,
            string? icon,
            bool disabled,
            bool isExpandable,
            bool isExpanded,
            bool isSelected,
            bool isLoading,
            int level,
            int setSize,
            int posInSet,
            TItem? item,
            TreeNodeEntry? parent)
        {
            Key = key;
            Text = text;
            Icon = icon;
            Disabled = disabled;
            IsExpandable = isExpandable;
            IsExpanded = isExpanded;
            IsSelected = isSelected;
            IsLoading = isLoading;
            Level = level;
            SetSize = setSize;
            PosInSet = posInSet;
            Item = item;
            Parent = parent;
        }

        public string Key { get; }
        public string Text { get; }
        public string? Icon { get; }
        public bool Disabled { get; }
        public bool IsExpandable { get; }
        public bool IsExpanded { get; }
        public bool IsSelected { get; }
        public bool IsLoading { get; }
        public int Level { get; }
        public int SetSize { get; }
        public int PosInSet { get; }
        public TItem? Item { get; }
        public TreeNodeEntry? Parent { get; }
        public List<TreeNodeEntry> Children { get; } = [];
    }
}
