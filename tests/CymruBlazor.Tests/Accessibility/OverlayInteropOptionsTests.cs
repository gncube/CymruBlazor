using System.Text.Json;
using CymruBlazor.Components.Accessibility;
using Shouldly;
using Xunit;

namespace CymruBlazor.Tests.Accessibility;

public sealed class OverlayInteropOptionsTests
{
    [Theory]
    [InlineData("CymruBlazor.Accessibility.Focus.DialogInteropOptions")]
    [InlineData("CymruBlazor.Accessibility.Focus.FocusTrapInteropOptions")]
    public void InteropOptions_Has_Only_Parameterless_Constructor_For_Wasm_Trimming(string fullTypeName)
    {
        var type = typeof(CyDialog).Assembly.GetType(fullTypeName, throwOnError: true)!;
        var constructors = type.GetConstructors();

        constructors.Length.ShouldBe(1);
        constructors[0].GetParameters().ShouldBeEmpty();
    }

    [Fact]
    public void DialogInteropOptions_Serializes_With_Expected_Json_Property_Names()
    {
        var type = typeof(CyDialog).Assembly.GetType("CymruBlazor.Accessibility.Focus.DialogInteropOptions", throwOnError: true)!;
        var instance = Activator.CreateInstance(type)!;
        type.GetProperty("Dismissible")!.SetValue(instance, true);
        type.GetProperty("CloseOnBackdropClick")!.SetValue(instance, false);

        var json = JsonSerializer.Serialize(instance, type);

        json.ShouldBe("{\"dismissible\":true,\"closeOnBackdropClick\":false}");
    }
}
