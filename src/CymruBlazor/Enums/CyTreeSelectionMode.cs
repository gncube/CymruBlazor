using System.Diagnostics.CodeAnalysis;

namespace CymruBlazor.Enums;

/// <summary>
/// Specifies the selection behaviour of a <c>CyTreeView</c>.
/// </summary>
public enum CyTreeSelectionMode
{
    /// <summary>Nodes cannot be selected.</summary>
    None = 0,

    /// <summary>At most one node can be selected at a time.</summary>
    [SuppressMessage("Naming", "CA1720:Identifier contains type name", Justification = "Matches standard UI SelectionMode naming (None, Single, Multiple).")]
    Single = 1,

    /// <summary>Multiple nodes can be selected independently.</summary>
    Multiple = 2
}
