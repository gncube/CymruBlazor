namespace CymruBlazor.Components.Data;

internal interface ITreeNodeRegistrar
{
    void RegisterChild(CyTreeNode node);
    void UnregisterChild(CyTreeNode node);
    void NotifyTreeChanged();
}
