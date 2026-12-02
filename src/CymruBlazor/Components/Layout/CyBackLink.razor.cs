using Microsoft.AspNetCore.Components;

namespace CymruBlazor.Components.Layout;

/// <summary>
/// A back link component following the NHS Design System pattern.
/// Helps users navigate back to the previous page in a multi-step service or clinical workflow.
/// Renders as an anchor (<c>&lt;a&gt;</c>) when <see cref="Href"/> is provided, or as a
/// <c>&lt;button type="button"&gt;</c> when <see cref="Href"/> is omitted.
/// </summary>
public partial class CyBackLink : CyLayoutComponentBase
{
    private static readonly CyBackLinkText s_defaultText = new();

    /// <summary>
    /// Gets or sets the target URL. When set, the component renders as an <c>&lt;a&gt;</c> element.
    /// When omitted or whitespace, it renders as a <c>&lt;button type="button"&gt;</c>.
    /// </summary>
    [Parameter]
    public string? Href { get; set; }

    /// <summary>
    /// Gets or sets the visible link label. Overridden by <see cref="CyLayoutComponentBase.ChildContent"/> when provided.
    /// Falls back to <see cref="CyBackLinkText.DefaultLabel"/> ("Back").
    /// </summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>
    /// Callback invoked when the back link is clicked (when rendered as a button or alongside <see cref="Href"/>).
    /// </summary>
    [Parameter]
    public EventCallback OnClick { get; set; }

    /// <summary>
    /// Gets or sets the localized text configuration.
    /// </summary>
    [Parameter]
    public CyBackLinkText? Text { get; set; }

    /// <summary>
    /// Gets the effective localized phrases.
    /// </summary>
    protected CyBackLinkText EffectiveText => Text ?? s_defaultText;

    /// <summary>
    /// Gets the effective label when <see cref="CyLayoutComponentBase.ChildContent"/> is not supplied.
    /// </summary>
    protected string EffectiveLabel => Label ?? EffectiveText.DefaultLabel;

    /// <summary>
    /// Gets whether the component renders as an anchor element.
    /// </summary>
    protected bool IsLink => !string.IsNullOrWhiteSpace(Href);

    /// <inheritdoc />
    protected override string BaseCssClass => "cy-back-link";

    private async Task HandleClickAsync()
    {
        if (OnClick.HasDelegate)
        {
            await OnClick.InvokeAsync();
        }
    }
}
