using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using CymruBlazor.Accessibility.Focus;
using CymruBlazor.Components.Core;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace CymruBlazor.Components.Forms;

/// <summary>
/// A calendar date picker form field (<c>DateOnly?</c>) combining a formatted text input
/// with an accessible popup calendar grid for clinical scheduling, appointments, and date filters.
/// </summary>
public partial class CyDatePicker : CyFormFieldComponentBase<DateOnly?>, IAsyncDisposable
{
    private static readonly CyDatePickerText DefaultText = new();

    private ElementReference _root;
    private ElementReference _input;
    private ElementReference _toggle;
    private DotNetObjectReference<CyDatePicker>? _selfReference;
    private IJSObjectReference? _module;
    private int _token;

    private bool _open;
    private bool _pendingFocusToggle;
    private string _inputText = string.Empty;
    private DateOnly? _lastSyncedValue;
    private DateOnly _displayMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private DateOnly _focusedDate = DateOnly.FromDateTime(DateTime.Today);

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    /// <summary>Minimum selectable date (inclusive).</summary>
    [Parameter]
    public DateOnly? Min { get; set; }

    /// <summary>Maximum selectable date (inclusive).</summary>
    [Parameter]
    public DateOnly? Max { get; set; }

    /// <summary>Date format used for display and parsing. Defaults to <c>"dd/MM/yyyy"</c>.</summary>
    [Parameter]
    public string DateFormat { get; set; } = "dd/MM/yyyy";

    /// <summary>Optional input placeholder. Defaults to <see cref="CyDatePickerText.Placeholder"/>.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>First day of the week in the calendar grid. Defaults to <see cref="DayOfWeek.Monday"/>.</summary>
    [Parameter]
    public DayOfWeek FirstDayOfWeek { get; set; } = DayOfWeek.Monday;

    /// <summary>Optional predicate to disable specific dates (e.g. weekends or holidays).</summary>
    [Parameter]
    public Func<DateOnly, bool>? IsDateDisabled { get; set; }

    /// <summary>Whether a clear button is shown when a date is selected. Defaults to <see langword="false"/>.</summary>
    [Parameter]
    public bool Clearable { get; set; }

    /// <summary>Whether a "Today" shortcut button is shown in the calendar footer. Defaults to <see langword="true"/>.</summary>
    [Parameter]
    public bool ShowTodayButton { get; set; } = true;

    /// <summary>Localised phrases for the date picker. When <see langword="null"/>, English defaults are used.</summary>
    [Parameter]
    public CyDatePickerText? Text { get; set; }

    private CyDatePickerText EffectiveText => Text ?? DefaultText;

    private string EffectivePlaceholder => Placeholder ?? EffectiveText.Placeholder;

    private string CalendarId => $"{FieldId}-calendar";

    private string MonthHeadingId => $"{FieldId}-month-heading";

    private string MonthYearLabel =>
        $"{EffectiveText.MonthNames[_displayMonth.Month - 1]} {_displayMonth.Year}";

    private IEnumerable<DayOfWeek> OrderedDaysOfWeek =>
        Enumerable.Range(0, 7).Select(offset => (DayOfWeek)(((int)FirstDayOfWeek + offset) % 7));

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        if (CurrentValue != _lastSyncedValue)
        {
            _lastSyncedValue = CurrentValue;
            _inputText = CurrentValue?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? string.Empty;
        }
    }

    /// <inheritdoc />
    protected override bool TryParseValueFromString(
        string? value,
        out DateOnly? result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            result = null;
            validationErrorMessage = null;
            return true;
        }

        if (!DateOnly.TryParseExact(value.Trim(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            && !DateOnly.TryParse(value.Trim(), CultureInfo.CurrentCulture, DateTimeStyles.None, out parsed))
        {
            result = null;
            validationErrorMessage = EffectiveText.InvalidDateError;
            return false;
        }

        var rangeError = ValidateDateRules(parsed);
        if (rangeError is not null)
        {
            result = null;
            validationErrorMessage = rangeError;
            return false;
        }

        result = parsed;
        validationErrorMessage = null;
        return true;
    }

    private string? ValidateDateRules(DateOnly date)
    {
        if (Min.HasValue && date < Min.Value)
        {
            return string.Format(CultureInfo.CurrentCulture, EffectiveText.DateBelowMinError, Min.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
        }

        if (Max.HasValue && date > Max.Value)
        {
            return string.Format(CultureInfo.CurrentCulture, EffectiveText.DateAboveMaxError, Max.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
        }

        if (IsDateDisabled?.Invoke(date) == true)
        {
            return EffectiveText.DateDisabledError;
        }

        return null;
    }

    private void HandleInputChangeAsync(ChangeEventArgs args)
    {
        var raw = args.Value?.ToString() ?? string.Empty;
        _inputText = raw;

        if (TryParseValueFromString(raw, out var parsed, out var error))
        {
            LocalError = null;
            CurrentValue = parsed;
            _lastSyncedValue = parsed;
            if (parsed.HasValue)
            {
                _inputText = parsed.Value.ToString(DateFormat, CultureInfo.InvariantCulture);
            }
        }
        else
        {
            LocalError = error;
        }
    }

    private void ToggleCalendarAsync()
    {
        if (Disabled)
        {
            return;
        }

        if (_open)
        {
            _open = false;
            return;
        }

        var anchor = CurrentValue ?? ClampToRange(DateOnly.FromDateTime(DateTime.Today));
        _focusedDate = anchor;
        _displayMonth = new DateOnly(anchor.Year, anchor.Month, 1);
        _open = true;
    }

    private DateOnly ClampToRange(DateOnly date)
    {
        if (Min.HasValue && date < Min.Value)
        {
            return Min.Value;
        }

        if (Max.HasValue && date > Max.Value)
        {
            return Max.Value;
        }

        return date;
    }

    private void PreviousMonth()
    {
        _displayMonth = _displayMonth.AddMonths(-1);
        _focusedDate = ClampDayInMonth(_displayMonth, _focusedDate.Day);
    }

    private void NextMonth()
    {
        _displayMonth = _displayMonth.AddMonths(1);
        _focusedDate = ClampDayInMonth(_displayMonth, _focusedDate.Day);
    }

    private static DateOnly ClampDayInMonth(DateOnly monthStart, int desiredDay)
    {
        var daysInMonth = DateTime.DaysInMonth(monthStart.Year, monthStart.Month);
        return new DateOnly(monthStart.Year, monthStart.Month, Math.Min(desiredDay, daysInMonth));
    }

    private void SelectDateAsync(DateOnly date)
    {
        if (IsDayDisabled(date))
        {
            return;
        }

        LocalError = null;
        CurrentValue = date;
        _lastSyncedValue = date;
        _inputText = date.ToString(DateFormat, CultureInfo.InvariantCulture);
        _open = false;
        _pendingFocusToggle = true;
    }

    private void SelectTodayAsync()
    {
        SelectDateAsync(DateOnly.FromDateTime(DateTime.Today));
    }

    private void ClearAsync()
    {
        if (Disabled)
        {
            return;
        }

        LocalError = null;
        CurrentValue = null;
        _lastSyncedValue = null;
        _inputText = string.Empty;
    }

    private void CloseFromButtonAsync()
    {
        _open = false;
        _pendingFocusToggle = true;
    }

    private void HandleCalendarKeyDownAsync(KeyboardEventArgs args)
    {
        if (args.Key == "Escape" && _open)
        {
            _open = false;
            _pendingFocusToggle = true;
        }
    }

    private void HandleGridKeyDownAsync(KeyboardEventArgs args)
    {
        switch (args.Key)
        {
            case "ArrowLeft":
                MoveFocusedDate(_focusedDate.AddDays(-1));
                break;
            case "ArrowRight":
                MoveFocusedDate(_focusedDate.AddDays(1));
                break;
            case "ArrowUp":
                MoveFocusedDate(_focusedDate.AddDays(-7));
                break;
            case "ArrowDown":
                MoveFocusedDate(_focusedDate.AddDays(7));
                break;
            case "Home":
            {
                var diff = ((int)_focusedDate.DayOfWeek - (int)FirstDayOfWeek + 7) % 7;
                MoveFocusedDate(_focusedDate.AddDays(-diff));
                break;
            }
            case "End":
            {
                var diff = ((int)_focusedDate.DayOfWeek - (int)FirstDayOfWeek + 7) % 7;
                MoveFocusedDate(_focusedDate.AddDays(6 - diff));
                break;
            }
            case "PageUp":
                MoveFocusedDate(_focusedDate.AddMonths(args.ShiftKey ? -12 : -1));
                break;
            case "PageDown":
                MoveFocusedDate(_focusedDate.AddMonths(args.ShiftKey ? 12 : 1));
                break;
            case "Enter":
            case " ":
                SelectDateAsync(_focusedDate);
                break;
        }
    }

    private void MoveFocusedDate(DateOnly target)
    {
        _focusedDate = target;
        _displayMonth = new DateOnly(target.Year, target.Month, 1);
    }

    private bool IsDayDisabled(DateOnly date) =>
        (Min.HasValue && date < Min.Value)
        || (Max.HasValue && date > Max.Value)
        || (IsDateDisabled?.Invoke(date) == true);

    private List<List<DateOnly>> BuildCalendarWeeks()
    {
        var firstOfMonth = _displayMonth;
        var offset = ((int)firstOfMonth.DayOfWeek - (int)FirstDayOfWeek + 7) % 7;
        var gridStart = firstOfMonth.AddDays(-offset);

        var weeks = new List<List<DateOnly>>(6);
        var current = gridStart;

        for (var w = 0; w < 6; w++)
        {
            var week = new List<DateOnly>(7);
            for (var d = 0; d < 7; d++)
            {
                week.Add(current);
                current = current.AddDays(1);
            }
            weeks.Add(week);
        }

        return weeks;
    }

    private string FormatDayAriaLabel(DateOnly date)
    {
        var dayName = EffectiveText.FullDayNames[(int)date.DayOfWeek];
        var monthName = EffectiveText.MonthNames[date.Month - 1];
        return $"{dayName} {date.Day} {monthName} {date.Year}";
    }

    private static string DayCssClass(bool isOutside, bool isSelected, bool isToday) =>
        CssBuilder.Empty
            .AddClass("cy-date-picker__day")
            .AddClass("cy-date-picker__day--outside", isOutside)
            .AddClass("cy-date-picker__day--selected", isSelected)
            .AddClass("cy-date-picker__day--today", isToday)
            .Build();

    /// <summary>
    /// Called by JS interop when a pointer down occurs outside the date picker root.
    /// </summary>
    [JSInvokable]
    public async Task OnOutsidePointer()
    {
        if (_open)
        {
            await InvokeAsync(() =>
            {
                _open = false;
                StateHasChanged();
            });
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_open && _token == 0)
        {
            await AttachAsync();
        }
        else if (!_open && _token != 0)
        {
            await DetachAsync();
        }

        if (_pendingFocusToggle)
        {
            _pendingFocusToggle = false;
            try
            {
                await _toggle.FocusAsync();
            }
            catch (Exception ex) when (ex is JSException or JSDisconnectedException or InvalidOperationException)
            {
            }
        }
    }

    private async Task AttachAsync()
    {
        if (_token != 0)
        {
            return;
        }

        try
        {
            _module ??= await EditingInterop.ImportAsync(JSRuntime);
            _selfReference ??= DotNetObjectReference.Create(this);
            _token = await _module.InvokeAsync<int>("attachMenu", _root, _selfReference);
        }
        catch (Exception)
        {
            // Operates gracefully without JS.
        }
    }

    private async Task DetachAsync()
    {
        if (_token != 0 && _module is not null)
        {
            try
            {
                await _module.InvokeVoidAsync("detachMenu", _token);
            }
            catch (Exception ex) when (ex is JSException or JSDisconnectedException or ObjectDisposedException or InvalidOperationException)
            {
            }

            _token = 0;
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);

        try
        {
            if (_module is not null)
            {
                await DetachAsync();
                await _module.DisposeAsync();
                _module = null;
            }
        }
        catch (Exception ex) when (ex is JSException or JSDisconnectedException or ObjectDisposedException or InvalidOperationException)
        {
        }

        _selfReference?.Dispose();
        _selfReference = null;
    }
}
