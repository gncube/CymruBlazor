using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace CymruBlazor.Accessibility.Focus;

/// <summary>
/// Loads the library's on-demand overlay ES module
/// (<c>wwwroot/js/cymru-overlay.js</c>). The browser evaluates the module once,
/// so every importer shares the same module state (trap stack, focus history).
/// </summary>
internal static class OverlayInterop
{
    internal const string ModulePath = "./_content/CymruBlazor/js/cymru-overlay.js";

    internal static ValueTask<IJSObjectReference> ImportAsync(IJSRuntime js, CancellationToken cancellationToken = default)
        => js.InvokeAsync<IJSObjectReference>("import", cancellationToken, ModulePath);

    /// <summary>True for the exceptions thrown when the browser or circuit is already gone.</summary>
    internal static bool IsTeardown(Exception exception)
        => exception is JSDisconnectedException or ObjectDisposedException or TaskCanceledException
            or OperationCanceledException or InvalidOperationException;
}

/// <summary>
/// Options passed to <c>showDialog</c> and <c>updateDialog</c> in <c>cymru-overlay.js</c>.
/// Uses a parameterless constructor and explicit properties to ensure System.Text.Json
/// can serialize without constructor parameter name reflection errors in WebAssembly/AOT.
/// </summary>
internal sealed class DialogInteropOptions
{
    [JsonPropertyName("dismissible")]
    public bool Dismissible { get; set; }

    [JsonPropertyName("closeOnBackdropClick")]
    public bool CloseOnBackdropClick { get; set; }

    public DialogInteropOptions() { }

    public DialogInteropOptions(bool dismissible, bool closeOnBackdropClick)
    {
        Dismissible = dismissible;
        CloseOnBackdropClick = closeOnBackdropClick;
    }
}

/// <summary>
/// Options passed to <c>activateTrapById</c> in <c>cymru-overlay.js</c>.
/// </summary>
internal sealed class FocusTrapInteropOptions
{
    [JsonPropertyName("autoFocus")]
    public bool AutoFocus { get; set; }

    [JsonPropertyName("restoreFocus")]
    public bool RestoreFocus { get; set; }

    [JsonPropertyName("preventScroll")]
    public bool PreventScroll { get; set; }

    [JsonPropertyName("mediaQuery")]
    public string? MediaQuery { get; set; }

    public FocusTrapInteropOptions() { }
}
