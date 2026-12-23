using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/material_state_property_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class MaterialStatePropertyUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "WidgetStateProperty.resolveWith()")]
    public void MaterialStatePropertyResolveWith()
    {
        WidgetStateProperty<WidgetState> value = WidgetStateProperty<WidgetState>.ResolveWith(states => states.First());
        Assert.Equal(WidgetState.Hovered, value.Resolve(new HashSet<WidgetState> { WidgetState.Hovered }));
        Assert.Equal(WidgetState.Focused, value.Resolve(new HashSet<WidgetState> { WidgetState.Focused }));
        Assert.Equal(WidgetState.Pressed, value.Resolve(new HashSet<WidgetState> { WidgetState.Pressed }));
        Assert.Equal(WidgetState.Dragged, value.Resolve(new HashSet<WidgetState> { WidgetState.Dragged }));
        Assert.Equal(WidgetState.Selected, value.Resolve(new HashSet<WidgetState> { WidgetState.Selected }));
        Assert.Equal(WidgetState.Disabled, value.Resolve(new HashSet<WidgetState> { WidgetState.Disabled }));
        Assert.Equal(WidgetState.Error, value.Resolve(new HashSet<WidgetState> { WidgetState.Error }));
    }

    [Fact(DisplayName = "WidgetStateProperty.all()")]
    public void MaterialStatePropertyAll()
    {
        WidgetStateProperty<int> value = WidgetStateProperty<int>.All(123);
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Hovered }));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Focused }));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Pressed }));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Dragged }));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Selected }));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Disabled }));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Error }));
    }

    [Fact(DisplayName = "MaterialStatePropertyAll")]
    public void MaterialStatePropertyAll2()
    {
        var value = new WidgetStatePropertyAll<int>(123);
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState>()));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Hovered }));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Focused }));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Pressed }));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Dragged }));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Selected }));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Disabled }));
        Assert.Equal(123, value.Resolve(new HashSet<WidgetState> { WidgetState.Error }));
    }

    [Fact(DisplayName = "toString formats correctly")]
    public void ToStringFormatsCorrectly()
    {
        WidgetStateProperty<Color?> colorProperty = new WidgetStatePropertyAll<Color?>(new Color(0xFFFFFFFF));
        Assert.Equal($"WidgetStatePropertyAll({new Color(0xffffffff)})", colorProperty.ToString());

        WidgetStateProperty<double?> doubleProperty = new WidgetStatePropertyAll<double?>(33 + 1 / 3.0);
        Assert.Equal("WidgetStatePropertyAll(33.3)", doubleProperty.ToString());
    }

    [Fact(DisplayName = "Can interpolate between two WidgetStateProperty's")]
    public void CanInterpolateBetweenTwoMaterialStatePropertyS()
    {
        WidgetStateProperty<TextStyle?> textStyle1 = new WidgetStatePropertyAll<TextStyle?>(
            new TextStyle(FontSize: 14.0));
        WidgetStateProperty<TextStyle?> textStyle2 = new WidgetStatePropertyAll<TextStyle?>(
            new TextStyle(FontSize: 20.0));

        // Using `0.0` interpolation value.
        TextStyle textStyle = WidgetStateProperty<TextStyle?>.Lerp(
            textStyle1,
            textStyle2,
            0.0,
            TextStyle.Lerp)!.Resolve(Enabled)!;
        Assert.Equal(14.0, textStyle.FontSize);

        // Using `0.5` interpolation value.
        textStyle = WidgetStateProperty<TextStyle?>.Lerp(
            textStyle1,
            textStyle2,
            0.5,
            TextStyle.Lerp)!.Resolve(Enabled)!;
        Assert.Equal(17.0, textStyle.FontSize);

        // Using `1.0` interpolation value.
        textStyle = WidgetStateProperty<TextStyle?>.Lerp(
            textStyle1,
            textStyle2,
            1.0,
            TextStyle.Lerp)!.Resolve(Enabled)!;
        Assert.Equal(20.0, textStyle.FontSize);
    }

    private static IReadOnlySet<WidgetState> Enabled = new HashSet<WidgetState>();
}
