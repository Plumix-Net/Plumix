using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/shaped_input_border_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ShapedInputBorderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ShapedInputBorder constructor")]
    public void ShapedInputBorderConstructor()
    {
        var inputBorder = new ShapedInputBorder(shape: new RoundedRectangleBorder());
        Assert.Equal(new BorderSide(), inputBorder.BorderSide);
        Assert.Equal(new RoundedRectangleBorder(), inputBorder.Shape);
        Assert.Equal(4.0, inputBorder.GapPadding);
        Assert.True(inputBorder.IsOutline);
    }

    [Fact(DisplayName = "ShapedInputBorder with RoundedSuperellipseBorder")]
    public void ShapedInputBorderWithRoundedSuperellipseBorder()
    {
        var inputBorder = new ShapedInputBorder(
            shape: new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))));
        Assert.Equal(new BorderSide(), inputBorder.BorderSide);
        Assert.Equal(
            new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))),
            inputBorder.Shape);
        Assert.Equal(4.0, inputBorder.GapPadding);
        Assert.True(inputBorder.IsOutline);
    }

    [Fact(DisplayName = "ShapedInputBorder copyWith, ==, hashCode")]
    public void ShapedInputBorderCopyWithHashCode()
    {
        var inputBorder = new ShapedInputBorder(shape: new RoundedRectangleBorder());
        var copy = (ShapedInputBorder)inputBorder.CopyWith();
        Assert.Equal(copy, inputBorder);
        Assert.Equal(copy.GetHashCode(), inputBorder.GetHashCode());

        ShapedInputBorder copy2 = inputBorder.CopyWith(
            borderSide: new BorderSide(color: MaterialColors.Blue),
            shape: new StadiumBorder(),
            gapPadding: 8.0);
        Assert.Equal(new BorderSide(color: MaterialColors.Blue), copy2.BorderSide);
        Assert.Equal(new StadiumBorder(), copy2.Shape);
        Assert.Equal(8.0, copy2.GapPadding);
        Assert.False(Equals(inputBorder, copy2));
    }

    [Fact(DisplayName = "ShapedInputBorder scale")]
    public void ShapedInputBorderScale()
    {
        var inputBorder = new ShapedInputBorder(
            borderSide: new BorderSide(width: 2.0),
            shape: new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(10.0))));
        var scaled = (ShapedInputBorder)inputBorder.Scale(2.0);
        Assert.Equal(4.0, scaled.BorderSide.Width);
        Assert.Equal(
            new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(20.0))),
            scaled.Shape);
        Assert.Equal(8.0, scaled.GapPadding);
    }

    [Fact(DisplayName = "ShapedInputBorder lerp")]
    public void ShapedInputBorderLerp()
    {
        var inputBorder1 = new ShapedInputBorder(
            shape: new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0))),
            gapPadding: 2.0);
        var inputBorder2 = new ShapedInputBorder(
            borderSide: new BorderSide(width: 3.0),
            shape: new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))),
            gapPadding: 6.0);

        var lerped = ((ShapedInputBorder)ShapeBorder.Lerp(inputBorder1, inputBorder2, 0.5)!);
        Assert.Equal(2.0, lerped.BorderSide.Width);
        Assert.Equal(
            new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(8.0))),
            lerped.Shape);
        // gapPadding is not interpolated, it takes the value from the source
        Assert.Equal(2.0, lerped.GapPadding);
    }

    [Fact(DisplayName = "ShapedInputBorder dimensions")]
    public void ShapedInputBorderDimensions()
    {
        var inputBorder = new ShapedInputBorder(
            borderSide: new BorderSide(width: 4.0),
            shape: new RoundedRectangleBorder());
        Assert.Equal(EdgeInsets.All(4.0), inputBorder.Dimensions);
    }

    [Fact(DisplayName = "ShapedInputBorder paint with RoundedSuperellipseBorder")]
    public void ShapedInputBorderPaintWithRoundedSuperellipseBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new TextField(
            decoration: new InputDecoration(
            border: new ShapedInputBorder(
                shape: new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))),
                borderSide: new BorderSide(color: MaterialColors.Blue, width: 2.0)),
            labelText: "Test Label"))))));

        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "ShapedInputBorder paint with gap")]
    public void ShapedInputBorderPaintWithGap()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new TextField(
            decoration: new InputDecoration(
            border: new ShapedInputBorder(
                shape: new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))),
                borderSide: new BorderSide(color: MaterialColors.Blue, width: 2.0)),
            labelText: "Test Label",
            floatingLabelBehavior: FloatingLabelBehavior.Always))))));

        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "ShapedInputBorder paint with StadiumBorder")]
    public void ShapedInputBorderPaintWithStadiumBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new TextField(
            decoration: new InputDecoration(
            border: new ShapedInputBorder(
                shape: new StadiumBorder(),
                borderSide: new BorderSide(color: MaterialColors.Blue, width: 2.0)),
            labelText: "Test Label"))))));

        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "ShapedInputBorder getInnerPath")]
    public void ShapedInputBorderGetInnerPath()
    {
        var inputBorder = new ShapedInputBorder(
            borderSide: new BorderSide(width: 4.0),
            shape: new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))));
        Plumix.UI.Path path = inputBorder.GetInnerPath(Rect.FromLTRB(10.0, 20.0, 30.0, 40.0));
        Assert.NotNull(path);
    }

    [Fact(DisplayName = "ShapedInputBorder getOuterPath")]
    public void ShapedInputBorderGetOuterPath()
    {
        var inputBorder = new ShapedInputBorder(
            shape: new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))));
        Plumix.UI.Path path = inputBorder.GetOuterPath(Rect.FromLTRB(10.0, 20.0, 30.0, 40.0));
        Assert.NotNull(path);
    }

    [Fact(DisplayName = "ShapedInputBorder paintInterior")]
    public void ShapedInputBorderPaintInterior()
    {
        var inputBorder = new ShapedInputBorder(
            shape: new RoundedSuperellipseBorder(borderRadius: BorderRadius.All(Radius.Circular(12.0))));
        Assert.True(inputBorder.PreferPaintInterior);

        var recorder = new PictureRecorder();
        var canvas = new Canvas(recorder);
        var paint = new Paint();

        inputBorder.PaintInterior(canvas, Rect.FromLTRB(10.0, 20.0, 30.0, 40.0), paint);

        recorder.EndRecording();
    }
}
