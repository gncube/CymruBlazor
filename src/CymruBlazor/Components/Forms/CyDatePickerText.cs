namespace CymruBlazor.Components.Forms;

/// <summary>
/// Localisable phrases for <see cref="CyDatePicker"/>. Unset properties keep their English defaults.
/// </summary>
public sealed record CyDatePickerText
{
    /// <summary>Default placeholder when <c>Placeholder</c> is not set.</summary>
    public string Placeholder { get; init; } = "DD/MM/YYYY";

    /// <summary>Accessible name of the calendar toggle button.</summary>
    public string OpenCalendar { get; init; } = "Choose date";

    /// <summary>Accessible name of the clear date button.</summary>
    public string ClearDate { get; init; } = "Clear date";

    /// <summary>Accessible name of the previous month navigation button.</summary>
    public string PreviousMonth { get; init; } = "Previous month";

    /// <summary>Accessible name of the next month navigation button.</summary>
    public string NextMonth { get; init; } = "Next month";

    /// <summary>Label for the Today shortcut button.</summary>
    public string Today { get; init; } = "Today";

    /// <summary>Label for the Close button inside the calendar popup.</summary>
    public string Close { get; init; } = "Close";

    /// <summary>Validation error when typed text cannot be parsed as a valid date.</summary>
    public string InvalidDateError { get; init; } = "Enter a valid date.";

    /// <summary>Validation error when the date is earlier than <c>Min</c>. {0} is the formatted minimum date.</summary>
    public string DateBelowMinError { get; init; } = "Date must be on or after {0}.";

    /// <summary>Validation error when the date is later than <c>Max</c>. {0} is the formatted maximum date.</summary>
    public string DateAboveMaxError { get; init; } = "Date must be on or before {0}.";

    /// <summary>Validation error when the date is disabled by <c>IsDateDisabled</c>.</summary>
    public string DateDisabledError { get; init; } = "Selected date is unavailable.";

    /// <summary>12 month names starting at January.</summary>
    public IReadOnlyList<string> MonthNames { get; init; } =
    [
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    ];

    /// <summary>7 short weekday names starting at Sunday (DayOfWeek 0..6).</summary>
    public IReadOnlyList<string> ShortDayNames { get; init; } =
    [
        "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"
    ];

    /// <summary>7 full weekday names starting at Sunday (DayOfWeek 0..6).</summary>
    public IReadOnlyList<string> FullDayNames { get; init; } =
    [
        "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"
    ];
}
