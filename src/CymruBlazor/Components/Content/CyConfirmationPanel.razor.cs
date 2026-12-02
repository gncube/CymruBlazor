using CymruBlazor.Components.Core;
using CymruBlazor.Components.Layout;
using CymruBlazor.Contracts;
using CymruBlazor.Enums;
using Microsoft.AspNetCore.Components;

namespace CymruBlazor.Components.Content;

/// <summary>
/// A confirmation panel component following the NHS / GOV.UK Design System pattern.
/// Used at the end of a transaction or clinical workflow to confirm completion
/// with a prominent banner, heading, optional reference number, and supporting content.
/// </summary>
public partial class CyConfirmationPanel : CyLayoutComponentBase, IHasColour
{
    private static readonly CyConfirmationPanelText s_defaultText = new();

    /// <summary>
    /// Gets or sets the panel heading text.
    /// </summary>
    [Parameter]
    public string? Heading { get; set; }

    /// <summary>
    /// Alias for <see cref="Heading"/>.
    /// </summary>
    [Parameter]
    public string? Title
    {
        get => Heading;
        set => Heading = value;
    }

    /// <summary>
    /// Gets or sets an optional custom template for the heading content.
    /// Takes precedence over <see cref="Heading"/>.
    /// </summary>
    [Parameter]
    public RenderFragment? HeadingTemplate { get; set; }

    /// <summary>
    /// Gets or sets the heading level (1-6). Defaults to 1 (<c>&lt;h1&gt;</c>) per NHS/GOV.UK confirmation page guidance.
    /// </summary>
    [Parameter]
    public int HeadingLevel { get; set; } = 1;

    /// <summary>
    /// Gets or sets an optional transaction or booking reference number displayed in the panel body.
    /// </summary>
    [Parameter]
    public string? Reference { get; set; }

    /// <summary>
    /// Gets or sets a custom label displayed before <see cref="Reference"/>.
    /// Falls back to <see cref="CyConfirmationPanelText.ReferenceLabel"/> ("Your reference number").
    /// </summary>
    [Parameter]
    public string? ReferenceLabel { get; set; }

    /// <summary>
    /// Gets or sets the semantic colour of the panel. Defaults to <see cref="ComponentColour.Success"/>.
    /// </summary>
    [Parameter]
    public ComponentColour Colour { get; set; } = ComponentColour.Success;

    /// <summary>
    /// Gets or sets the accessible ARIA role. Defaults to <c>"status"</c>.
    /// </summary>
    [Parameter]
    public string? Role { get; set; } = "status";

    /// <summary>
    /// Gets or sets the localized text configuration.
    /// </summary>
    [Parameter]
    public CyConfirmationPanelText? Text { get; set; }

    /// <summary>
    /// Gets the effective localized phrases.
    /// </summary>
    protected CyConfirmationPanelText EffectiveText => Text ?? s_defaultText;

    /// <summary>
    /// Gets the effective reference label.
    /// </summary>
    protected string EffectiveReferenceLabel => ReferenceLabel ?? EffectiveText.ReferenceLabel;

    /// <summary>
    /// Gets whether a heading should be rendered.
    /// </summary>
    protected bool HasHeading => HeadingTemplate is not null || !string.IsNullOrWhiteSpace(Heading);

    /// <inheritdoc />
    ComponentColour IHasColour.Colour => Colour;

    /// <inheritdoc />
    protected override string BaseCssClass => "cy-confirmation-panel";

    /// <inheritdoc />
    protected override string BuildCssClass()
    {
        var suffix = Colour switch
        {
            ComponentColour.Primary => "primary",
            ComponentColour.Info => "info",
            ComponentColour.Warning => "warning",
            ComponentColour.Danger => "danger",
            _ => "success"
        };

        return CssBuilder.Empty
            .AddClass(BaseCssClass)
            .AddClass(Class)
            .AddClass($"cy-confirmation-panel--{suffix}")
            .Build();
    }

    /// <inheritdoc />
    protected override void ValidateParameters()
    {
        base.ValidateParameters();

        if (HeadingLevel is < 1 or > 6)
        {
            throw new InvalidOperationException(
                $"{nameof(CyConfirmationPanel)}.{nameof(HeadingLevel)} must be between 1 and 6. Received '{HeadingLevel}'.");
        }
    }
}
