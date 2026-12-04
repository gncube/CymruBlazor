namespace CymruBlazor.Components.Layout;

internal interface ICommandPaletteRegistrar
{
    void RegisterItem(CyCommandItem item, string? groupTitle);
    void UnregisterItem(CyCommandItem item);
    void NotifyChanged();
}
