using System.Globalization;
using CymruBlazor.Accessibility;
using CymruBlazor.Accessibility.Notifications;
using CymruBlazor.Components.Accessibility;
using CymruBlazor.Components.Core;
using CymruBlazor.Enums;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace CymruBlazor.Components.Layout;

/// <summary>
/// A modal command palette (Ctrl+K / Cmd+K) wrapping <see cref="CyDialog"/> with a
/// WAI-ARIA combobox, keyboard navigation, sync/async search, and live-region announcements.
/// </summary>
public partial class CyCommandPalette : CyComponentBase, ICommandPaletteRegistrar, IAsyncDisposable
{
    private const string OverlayModulePath = "./_content/CymruBlazor/js/cymru-overlay.js";
    private static readonly CyCommandPaletteText DefaultText = new();

    private readonly List<(CyCommandItem Item, string? GroupTitle)> _declarativeItems = [];
    private List<CyCommandPaletteItem> _filteredItems = [];
    private string _query = string.Empty;
    private int _activeIndex = -1;
    private string _announcement = string.Empty;
    private bool _pendingRefresh;
    private CyLiveRegion? _liveRegion;

    private IJSObjectReference? _overlayModule;
    private DotNetObjectReference<CyCommandPalette>? _selfRef;
    private int _shortcutToken;
    private CancellationTokenSource? _searchCts;

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    [Inject]
    private NavigationManager NavigationManager { get; set; } = default!;

    [Inject]
    private IServiceProvider ServiceProvider { get; set; } = default!;

    /// <summary>Whether the command palette is open. Two-way bindable.</summary>
    [Parameter]
    public bool Open { get; set; }

    /// <summary>Callback raised when <see cref="Open"/> changes.</summary>
    [Parameter]
    public EventCallback<bool> OpenChanged { get; set; }

    /// <summary>Static list of command items.</summary>
    [Parameter]
    public IReadOnlyList<CyCommandPaletteItem>? Items { get; set; }

    /// <summary>Optional async search provider invoked as the query changes.</summary>
    [Parameter]
    public Func<string, CancellationToken, Task<IReadOnlyList<CyCommandPaletteItem>>>? SearchProvider { get; set; }

    /// <summary>Optional declarative <see cref="CyCommandGroup"/> and <see cref="CyCommandItem"/> children.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Whether to register the global Ctrl+K / Cmd+K keyboard shortcut. Defaults to true.</summary>
    [Parameter]
    public bool EnableGlobalShortcut { get; set; } = true;

    /// <summary>Optional dialog title override.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>Optional search input placeholder override.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Callback raised when any command item is executed.</summary>
    [Parameter]
    public EventCallback<CyCommandPaletteItem> OnItemExecuted { get; set; }

    /// <summary>Localisable text strings. Unset properties keep their English defaults.</summary>
    [Parameter]
    public CyCommandPaletteText? Text { get; set; }

    /// <inheritdoc />
    protected override string BaseCssClass => "cy-command-palette";

    private CyCommandPaletteText EffectiveText => Text ?? DefaultText;

    private string EffectiveTitle => !string.IsNullOrWhiteSpace(Title) ? Title : EffectiveText.Title;

    private string EffectivePlaceholder => !string.IsNullOrWhiteSpace(Placeholder) ? Placeholder : EffectiveText.SearchPlaceholder;

    private const string DialogCssClass = "cy-command-palette-dialog";

    private string ListboxId => $"{Id}-listbox";

    private string? ActiveOptionDomId =>
        _activeIndex >= 0 && _activeIndex < _filteredItems.Count
            ? GetOptionDomId(_activeIndex)
            : null;

    private bool HasLiveRegionService => ServiceProvider?.GetService(typeof(ILiveRegionRegistry)) is not null;

    /// <inheritdoc />
    protected override void OnParametersValidated()
    {
        base.OnParametersValidated();
        ApplyLocalFilter();
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (_pendingRefresh)
        {
            _pendingRefresh = false;
            ApplyLocalFilter();
            StateHasChanged();
        }

        if (firstRender && EnableGlobalShortcut)
        {
            try
            {
                _overlayModule ??= await JSRuntime.InvokeAsync<IJSObjectReference>("import", OverlayModulePath);
                _selfRef ??= DotNetObjectReference.Create(this);
                _shortcutToken = await _overlayModule.InvokeAsync<int>("registerCommandPaletteShortcut", _selfRef);
            }
            catch (JSException)
            {
                // Expected in bUnit tests without JS module.
            }
            catch (InvalidOperationException)
            {
                // Expected during prerendering.
            }
        }
    }

    /// <summary>Invoked from JS interop when Ctrl+K / Cmd+K is pressed.</summary>
    [JSInvokable]
    public async Task ToggleFromShortcutAsync()
    {
        var next = !Open;
        Open = next;
        if (next)
        {
            _query = string.Empty;
            await RefreshResultsAsync();
        }

        if (OpenChanged.HasDelegate)
        {
            await OpenChanged.InvokeAsync(next);
        }

        StateHasChanged();
    }

    void ICommandPaletteRegistrar.RegisterItem(CyCommandItem item, string? groupTitle)
    {
        if (_declarativeItems.All(x => x.Item != item))
        {
            _declarativeItems.Add((item, groupTitle));
            _pendingRefresh = true;
        }
    }

    void ICommandPaletteRegistrar.UnregisterItem(CyCommandItem item)
    {
        if (_declarativeItems.RemoveAll(x => x.Item == item) > 0)
        {
            _pendingRefresh = true;
        }
    }

    void ICommandPaletteRegistrar.NotifyChanged() => _pendingRefresh = true;

    private IReadOnlyList<CyCommandPaletteItem> GetSourceItems()
    {
        if (Items is not null)
        {
            return Items;
        }

        return _declarativeItems.Select(x => x.Item.ToModel(x.GroupTitle)).ToList();
    }

    private void ApplyLocalFilter()
    {
        if (SearchProvider is not null && !string.IsNullOrEmpty(_query))
        {
            return;
        }

        var source = GetSourceItems();
        if (string.IsNullOrWhiteSpace(_query))
        {
            _filteredItems = source.ToList();
        }
        else
        {
            var term = _query.Trim();
            _filteredItems = source
                .Where(i =>
                    i.Label.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrWhiteSpace(i.Description) && i.Description.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrWhiteSpace(i.Group) && i.Group.Contains(term, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        ResetActiveIndex();
        UpdateAnnouncementText();
    }

    private async Task HandleInputAsync(ChangeEventArgs e)
    {
        _query = e.Value?.ToString() ?? string.Empty;
        await RefreshResultsAsync();
    }

    private async Task RefreshResultsAsync()
    {
        if (SearchProvider is not null)
        {
            _searchCts?.Cancel();
            _searchCts?.Dispose();
            _searchCts = new CancellationTokenSource();
            var ct = _searchCts.Token;

            try
            {
                var results = await SearchProvider(_query, ct);
                if (!ct.IsCancellationRequested)
                {
                    _filteredItems = results.ToList();
                    ResetActiveIndex();
                    await AnnounceAsync();
                }
            }
            catch (OperationCanceledException)
            {
                // Ignore superseded searches.
            }
        }
        else
        {
            ApplyLocalFilter();
            await AnnounceAsync();
        }
    }

    private void ResetActiveIndex()
    {
        _activeIndex = _filteredItems.FindIndex(i => !i.Disabled);
    }

    private void UpdateAnnouncementText()
    {
        _announcement = _filteredItems.Count == 0
            ? EffectiveText.EmptyResults
            : string.Format(CultureInfo.CurrentCulture, EffectiveText.ResultsCount, _filteredItems.Count);
    }

    private async Task AnnounceAsync()
    {
        UpdateAnnouncementText();
        if (_liveRegion is not null)
        {
            await _liveRegion.Handle(
                new LiveRegionAnnouncement(_announcement, LiveRegionPoliteness.Polite),
                CancellationToken.None);
        }
    }

    private async Task HandleKeyDownAsync(KeyboardEventArgs e)
    {
        if (_filteredItems.Count == 0)
        {
            return;
        }

        switch (e.Key)
        {
            case "ArrowDown":
                MoveActive(1);
                break;

            case "ArrowUp":
                MoveActive(-1);
                break;

            case "Home":
                _activeIndex = _filteredItems.FindIndex(i => !i.Disabled);
                break;

            case "End":
                _activeIndex = _filteredItems.FindLastIndex(i => !i.Disabled);
                break;

            case "Enter":
                if (_activeIndex >= 0 && _activeIndex < _filteredItems.Count)
                {
                    await ExecuteItemAsync(_filteredItems[_activeIndex]);
                }
                break;
        }
    }

    private void MoveActive(int delta)
    {
        if (_filteredItems.Count == 0 || _filteredItems.All(i => i.Disabled))
        {
            _activeIndex = -1;
            return;
        }

        var idx = _activeIndex;
        for (var step = 0; step < _filteredItems.Count; step++)
        {
            idx = (idx + delta + _filteredItems.Count) % _filteredItems.Count;
            if (!_filteredItems[idx].Disabled)
            {
                _activeIndex = idx;
                return;
            }
        }
    }

    private async Task ExecuteItemAsync(CyCommandPaletteItem item)
    {
        if (item.Disabled)
        {
            return;
        }

        if (item.OnExecute is not null)
        {
            await item.OnExecute();
        }

        if (OnItemExecuted.HasDelegate)
        {
            await OnItemExecuted.InvokeAsync(item);
        }

        if (!string.IsNullOrWhiteSpace(item.Href))
        {
            NavigationManager.NavigateTo(item.Href);
        }

        await CloseAsync();
    }

    private async Task HandleDialogOpenChangedAsync(bool isOpen)
    {
        if (Open != isOpen)
        {
            Open = isOpen;
            if (OpenChanged.HasDelegate)
            {
                await OpenChanged.InvokeAsync(isOpen);
            }
        }
    }

    private async Task CloseAsync()
    {
        Open = false;
        _query = string.Empty;
        if (OpenChanged.HasDelegate)
        {
            await OpenChanged.InvokeAsync(false);
        }
    }

    private string GetOptionDomId(int index) => $"{Id}-option-{index}";

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        _searchCts?.Cancel();
        _searchCts?.Dispose();

        if (_overlayModule is not null)
        {
            try
            {
                if (_shortcutToken != 0)
                {
                    await _overlayModule.InvokeVoidAsync("unregisterCommandPaletteShortcut", _shortcutToken);
                }

                await _overlayModule.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // Ignore disconnected circuits.
            }
            catch (JSException)
            {
                // Ignore in test environments.
            }
        }

        _selfRef?.Dispose();
        GC.SuppressFinalize(this);
    }
}
