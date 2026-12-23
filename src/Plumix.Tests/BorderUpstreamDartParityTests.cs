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

// Dart parity source: flutter/packages/flutter/test/painting/border_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BorderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Border.symmetric constructor")]
    public void BorderSymmetricConstructor()
    {
        var side1 = new BorderSide(color: new Color(0xFFFFFFFF));
        var side2 = new BorderSide();
        var border = Border.Symmetric(vertical: side1, horizontal: side2);
        Assert.Equal(side1, border.Left);
        Assert.Equal(side2, border.Top);
        Assert.Equal(side1, border.Right);
        Assert.Equal(side2, border.Bottom);
    }

    [DebugOnlyFact(DisplayName = "Border.merge")]
    public void BorderMerge()
    {
        var magenta3 = new BorderSide(color: new Color(0xFFFF00FF), width: 3.0);
        var magenta6 = new BorderSide(color: new Color(0xFFFF00FF), width: 6.0);
        var yellow2 = new BorderSide(color: new Color(0xFFFFFF00), width: 2.0);
        var yellowNone0 = new BorderSide(color: new Color(0xFFFFFF00), width: 0.0, style: BorderStyle.None);
        Assert.Equal(
            new Border(top: yellow2, right: magenta3),
            Border.Merge(new Border(top: yellow2), new Border(right: magenta3)));
        Assert.Equal(
            new Border(bottom: magenta6),
            Border.Merge(new Border(bottom: magenta3), new Border(bottom: magenta3)));
        Assert.Equal(
            new Border(left: magenta3, right: yellow2),
            Border.Merge(new Border(left: magenta3, right: yellowNone0), new Border(right: yellow2)));
        Assert.Equal(new Border(), Border.Merge(new Border(), new Border()));
        Assert.ThrowsAny<AssertionError>(() => Border.Merge(new Border(left: magenta3), new Border(left: yellow2)));
    }

    [Fact(DisplayName = "Border.add")]
    public void BorderAdd()
    {
        var magenta3 = new BorderSide(color: new Color(0xFFFF00FF), width: 3.0);
        var magenta6 = new BorderSide(color: new Color(0xFFFF00FF), width: 6.0);
        var yellow2 = new BorderSide(color: new Color(0xFFFFFF00), width: 2.0);
        var yellowNone0 = new BorderSide(color: new Color(0xFFFFFF00), width: 0.0, style: BorderStyle.None);
        Assert.Equal(
            new Border(top: yellow2, right: magenta3),
            new Border(top: yellow2) + new Border(right: magenta3));
        Assert.Equal(new Border(bottom: magenta6), new Border(bottom: magenta3) + new Border(bottom: magenta3));
        Assert.Equal(
            new Border(left: magenta3, right: yellow2),
            new Border(left: magenta3, right: yellowNone0) + new Border(right: yellow2));
        Assert.Equal(new Border(), new Border() + new Border());
        Assert.False((new Border(left: magenta3) + new Border(left: yellow2)) is Border);
        var b3 = new Border(top: magenta3);
        var b6 = new Border(top: magenta6);
        Assert.Equal(b6, b3 + b3);
        var b0 = new Border(top: yellowNone0);
        var bZ = new Border();
        Assert.Equal(bZ, b0 + b0);
        Assert.Equal(bZ, bZ + bZ);
        Assert.Equal(bZ, b0 + bZ);
        Assert.Equal(bZ, bZ + b0);
    }

    [DebugOnlyFact(DisplayName = "Border - throws correct exception with strokeAlign")]
    public void BorderThrowsCorrectExceptionWithStrokeAlign()
    {
        FlutterError error = null!;
        try
        {
            var canvas = new Canvas(new PictureRecorder());
            // Border.all supports all StrokeAlign values.
            // Border() supports [BorderSide.strokeAlignInside] only.
            new Border(
                left: new BorderSide(strokeAlign: BorderSide.StrokeAlignCenter, color: new Color(0xff000001)),
                right: new BorderSide(strokeAlign: BorderSide.StrokeAlignOutside, color: new Color(0xff000002))).Paint(
                canvas,
                Rect.FromLTWH(10.0, 20.0, 30.0, 40.0));
        }
        catch (FlutterError e)
        {
            error = e;
        }
        Assert.NotNull(error);
        Assert.Equal(1, error.Diagnostics.Count);
        Assert.Equal(
            "A Border can only draw strokeAlign different than\n"
                + "BorderSide.strokeAlignInside on borders with uniform colors.\n",
            error.Diagnostics[0].ToStringDeep());
    }

    [Fact(DisplayName = "Compound borders with differing preferPaintInteriors")]
    public void CompoundBordersWithDifferingPreferPaintInteriors()
    {
        Assert.True(new ShapeWithInterior().PreferPaintInterior);
        Assert.False(new ShapeWithoutInterior().PreferPaintInterior);
        Assert.True((new ShapeWithInterior() + new ShapeWithInterior()).PreferPaintInterior);
        Assert.False((new ShapeWithInterior() + new ShapeWithoutInterior()).PreferPaintInterior);
        Assert.False((new ShapeWithoutInterior() + new ShapeWithInterior()).PreferPaintInterior);
        Assert.False((new ShapeWithoutInterior() + new ShapeWithoutInterior()).PreferPaintInterior);
    }

    [Fact(DisplayName = "BoxBorder factories")]
    public void BoxBorderFactories()
    {
        var side1 = new BorderSide();
        var side2 = new BorderSide(width: 2.0);
        var side3 = new BorderSide(width: 3.0);
        var side4 = new BorderSide(width: 4.0);
        Assert.Equal(
            new Border(left: side1, top: side2, right: side3, bottom: side4),
            BoxBorder.FromLTRB(left: side1, top: side2, right: side3, bottom: side4));
        Assert.Equal(Border.All(width: 4.0), BoxBorder.All(width: 4.0));
        Assert.Equal(Border.FromBorderSide(side3), BoxBorder.FromBorderSide(side3));
        Assert.Equal(
            Border.Symmetric(horizontal: side2, vertical: side3),
            BoxBorder.Symmetric(horizontal: side2, vertical: side3));
        Assert.Equal(
            new BorderDirectional(start: side1, top: side2, end: side3, bottom: side4),
            BoxBorder.FromSTEB(start: side1, top: side2, end: side3, bottom: side4));
    }

    private sealed record ShapeWithInterior : ShapeBorder
    {
        public override bool PreferPaintInterior => true;

        public override ShapeBorder Scale(double t)
        {
            return this;
        }

        public override EdgeInsetsGeometry Dimensions => EdgeInsets.Zero;

        public override Path GetInnerPath(Rect rect, TextDirection? textDirection = null)
        {
            return new Path();
        }

        public override Path GetOuterPath(Rect rect, TextDirection? textDirection = null)
        {
            return new Path();
        }

        public override void PaintInterior(Canvas canvas, Rect rect, Paint paint, TextDirection? textDirection = null)
        {
        }

        public override void Paint(Canvas canvas, Rect rect, TextDirection? textDirection = null)
        {
        }
    }

    private sealed record ShapeWithoutInterior : ShapeBorder
    {
        public override bool PreferPaintInterior => false;

        public override ShapeBorder Scale(double t)
        {
            return this;
        }

        public override EdgeInsetsGeometry Dimensions => EdgeInsets.Zero;

        public override Path GetInnerPath(Rect rect, TextDirection? textDirection = null)
        {
            return new Path();
        }

        public override Path GetOuterPath(Rect rect, TextDirection? textDirection = null)
        {
            return new Path();
        }

        public override void PaintInterior(Canvas canvas, Rect rect, Paint paint, TextDirection? textDirection = null)
        {
        }

        public override void Paint(Canvas canvas, Rect rect, TextDirection? textDirection = null)
        {
        }
    }
}
