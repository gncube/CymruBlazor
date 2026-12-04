using CymruBlazor.Components.Core;
using Microsoft.AspNetCore.Components;

namespace CymruBlazor.Components.Layout;

/// <summary>
/// Groups declarative <see cref="CyCommandItem"/> entries inside <see cref="CyCommandPalette"/>.
/// </summary>
public partial class CyCommandGroup : CyComponentBase, ICommandPaletteRegistrar
{
    [CascadingParameter]
    private ICommandPaletteRegistrar? Parent { get; set; }

    /// <summary>Group heading displayed above the items.</summary>
    [Parameter, EditorRequired]
    public required string Title { get; set; }

    /// <summary>Child <see cref="CyCommandItem"/> elements.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    void ICommandPaletteRegistrar.RegisterItem(CyCommandItem item, string? groupTitle) =>
        Parent?.RegisterItem(item, groupTitle ?? Title);

    void ICommandPaletteRegistrar.UnregisterItem(CyCommandItem item) =>
        Parent?.UnregisterItem(item);

    void ICommandPaletteRegistrar.NotifyChanged() =>
        Parent?.NotifyChanged();
}
