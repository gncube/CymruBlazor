using CymruBlazor.Accessibility.Focus;
using CymruBlazor.Components.Core;
using CymruBlazor.Contracts;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace CymruBlazor.Components.Layout;

/// <summary>
/// A WAI-ARIA menu button that opens a dropdown list of actions (<see cref="CyDropdownMenuItem"/>),
/// section labels (<see cref="CyDropdownMenuLabel"/>), and dividers (<see cref="CyDropdownMenuDivider"/>).
/// </summary>
public partial class CyDropdownMenu : CyLayoutComponentBase, IHasDisabledState, IAsyncDisposable
{
    private enum FocusRequest { None, First, Last, Trigger }

    private readonly List<CyDropdownMenuItem> _items = [];
    private ElementReference _root;
    private ElementReference _trigger;
    private DotNetObjectReference<CyDropdownMenu>? _selfReference;
    private IJSObjectReference? _module;
    private int _token;
    private CyDropdownMenuItem? _activeItem;
    private FocusRequest _pendingFocus;

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    /// <summary>Accessible name of the trigger button. Required when <see cref="Text"/> is not set.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Optional visible text on the trigger button.</summary>
    [Parameter]
    public string? Text { get; set; }

    /// <summary>Optional leading icon name (from <c>IconRegistry</c>). Defaults to <c>"more"</c> when <see cref="Text"/> is empty.</summary>
    [Parameter]
    public string? Icon { get; set; }

    /// <summary>Whether to show a trailing chevron icon. Defaults to <see langword="true"/> when <see cref="Text"/> is set.</summary>
    [Parameter]
    public bool? ShowChevron { get; set; }

    /// <summary>Optional CSS class(es) added to the trigger button.</summary>
    [Parameter]
    public string? TriggerClass { get; set; }

    /// <summary>Whether the menu is open. Two-way bindable.</summary>
    [Parameter]
    public bool Open { get; set; }

    /// <summary>Raised when <see cref="Open"/> changes.</summary>
    [Parameter]
    public EventCallback<bool> OpenChanged { get; set; }

    /// <summary>Disables the trigger button.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>When <see langword="true"/>, aligns the menu's right edge with the trigger's right edge.</summary>
    [Parameter]
    public bool AlignEnd { get; set; }

    /// <inheritdoc />
    protected override string BaseCssClass => "cy-dropdown-menu";

    private string TriggerId => $"{Id}-trigger";

    private string ListId => $"{Id}-list";

    private bool HasVisibleText => !string.IsNullOrWhiteSpace(Text);

    private string? EffectiveIcon =>
        !string.IsNullOrWhiteSpace(Icon)
            ? Icon
            : (!HasVisibleText ? "more" : null);

    private bool EffectiveShowChevron => ShowChevron ?? HasVisibleText;

    private string TriggerCssClass =>
        CssBuilder.Empty
            .AddClass("cy-dropdown-menu__trigger")
            .AddClass("cy-dropdown-menu__trigger--icon-only", !HasVisibleText)
            .AddClass(TriggerClass)
            .Build();

    private string ListCssClass =>
        CssBuilder.Empty
            .AddClass("cy-dropdown-menu__list")
            .AddClass(AlignEnd ? "cy-dropdown-menu__list--end" : "cy-dropdown-menu__list--start")
            .Build();

    /// <inheritdoc />
    protected override string BuildCssClass() =>
        CssBuilder.Empty
            .AddClass(BaseCssClass)
            .AddClass("cy-dropdown-menu--open", Open)
            .AddClass("cy-dropdown-menu--disabled", Disabled)
            .AddClass(Class)
            .Build();

    /// <inheritdoc />
    protected override void ValidateParameters()
    {
        base.ValidateParameters();

        if (string.IsNullOrWhiteSpace(Label) && string.IsNullOrWhiteSpace(Text))
        {
            throw new InvalidOperationException(
                $"{nameof(CyDropdownMenu)} requires either {nameof(Label)} or {nameof(Text)} to name the trigger button.");
        }
    }

    internal bool IsActive(CyDropdownMenuItem item) => ReferenceEquals(_activeItem, item);

    internal void Register(CyDropdownMenuItem item)
    {
        _items.Add(item);
        _activeItem ??= item.Disabled ? null : item;
    }

    internal void Unregister(CyDropdownMenuItem item)
    {
        _items.Remove(item);
        if (ReferenceEquals(_activeItem, item))
        {
            _activeItem = _items.FirstOrDefault(i => !i.Disabled);
        }
    }

    internal async Task ActivateAsync(CyDropdownMenuItem item)
    {
        if (item.Disabled)
        {
            return;
        }

        await SetOpenAsync(false, focus: string.IsNullOrWhiteSpace(item.Href) ? FocusRequest.Trigger : FocusRequest.None);

        if (item.OnClick.HasDelegate)
        {
            await item.OnClick.InvokeAsync();
        }
    }

    private async Task ToggleAsync()
    {
        if (Disabled)
        {
            return;
        }

        await SetOpenAsync(!Open, Open ? FocusRequest.None : FocusRequest.First);
    }

    private async Task SetOpenAsync(bool open, FocusRequest focus)
    {
        if (Open == open)
        {
            return;
        }

        Open = open;
        if (!open)
        {
            _activeItem = null;
        }

        _pendingFocus = focus;
        RefreshCssState();

        if (OpenChanged.HasDelegate)
        {
            await OpenChanged.InvokeAsync(open);
        }

        StateHasChanged();
    }

    private async Task HandleTriggerKeyDownAsync(KeyboardEventArgs args)
    {
        if (Disabled)
        {
            return;
        }

        switch (args.Key)
        {
            case "Enter":
            case " ":
            case "ArrowDown":
                if (!Open)
                {
                    await SetOpenAsync(true, FocusRequest.First);
                }
                else
                {
                    await FocusEnabledAsync(fromEnd: false);
                }
                break;

            case "ArrowUp":
                if (!Open)
                {
                    await SetOpenAsync(true, FocusRequest.Last);
                }
                else
                {
                    await FocusEnabledAsync(fromEnd: true);
                }
                break;

            case "Escape" when Open:
                await SetOpenAsync(false, FocusRequest.Trigger);
                break;
        }
    }

    private async Task HandleListKeyDownAsync(KeyboardEventArgs args)
    {
        switch (args.Key)
        {
            case "ArrowDown":
                await MoveAsync(1);
                break;
            case "ArrowUp":
                await MoveAsync(-1);
                break;
            case "Home":
                await FocusEnabledAsync(fromEnd: false);
                break;
            case "End":
                await FocusEnabledAsync(fromEnd: true);
                break;
            case "Escape":
                await SetOpenAsync(false, FocusRequest.Trigger);
                break;
            case "Tab":
                await SetOpenAsync(false, FocusRequest.None);
                break;
        }
    }

    private Task MoveAsync(int delta)
    {
        var enabled = _items.Where(i => !i.Disabled).ToList();
        if (enabled.Count == 0)
        {
            return Task.CompletedTask;
        }

        var currentIndex = _activeItem is null ? -1 : enabled.IndexOf(_activeItem);
        var nextIndex = currentIndex < 0
            ? (delta > 0 ? 0 : enabled.Count - 1)
            : (currentIndex + delta + enabled.Count) % enabled.Count;

        return SetActiveAsync(enabled[nextIndex]);
    }

    private Task FocusEnabledAsync(bool fromEnd)
    {
        var enabled = _items.Where(i => !i.Disabled).ToList();
        if (enabled.Count == 0)
        {
            return Task.CompletedTask;
        }

        return SetActiveAsync(fromEnd ? enabled[^1] : enabled[0]);
    }

    private async Task SetActiveAsync(CyDropdownMenuItem target)
    {
        var previous = _activeItem;
        _activeItem = target;
        previous?.RefreshVisualState();
        target.RefreshVisualState();
        await target.FocusAsync();
    }

    /// <summary>
    /// Called by JS interop when a pointer down occurs outside the menu root.
    /// </summary>
    [JSInvokable]
    public async Task OnOutsidePointer()
    {
        if (Open)
        {
            await InvokeAsync(() => SetOpenAsync(false, FocusRequest.None));
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (Open && _token == 0)
        {
            await AttachAsync();
        }
        else if (!Open && _token != 0)
        {
            await DetachAsync();
        }

        if (_pendingFocus != FocusRequest.None)
        {
            var focus = _pendingFocus;
            _pendingFocus = FocusRequest.None;

            switch (focus)
            {
                case FocusRequest.First:
                    await FocusEnabledAsync(fromEnd: false);
                    break;
                case FocusRequest.Last:
                    await FocusEnabledAsync(fromEnd: true);
                    break;
                case FocusRequest.Trigger:
                    try
                    {
                        await _trigger.FocusAsync();
                    }
                    catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException)
                    {
                    }
                    break;
            }
        }
    }

    private async Task AttachAsync()
    {
        if (_token != 0)
        {
            return;
        }

        try
        {
            _module ??= await EditingInterop.ImportAsync(JSRuntime);
            _selfReference ??= DotNetObjectReference.Create(this);
            _token = await _module.InvokeAsync<int>("attachMenu", _root, _selfReference);
        }
        catch (Exception)
        {
            // Operates gracefully without JS.
        }
    }

    private async Task DetachAsync()
    {
        if (_token != 0 && _module is not null)
        {
            try
            {
                await _module.InvokeVoidAsync("detachMenu", _token);
            }
            catch (Exception ex) when (ex is JSException or JSDisconnectedException or ObjectDisposedException or InvalidOperationException)
            {
            }

            _token = 0;
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);

        try
        {
            if (_module is not null)
            {
                await DetachAsync();
                await _module.DisposeAsync();
                _module = null;
            }
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or ObjectDisposedException or InvalidOperationException)
        {
        }

        _selfReference?.Dispose();
        _selfReference = null;
    }
}
