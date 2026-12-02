using CymruBlazor.Accessibility.Focus;
using CymruBlazor.Components.Core;
using CymruBlazor.Contracts;
using CymruBlazor.Enums;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace CymruBlazor.Components.Layout;

/// <summary>
/// An interactive, non-modal disclosure overlay anchored to a trigger button.
/// Suitable for column choosers, filter panels, and rich interactive controls.
/// </summary>
public partial class CyPopover : CyLayoutComponentBase, IHasDisabledState, IAsyncDisposable
{
    private static readonly CyPopoverText DefaultText = new();

    private ElementReference _root;
    private ElementReference _trigger;
    private DotNetObjectReference<CyPopover>? _selfReference;
    private IJSObjectReference? _module;
    private int _token;
    private bool _open;
    private bool _seenOpen;
    private bool _paramsInitialized;
    private bool _pendingFocusTrigger;

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    /// <summary>Accessible name of the trigger button. Required when <see cref="TriggerText"/> is not set.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Optional visible text rendered inside the trigger button.</summary>
    [Parameter]
    public string? TriggerText { get; set; }

    /// <summary>Optional icon name (from <c>IconRegistry</c>) rendered inside the trigger button.</summary>
    [Parameter]
    public string? TriggerIcon { get; set; }

    /// <summary>Custom content rendered inside the trigger button, overriding <see cref="TriggerText"/> and <see cref="TriggerIcon"/>.</summary>
    [Parameter]
    public RenderFragment? TriggerContent { get; set; }

    /// <summary>Optional CSS class(es) added to the trigger button.</summary>
    [Parameter]
    public string? TriggerClass { get; set; }

    /// <summary>Optional heading displayed at the top of the popover panel.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>Whether to show a close button in the popover header. Defaults to <see langword="false"/>.</summary>
    [Parameter]
    public bool ShowCloseButton { get; set; }

    /// <summary>Placement of the popover panel relative to the trigger. Defaults to <see cref="CyPopoverPlacement.BottomStart"/>.</summary>
    [Parameter]
    public CyPopoverPlacement Placement { get; set; } = CyPopoverPlacement.BottomStart;

    /// <summary>Whether the popover is currently open. Two-way bindable.</summary>
    [Parameter]
    public bool Open { get; set; }

    /// <summary>Raised when <see cref="Open"/> changes.</summary>
    [Parameter]
    public EventCallback<bool> OpenChanged { get; set; }

    /// <summary>Whether the trigger button is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Whether clicking outside the popover closes it. Defaults to <see langword="true"/>.</summary>
    [Parameter]
    public bool CloseOnOutsideClick { get; set; } = true;

    /// <summary>Whether the panel matches the trigger width. Defaults to <see langword="false"/>.</summary>
    [Parameter]
    public bool MatchTriggerWidth { get; set; }

    /// <summary>Localised phrases for the popover. When <see langword="null"/>, English defaults are used.</summary>
    [Parameter]
    public CyPopoverText? Text { get; set; }

    /// <inheritdoc />
    protected override string BaseCssClass => "cy-popover";

    private string TriggerId => $"{Id}-trigger";

    private string PanelId => $"{Id}-panel";

    private string TitleId => $"{Id}-title";

    private CyPopoverText EffectiveText => Text ?? DefaultText;

    private bool HasVisibleTriggerText => !string.IsNullOrWhiteSpace(TriggerText);

    private string? TriggerAriaLabel =>
        !HasVisibleTriggerText && !string.IsNullOrWhiteSpace(Label)
            ? Label
            : null;

    private string PanelLabelledBy =>
        !string.IsNullOrWhiteSpace(Title) ? TitleId : TriggerId;

    private string TriggerCssClass =>
        CssBuilder.Empty
            .AddClass("cy-popover__trigger")
            .AddClass("cy-popover__trigger--icon-only", !HasVisibleTriggerText && TriggerContent is null)
            .AddClass(TriggerClass)
            .Build();

    private string PanelCssClass =>
        CssBuilder.Empty
            .AddClass("cy-popover__panel")
            .AddClass($"cy-popover__panel--{PlacementModifier}")
            .AddClass("cy-popover__panel--match-width", MatchTriggerWidth)
            .Build();

    private string PlacementModifier => Placement switch
    {
        CyPopoverPlacement.BottomEnd => "bottom-end",
        CyPopoverPlacement.TopStart => "top-start",
        CyPopoverPlacement.TopEnd => "top-end",
        _ => "bottom-start"
    };

    /// <inheritdoc />
    protected override void OnParametersValidated()
    {
        if (!_paramsInitialized || Open != _seenOpen)
        {
            _paramsInitialized = true;
            _seenOpen = Open;
            _open = Open;
            RefreshCssState();
        }
    }

    /// <inheritdoc />
    protected override string BuildCssClass() =>
        CssBuilder.Empty
            .AddClass(BaseCssClass)
            .AddClass("cy-popover--open", _open)
            .AddClass("cy-popover--disabled", Disabled)
            .AddClass(Class)
            .Build();

    /// <inheritdoc />
    protected override void ValidateParameters()
    {
        base.ValidateParameters();

        if (string.IsNullOrWhiteSpace(Label) && string.IsNullOrWhiteSpace(TriggerText))
        {
            throw new InvalidOperationException(
                $"{nameof(CyPopover)} requires either {nameof(Label)} or {nameof(TriggerText)} to name the trigger button.");
        }
    }

    /// <summary>Closes the popover programmatically.</summary>
    public Task CloseAsync(bool returnFocusToTrigger = false) =>
        SetOpenAsync(false, returnFocusToTrigger);

    private async Task ToggleAsync()
    {
        if (Disabled)
        {
            return;
        }

        await SetOpenAsync(!_open, returnFocusToTrigger: false);
    }

    private Task CloseFromButtonAsync() => SetOpenAsync(false, returnFocusToTrigger: true);

    private async Task SetOpenAsync(bool open, bool returnFocusToTrigger)
    {
        if (_open == open)
        {
            return;
        }

        _open = open;
        RefreshCssState();

        if (OpenChanged.HasDelegate)
        {
            await OpenChanged.InvokeAsync(open);
        }

        if (!open && returnFocusToTrigger)
        {
            _pendingFocusTrigger = true;
        }

        StateHasChanged();
    }

    private async Task HandleTriggerKeyDownAsync(KeyboardEventArgs args)
    {
        if (Disabled)
        {
            return;
        }

        if (args.Key == "Escape" && _open)
        {
            await SetOpenAsync(false, returnFocusToTrigger: true);
        }
    }

    private async Task HandlePanelKeyDownAsync(KeyboardEventArgs args)
    {
        if (args.Key == "Escape" && _open)
        {
            await SetOpenAsync(false, returnFocusToTrigger: true);
        }
    }

    /// <summary>
    /// Called by JS interop when a pointer down occurs outside the popover root.
    /// </summary>
    [JSInvokable]
    public async Task OnOutsidePointer()
    {
        if (_open && CloseOnOutsideClick)
        {
            await InvokeAsync(() => SetOpenAsync(false, returnFocusToTrigger: false));
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_open && _token == 0)
        {
            await AttachAsync();
        }
        else if (!_open && _token != 0)
        {
            await DetachAsync();
        }

        if (_pendingFocusTrigger)
        {
            _pendingFocusTrigger = false;
            try
            {
                await _trigger.FocusAsync();
            }
            catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException)
            {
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
