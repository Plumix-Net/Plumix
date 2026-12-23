using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/painting/shape_border_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ShapeBorderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Border.lerp identical a,b")]
    public void BorderLerpIdenticalAB()
    {
        Assert.Null(Border.Lerp(null, null, 0.0));
        var border = new Border();
        Assert.True(ReferenceEquals(Border.Lerp(border, border, 0.5), border));
    }

    [Fact(DisplayName = "BoxBorder.lerp identical a,b")]
    public void BoxBorderLerpIdenticalAB()
    {
        Assert.Null(BoxBorder.Lerp(null, null, 0.0));
        BoxBorder border = new Border();
        Assert.True(ReferenceEquals(BoxBorder.Lerp(border, border, 0.5), border));
    }

    [Fact(DisplayName = "BorderDirectional.lep identical a,b")]
    public void BorderDirectionalLepIdenticalAB()
    {
        Assert.Null(BorderDirectional.Lerp(null, null, 0.0));
        var border = new BorderDirectional();
        Assert.True(ReferenceEquals(ShapeBorder.Lerp(border, border, 0.5), border));
    }

    [Fact(DisplayName = "OutlinedBorder.lep identical a,b")]
    public void OutlinedBorderLepIdenticalAB()
    {
        Assert.Null(OutlinedBorder.Lerp(null, null, 0.0));
        OutlinedBorder border = new RoundedRectangleBorder();
        Assert.True(ReferenceEquals(OutlinedBorder.Lerp(border, border, 0.5), border));
    }

    [Fact(DisplayName = "ShapeBorder.lep identical a,b")]
    public void ShapeBorderLepIdenticalAB()
    {
        Assert.Null(ShapeBorder.Lerp(null, null, 0.0));
        ShapeBorder border = new CircleBorder();
        Assert.True(ReferenceEquals(ShapeBorder.Lerp(border, border, 0.5), border));
    }

    [Fact(DisplayName = "ShapeBorder.lerp tries equivalent reverse interpolation")]
    public void ShapeBorderLerpTriesEquivalentReverseInterpolation()
    {
        Assert.Equal(new LerpBorder(0.75), ShapeBorder.Lerp(new LerpBorder(), new ReverseLerpToBorder(), 0.25));
        Assert.Equal(new LerpBorder(0.75), ShapeBorder.Lerp(new ReverseLerpFromBorder(), new LerpBorder(), 0.25));
    }

    [Fact(DisplayName = "OutlinedBorder.lerp tries equivalent reverse interpolation")]
    public void OutlinedBorderLerpTriesEquivalentReverseInterpolation()
    {
        Assert.Equal(new LerpBorder(0.75), OutlinedBorder.Lerp(new LerpBorder(), new ReverseLerpToBorder(), 0.25));
        Assert.Equal(new LerpBorder(0.75), OutlinedBorder.Lerp(new ReverseLerpFromBorder(), new LerpBorder(), 0.25));
    }

    [Fact(DisplayName = "Outlined shape borders interpolate symmetrically")]
    public void OutlinedShapeBordersInterpolateSymmetrically()
    {
        List<OutlinedBorder> borders =
        [
            new RoundedRectangleBorder(),
            new StadiumBorder(),
            new CircleBorder(),
            new OvalBorder(),
            new StarBorder(),
        ];

        foreach (var a in borders)
        {
            foreach (var b in borders)
            {
                Assert.Equal(ShapeBorder.Lerp(b, a, 0.75)!.GetType(), ShapeBorder.Lerp(a, b, 0.25)!.GetType());
                Assert.Equal(OutlinedBorder.Lerp(b, a, 0.75)!.GetType(), OutlinedBorder.Lerp(a, b, 0.25)!.GetType());
            }
        }
    }

    [DebugOnlyFact(DisplayName = "Compound borders")]
    public void CompoundBorders()
    {
        var b1 = Border.All(color: new Color(0xFF00FF00));
        var b2 = Border.All(color: new Color(0xFF0000FF));
        Assert.Equal(
            $"Border.all(BorderSide(color: {new Color(0xff00ff00)})) + "
                + $"Border.all(BorderSide(color: {new Color(0xff0000ff)}))",
            (b1 + b2).ToString());
        Assert.Equal(
            $"Border.all(BorderSide(color: {new Color(0xff00ff00)})) + "
                + $"Border.all(BorderSide(color: {new Color(0xff0000ff)}, width: 2.0))",
            (b1 + (b2 + b2)).ToString());
        Assert.Equal(
            $"Border.all(BorderSide(color: {new Color(0xff00ff00)})) + "
                + $"Border.all(BorderSide(color: {new Color(0xff0000ff)}, width: 2.0))",
            ((b1 + b2) + b2).ToString());
        Assert.Equal(b1 + (b2 + b2), (b1 + b2) + b2);
        Assert.Equal(
            $"Border.all(BorderSide(color: {new Color(0xff00ff00)}, width: 3.0)) + "
                + $"Border.all(BorderSide(color: {new Color(0xff0000ff)}, width: 3.0))",
            (b1 + b2).Scale(3.0).ToString());
        Assert.Equal(
            $"Border.all(BorderSide(color: {new Color(0xff00ff00)}, width: 0.0, style: none)) + "
                + $"Border.all(BorderSide(color: {new Color(0xff0000ff)}, width: 0.0, style: none))",
            (b1 + b2).Scale(0.0).ToString());
        Assert.Equal(
            $"Border.all(BorderSide(color: {new Color(0xff0000ff)})) + "
                + $"Border.all(BorderSide(color: {new Color(0xff00ff00)}))",
            ShapeBorder.Lerp(b2 + b1, b1 + b2, 0.0)!.ToString());
        Assert.Equal(
            $"Border.all(BorderSide(color: {new Color(0xff0033cc)})) + "
                + $"Border.all(BorderSide(color: {new Color(0xff00cc33)}))",
            ShapeBorder.Lerp(b2 + b1, b1 + b2, 0.20)!.ToString());
        Assert.Equal(
            $"Border.all(BorderSide(color: {new Color(0xff0055aa)})) + "
                + $"Border.all(BorderSide(color: {new Color(0xff00aa55)}))",
            ShapeBorder.Lerp(b2 + b1, b1 + b2, (double)1 / 3)!.ToString());
        Assert.Equal(
            $"Border.all(BorderSide(color: {new Color(0xff00ff00)})) + "
                + $"Border.all(BorderSide(color: {new Color(0xff0000ff)}))",
            ShapeBorder.Lerp(b2 + b1, b1 + b2, 1.0)!.ToString());
        Assert.Equal(EdgeInsets.All(2.0), (b1 + b2).Dimensions);
        var rect = Rect.FromLTRB(11.0, 15.0, 299.0, 175.0);
        PaintAssert.Paints(
            (Canvas canvas) => (b1 + b2).Paint(canvas, rect),
            PaintPattern.Paints
                .Rect(rect: rect.Deflate(0.5), color: b2.Top.Color)
                .Rect(rect: rect.Deflate(1.5), color: b1.Top.Color));
        Assert.Equal(EdgeInsets.All(3.0), (b1 + b2 + b1).Dimensions);
        PaintAssert.Paints(
            (Canvas canvas) => (b1 + b2 + b1).Paint(canvas, rect),
            PaintPattern.Paints
                .Rect(rect: rect.Deflate(0.5), color: b1.Top.Color)
                .Rect(rect: rect.Deflate(1.5), color: b2.Top.Color)
                .Rect(rect: rect.Deflate(2.5), color: b1.Top.Color));
    }

    [DebugOnlyFact(DisplayName = "Compound borders")]
    public void CompoundBorders2()
    {
        var side1 = new BorderSide(color: new Color(0xFF00FF00));
        var side2 = new BorderSide(color: new Color(0xFF0000FF));
        var b1 = new BorderDirectional(top: side1, start: side1, end: side1, bottom: side1);
        var b2 = new BorderDirectional(top: side2, start: side2, end: side2, bottom: side2);
        Assert.Equal(
            $"BorderDirectional(top: BorderSide(color: {new Color(0xff00ff00)}), start: BorderSide(color: "
                + $"{new Color(0xff00ff00)}), end: BorderSide(color: {new Color(0xff00ff00)}), bottom: "
                + $"BorderSide(color: {new Color(0xff00ff00)})) + "
                + $"BorderDirectional(top: BorderSide(color: {new Color(0xff0000ff)}), start: BorderSide(color: "
                + $"{new Color(0xff0000ff)}), end: BorderSide(color: {new Color(0xff0000ff)}), bottom: "
                + $"BorderSide(color: {new Color(0xff0000ff)}))",
            (b1 + b2).ToString());
        Assert.Equal(
            $"BorderDirectional(top: BorderSide(color: {new Color(0xff00ff00)}), start: BorderSide(color: "
                + $"{new Color(0xff00ff00)}), end: BorderSide(color: {new Color(0xff00ff00)}), bottom: "
                + $"BorderSide(color: {new Color(0xff00ff00)})) + "
                + $"BorderDirectional(top: BorderSide(color: {new Color(0xff0000ff)}, width: 2.0), start: "
                + $"BorderSide(color: {new Color(0xff0000ff)}, width: 2.0), end: BorderSide(color: "
                + $"{new Color(0xff0000ff)}, width: 2.0), bottom: BorderSide(color: {new Color(0xff0000ff)}, width: "
                + $"2.0))",
            (b1 + (b2 + b2)).ToString());
        Assert.Equal(
            $"BorderDirectional(top: BorderSide(color: {new Color(0xff00ff00)}), start: BorderSide(color: "
                + $"{new Color(0xff00ff00)}), end: BorderSide(color: {new Color(0xff00ff00)}), bottom: "
                + $"BorderSide(color: {new Color(0xff00ff00)})) + "
                + $"BorderDirectional(top: BorderSide(color: {new Color(0xff0000ff)}, width: 2.0), start: "
                + $"BorderSide(color: {new Color(0xff0000ff)}, width: 2.0), end: BorderSide(color: "
                + $"{new Color(0xff0000ff)}, width: 2.0), bottom: BorderSide(color: {new Color(0xff0000ff)}, width: "
                + $"2.0))",
            ((b1 + b2) + b2).ToString());
        Assert.Equal(b1 + (b2 + b2), (b1 + b2) + b2);
        Assert.Equal(
            $"BorderDirectional(top: BorderSide(color: {new Color(0xff00ff00)}, width: 3.0), start: "
                + $"BorderSide(color: {new Color(0xff00ff00)}, width: 3.0), end: BorderSide(color: "
                + $"{new Color(0xff00ff00)}, width: 3.0), bottom: BorderSide(color: {new Color(0xff00ff00)}, width: "
                + $"3.0)) + "
                + $"BorderDirectional(top: BorderSide(color: {new Color(0xff0000ff)}, width: 3.0), start: "
                + $"BorderSide(color: {new Color(0xff0000ff)}, width: 3.0), end: BorderSide(color: "
                + $"{new Color(0xff0000ff)}, width: 3.0), bottom: BorderSide(color: {new Color(0xff0000ff)}, width: "
                + $"3.0))",
            (b1 + b2).Scale(3.0).ToString());
        Assert.Equal(
            $"BorderDirectional(top: BorderSide(color: {new Color(0xff00ff00)}, width: 0.0, style: none), start: "
                + $"BorderSide(color: {new Color(0xff00ff00)}, width: 0.0, style: none), end: BorderSide(color: "
                + $"{new Color(0xff00ff00)}, width: 0.0, style: none), bottom: BorderSide(color: "
                + $"{new Color(0xff00ff00)}, width: 0.0, style: none)) + "
                + $"BorderDirectional(top: BorderSide(color: {new Color(0xff0000ff)}, width: 0.0, style: none), "
                + $"start: BorderSide(color: {new Color(0xff0000ff)}, width: 0.0, style: none), end: "
                + $"BorderSide(color: {new Color(0xff0000ff)}, width: 0.0, style: none), bottom: BorderSide(color: "
                + $"{new Color(0xff0000ff)}, width: 0.0, style: none))",
            (b1 + b2).Scale(0.0).ToString());
        Assert.Equal(
            $"BorderDirectional(top: BorderSide(color: {new Color(0xff0000ff)}), start: BorderSide(color: "
                + $"{new Color(0xff0000ff)}), end: BorderSide(color: {new Color(0xff0000ff)}), bottom: "
                + $"BorderSide(color: {new Color(0xff0000ff)})) + "
                + $"BorderDirectional(top: BorderSide(color: {new Color(0xff00ff00)}), start: BorderSide(color: "
                + $"{new Color(0xff00ff00)}), end: BorderSide(color: {new Color(0xff00ff00)}), bottom: "
                + $"BorderSide(color: {new Color(0xff00ff00)}))",
            ShapeBorder.Lerp(b2 + b1, b1 + b2, 0.0)!.ToString());
        Assert.Equal(
            $"BorderDirectional(top: BorderSide(color: {new Color(0xff0033cc)}), start: BorderSide(color: "
                + $"{new Color(0xff0033cc)}), end: BorderSide(color: {new Color(0xff0033cc)}), bottom: "
                + $"BorderSide(color: {new Color(0xff0033cc)})) + "
                + $"BorderDirectional(top: BorderSide(color: {new Color(0xff00cc33)}), start: BorderSide(color: "
                + $"{new Color(0xff00cc33)}), end: BorderSide(color: {new Color(0xff00cc33)}), bottom: "
                + $"BorderSide(color: {new Color(0xff00cc33)}))",
            ShapeBorder.Lerp(b2 + b1, b1 + b2, 0.20)!.ToString());
        Assert.Equal(
            $"BorderDirectional(top: BorderSide(color: {new Color(0xff0055aa)}), start: BorderSide(color: "
                + $"{new Color(0xff0055aa)}), end: BorderSide(color: {new Color(0xff0055aa)}), bottom: "
                + $"BorderSide(color: {new Color(0xff0055aa)})) + "
                + $"BorderDirectional(top: BorderSide(color: {new Color(0xff00aa55)}), start: BorderSide(color: "
                + $"{new Color(0xff00aa55)}), end: BorderSide(color: {new Color(0xff00aa55)}), bottom: "
                + $"BorderSide(color: {new Color(0xff00aa55)}))",
            ShapeBorder.Lerp(b2 + b1, b1 + b2, (double)1 / 3)!.ToString());
        Assert.Equal(
            $"BorderDirectional(top: BorderSide(color: {new Color(0xff00ff00)}), start: BorderSide(color: "
                + $"{new Color(0xff00ff00)}), end: BorderSide(color: {new Color(0xff00ff00)}), bottom: "
                + $"BorderSide(color: {new Color(0xff00ff00)})) + "
                + $"BorderDirectional(top: BorderSide(color: {new Color(0xff0000ff)}), start: BorderSide(color: "
                + $"{new Color(0xff0000ff)}), end: BorderSide(color: {new Color(0xff0000ff)}), bottom: "
                + $"BorderSide(color: {new Color(0xff0000ff)}))",
            ShapeBorder.Lerp(b2 + b1, b1 + b2, 1.0)!.ToString());
        Assert.Equal(EdgeInsetsDirectional.FromSTEB(2.0, 2.0, 2.0, 2.0), (b1 + b2).Dimensions);
        var rect = Rect.FromLTRB(11.0, 15.0, 299.0, 175.0);
        PaintAssert.Paints(
            (Canvas canvas) => (b1 + b2).Paint(canvas, rect, textDirection: TextDirection.Rtl),
            PaintPattern.Paints
                .Rect(rect: rect.Deflate(0.5), color: b2.Top.Color)
                .Rect(rect: rect.Deflate(1.5), color: b1.Top.Color));
        Assert.Equal(EdgeInsetsDirectional.FromSTEB(3.0, 3.0, 3.0, 3.0), (b1 + b2 + b1).Dimensions);
        PaintAssert.Paints(
            (Canvas canvas) => (b1 + b2 + b1).Paint(canvas, rect, textDirection: TextDirection.Rtl),
            PaintPattern.Paints
                .Rect(rect: rect.Deflate(0.5), color: b1.Top.Color)
                .Rect(rect: rect.Deflate(1.5), color: b2.Top.Color)
                .Rect(rect: rect.Deflate(2.5), color: b1.Top.Color));
    }

    private record LerpBorder : OutlinedBorder
    {
        public double? T { get; }

        public LerpBorder(double? t = null, BorderSide? side = null) : base(side: side ?? BorderSide.None)
        {
            T = t;
        }

        public override LerpBorder CopyWith(BorderSide? side = null) => new LerpBorder(T, side ?? this.Side);

        public override Path GetInnerPath(Rect rect, TextDirection? textDirection = null) => DartMatchers.Also(
            new Path(),
            it =>
            {
                it.AddRect(rect);
            });

        public override Path GetOuterPath(Rect rect, TextDirection? textDirection = null) => DartMatchers.Also(
            new Path(),
            it =>
            {
                it.AddRect(rect);
            });

        public override void Paint(Canvas canvas, Rect rect, TextDirection? textDirection = null)
        {
        }

        public override ShapeBorder Scale(double t) => new LerpBorder(t, Side.Scale(t));

        public override string ToString() => $"_LerpBorder(t: {T})";
    }

    private sealed record ReverseLerpToBorder : LerpBorder
    {
        public ReverseLerpToBorder()
        {
        }

        public override ShapeBorder? LerpTo(ShapeBorder? b, double t)
        {
            return b is LerpBorder ? new LerpBorder(t) : base.LerpTo(b, t);
        }
    }

    private sealed record ReverseLerpFromBorder : LerpBorder
    {
        public ReverseLerpFromBorder()
        {
        }

        public override ShapeBorder? LerpFrom(ShapeBorder? a, double t)
        {
            return a is LerpBorder ? new LerpBorder(t) : base.LerpFrom(a, t);
        }
    }
}
