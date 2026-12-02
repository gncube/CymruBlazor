namespace CymruBlazor.Components.Content;

/// <summary>
/// Describes one task row in a <see cref="CyTaskList"/>.
/// </summary>
public sealed record CyTaskItem
{
    /// <summary>
    /// Creates a task item with the given title.
    /// </summary>
    public CyTaskItem(string title)
    {
        Title = title;
    }

    /// <summary>
    /// Gets the task title. Required.
    /// </summary>
    public string Title { get; init; }

    /// <summary>
    /// Gets an optional short hint or description shown under the task title.
    /// </summary>
    public string? Hint { get; init; }

    /// <summary>
    /// Gets an optional URL for the task. Ignored when <see cref="Status"/> is <see cref="CyTaskStatus.CannotStartYet"/>.
    /// </summary>
    public string? Href { get; init; }

    /// <summary>
    /// Gets the task's current status. Defaults to <see cref="CyTaskStatus.NotStarted"/>.
    /// </summary>
    public CyTaskStatus Status { get; init; } = CyTaskStatus.NotStarted;

    /// <summary>
    /// Gets an optional custom status label overriding the default localized status text.
    /// </summary>
    public string? StatusText { get; init; }

    /// <summary>
    /// Gets an optional custom identifier for the task item.
    /// </summary>
    public string? Id { get; init; }
}
