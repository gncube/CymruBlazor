namespace CymruBlazor.Components.Content;

/// <summary>
/// Localizable text strings for <see cref="CyConfirmationPanel"/>.
/// </summary>
public sealed record CyConfirmationPanelText
{
    /// <summary>
    /// Label displayed before <see cref="CyConfirmationPanel.Reference"/>.
    /// Defaults to "Your reference number" (Welsh: "Eich cyfeirnod").
    /// </summary>
    public string ReferenceLabel { get; init; } = "Your reference number";
}
