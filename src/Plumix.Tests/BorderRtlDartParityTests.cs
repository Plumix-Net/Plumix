using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/painting/border_rtl_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BorderRtlDartParityTests
{
    [DebugOnlyFact(DisplayName = "BoxBorder.lerp")]
    public void BoxBorderLerp()
    {
        // names of the form fooAtX are foo, lerped X% of the way to null
        BoxBorder directionalWithMagentaTop5 = new BorderDirectional(top: new BorderSide(
            color: new Color(0xFFFF00FF),
            width: 5.0));
        BoxBorder directionalWithMagentaTop5At25 = new BorderDirectional(top: new BorderSide(
            color: new Color(0x3F3F003F),
            width: 1.25));
        BoxBorder directionalWithMagentaTop5At75 = new BorderDirectional(top: new BorderSide(
            color: new Color(0xBFBF00BF),
            width: 3.75));
        BoxBorder directionalWithSides10 = new BorderDirectional(
            start: new BorderSide(width: 10.0),
            end: new BorderSide(width: 20.0));
        BoxBorder directionalWithSides10At25 = new BorderDirectional(
            start: new BorderSide(width: 2.5, color: new Color(0x3F000000)),
            end: new BorderSide(width: 5.0, color: new Color(0x3F000000)));
        BoxBorder directionalWithSides10At50 = new BorderDirectional(
            start: new BorderSide(width: 5.0, color: new Color(0x7F000000)),
            end: new BorderSide(width: 10.0, color: new Color(0x7F000000)));
        BoxBorder directionalWithSides10At75 = new BorderDirectional(
            start: new BorderSide(width: 7.5, color: new Color(0xBF000000)),
            end: new BorderSide(width: 15.0, color: new Color(0xBF000000)));
        BoxBorder directionalWithSides20 = new BorderDirectional(
            start: new BorderSide(width: 20.0),
            end: new BorderSide(width: 40.0));
        BoxBorder directionalWithSides30 = new BorderDirectional(
            start: new BorderSide(width: 30.0),
            end: new BorderSide(width: 60.0));
        BoxBorder directionalWithTop10 = new BorderDirectional(top: new BorderSide(width: 10.0));
        BoxBorder directionalWithYellowTop10 = new BorderDirectional(top: new BorderSide(
            color: new Color(0xFFFFFF00),
            width: 10.0));
        BoxBorder directionalWithYellowTop5 = new BorderDirectional(top: new BorderSide(
            color: new Color(0xFFFFFF00),
            width: 5.0));
        BoxBorder visualWithMagentaTop10 = new Border(top: new BorderSide(color: new Color(0xFFFF00FF), width: 10.0));
        BoxBorder visualWithMagentaTop5 = new Border(top: new BorderSide(color: new Color(0xFFFF00FF), width: 5.0));
        BoxBorder visualWithSides10 = new Border(
            left: new BorderSide(width: 10.0),
            right: new BorderSide(width: 20.0));
        BoxBorder visualWithSides10At25 = new Border(
            left: new BorderSide(width: 2.5, color: new Color(0x3F000000)),
            right: new BorderSide(width: 5.0, color: new Color(0x3F000000)));
        BoxBorder visualWithSides10At50 = new Border(
            left: new BorderSide(width: 5.0, color: new Color(0x7F000000)),
            right: new BorderSide(width: 10.0, color: new Color(0x7F000000)));
        BoxBorder visualWithSides10At75 = new Border(
            left: new BorderSide(width: 7.5, color: new Color(0xBF000000)),
            right: new BorderSide(width: 15.0, color: new Color(0xBF000000)));
        BoxBorder visualWithSides20 = new Border(
            left: new BorderSide(width: 20.0),
            right: new BorderSide(width: 40.0));
        BoxBorder visualWithSides30 = new Border(
            left: new BorderSide(width: 30.0),
            right: new BorderSide(width: 60.0));
        BoxBorder visualWithTop10 = new Border(top: new BorderSide(width: 10.0));
        BoxBorder visualWithTop100 = new Border(top: new BorderSide(width: 100.0));
        BoxBorder visualWithTop190 = new Border(top: new BorderSide(width: 190.0));
        BoxBorder visualWithYellowTop5 = new Border(top: new BorderSide(color: new Color(0xFFFFFF00), width: 5.0));
        BoxBorder visualWithYellowTop5At25 = new Border(top: new BorderSide(
            color: new Color(0x3F3F3F00),
            width: 1.25));
        BoxBorder visualWithYellowTop5At75 = new Border(top: new BorderSide(
            color: new Color(0xBFBFBF00),
            width: 3.75));

        Assert.Null(BoxBorder.Lerp(null, null, -1.0));
        Assert.Equal(Border.All(width: 20.0), BoxBorder.Lerp(Border.All(width: 10.0), null, -1.0));
        Assert.Equal(
            Border.All(width: 0.0, style: BorderStyle.None),
            BoxBorder.Lerp(null, Border.All(width: 10.0), -1.0));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 20.0)),
            BoxBorder.Lerp(directionalWithTop10, null, -1.0));
        Assert.Equal(new BorderDirectional(), BoxBorder.Lerp(null, directionalWithTop10, -1.0));
        Assert.Equal(new Border(), BoxBorder.Lerp(directionalWithTop10, visualWithTop100, -1.0));
        Assert.Equal(visualWithSides20, BoxBorder.Lerp(visualWithSides10, directionalWithMagentaTop5, -1.0));
        Assert.Equal(
            new Border(top: new BorderSide(color: new Color(0xFFFFFF00), width: 5.0)),
            BoxBorder.Lerp(visualWithYellowTop5, directionalWithMagentaTop5, -1.0));
        Assert.Equal(visualWithSides30, BoxBorder.Lerp(visualWithSides10, directionalWithSides10, -1.0));
        Assert.Equal(directionalWithYellowTop10, BoxBorder.Lerp(visualWithYellowTop5, directionalWithSides10, -1.0));
        Assert.ThrowsAny<FlutterError>(() => BoxBorder.Lerp(new SillyBorder(), new Border(), -1.0));

        Assert.Null(BoxBorder.Lerp(null, null, 0.0));
        Assert.Equal(Border.All(width: 10.0), BoxBorder.Lerp(Border.All(width: 10.0), null, 0.0));
        Assert.Equal(new Border(), BoxBorder.Lerp(null, Border.All(width: 10.0), 0.0));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 10.0)),
            BoxBorder.Lerp(directionalWithTop10, null, 0.0));
        Assert.Equal(new BorderDirectional(), BoxBorder.Lerp(null, directionalWithTop10, 0.0));
        Assert.Equal(visualWithTop10, BoxBorder.Lerp(directionalWithTop10, visualWithTop100, 0.0));
        Assert.Equal(visualWithSides10, BoxBorder.Lerp(visualWithSides10, directionalWithMagentaTop5, 0.0));
        Assert.Equal(
            new Border(top: new BorderSide(color: new Color(0xFFFFFF00), width: 5.0)),
            BoxBorder.Lerp(visualWithYellowTop5, directionalWithMagentaTop5, 0.0));
        Assert.Equal(visualWithSides10, BoxBorder.Lerp(visualWithSides10, directionalWithSides10, 0.0));
        Assert.Equal(directionalWithYellowTop5, BoxBorder.Lerp(visualWithYellowTop5, directionalWithSides10, 0.0));
        Assert.ThrowsAny<FlutterError>(() => BoxBorder.Lerp(new SillyBorder(), new Border(), 0.0));

        Assert.Null(BoxBorder.Lerp(null, null, 0.25));
        Assert.Equal(Border.All(width: 7.5), BoxBorder.Lerp(Border.All(width: 10.0), null, 0.25));
        Assert.Equal(Border.All(width: 2.5), BoxBorder.Lerp(null, Border.All(width: 10.0), 0.25));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 7.5)),
            BoxBorder.Lerp(directionalWithTop10, null, 0.25));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 2.5)),
            BoxBorder.Lerp(null, directionalWithTop10, 0.25));
        Assert.Equal(
            new Border(top: new BorderSide(width: 32.5)),
            BoxBorder.Lerp(directionalWithTop10, visualWithTop100, 0.25));
        MatchesBorder(
            (BoxBorder?)(visualWithSides10At75 + directionalWithMagentaTop5At25),
            BoxBorder.Lerp(visualWithSides10, directionalWithMagentaTop5, 0.25));
        Assert.Equal(
            new Border(top: new BorderSide(
                width: 5.0,
                color: Color.Lerp(new Color(0xFFFFFF00), new Color(0xFFFF00FF), 0.25)!)),
            BoxBorder.Lerp(visualWithYellowTop5, directionalWithMagentaTop5, 0.25));
        MatchesBorder(
            visualWithSides10At50,
            BoxBorder.Lerp(visualWithSides10, directionalWithSides10, 0.25));
        MatchesBorderDirectional(
            (BoxBorder?)(visualWithYellowTop5At75 + directionalWithSides10At25),
            BoxBorder.Lerp(visualWithYellowTop5, directionalWithSides10, 0.25));
        Assert.ThrowsAny<FlutterError>(() => BoxBorder.Lerp(new SillyBorder(), new Border(), 0.25));

        Assert.Null(BoxBorder.Lerp(null, null, 0.75));
        Assert.Equal(Border.All(width: 2.5), BoxBorder.Lerp(Border.All(width: 10.0), null, 0.75));
        Assert.Equal(Border.All(width: 7.5), BoxBorder.Lerp(null, Border.All(width: 10.0), 0.75));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 2.5)),
            BoxBorder.Lerp(directionalWithTop10, null, 0.75));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 7.5)),
            BoxBorder.Lerp(null, directionalWithTop10, 0.75));
        Assert.Equal(
            new Border(top: new BorderSide(width: 77.5)),
            BoxBorder.Lerp(directionalWithTop10, visualWithTop100, 0.75));
        MatchesBorder(
            (BoxBorder?)(visualWithSides10At25 + directionalWithMagentaTop5At75),
            BoxBorder.Lerp(visualWithSides10, directionalWithMagentaTop5, 0.75));
        Assert.Equal(
            new Border(top: new BorderSide(
                width: 5.0,
                color: Color.Lerp(new Color(0xFFFFFF00), new Color(0xFFFF00FF), 0.75)!)),
            BoxBorder.Lerp(visualWithYellowTop5, directionalWithMagentaTop5, 0.75));
        MatchesBorderDirectional(
            directionalWithSides10At50,
            BoxBorder.Lerp(visualWithSides10, directionalWithSides10, 0.75));
        MatchesBorderDirectional(
            (BoxBorder?)(visualWithYellowTop5At25 + directionalWithSides10At75),
            BoxBorder.Lerp(visualWithYellowTop5, directionalWithSides10, 0.75));
        Assert.ThrowsAny<FlutterError>(() => BoxBorder.Lerp(new SillyBorder(), new Border(), 0.75));

        Assert.Null(BoxBorder.Lerp(null, null, 1.0));
        Assert.Equal(
            Border.All(width: 0.0, style: BorderStyle.None),
            BoxBorder.Lerp(Border.All(width: 10.0), null, 1.0));
        Assert.Equal(Border.All(width: 10.0), BoxBorder.Lerp(null, Border.All(width: 10.0), 1.0));
        Assert.Equal(new BorderDirectional(), BoxBorder.Lerp(directionalWithTop10, null, 1.0));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 10.0)),
            BoxBorder.Lerp(null, directionalWithTop10, 1.0));
        Assert.Equal(visualWithTop100, BoxBorder.Lerp(directionalWithTop10, visualWithTop100, 1.0));
        Assert.Equal(visualWithMagentaTop5, BoxBorder.Lerp(visualWithSides10, directionalWithMagentaTop5, 1.0));
        Assert.Equal(visualWithMagentaTop5, BoxBorder.Lerp(visualWithYellowTop5, directionalWithMagentaTop5, 1.0));
        Assert.Equal(directionalWithSides10, BoxBorder.Lerp(visualWithSides10, directionalWithSides10, 1.0));
        Assert.Equal(directionalWithSides10, BoxBorder.Lerp(visualWithYellowTop5, directionalWithSides10, 1.0));
        Assert.ThrowsAny<FlutterError>(() => BoxBorder.Lerp(new SillyBorder(), new Border(), 1.0));

        Assert.Null(BoxBorder.Lerp(null, null, 2.0));
        Assert.Equal(
            Border.All(width: 0.0, style: BorderStyle.None),
            BoxBorder.Lerp(Border.All(width: 10.0), null, 2.0));
        Assert.Equal(Border.All(width: 20.0), BoxBorder.Lerp(null, Border.All(width: 10.0), 2.0));
        Assert.Equal(new BorderDirectional(), BoxBorder.Lerp(directionalWithTop10, null, 2.0));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 20.0)),
            BoxBorder.Lerp(null, directionalWithTop10, 2.0));
        Assert.Equal(visualWithTop190, BoxBorder.Lerp(directionalWithTop10, visualWithTop100, 2.0));
        Assert.Equal(visualWithMagentaTop10, BoxBorder.Lerp(visualWithSides10, directionalWithMagentaTop5, 2.0));
        Assert.Equal(visualWithMagentaTop5, BoxBorder.Lerp(visualWithYellowTop5, directionalWithMagentaTop5, 2.0));
        Assert.Equal(directionalWithSides30, BoxBorder.Lerp(visualWithSides10, directionalWithSides10, 2.0));
        Assert.Equal(directionalWithSides20, BoxBorder.Lerp(visualWithYellowTop5, directionalWithSides10, 2.0));
        Assert.ThrowsAny<FlutterError>(() => BoxBorder.Lerp(new SillyBorder(), new Border(), 2.0));
    }

    [DebugOnlyFact(DisplayName = "BoxBorder.lerp throws correct FlutterError message")]
    public void BoxBorderLerpThrowsCorrectFlutterErrorMessage()
    {
        FlutterError error = null!;
        try
        {
            BoxBorder.Lerp(new SillyBorder(), new Border(), 2.0);
        }
        catch (FlutterError e)
        {
            error = e;
        }
        Assert.NotNull(error);
        Assert.Equal(3, error.Diagnostics.Count);
        Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[2].Level);
        Assert.Equal(
            "For a more general interpolation method, consider using\n" + "ShapeBorder.lerp instead.\n",
            FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[2].ToStringDeep()));
        Assert.Equal(
            "FlutterError\n"
                + "   BoxBorder.lerp can only interpolate Border and BorderDirectional\n"
                + "   classes.\n"
                + "   BoxBorder.lerp() was called with two objects of type SillyBorder\n"
                + "   and Border:\n"
                + "     SillyBorder()\n"
                + "     Border.all(BorderSide(width: 0.0, style: none))\n"
                + "   However, only Border and BorderDirectional classes are supported\n"
                + "   by this method.\n"
                + "   For a more general interpolation method, consider using\n"
                + "   ShapeBorder.lerp instead.\n",
            FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
    }

    [Fact(DisplayName = "BoxBorder.getInnerPath / BoxBorder.getOuterPath")]
    public void BoxBorderGetInnerPathBoxBorderGetOuterPath()
    {
        // for Border, BorderDirectional
        var border = new Border(top: new BorderSide(width: 10.0), right: new BorderSide(width: 20.0));
        var borderDirectional = new BorderDirectional(
            top: new BorderSide(width: 10.0),
            end: new BorderSide(width: 20.0));
        PathMatchers.AssertPathThat(
            border.GetOuterPath(Rect.FromLTRB(50.0, 60.0, 110.0, 190.0), textDirection: TextDirection.Rtl),
            includes:
            [
                new Offset(50.0, 60.0),
                new Offset(60.0, 60.0),
                new Offset(60.0, 70.0),
                new Offset(80.0, 190.0),
                new Offset(109.0, 189.0),
                new Offset(110.0, 80.0),
                new Offset(110.0, 190.0),
            ],
            excludes:
            [
                new Offset(40.0, 60.0),
                new Offset(50.0, 50.0),
                new Offset(111.0, 190.0),
                new Offset(110.0, 191.0),
                new Offset(111.0, 191.0),
                Offset.Zero,
                new Offset(-10.0, -10.0),
                new Offset(0.0, -10.0),
                new Offset(-10.0, 0.0),
                new Offset(1000.0, 1000.0),
            ]);
        PathMatchers.AssertPathThat(
            border.GetInnerPath(Rect.FromLTRB(50.0, 60.0, 110.0, 190.0), textDirection: TextDirection.Rtl),
            includes:
            [
                new Offset(50.0, 70.0),
                new Offset(55.0, 70.0),
                new Offset(50.0, 75.0),
                new Offset(70.0, 70.0),
                new Offset(70.0, 71.0),
                new Offset(71.0, 70.0),
                new Offset(71.0, 71.0),
                new Offset(80.0, 180.0),
                new Offset(80.0, 190.0),
                new Offset(89.0, 189.0),
                new Offset(90.0, 190.0),
            ],
            excludes:
            [
                new Offset(40.0, 60.0),
                new Offset(50.0, 50.0),
                new Offset(50.0, 60.0),
                new Offset(60.0, 60.0),
                Offset.Zero,
                new Offset(-10.0, -10.0),
                new Offset(0.0, -10.0),
                new Offset(-10.0, 0.0),
                new Offset(110.0, 80.0),
                new Offset(89.0, 191.0),
                new Offset(90.0, 191.0),
                new Offset(91.0, 189.0),
                new Offset(91.0, 190.0),
                new Offset(91.0, 191.0),
                new Offset(109.0, 189.0),
                new Offset(110.0, 190.0),
                new Offset(1000.0, 1000.0),
            ]);
        PathMatchers.AssertPathThat(
            borderDirectional.GetOuterPath(Rect.FromLTRB(50.0, 60.0, 110.0, 190.0), textDirection: TextDirection.Rtl),
            includes:
            [
                new Offset(50.0, 60.0),
                new Offset(60.0, 60.0),
                new Offset(60.0, 70.0),
                new Offset(80.0, 190.0),
                new Offset(109.0, 189.0),
                new Offset(110.0, 80.0),
                new Offset(110.0, 190.0),
            ],
            excludes:
            [
                new Offset(40.0, 60.0),
                new Offset(50.0, 50.0),
                new Offset(111.0, 190.0),
                new Offset(110.0, 191.0),
                new Offset(111.0, 191.0),
                Offset.Zero,
                new Offset(-10.0, -10.0),
                new Offset(0.0, -10.0),
                new Offset(-10.0, 0.0),
                new Offset(1000.0, 1000.0),
            ]);
        PathMatchers.AssertPathThat(
            borderDirectional.GetInnerPath(Rect.FromLTRB(50.0, 60.0, 110.0, 190.0), textDirection: TextDirection.Rtl),
            includes:
            [
                new Offset(70.0, 70.0),
                new Offset(70.0, 71.0),
                new Offset(71.0, 70.0),
                new Offset(71.0, 71.0),
                new Offset(80.0, 180.0),
                new Offset(80.0, 190.0),
                new Offset(89.0, 189.0),
                new Offset(90.0, 190.0),
                new Offset(91.0, 189.0),
                new Offset(91.0, 190.0),
                new Offset(109.0, 189.0),
                new Offset(110.0, 80.0),
                new Offset(110.0, 190.0),
            ],
            excludes:
            [
                new Offset(40.0, 60.0),
                new Offset(50.0, 50.0),
                new Offset(50.0, 60.0),
                new Offset(50.0, 70.0),
                new Offset(50.0, 75.0),
                new Offset(55.0, 70.0),
                new Offset(60.0, 60.0),
                Offset.Zero,
                new Offset(-10.0, -10.0),
                new Offset(0.0, -10.0),
                new Offset(-10.0, 0.0),
                new Offset(89.0, 191.0),
                new Offset(90.0, 191.0),
                new Offset(91.0, 191.0),
                new Offset(110.0, 191.0),
                new Offset(111.0, 190.0),
                new Offset(111.0, 191.0),
                new Offset(1000.0, 1000.0),
            ]);
        PathMatchers.AssertPathThat(
            borderDirectional.GetOuterPath(Rect.FromLTRB(50.0, 60.0, 110.0, 190.0), textDirection: TextDirection.Ltr),
            includes:
            [
                new Offset(50.0, 60.0),
                new Offset(60.0, 60.0),
                new Offset(60.0, 70.0),
                new Offset(80.0, 190.0),
                new Offset(109.0, 189.0),
                new Offset(110.0, 80.0),
                new Offset(110.0, 190.0),
            ],
            excludes:
            [
                new Offset(40.0, 60.0),
                new Offset(50.0, 50.0),
                new Offset(111.0, 190.0),
                new Offset(110.0, 191.0),
                new Offset(111.0, 191.0),
                Offset.Zero,
                new Offset(-10.0, -10.0),
                new Offset(0.0, -10.0),
                new Offset(-10.0, 0.0),
                new Offset(1000.0, 1000.0),
            ]);
        PathMatchers.AssertPathThat(
            borderDirectional.GetInnerPath(Rect.FromLTRB(50.0, 60.0, 110.0, 190.0), textDirection: TextDirection.Ltr),
            includes:
            [
                new Offset(50.0, 70.0),
                new Offset(50.0, 75.0),
                new Offset(55.0, 70.0),
                new Offset(70.0, 70.0),
                new Offset(70.0, 71.0),
                new Offset(71.0, 70.0),
                new Offset(71.0, 71.0),
                new Offset(80.0, 180.0),
                new Offset(80.0, 190.0),
                new Offset(89.0, 189.0),
                new Offset(90.0, 190.0),
            ],
            excludes:
            [
                new Offset(50.0, 50.0),
                new Offset(40.0, 60.0),
                new Offset(50.0, 60.0),
                new Offset(60.0, 60.0),
                Offset.Zero,
                new Offset(-10.0, -10.0),
                new Offset(0.0, -10.0),
                new Offset(-10.0, 0.0),
                new Offset(110.0, 80.0),
                new Offset(89.0, 191.0),
                new Offset(90.0, 191.0),
                new Offset(91.0, 189.0),
                new Offset(91.0, 190.0),
                new Offset(91.0, 191.0),
                new Offset(109.0, 189.0),
                new Offset(110.0, 190.0),
                new Offset(1000.0, 1000.0),
            ]);
    }

    [DebugOnlyFact(DisplayName = "BorderDirectional.merge")]
    public void BorderDirectionalMerge()
    {
        var magenta3 = new BorderSide(color: new Color(0xFFFF00FF), width: 3.0);
        var magenta6 = new BorderSide(color: new Color(0xFFFF00FF), width: 6.0);
        var yellow2 = new BorderSide(color: new Color(0xFFFFFF00), width: 2.0);
        var yellowNone0 = new BorderSide(color: new Color(0xFFFFFF00), width: 0.0, style: BorderStyle.None);
        Assert.Equal(
            new BorderDirectional(top: yellow2, end: magenta3),
            BorderDirectional.Merge(new BorderDirectional(top: yellow2), new BorderDirectional(end: magenta3)));
        Assert.Equal(
            new BorderDirectional(bottom: magenta6),
            BorderDirectional.Merge(new BorderDirectional(bottom: magenta3), new BorderDirectional(bottom: magenta3)));
        Assert.Equal(
            new BorderDirectional(start: magenta3, end: yellow2),
            BorderDirectional.Merge(
                new BorderDirectional(start: magenta3, end: yellowNone0),
                new BorderDirectional(end: yellow2)));
        Assert.Equal(
            new BorderDirectional(),
            BorderDirectional.Merge(new BorderDirectional(), new BorderDirectional()));
        Assert.ThrowsAny<AssertionError>(() => BorderDirectional.Merge(
            new BorderDirectional(start: magenta3),
            new BorderDirectional(start: yellow2)));
    }

    [Fact(DisplayName = "BorderDirectional.dimensions")]
    public void BorderDirectionalDimensions()
    {
        Assert.Equal(
            EdgeInsetsDirectional.FromSTEB(2.0, 3.0, 7.0, 5.0),
            new BorderDirectional(
                top: new BorderSide(width: 3.0),
                start: new BorderSide(width: 2.0),
                end: new BorderSide(width: 7.0),
                bottom: new BorderSide(width: 5.0)).Dimensions);
    }

    [Fact(DisplayName = "BorderDirectional.isUniform")]
    public void BorderDirectionalIsUniform()
    {
        Assert.False(
            new BorderDirectional(
                top: new BorderSide(width: 3.0),
                start: new BorderSide(width: 3.0),
                end: new BorderSide(width: 3.0),
                bottom: new BorderSide(width: 3.1)).IsUniform);
        Assert.True(
            new BorderDirectional(
                top: new BorderSide(width: 3.0),
                start: new BorderSide(width: 3.0),
                end: new BorderSide(width: 3.0),
                bottom: new BorderSide(width: 3.0)).IsUniform);
        Assert.False(
            new BorderDirectional(
                top: new BorderSide(color: new Color(0xFFFFFFFF)),
                start: new BorderSide(color: new Color(0xFFFFFFFE)),
                end: new BorderSide(color: new Color(0xFFFFFFFF)),
                bottom: new BorderSide(color: new Color(0xFFFFFFFF))).IsUniform);
        Assert.True(
            new BorderDirectional(
                top: new BorderSide(color: new Color(0xFFFFFFFF)),
                start: new BorderSide(color: new Color(0xFFFFFFFF)),
                end: new BorderSide(color: new Color(0xFFFFFFFF)),
                bottom: new BorderSide(color: new Color(0xFFFFFFFF))).IsUniform);
        Assert.False(
            new BorderDirectional(
                top: new BorderSide(style: BorderStyle.None),
                start: new BorderSide(style: BorderStyle.None),
                end: new BorderSide(style: BorderStyle.None),
                bottom: new BorderSide(width: 0.0)).IsUniform);
        Assert.False(
            new BorderDirectional(
                top: new BorderSide(style: BorderStyle.None),
                start: new BorderSide(style: BorderStyle.None),
                end: new BorderSide(style: BorderStyle.None)).IsUniform);
        Assert.True(new BorderDirectional().IsUniform);
        Assert.True(new BorderDirectional().IsUniform);
    }

    [Fact(DisplayName = "BorderDirectional.add - all directional")]
    public void BorderDirectionalAddAllDirectional()
    {
        var magenta3 = new BorderSide(color: new Color(0xFFFF00FF), width: 3.0);
        var magenta6 = new BorderSide(color: new Color(0xFFFF00FF), width: 6.0);
        var yellow2 = new BorderSide(color: new Color(0xFFFFFF00), width: 2.0);
        var yellowNone0 = new BorderSide(color: new Color(0xFFFFFF00), width: 0.0, style: BorderStyle.None);
        Assert.Equal(
            new BorderDirectional(top: yellow2, end: magenta3),
            new BorderDirectional(top: yellow2) + new BorderDirectional(end: magenta3));
        Assert.Equal(
            new BorderDirectional(bottom: magenta6),
            new BorderDirectional(bottom: magenta3) + new BorderDirectional(bottom: magenta3));
        Assert.Equal(
            new BorderDirectional(start: magenta3, end: yellow2),
            new BorderDirectional(start: magenta3, end: yellowNone0) + new BorderDirectional(end: yellow2));
        Assert.Equal(new BorderDirectional(), new BorderDirectional() + new BorderDirectional());
        Assert.IsNotType<BorderDirectional>(
            new BorderDirectional(start: magenta3) + new BorderDirectional(start: yellow2));
        var b3 = new BorderDirectional(top: magenta3);
        var b6 = new BorderDirectional(top: magenta6);
        Assert.Equal(b6, b3 + b3);
        var b0 = new BorderDirectional(top: yellowNone0);
        var bZ = new BorderDirectional();
        Assert.Equal(bZ, b0 + b0);
        Assert.Equal(bZ, bZ + bZ);
        Assert.Equal(bZ, b0 + bZ);
        Assert.Equal(bZ, bZ + b0);
    }

    [Fact(DisplayName = "BorderDirectional.add")]
    public void BorderDirectionalAdd()
    {
        var side1 = new BorderSide(color: new Color(0x11111111));
        var doubleSide1 = new BorderSide(color: new Color(0x11111111), width: 2.0);
        var side2 = new BorderSide(color: new Color(0x22222222));
        var doubleSide2 = new BorderSide(color: new Color(0x22222222), width: 2.0);

        // adding tops and sides
        Assert.Equal(new Border(left: side1, top: side2), new Border(left: side1) + new BorderDirectional(top: side2));
        Assert.Equal(
            new BorderDirectional(start: side1, top: side2),
            new BorderDirectional(start: side1) + new Border(top: side2));
        Assert.Equal(
            new BorderDirectional(start: side1, top: side2),
            new Border(top: side2) + new BorderDirectional(start: side1));
        Assert.Equal(new Border(left: side1, top: side2), new BorderDirectional(top: side2) + new Border(left: side1));

        // adding incompatible tops and bottoms
        Assert.Contains(" + ", (new Border(top: side1) + new BorderDirectional(top: side2)).ToString());
        Assert.Contains(" + ", (new BorderDirectional(top: side2) + new Border(top: side1)).ToString());
        Assert.Contains(" + ", (new Border(bottom: side1) + new BorderDirectional(bottom: side2)).ToString());
        Assert.Contains(" + ", (new BorderDirectional(bottom: side2) + new Border(bottom: side1)).ToString());

        // adding compatible tops and bottoms
        Assert.Equal(new Border(top: doubleSide1), new BorderDirectional(top: side1) + new Border(top: side1));
        Assert.Equal(new Border(top: doubleSide1), new Border(top: side1) + new BorderDirectional(top: side1));
        Assert.Equal(
            new Border(bottom: doubleSide1),
            new BorderDirectional(bottom: side1) + new Border(bottom: side1));
        Assert.Equal(
            new Border(bottom: doubleSide1),
            new Border(bottom: side1) + new BorderDirectional(bottom: side1));

        var borderWithLeft = new Border(left: side1, top: side2, bottom: side2);
        var borderWithRight = new Border(right: side1, top: side2, bottom: side2);
        var borderWithoutSides = new Border(top: side2, bottom: side2);
        var borderDirectionalWithStart = new BorderDirectional(start: side1, top: side2, bottom: side2);
        var borderDirectionalWithEnd = new BorderDirectional(end: side1, top: side2, bottom: side2);
        var borderDirectionalWithoutSides = new BorderDirectional(top: side2, bottom: side2);

        Assert.Equal(
            $"{borderWithLeft} + {borderDirectionalWithStart}",
            (borderWithLeft + borderDirectionalWithStart).ToString());
        Assert.Equal(
            $"{borderWithLeft} + {borderDirectionalWithEnd}",
            (borderWithLeft + borderDirectionalWithEnd).ToString());
        Assert.Equal(
            $"{new Border(left: side1, top: doubleSide2, bottom: doubleSide2)}",
            (borderWithLeft + borderDirectionalWithoutSides).ToString());
        Assert.Equal(
            $"{borderWithRight} + {borderDirectionalWithStart}",
            (borderWithRight + borderDirectionalWithStart).ToString());
        Assert.Equal(
            $"{borderWithRight} + {borderDirectionalWithEnd}",
            (borderWithRight + borderDirectionalWithEnd).ToString());
        Assert.Equal(
            $"{new Border(right: side1, top: doubleSide2, bottom: doubleSide2)}",
            (borderWithRight + borderDirectionalWithoutSides).ToString());
        Assert.Equal(
            $"{new BorderDirectional(start: side1, top: doubleSide2, bottom: doubleSide2)}",
            (borderWithoutSides + borderDirectionalWithStart).ToString());
        Assert.Equal(
            $"{new BorderDirectional(end: side1, top: doubleSide2, bottom: doubleSide2)}",
            (borderWithoutSides + borderDirectionalWithEnd).ToString());
        Assert.Equal(
            $"{new Border(top: doubleSide2, bottom: doubleSide2)}",
            (borderWithoutSides + borderDirectionalWithoutSides).ToString());

        Assert.Equal(
            $"{borderDirectionalWithStart} + {borderWithLeft}",
            (borderDirectionalWithStart + borderWithLeft).ToString());
        Assert.Equal(
            $"{borderDirectionalWithEnd} + {borderWithLeft}",
            (borderDirectionalWithEnd + borderWithLeft).ToString());
        Assert.Equal(
            $"{new Border(left: side1, top: doubleSide2, bottom: doubleSide2)}",
            (borderDirectionalWithoutSides + borderWithLeft).ToString());
        Assert.Equal(
            $"{borderDirectionalWithStart} + {borderWithRight}",
            (borderDirectionalWithStart + borderWithRight).ToString());
        Assert.Equal(
            $"{borderDirectionalWithEnd} + {borderWithRight}",
            (borderDirectionalWithEnd + borderWithRight).ToString());
        Assert.Equal(
            $"{new Border(right: side1, top: doubleSide2, bottom: doubleSide2)}",
            (borderDirectionalWithoutSides + borderWithRight).ToString());
        Assert.Equal(
            $"{new BorderDirectional(start: side1, top: doubleSide2, bottom: doubleSide2)}",
            (borderDirectionalWithStart + borderWithoutSides).ToString());
        Assert.Equal(
            $"{new BorderDirectional(end: side1, top: doubleSide2, bottom: doubleSide2)}",
            (borderDirectionalWithEnd + borderWithoutSides).ToString());
        Assert.Equal(
            $"{new Border(top: doubleSide2, bottom: doubleSide2)}",
            (borderDirectionalWithoutSides + borderWithoutSides).ToString());
    }

    [Fact(DisplayName = "BorderDirectional.scale")]
    public void BorderDirectionalScale()
    {
        var magenta3 = new BorderSide(color: new Color(0xFFFF00FF), width: 3.0);
        var magenta6 = new BorderSide(color: new Color(0xFFFF00FF), width: 6.0);
        var yellow2 = new BorderSide(color: new Color(0xFFFFFF00), width: 2.0);
        var yellowNone0 = new BorderSide(color: new Color(0xFFFFFF00), width: 0.0, style: BorderStyle.None);
        var b3 = new BorderDirectional(start: magenta3);
        var b6 = new BorderDirectional(start: magenta6);
        Assert.Equal(b6, b3.Scale(2.0));
        var bY0 = new BorderDirectional(top: yellowNone0);
        Assert.Equal(bY0, bY0.Scale(3.0));
        var bY2 = new BorderDirectional(top: yellow2);
        Assert.Equal(bY0, bY2.Scale(0.0));
    }

    [Fact(DisplayName = "BorderDirectional.lerp")]
    public void BorderDirectionalLerp()
    {
        var directionalWithTop10 = new BorderDirectional(top: new BorderSide(width: 10.0));
        var atMinus100 = new BorderDirectional(start: new BorderSide(width: 0.0), end: new BorderSide(width: 300.0));
        var at0 = new BorderDirectional(start: new BorderSide(width: 100.0), end: new BorderSide(width: 200.0));
        var at25 = new BorderDirectional(start: new BorderSide(width: 125.0), end: new BorderSide(width: 175.0));
        var at75 = new BorderDirectional(start: new BorderSide(width: 175.0), end: new BorderSide(width: 125.0));
        var at100 = new BorderDirectional(start: new BorderSide(width: 200.0), end: new BorderSide(width: 100.0));
        var at200 = new BorderDirectional(start: new BorderSide(width: 300.0), end: new BorderSide(width: 0.0));

        Assert.Null(BorderDirectional.Lerp(null, null, -1.0));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 20.0)),
            BorderDirectional.Lerp(directionalWithTop10, null, -1.0));
        Assert.Equal(new BorderDirectional(), BorderDirectional.Lerp(null, directionalWithTop10, -1.0));
        Assert.Equal(atMinus100, BorderDirectional.Lerp(at0, at100, -1.0));

        Assert.Null(BorderDirectional.Lerp(null, null, 0.0));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 10.0)),
            BorderDirectional.Lerp(directionalWithTop10, null, 0.0));
        Assert.Equal(new BorderDirectional(), BorderDirectional.Lerp(null, directionalWithTop10, 0.0));
        Assert.Equal(at0, BorderDirectional.Lerp(at0, at100, 0.0));

        Assert.Null(BorderDirectional.Lerp(null, null, 0.25));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 7.5)),
            BorderDirectional.Lerp(directionalWithTop10, null, 0.25));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 2.5)),
            BorderDirectional.Lerp(null, directionalWithTop10, 0.25));
        Assert.Equal(at25, BorderDirectional.Lerp(at0, at100, 0.25));

        Assert.Null(BorderDirectional.Lerp(null, null, 0.75));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 2.5)),
            BorderDirectional.Lerp(directionalWithTop10, null, 0.75));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 7.5)),
            BorderDirectional.Lerp(null, directionalWithTop10, 0.75));
        Assert.Equal(at75, BorderDirectional.Lerp(at0, at100, 0.75));

        Assert.Null(BorderDirectional.Lerp(null, null, 1.0));
        Assert.Equal(new BorderDirectional(), BorderDirectional.Lerp(directionalWithTop10, null, 1.0));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 10.0)),
            BorderDirectional.Lerp(null, directionalWithTop10, 1.0));
        Assert.Equal(at100, BorderDirectional.Lerp(at0, at100, 1.0));

        Assert.Null(BorderDirectional.Lerp(null, null, 2.0));
        Assert.Equal(new BorderDirectional(), BorderDirectional.Lerp(directionalWithTop10, null, 2.0));
        Assert.Equal(
            new BorderDirectional(top: new BorderSide(width: 20.0)),
            BorderDirectional.Lerp(null, directionalWithTop10, 2.0));
        Assert.Equal(at200, BorderDirectional.Lerp(at0, at100, 2.0));
    }

    [DebugOnlyFact(DisplayName = "BorderDirectional.paint")]
    public void BorderDirectionalPaint()
    {
        PaintAssert.Paints(
            (Canvas canvas) =>
                new BorderDirectional(end: new BorderSide(width: 10.0, color: new Color(0xFF00FF00))).Paint(
                canvas,
                Rect.FromLTRB(10.0, 20.0, 30.0, 40.0),
                textDirection: TextDirection.Rtl),
            PaintPattern.Paints
                .Path(
                    includes: [new Offset(15.0, 30.0)],
                    excludes: [new Offset(25.0, 30.0)],
                    color: new Color(0xFF00FF00)));
        PaintAssert.Paints(
            (Canvas canvas) =>
                new BorderDirectional(end: new BorderSide(width: 10.0, color: new Color(0xFF00FF00))).Paint(
                canvas,
                Rect.FromLTRB(10.0, 20.0, 30.0, 40.0),
                textDirection: TextDirection.Ltr),
            PaintPattern.Paints
                .Path(
                    includes: [new Offset(25.0, 30.0)],
                    excludes: [new Offset(15.0, 30.0)],
                    color: new Color(0xFF00FF00)));
        PaintAssert.PaintsAssertion(
            (Canvas canvas) =>
                new BorderDirectional(end: new BorderSide(width: 10.0, color: new Color(0xFF00FF00))).Paint(
                canvas,
                Rect.FromLTRB(10.0, 20.0, 30.0, 40.0)));
    }

    [Fact(DisplayName = "BorderDirectional hashCode")]
    public void BorderDirectionalHashCode()
    {
        var side = new BorderSide(width: 2.0);
        Assert.Equal(new BorderDirectional(top: side).GetHashCode(), new BorderDirectional(top: side).GetHashCode());
        Assert.NotEqual(
            new BorderDirectional(bottom: side).GetHashCode(),
            new BorderDirectional(top: side).GetHashCode());
    }

    [Fact(DisplayName = "BoxDecoration.border takes a BorderDirectional")]
    public void BoxDecorationBorderTakesABorderDirectional()
    {
        var decoration2 = new BoxDecoration(Border: new BorderDirectional(start: new BorderSide(width: 2.0)));
        var decoration4 = new BoxDecoration(Border: new BorderDirectional(start: new BorderSide(width: 4.0)));
        var decoration6 = new BoxDecoration(Border: new BorderDirectional(start: new BorderSide(width: 6.0)));
        BoxPainter painter = decoration2.CreateBoxPainter();
        PaintAssert.Paints(
            (Canvas canvas) => painter.Paint(
                canvas,
                new Offset(30.0, 0.0),
                new ImageConfiguration(Size: new Size(20.0, 20.0), TextDirection: TextDirection.Rtl)),
            PaintPattern.Paints.Path(includes: [new Offset(49.0, 10.0)], excludes: [new Offset(31.0, 10.0)]));
        PaintAssert.Paints(
            (Canvas canvas) => painter.Paint(
                canvas,
                new Offset(30.0, 0.0),
                new ImageConfiguration(Size: new Size(20.0, 20.0), TextDirection: TextDirection.Ltr)),
            PaintPattern.Paints.Path(includes: [new Offset(31.0, 10.0)], excludes: [new Offset(49.0, 10.0)]));
        Assert.Equal(EdgeInsetsDirectional.FromSTEB(2.0, 0.0, 0.0, 0.0), decoration2.Padding);
        Assert.Equal(decoration4, decoration2.Scale(2.0));
        Assert.Equal(decoration4, BoxDecoration.Lerp(decoration2, decoration6, 0.5));
    }

    private sealed record SillyBorder : BoxBorder
    {
        public override BorderSide Top => default;

        public override BorderSide Bottom => default;

        public override bool IsUniform => true;

        public override EdgeInsetsGeometry Dimensions => EdgeInsets.Zero;

        public override ShapeBorder Scale(double t) => this;

        public override void Paint(
            Canvas canvas,
            Rect rect,
            TextDirection? textDirection,
            BoxShape shape,
            BorderRadius? borderRadius)
        {
        }

        public override string ToString() => "SillyBorder()";
    }

    private static bool SideMatches(BorderSide x, BorderSide y)
    {
        const double limit = (double)1 / 255;
        return Math.Abs((x.Color.A - y.Color.A)) < limit
            && Math.Abs((x.Color.R - y.Color.R)) < limit
            && Math.Abs((x.Color.G - y.Color.G)) < limit
            && Math.Abs((x.Color.B - y.Color.B)) < limit
            && x.Width == y.Width
            && x.Style == y.Style
            && x.StrokeAlign == y.StrokeAlign;
    }

    private static void MatchesBorder(BoxBorder? expected, BoxBorder? actual)
    {
        Border target = Assert.IsType<Border>(expected);
        Border item = Assert.IsType<Border>(actual);
        Assert.True(
            SideMatches(item.Top, target.Top)
            && SideMatches(item.Right, target.Right)
            && SideMatches(item.Bottom, target.Bottom)
            && SideMatches(item.Left, target.Left),
            $"expected {target}, got {item}");
    }

    private static void MatchesBorderDirectional(BoxBorder? expected, BoxBorder? actual)
    {
        BorderDirectional target = Assert.IsType<BorderDirectional>(expected);
        BorderDirectional item = Assert.IsType<BorderDirectional>(actual);
        Assert.True(
            SideMatches(item.Top, target.Top)
            && SideMatches(item.Start, target.Start)
            && SideMatches(item.Bottom, target.Bottom)
            && SideMatches(item.End, target.End),
            $"expected {target}, got {item}");
    }
}
