namespace CymruBlazor.Components.Content;

/// <summary>
/// Localizable text strings for <see cref="CyTaskList"/>.
/// </summary>
public sealed record CyTaskListText
{
    /// <summary>Status text for <see cref="CyTaskStatus.NotStarted"/>. Defaults to "Incomplete".</summary>
    public string NotStarted { get; init; } = "Incomplete";

    /// <summary>Status text for <see cref="CyTaskStatus.InProgress"/>. Defaults to "In progress".</summary>
    public string InProgress { get; init; } = "In progress";

    /// <summary>Status text for <see cref="CyTaskStatus.Completed"/>. Defaults to "Completed".</summary>
    public string Completed { get; init; } = "Completed";

    /// <summary>Status text for <see cref="CyTaskStatus.CannotStartYet"/>. Defaults to "Cannot start yet".</summary>
    public string CannotStartYet { get; init; } = "Cannot start yet";

    /// <summary>Status text for <see cref="CyTaskStatus.Error"/>. Defaults to "There is a problem".</summary>
    public string Error { get; init; } = "There is a problem";
}
