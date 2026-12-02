namespace CymruBlazor.Components.Layout;

/// <summary>
/// Localizable text strings for <see cref="CyBackLink"/>.
/// </summary>
public sealed record CyBackLinkText
{
    /// <summary>
    /// Default label when neither <see cref="CyBackLink.Label"/> nor <see cref="CyLayoutComponentBase.ChildContent"/> is provided.
    /// Defaults to "Back" (Welsh: "Yn ôl").
    /// </summary>
    public string DefaultLabel { get; init; } = "Back";
}
