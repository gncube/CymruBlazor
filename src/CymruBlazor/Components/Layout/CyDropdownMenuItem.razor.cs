using CymruBlazor.Components.Core;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace CymruBlazor.Components.Layout;

/// <summary>
/// One action or link item inside a <see cref="CyDropdownMenu"/>.
/// </summary>
public partial class CyDropdownMenuItem : CyComponentBase, IDisposable
{
    private ElementReference _element;

    [CascadingParameter]
    private CyDropdownMenu? Menu { get; set; }

    /// <summary>Item label when <see cref="ChildContent"/> is not provided.</summary>
    [Parameter]
    public string? Text { get; set; }

    /// <summary>Optional secondary description text below the item label.</summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary>Custom content replacing <see cref="Text"/>.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Optional leading icon name (from <c>IconRegistry</c>).</summary>
    [Parameter]
    public string? Icon { get; set; }

    /// <summary>Optional navigation URL; renders an <c>&lt;a role="menuitem"&gt;</c> when set.</summary>
    [Parameter]
    public string? Href { get; set; }

    /// <summary>Whether the item is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Marks a destructive action (e.g. "Delete") with danger styling.</summary>
    [Parameter]
    public bool Destructive { get; set; }

    /// <summary>Raised when an enabled item is activated.</summary>
    [Parameter]
    public EventCallback OnClick { get; set; }

    /// <inheritdoc />
    protected override string BaseCssClass => "cy-dropdown-menu__item";

    /// <inheritdoc />
    protected override string BuildCssClass() =>
        CssBuilder.Empty
            .AddClass(BaseCssClass)
            .AddClass("cy-dropdown-menu__item--destructive", Destructive)
            .AddClass("cy-dropdown-menu__item--disabled", Disabled)
            .AddClass(Class)
            .Build();

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (Menu is null)
        {
            throw new InvalidOperationException(
                $"{nameof(CyDropdownMenuItem)} must be placed inside a {nameof(CyDropdownMenu)}.");
        }

        Menu.Register(this);
    }

    private Task ActivateAsync() =>
        Menu is null ? Task.CompletedTask : Menu.ActivateAsync(this);

    internal void RefreshVisualState()
    {
        RefreshCssState();
        StateHasChanged();
    }

    internal async ValueTask FocusAsync()
    {
        try
        {
            await _element.FocusAsync();
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException)
        {
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Menu?.Unregister(this);
        GC.SuppressFinalize(this);
    }
}
