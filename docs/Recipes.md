# Recipes

Complete, working pages that show how the components fit together. Each one is also a page in the Demo
(Getting Started, Recipes), where it is scanned for accessibility problems in every theme. The code below is the
copy-and-adapt version.

## List page

A page header with an action above a sortable, paged table.

```razor
<CyPageHeader Title="Appointments" Eyebrow="Cardiff clinic" Subtitle="Today's appointments, sortable and paged.">
    <Actions>
        <CyButton>New appointment</CyButton>
    </Actions>
</CyPageHeader>

<CyPage>
    <CyDataTable TItem="Appointment" Caption="Today's appointments" CaptionVisuallyHidden="true"
                 Columns="_columns" Items="_rows" PageSize="10" KeySelector="a => a.Id" />
</CyPage>

@code {
    private IReadOnlyList<CyDataColumn<Appointment>> _columns = [
        new() { Header = "Patient", Value = a => a.Patient, Sortable = true, RowHeader = true },
        new() { Header = "Clinic", Value = a => a.Clinic, Sortable = true },
        new() { Header = "Minutes", Value = a => a.Minutes, Sortable = true, Align = CyColumnAlign.End }
    ];
}
```

## Editor page

A form with a toolbar and a guard against losing unsaved changes. Try editing a field, then following a link.

```razor
<CyUnsavedChanges Dirty="IsDirty" SaveState="_state" SavedAt="_savedAt" />

<CyPageHeader Title="Edit referral" Eyebrow="Genomics" />

<CyToolbar Label="Referral actions">
    <CyButton Disabled="@(!CanSave)" OnClick="SaveAsync">Save</CyButton>
    <CyButton Variant="ComponentColour.Secondary" Disabled="@(!IsDirty)" OnClick="Discard">Discard changes</CyButton>
</CyToolbar>

<CyPage Width="CyPageWidth.Narrow">
    <CyPageSection Heading="Patient">
        <CyStack>
            <CyField Label="Full name" Required="true" Context="field"
                     Error="@(string.IsNullOrWhiteSpace(_name) ? "Enter the patient's full name" : null)">
                <input @attributes="field.Attributes" class="cy-input" type="text" @bind="_name" @bind:event="oninput" />
            </CyField>
        </CyStack>
    </CyPageSection>
</CyPage>

@code {
    private string _name = "Gwen Davies", _savedName = "Gwen Davies";
    private CySaveState _state;
    private DateTimeOffset? _savedAt;

    private bool IsDirty => _name != _savedName;
    private bool CanSave => IsDirty && !string.IsNullOrWhiteSpace(_name) && _state != CySaveState.Saving;

    private async Task SaveAsync()
    {
        _state = CySaveState.Saving;
        await Task.Delay(800);              // your save call
        _savedName = _name;
        _savedAt = DateTimeOffset.Now;
        _state = CySaveState.Saved;
    }

    private void Discard() => _name = _savedName;
}
```

## Wizard

A multi-step task that ends with a check-your-answers summary whose Change actions return to the owning step.

```razor
<CyStepper Label="Request a test" Steps="_steps" @bind-Current="_current" Clickable="true" />

@if (_current == 0) { <CyTextBox @bind-Value="_name" Label="Patient name" /> }
else if (_current == 1) { <CyTextBox @bind-Value="_test" Label="Test requested" /> }
else
{
    <CySummaryList>
        <CySummaryRow Key="Patient" Value="@_name" OnChange="@(() => _current = 0)" />
        <CySummaryRow Key="Test" Value="@_test" OnChange="@(() => _current = 1)" />
    </CySummaryList>
}

<CyButton Variant="ComponentColour.Secondary" Disabled="@(_current == 0)" OnClick="Back">Back</CyButton>
<CyButton OnClick="Next">Next</CyButton>

@code {
    private int _current;
    private string? _name, _test;

    private readonly IReadOnlyList<CyStepItem> _steps =
    [
        new CyStepItem("Patient"),
        new CyStepItem("Test"),
        new CyStepItem("Check your answers")
    ];

    private void Back() => _current = Math.Max(0, _current - 1);
    private void Next() => _current = Math.Min(_steps.Count - 1, _current + 1);
}
```

## Tool workspace

Palette, canvas and inspector side by side. Selection is a pressed button, so it is announced and not only coloured.

```razor
<CyWorkspace Style="--cy-workspace-height: 70vh">
    <CyWorkspacePane Title="Palette" Collapsible="true" Width="12rem" MinWidth="8rem">...</CyWorkspacePane>
    <CyWorkspacePane Title="Canvas" Fill="true">...</CyWorkspacePane>
    <CyWorkspacePane Title="Inspector" Collapsible="true" Width="14rem" MinWidth="10rem">...</CyWorkspacePane>
</CyWorkspace>

@* Selecting is a button with aria-pressed, so the selection is announced, not only coloured. *@
<CyButton Variant="ComponentColour.Tertiary" aria-pressed="@(index == _selected ? "true" : "false")"
          OnClick="@(() => _selected = index)">@_questions[index]</CyButton>

@code {
    private readonly List<string> _questions = [];
    private int? _selected;

    private void Add(string kind)
    {
        _questions.Add(kind);
        _selected = _questions.Count - 1;
    }
}
```

## Layout cookbook

Use `CyCluster` for things on a line that may wrap, `CyStack` for a column, `CyGrid` for equal columns, `CyPage` for the page width policy and `CyContainer` to cap a block inside a region you already have.

```razor
@* Action row: items on one line, wrapping when there is no room *@
<CyCluster JustifyContent="JustifyContent.SpaceBetween">
    <strong>Referrals</strong>
    <CyCluster Gap="ComponentSize.Small"> ...buttons... </CyCluster>
</CyCluster>

@* Form row: two equal columns *@
<CyGrid Columns="GridColumns.Two"> ...two fields... </CyGrid>

@* Card grid: as many columns as fit *@
<CyGrid Columns="GridColumns.Auto"> ...cards... </CyGrid>

@* Page width: one policy per page *@
<CyPage Width="CyPageWidth.Narrow"> ... </CyPage>

@* Vertical rhythm for a single column of content *@
<CyStack Gap="ComponentSize.Medium"> ... </CyStack>

@* CyContainer caps width inside a region you already have; CyPage is the page-level policy. *@
```

## Localisation example

The library takes every string as a parameter, so your app owns one scoped service and hands strings to components. Keep your own strings in a separate record beside the library strings, and mark other-language text with `lang`. There is no `ILocalisationService` type in the library; the service is your own `AppStrings` (see the Localisation page in the Demo).

```csharp
// 1. Your strings: a plain record, one instance per language.
public sealed record ClinicStrings(string Heading, string Intro, string Count)
{
    public static ClinicStrings English { get; } = new("Clinic referrals", "Check each referral before you book.", "{0} referrals waiting");
    public static ClinicStrings Welsh   { get; } = new("Atgyfeiriadau clinig", "Gwiriwch bob atgyfeiriad cyn archebu.", "{0} atgyfeiriad yn aros");
}

// 2. Resolve it beside the library strings, from the same service and language.
public sealed class AppStrings
{
    public AppLanguage Language { get; private set; }
    public event Action? Changed;

    public LibraryStrings Library => Language == AppLanguage.Welsh ? WelshLibrary : EnglishLibrary;
    public ClinicStrings Clinic   => Language == AppLanguage.Welsh ? ClinicStrings.Welsh : ClinicStrings.English;
    public string LangTag => Language == AppLanguage.Welsh ? "cy" : "en";

    public void SetLanguage(AppLanguage language) { Language = language; Changed?.Invoke(); }
}

// 3. Use both in a page, and mark Welsh text with lang so assistive technology pronounces it correctly.
@inject AppStrings T
<CyBreadcrumb AriaLabel="@T.Library.BreadcrumbLabel"> ... </CyBreadcrumb>
<h1 lang="@T.LangTag">@T.Clinic.Heading</h1>
```

## Razor trap: text beside `@`

Razor reads `v@q` as an email address, so it does not insert the value of `q`. Use `@(...)` whenever static text sits
right beside the expression.

```razor
@* Wrong: v@q is treated as an email address and printed as-is *@
<p>Version v@version</p>

@* Right: explicit expression *@
<p>Version v@(version)</p>
<p>@(count)x @(unit)</p>
```

## Clinical form

A validated clinical intake form combining `CyNumberInput<TValue>`, `CyDatePicker`, `CyRadioGroup`, `CySwitch`, and `CyTextArea`.

```razor
<EditForm Model="_model" OnValidSubmit="SubmitAsync">
    <DataAnnotationsValidator />
    <CyValidationSummary Title="There is a problem" />

    <CyStack Gap="ComponentSize.Medium">
        <CyNumberInput TValue="decimal?" @bind-Value="_model.DosageMg"
                       Label="Dosage" Unit="mg" Min="0.5m" Max="500m" Step="0.5m" Required="true" />

        <CyDatePicker @bind-Value="_model.SampleCollectedDate"
                      Label="Sample collection date"
                      Max="@DateOnly.FromDateTime(DateTime.Today)" />

        <CyRadioGroup @bind-Value="_model.Urgency" Label="Priority" Required="true">
            <CyRadio Value="@("routine")" Label="Routine" />
            <CyRadio Value="@("urgent")" Label="Urgent" />
        </CyRadioGroup>

        <CySwitch @bind-Value="_model.NotifyClinician" Label="Notify requesting clinician on result" />

        <CyTextArea @bind-Value="_model.Notes" Label="Clinical notes" Rows="4" MaxLength="500" ShowCharacterCount="true" />

        <CyButton Type="submit" Variant="ComponentColour.Primary">Save clinical record</CyButton>
    </CyStack>
</EditForm>
```

## Review summary

A check-your-answers summary with inline change links and a confirmation panel.

```razor
<CySummaryList>
    <CySummaryRow Key="Dosage" Value="@($"{_model.DosageMg} mg")" OnChange="@(() => EditStep(0))" />
    <CySummaryRow Key="Priority" Value="@_model.Urgency" OnChange="@(() => EditStep(1))" />
</CySummaryList>

<CyConfirmationPanel Title="Test profile submitted" Reference="@_referenceNumber">
    <p>The profile is now queued for governance review.</p>
</CyConfirmationPanel>
```

## Rule authoring

An eligibility or branching rule editor using `CyRuleBuilder` with live summary and explicit Save validation. Rule evaluation remains in your application's domain layer.

```razor
<CyRuleBuilder Label="Eligibility rule"
               Fields="_ruleFields"
               @bind-Value="_rule"
               ShowIssues="_showIssues" />

<CyInsetText>
    <strong>Summary:</strong> @CyRuleSummary.Describe(_rule, _ruleFields)
</CyInsetText>

@code {
    private CyRuleGroup _rule = new();
    private bool _showIssues;
    private readonly IReadOnlyList<CyRuleField> _ruleFields =
    [
        new() { Key = "age", Label = "Patient age", Type = CyRuleFieldType.Number },
        new() { Key = "consent", Label = "Consent recorded", Type = CyRuleFieldType.Boolean }
    ];
}
```

## Audit timeline

Projecting governance audit entries onto `CyTimeline` and `CyTimelineItem`.

```razor
<CyTimeline Label="Profile audit history">
    @foreach (var entry in _auditEntries)
    {
        <CyTimelineItem Title="@entry.EventLabel"
                        Actor="@entry.Actor"
                        Time="@entry.Timestamp.ToString("HH:mm, dd MMM yyyy")"
                        DateTime="@entry.Timestamp"
                        BadgeText="@entry.Action"
                        Colour="@entry.Colour"
                        Description="@entry.DiffSummary" />
    }
</CyTimeline>
```

## Searchable terminology

Async coded-term selection with `CyMultiCombobox<TValue>` and `SelectedOptions` for stable chip labels.

```razor
<CyMultiCombobox TValue="string"
                 Label="HPO phenotypes"
                 ItemsProvider="SearchHpoAsync"
                 SelectedOptions="_selectedChips"
                 @bind-Value="_selectedCodes"
                 Placeholder="Type at least 2 characters (e.g. HP:0001250)"
                 MinSearchLength="2" />
```

## Document upload

Attaching supporting documents or questionnaire file answers with `CyFileUpload`. Client-side checks (`Accept`, `MaxFileSize`, `MaxFiles`, `MaxTotalSize`) are advisory UX only — always re-validate size, extension, and magic bytes on the server.

```razor
<CyFileUpload Label="Supporting clinical documents"
              HintText="PDF or PNG, up to 5 MB each."
              Accept=".pdf,image/png"
              Multiple="true"
              MaxFiles="5"
              MaxFileSize="5 * 1024 * 1024"
              Upload="UploadDocumentAsync" />

@code {
    private async Task<CyUploadResult> UploadDocumentAsync(CyFileUploadContext ctx)
    {
        await using var stream = ctx.OpenReadStream();
        // Send stream to your authenticated server API; re-validate content/magic bytes server-side.
        return CyUploadResult.Success();
    }
}
```
