using Microsoft.AspNetCore.Components;

namespace CymruBlazor.Components.Layout;

/// <summary>
/// An action link component following the NHS Design System pattern.
/// Signposts the start of a digital service or a key next action with a distinctive
/// circular arrow icon and bold link text.
/// Renders as an anchor (<c>&lt;a&gt;</c>) when <see cref="Href"/> is provided, or as a
/// <c>&lt;button type="button"&gt;</c> when <see cref="Href"/> is omitted.
/// </summary>
public partial class CyActionLink : CyLayoutComponentBase
{
    private static readonly CyActionLinkText s_defaultText = new();

    /// <summary>
    /// Gets or sets the target URL. When set, the component renders as an <c>&lt;a&gt;</c> element.
    /// When omitted or whitespace, it renders as a <c>&lt;button type="button"&gt;</c>.
    /// </summary>
    [Parameter]
    public string? Href { get; set; }

    /// <summary>
    /// Gets or sets the visible link label. Overridden by <see cref="CyLayoutComponentBase.ChildContent"/> when provided.
    /// </summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>
    /// Gets or sets whether the link opens in a new browser tab.
    /// When <see langword="true"/> (and <see cref="Href"/> is set), adds <c>target="_blank"</c>,
    /// <c>rel="noopener noreferrer"</c>, and a visually hidden notice for screen readers.
    /// </summary>
    [Parameter]
    public bool OpenInNewTab { get; set; }

    /// <summary>
    /// Callback invoked when the action link is clicked (when rendered as a button).
    /// </summary>
    [Parameter]
    public EventCallback OnClick { get; set; }

    /// <summary>
    /// Gets or sets the localized text configuration.
    /// </summary>
    [Parameter]
    public CyActionLinkText? Text { get; set; }

    /// <summary>
    /// Gets the effective localized phrases.
    /// </summary>
    protected CyActionLinkText EffectiveText => Text ?? s_defaultText;

    /// <summary>
    /// Gets whether the component renders as an anchor element.
    /// </summary>
    protected bool IsLink => !string.IsNullOrWhiteSpace(Href);

    /// <inheritdoc />
    protected override string BaseCssClass => "cy-action-link";

    private async Task HandleClickAsync()
    {
        if (OnClick.HasDelegate)
        {
            await OnClick.InvokeAsync();
        }
    }
}
