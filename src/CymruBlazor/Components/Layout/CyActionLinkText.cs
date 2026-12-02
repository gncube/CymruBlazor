namespace CymruBlazor.Components.Layout;

/// <summary>
/// Localizable text strings for <see cref="CyActionLink"/>.
/// </summary>
public sealed record CyActionLinkText
{
    /// <summary>
    /// Visually hidden suffix announced to screen readers when <see cref="CyActionLink.OpenInNewTab"/> is true.
    /// Defaults to "(opens in a new tab)" (Welsh: "(yn agor mewn tab newydd)").
    /// </summary>
    public string OpensInNewTab { get; init; } = "(opens in a new tab)";
}
