namespace CymruBlazor.Components.Layout;

/// <summary>
/// Localisable phrases for <see cref="CyPopover"/>. Unset properties keep their English defaults.
/// </summary>
public sealed record CyPopoverText
{
    /// <summary>Accessible name of the optional close button inside the popover panel.</summary>
    public string Close { get; init; } = "Close";
}
