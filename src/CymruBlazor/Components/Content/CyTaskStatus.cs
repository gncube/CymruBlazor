namespace CymruBlazor.Components.Content;

/// <summary>
/// Represents the completion status of a task in a <see cref="CyTaskList"/>.
/// </summary>
public enum CyTaskStatus
{
    /// <summary>
    /// The task has not been started yet (displayed as "Incomplete").
    /// </summary>
    NotStarted = 0,

    /// <summary>
    /// The task has been started but is not yet finished (displayed as "In progress").
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// The task is finished (displayed as "Completed").
    /// </summary>
    Completed = 2,

    /// <summary>
    /// The task is locked until earlier tasks are completed (displayed as "Cannot start yet").
    /// Tasks with this status render as non-interactive text.
    /// </summary>
    CannotStartYet = 3,

    /// <summary>
    /// The task has a validation or submission problem (displayed as "There is a problem").
    /// </summary>
    Error = 4
}
