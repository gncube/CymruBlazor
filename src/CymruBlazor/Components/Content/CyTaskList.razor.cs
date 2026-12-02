using CymruBlazor.Components.Core;
using CymruBlazor.Components.Layout;
using Microsoft.AspNetCore.Components;

namespace CymruBlazor.Components.Content;

/// <summary>
/// A task list component following the NHS / GOV.UK Design System pattern.
/// Displays a structured list of tasks with completion statuses, optional hints,
/// and accessible <c>aria-describedby</c> wiring between each task action and its hint/status.
/// </summary>
public partial class CyTaskList : CyLayoutComponentBase
{
    private static readonly CyTaskListText s_defaultText = new();

    /// <summary>
    /// Gets or sets the list of tasks to render.
    /// </summary>
    [Parameter]
    public IReadOnlyList<CyTaskItem>? Items { get; set; }

    /// <summary>
    /// Callback invoked when a task without an <see cref="CyTaskItem.Href"/> is clicked.
    /// Not invoked for tasks with <see cref="CyTaskStatus.CannotStartYet"/>.
    /// </summary>
    [Parameter]
    public EventCallback<CyTaskItem> OnItemClick { get; set; }

    /// <summary>
    /// Gets or sets whether to render an ordered list (<c>&lt;ol&gt;</c>) with step numbers
    /// instead of an unordered list (<c>&lt;ul&gt;</c>). Defaults to <see langword="false"/>.
    /// </summary>
    [Parameter]
    public bool ShowNumbers { get; set; }

    /// <summary>
    /// Gets or sets the accessible label for the task list element.
    /// </summary>
    [Parameter]
    public string? AriaLabel { get; set; }

    /// <summary>
    /// Gets or sets the localized status text configuration.
    /// </summary>
    [Parameter]
    public CyTaskListText? Text { get; set; }

    /// <summary>
    /// Gets the effective localized phrases.
    /// </summary>
    protected CyTaskListText EffectiveText => Text ?? s_defaultText;

    /// <inheritdoc />
    protected override string BaseCssClass => "cy-task-list";

    /// <inheritdoc />
    protected override string BuildCssClass() =>
        CssBuilder.Empty
            .AddClass(BaseCssClass)
            .AddClass("cy-task-list--numbered", ShowNumbers)
            .AddClass(Class)
            .Build();

    /// <summary>
    /// Resolves the display label for a task's status.
    /// </summary>
    protected string GetStatusLabel(CyTaskItem item)
    {
        if (!string.IsNullOrWhiteSpace(item.StatusText))
        {
            return item.StatusText;
        }

        return item.Status switch
        {
            CyTaskStatus.Completed => EffectiveText.Completed,
            CyTaskStatus.InProgress => EffectiveText.InProgress,
            CyTaskStatus.CannotStartYet => EffectiveText.CannotStartYet,
            CyTaskStatus.Error => EffectiveText.Error,
            _ => EffectiveText.NotStarted
        };
    }

    /// <summary>
    /// Resolves the CSS modifier class for a task's status badge.
    /// </summary>
    protected static string GetStatusCssClass(CyTaskStatus status) => status switch
    {
        CyTaskStatus.Completed => "cy-task-list__status cy-task-list__status--completed",
        CyTaskStatus.InProgress => "cy-task-list__status cy-task-list__status--in-progress",
        CyTaskStatus.CannotStartYet => "cy-task-list__status cy-task-list__status--cannot-start",
        CyTaskStatus.Error => "cy-task-list__status cy-task-list__status--error",
        _ => "cy-task-list__status cy-task-list__status--not-started"
    };

    /// <summary>
    /// Builds the space-separated <c>aria-describedby</c> ID list for a task item.
    /// </summary>
    protected static string GetDescribedBy(CyTaskItem item, string hintId, string statusId)
    {
        return string.IsNullOrWhiteSpace(item.Hint)
            ? statusId
            : $"{hintId} {statusId}";
    }

    private async Task HandleItemClickAsync(CyTaskItem item)
    {
        if (item.Status == CyTaskStatus.CannotStartYet)
        {
            return;
        }

        if (OnItemClick.HasDelegate)
        {
            await OnItemClick.InvokeAsync(item);
        }
    }
}
