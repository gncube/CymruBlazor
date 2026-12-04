using CymruBlazor.Components.Core;
using Microsoft.AspNetCore.Components;

namespace CymruBlazor.Components.Layout;

/// <summary>
/// Declarative command item for <see cref="CyCommandPalette"/>.
/// </summary>
public partial class CyCommandItem : CyComponentBase, IDisposable
{
    [CascadingParameter]
    private ICommandPaletteRegistrar? Parent { get; set; }

    /// <summary>Primary display label.</summary>
    [Parameter, EditorRequired]
    public required string Label { get; set; }

    /// <summary>Optional secondary description.</summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary>Optional built-in icon name.</summary>
    [Parameter]
    public string? Icon { get; set; }

    /// <summary>Optional keyboard shortcut hint (for display only).</summary>
    [Parameter]
    public string? Shortcut { get; set; }

    /// <summary>Optional URL to navigate to when executed.</summary>
    [Parameter]
    public string? Href { get; set; }

    /// <summary>Whether the command is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Callback invoked when this command is executed.</summary>
    [Parameter]
    public EventCallback OnExecute { get; set; }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        Parent?.RegisterItem(this, null);
    }

    internal CyCommandPaletteItem ToModel(string? groupTitle) =>
        new(
            Id,
            Label,
            Description,
            groupTitle,
            Icon,
            Shortcut,
            Href,
            OnExecute.HasDelegate ? () => OnExecute.InvokeAsync() : null,
            Disabled);

    /// <inheritdoc />
    public void Dispose()
    {
        Parent?.UnregisterItem(this);
        GC.SuppressFinalize(this);
    }
}
