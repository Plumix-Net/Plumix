// Dart parity sources:
// material_ui/lib/src/material_shape_border.dart
// material_ui/lib/src/material_shapes.dart
// Ports material_shape_border_test.dart and material_shapes_test.dart of material_ui/test.

using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MaterialShapeBorderDartParityTests
{
    private static readonly RoundedPolygon UnitSquare = RoundedPolygon.Rectangle(
        width: 1,
        height: 1,
        center: new Offset(0.5, 0.5));

    private static readonly MaterialShapeBorder Circle = new(MaterialShapes.Circle);
    private static readonly MaterialShapeBorder Square = new(MaterialShapes.Square);
    private static readonly MaterialShapeBorder Triangle = new(MaterialShapes.Triangle);

    private static readonly Dictionary<string, RoundedPolygon> NamedShapes = new()
    {
        ["circle"] = MaterialShapes.Circle,
        ["square"] = MaterialShapes.Square,
        ["slanted"] = MaterialShapes.Slanted,
        ["arch"] = MaterialShapes.Arch,
        ["semiCircle"] = MaterialShapes.SemiCircle,
        ["oval"] = MaterialShapes.Oval,
        ["pill"] = MaterialShapes.Pill,
        ["triangle"] = MaterialShapes.Triangle,
        ["arrow"] = MaterialShapes.Arrow,
        ["fan"] = MaterialShapes.Fan,
        ["diamond"] = MaterialShapes.Diamond,
        ["clamShell"] = MaterialShapes.ClamShell,
        ["pentagon"] = MaterialShapes.Pentagon,
        ["gem"] = MaterialShapes.Gem,
        ["sunny"] = MaterialShapes.Sunny,
        ["verySunny"] = MaterialShapes.VerySunny,
        ["cookie4Sided"] = MaterialShapes.Cookie4Sided,
        ["cookie6Sided"] = MaterialShapes.Cookie6Sided,
        ["cookie7Sided"] = MaterialShapes.Cookie7Sided,
        ["cookie9Sided"] = MaterialShapes.Cookie9Sided,
        ["cookie12Sided"] = MaterialShapes.Cookie12Sided,
        ["clover4Leaf"] = MaterialShapes.Clover4Leaf,
        ["clover8Leaf"] = MaterialShapes.Clover8Leaf,
        ["burst"] = MaterialShapes.Burst,
        ["softBurst"] = MaterialShapes.SoftBurst,
        ["boom"] = MaterialShapes.Boom,
        ["softBoom"] = MaterialShapes.SoftBoom,
        ["flower"] = MaterialShapes.Flower,
        ["puffy"] = MaterialShapes.Puffy,
        ["puffyDiamond"] = MaterialShapes.PuffyDiamond,
        ["ghostish"] = MaterialShapes.Ghostish,
        ["pixelCircle"] = MaterialShapes.PixelCircle,
        ["pixelTriangle"] = MaterialShapes.PixelTriangle,
        ["bun"] = MaterialShapes.Bun,
        ["heart"] = MaterialShapes.Heart,
    };

    // Dart's `BorderSide(width: ...)`, which is black.
    private static BorderSide SideOf(
        double width,
        BorderStyle style = BorderStyle.Solid,
        double strokeAlign = BorderSide.StrokeAlignInside) =>
        new(new Color(0xFF000000), width, style, strokeAlign);

    private static OutlinedBorder Outlined(ShapeBorder? border) => Assert.IsAssignableFrom<OutlinedBorder>(border);

    [Fact]
    public void MaterialShapes_AllListsEveryShapeInOrder()
    {
        Assert.Equal(NamedShapes.Values, MaterialShapes.All);
        Assert.Same(MaterialShapes.Circle, MaterialShapes.Circle);
        Assert.Throws<NotSupportedException>(((IList<RoundedPolygon>)MaterialShapes.All).Clear);
    }

    // Upstream compares golden images; here the reference is the curve count and the measured outline length the Dart
    // source of material_ui 1.11.1 gives for each shape.
    [Theory]
    [InlineData("circle", 11, 3.1362855573587263)]
    [InlineData("square", 9, 3.467720226997167)]
    [InlineData("slanted", 17, 3.3792593344475415)]
    [InlineData("arch", 8, 3.4333864714444626)]
    [InlineData("semiCircle", 8, 2.71136069786538)]
    [InlineData("oval", 9, 3.0049033817646746)]
    [InlineData("pill", 13, 3.0812256416663657)]
    [InlineData("triangle", 7, 2.8293598409058256)]
    [InlineData("arrow", 10, 2.654456029796951)]
    [InlineData("fan", 11, 3.4361395561287593)]
    [InlineData("diamond", 13, 2.682386454987318)]
    [InlineData("clamShell", 13, 2.7465254236687704)]
    [InlineData("pentagon", 11, 2.972747070760937)]
    [InlineData("gem", 16, 3.0744748629706136)]
    [InlineData("sunny", 33, 3.1317273113800295)]
    [InlineData("verySunny", 33, 3.2943908335433125)]
    [InlineData("cookie4Sided", 17, 3.1320930270671927)]
    [InlineData("cookie6Sided", 19, 2.921864164867247)]
    [InlineData("cookie7Sided", 15, 2.969171989874476)]
    [InlineData("cookie9Sided", 19, 3.0477012483972166)]
    [InlineData("cookie12Sided", 25, 3.1565615426777436)]
    [InlineData("clover4Leaf", 16, 3.3908349843807666)]
    [InlineData("clover8Leaf", 24, 3.0690958949977634)]
    [InlineData("burst", 49, 4.358897365893741)]
    [InlineData("softBurst", 41, 3.5638964890698364)]
    [InlineData("boom", 61, 8.727652547193001)]
    [InlineData("softBoom", 192, 9.375709628709584)]
    [InlineData("flower", 56, 3.847288533735651)]
    [InlineData("puffy", 58, 3.5060713844376585)]
    [InlineData("puffyDiamond", 29, 3.263893802533542)]
    [InlineData("ghostish", 11, 3.241881481924051)]
    [InlineData("pixelCircle", 30, 4.0)]
    [InlineData("pixelTriangle", 25, 3.548030657558832)]
    [InlineData("bun", 22, 3.826660721377145)]
    [InlineData("heart", 12, 3.000849413672655)]
    public void MaterialShapes_MatchTheDartShapes(string name, int cubicCount, double outlineLength)
    {
        RoundedPolygon shape = NamedShapes[name];

        Assert.Equal(cubicCount, shape.Cubics.Count);
        Assert.Equal(outlineLength, shape.Cubics.Sum(LengthMeasurer.Instance.MeasureCubic), tolerance: 1e-9);
    }

    [Fact]
    public void MaterialShapes_AMorphBetweenAnyTwoShapesKeepsEveryCurve()
    {
        // A morph that loses a curve of one of its shapes has a jump in its outline where that curve used to be. Some
        // pairs used to hit this when the point at which one shape got cut to line it up with the other fell, up to
        // rounding, on the boundary between two of its curves.
        foreach ((string startName, RoundedPolygon start) in NamedShapes)
        {
            foreach ((string endName, RoundedPolygon end) in NamedShapes)
            {
                var morph = new Morph(start, end);

                foreach (double progress in new[] { 0.0, 0.5, 1.0 })
                {
                    IReadOnlyList<CubicBezier> cubics = morph.ToCubics(progress);

                    for (int i = 0; i < cubics.Count; i++)
                    {
                        CubicBezier previous = cubics[(i + cubics.Count - 1) % cubics.Count];
                        Assert.True(
                            (cubics[i].Anchor0 - previous.Anchor1).Distance < 1e-4,
                            $"The morph from {startName} to {endName} jumps between curves {i - 1} and {i} at progress "
                            + $"{progress}.");
                    }
                }
            }
        }
    }

    [Fact]
    public void Equality_ComparesLerpResultsByValue()
    {
        ShapeBorder? first = Circle.LerpTo(Square, 0.5);
        ShapeBorder? second = Circle.LerpTo(Square, 0.5);
        ShapeBorder? reverse = Square.LerpFrom(Circle, 0.5);

        Assert.NotNull(first);
        Assert.NotSame(first, second);
        Assert.Equal(first, second);
        Assert.Equal(first, reverse);
        Assert.Equal(first.GetHashCode(), second!.GetHashCode());
        Assert.Equal(first.GetHashCode(), reverse!.GetHashCode());
    }

    [Fact]
    public void Equality_DistinguishesLerpProgress()
    {
        Assert.NotEqual(Circle.LerpTo(Square, 0.25), Circle.LerpTo(Square, 0.75));
    }

    [Fact]
    public void Equality_ComparesLerpedSideAndSquash()
    {
        var thickEnd = new MaterialShapeBorder(MaterialShapes.Square, SideOf(4), squash: 1);

        Assert.NotEqual(Circle.LerpTo(Square, 0.5), Circle.LerpTo(thickEnd, 0.5));
    }

    [Fact]
    public void Equality_ComparesShapesByValue()
    {
        var border = new MaterialShapeBorder(RoundedPolygon.FromFeatures(MaterialShapes.Circle.Features));
        var other = new MaterialShapeBorder(RoundedPolygon.FromFeatures([.. MaterialShapes.Circle.Features]));
        Assert.Equal(border, other);
        Assert.Equal(border.GetHashCode(), other.GetHashCode());

        border = new MaterialShapeBorder(RoundedPolygon.Circle());
        other = new MaterialShapeBorder(RoundedPolygon.Circle());
        Assert.Equal(border, other);
        Assert.Equal(border.GetHashCode(), other.GetHashCode());
    }

    [Fact]
    public void CopyWith_Equality()
    {
        var border = new MaterialShapeBorder(MaterialShapes.Circle, SideOf(2), squash: 0.5);

        Assert.Equal(border, border.CopyWith());
        Assert.Equal(border.GetHashCode(), border.CopyWith().GetHashCode());

        Assert.NotEqual(border, border.CopyWith(shape: MaterialShapes.Square));
        Assert.NotEqual(border, border.CopyWith(side: SideOf(3)));
        Assert.NotEqual(border, border.CopyWith(squash: 1));

        // Through the base class the shape and the squash are kept too.
        Assert.Equal(border.CopyWith(side: SideOf(3)), Outlined(border).CopyWith(SideOf(3)));
    }

    [Fact]
    public void Defaults()
    {
        var border = new MaterialShapeBorder(UnitSquare);

        Assert.Same(UnitSquare, border.Shape);
        Assert.Equal(BorderSide.None, border.Side);
        Assert.Equal(0, border.Squash);
    }

    [Fact]
    public void AssertsThatSquashIsBetweenZeroAndOne()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new MaterialShapeBorder(UnitSquare, squash: -0.1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new MaterialShapeBorder(UnitSquare, squash: 1.1));
    }

    [DebugOnlyFact]
    public void ToString_DescribesTheBorder()
    {
        Assert.Equal(
            $"MaterialShapeBorder(shape: {UnitSquare}, side: BorderSide(width: 0.0, style: none), squash: 0.5)",
            new MaterialShapeBorder(UnitSquare, squash: 0.5).ToString());
    }

    [Fact]
    public void GetOuterPathAndGetInnerPath_InsetTheShapeByTheSide()
    {
        Rect rect = Rect.FromLTWH(0, 0, 200, 100);

        var border = new MaterialShapeBorder(UnitSquare, squash: 1);
        Assert.Equal(rect, border.GetOuterPath(rect).GetBounds());
        Assert.Equal(rect, border.GetInnerPath(rect).GetBounds());

        // The default stroke alignment is inside, so the whole stroke width lies within the outer path and nothing lies
        // outside it.
        var inside = new MaterialShapeBorder(UnitSquare, SideOf(10), squash: 1);
        Assert.Equal(rect, inside.GetOuterPath(rect).GetBounds());
        Assert.Equal(Rect.FromLTWH(10, 10, 180, 80), inside.GetInnerPath(rect).GetBounds());

        var outside = new MaterialShapeBorder(
            UnitSquare,
            SideOf(10, strokeAlign: BorderSide.StrokeAlignOutside),
            squash: 1);
        Assert.Equal(Rect.FromLTWH(-10, -10, 220, 120), outside.GetOuterPath(rect).GetBounds());
        Assert.Equal(rect, outside.GetInnerPath(rect).GetBounds());
    }

    [Fact]
    public void GetInnerPath_ReturnsAnEmptyPathWhenTheSideSwallowsTheRect()
    {
        // The stroke inset (10.0) is larger than half of the rect's size (16.0 / 2), so deflating the rect by it
        // produces negative dimensions.
        var border = new MaterialShapeBorder(UnitSquare, SideOf(10));

        Path path = border.GetInnerPath(Rect.FromLTWH(0, 0, 16, 16));
        Assert.Equal(default, path.GetBounds());
        Assert.Empty(path.ComputeMetrics());
    }

    [Fact]
    public void Squash_TakesOnTheAspectRatioOfAWideRect()
    {
        Rect rect = Rect.FromLTWH(0, 0, 200, 100);

        // Zero squash draws a centered square the size of the shortest side.
        Assert.Equal(Rect.FromLTWH(50, 0, 100, 100), OuterBounds(0, rect));
        Assert.Equal(Rect.FromLTWH(25, 0, 150, 100), OuterBounds(0.5, rect));
        Assert.Equal(rect, OuterBounds(1, rect));
    }

    [Fact]
    public void Squash_TakesOnTheAspectRatioOfATallRect()
    {
        Rect rect = Rect.FromLTWH(0, 0, 100, 200);

        Assert.Equal(Rect.FromLTWH(0, 50, 100, 100), OuterBounds(0, rect));
        Assert.Equal(Rect.FromLTWH(0, 25, 100, 150), OuterBounds(0.5, rect));
        Assert.Equal(rect, OuterBounds(1, rect));
    }

    [Fact]
    public void Squash_HasNoEffectOnASquareRect()
    {
        Rect rect = Rect.FromLTWH(10, 20, 100, 100);

        Assert.Equal(rect, OuterBounds(0, rect));
        Assert.Equal(rect, OuterBounds(1, rect));
    }

    private static Rect OuterBounds(double squash, Rect rect) =>
        new MaterialShapeBorder(UnitSquare, squash: squash).GetOuterPath(rect).GetBounds();

    [Fact]
    public void Paint_StrokesTheShapeWithTheSide()
    {
        var border = new MaterialShapeBorder(
            UnitSquare,
            new BorderSide(new Color(0xFF00FF00), width: 4),
            squash: 1);
        var context = new TestRecordingPaintingContext();

        border.Paint(context.Canvas, Rect.FromLTWH(0, 0, 100, 100));

        PaintAssert.Paints(context.Calls, PaintPattern.Paints.Path(
            color: new Color(0xFF00FF00),
            strokeWidth: 4,
            style: PaintingStyle.Stroke,
            // The stroke is centered on the painted path, which the inside stroke alignment pulls half a stroke width
            // in from the rect.
            includes: [new Offset(3, 50), new Offset(97, 50)],
            excludes: [new Offset(1, 50), new Offset(99, 50)]));
    }

    [Fact]
    public void Paint_DrawsNothingWithoutASolidSide()
    {
        var context = new TestRecordingPaintingContext();

        new MaterialShapeBorder(UnitSquare).Paint(context.Canvas, Rect.FromLTWH(0, 0, 100, 100));
        new MaterialShapeBorder(UnitSquare, SideOf(4, style: BorderStyle.None))
            .Paint(context.Canvas, Rect.FromLTWH(0, 0, 100, 100));

        Assert.Empty(context.Calls);
    }

    [Fact]
    public void Scale_ScalesTheSideAndLeavesTheShapeAlone()
    {
        var border = new MaterialShapeBorder(UnitSquare, SideOf(2), squash: 0.5);
        MaterialShapeBorder scaled = Assert.IsType<MaterialShapeBorder>(border.Scale(2));

        Assert.Same(UnitSquare, scaled.Shape);
        Assert.Equal(SideOf(4), scaled.Side);
        // Squash is a ratio, so scaling it would take it out of range.
        Assert.Equal(0.5, scaled.Squash);
    }

    [Fact]
    public void Lerp_DifferentShapesDoesNotReturnAMaterialShapeBorder()
    {
        // The shape in between is not a RoundedPolygon, so it can't be represented by a MaterialShapeBorder.
        Assert.IsNotType<MaterialShapeBorder>(Outlined(Circle.LerpTo(Square, 0.5)));
        Assert.IsNotType<MaterialShapeBorder>(Outlined(Square.LerpFrom(Circle, 0.5)));
    }

    [DebugOnlyFact]
    public void Lerp_ResultToString()
    {
        var start = new MaterialShapeBorder(UnitSquare);
        var end = new MaterialShapeBorder(MaterialShapes.Circle, squash: 1);

        Assert.Equal(
            "MaterialShapeBorder(side: BorderSide(width: 0.0, style: none), squash: 0.25, "
            + $"25.0% of the way from {UnitSquare} to {MaterialShapes.Circle})",
            start.LerpTo(end, 0.25)!.ToString());
    }

    [Fact]
    public void ToString_StaysShortForShapesWithManyCurves()
    {
        // The description ends up in the diagnostics of Material and ShapeDecoration, so it must not list every curve
        // of the shape.
        var start = new MaterialShapeBorder(MaterialShapes.SoftBoom);
        var end = new MaterialShapeBorder(MaterialShapes.Boom);

        Assert.True(MaterialShapes.SoftBoom.Cubics.Count > 100);
        Assert.True(start.ToString().Length < 200);
        Assert.True(start.LerpTo(end, 0.5)!.ToString()!.Length < 300);
    }

    [Fact]
    public void Scale_KeepsTheMorphOfALerpedBorder()
    {
        var end = new MaterialShapeBorder(MaterialShapes.Square, SideOf(2));

        OutlinedBorder lerped = Outlined(Circle.LerpTo(end, 0.5));
        OutlinedBorder scaled = Outlined(lerped.Scale(2));

        Assert.IsNotType<MaterialShapeBorder>(scaled);
        Assert.Equal(lerped.Side.Scale(2), scaled.Side);
        // The morph survives the scale, so restoring the side restores the border.
        Assert.Equal(lerped, scaled.CopyWith(lerped.Side));
    }

    [Fact]
    public void CopyWith_KeepsTheMorphOfALerpedBorder()
    {
        OutlinedBorder lerped = Outlined(Circle.LerpTo(Square, 0.5));
        OutlinedBorder copy = lerped.CopyWith(SideOf(3));

        Assert.IsNotType<MaterialShapeBorder>(copy);
        Assert.Equal(SideOf(3), copy.Side);
        Assert.NotEqual(lerped, copy);
        Assert.Equal(lerped, copy.CopyWith(lerped.Side));
    }

    [Fact]
    public void ScaleAndCopyWith_KeepALerpedBorderOnItsMorph()
    {
        OutlinedBorder lerped = Outlined(Circle.LerpTo(Square, 0.5));
        OutlinedBorder expected = Outlined(Circle.LerpTo(Square, 0.25));

        // Both carry the morph through, so a transition interrupted after its current value was scaled or copied still
        // resumes instead of snapping. The side is normalized away because that is what Scale and CopyWith set out to
        // change.
        OutlinedBorder resumedFromScale = Outlined(lerped.Scale(2).LerpTo(Circle, 0.5));
        Assert.Equal(expected, resumedFromScale.CopyWith(expected.Side));

        OutlinedBorder resumedFromCopy = Outlined(lerped.CopyWith(SideOf(3)).LerpTo(Circle, 0.5));
        Assert.Equal(expected, resumedFromCopy.CopyWith(expected.Side));
    }

    [Fact]
    public void Lerp_ReturnsTheEndpointsAtZeroAndOne()
    {
        Assert.Same(Circle, Circle.LerpTo(Square, 0));
        Assert.Same(Square, Circle.LerpTo(Square, 1));
        Assert.Same(Circle, Square.LerpFrom(Circle, 0));
        Assert.Same(Square, Square.LerpFrom(Circle, 1));

        // The same holds for a border that is already the result of a lerp.
        OutlinedBorder lerped = Outlined(Circle.LerpTo(Square, 0.5));
        Assert.Same(lerped, lerped.LerpTo(Square, 0));
        Assert.Same(lerped, lerped.LerpFrom(Circle, 1));
    }

    [Fact]
    public void Lerp_InterpolatesTheSideAndTheSquash()
    {
        var start = new MaterialShapeBorder(MaterialShapes.Circle, SideOf(2));
        var end = new MaterialShapeBorder(MaterialShapes.Square, SideOf(6), squash: 1);

        OutlinedBorder forward = Outlined(start.LerpTo(end, 0.25));
        Assert.Equal(SideOf(3), forward.Side);

        OutlinedBorder backward = Outlined(end.LerpFrom(start, 0.25));
        Assert.Equal(SideOf(3), backward.Side);

        // A lerp result doesn't expose its squash, so compare it with a lerp whose side and squash stay at the expected
        // values throughout.
        ShapeBorder? expected = new MaterialShapeBorder(MaterialShapes.Circle, SideOf(3), squash: 0.25)
            .LerpTo(new MaterialShapeBorder(MaterialShapes.Square, SideOf(3), squash: 0.25), 0.25);
        Assert.Equal(expected, forward);
        Assert.Equal(expected, backward);
    }

    [Fact]
    public void Lerp_BetweenBordersWithEqualShapesKeepsTheShape()
    {
        var start = new MaterialShapeBorder(MaterialShapes.Circle, SideOf(2));
        var end = new MaterialShapeBorder(MaterialShapes.Circle, SideOf(4), squash: 1);

        // Only the side and the squash animate, so no morph is needed and the result keeps the shape instead of
        // becoming a lerp result.
        MaterialShapeBorder lerped = Assert.IsType<MaterialShapeBorder>(start.LerpTo(end, 0.25));
        Assert.Equal(new MaterialShapeBorder(MaterialShapes.Circle, SideOf(2.5), squash: 0.25), lerped);

        // Interrupting the animation and redirecting it toward another border with the same shape continues from the
        // current state instead of restarting.
        MaterialShapeBorder redirected = Assert.IsType<MaterialShapeBorder>(lerped.LerpTo(end, 0.5));
        Assert.Equal(
            new MaterialShapeBorder(MaterialShapes.Circle, SideOf(3.25), squash: 0.625),
            redirected);
    }

    [Fact]
    public void Lerp_ClampsTheSquashWhenTOvershoots()
    {
        var end = new MaterialShapeBorder(MaterialShapes.Circle, squash: 1);

        Assert.Equal(1, Assert.IsType<MaterialShapeBorder>(Circle.LerpTo(end, 1.5)).Squash);
        Assert.Equal(0, Assert.IsType<MaterialShapeBorder>(Circle.LerpTo(end, -0.5)).Squash);

        // A morph clamps the same way, so it draws like the in-range border.
        var square = new MaterialShapeBorder(MaterialShapes.Square, squash: 1);
        Assert.Equal(end.LerpTo(square, 1.5), Circle.LerpTo(square, 1.5));
    }

    [Fact]
    public void Lerp_ResumesTheMorphOfAnAlreadyLerpedBorder()
    {
        OutlinedBorder lerped = Outlined(Circle.LerpTo(Square, 0.5));

        // Halfway from progress 0.5 back to the start is progress 0.25 on the same morph, which is what the
        // uninterrupted transition drew there. ShapeBorder.Lerp reaches this through LerpFrom on the second border.
        Assert.Equal(Circle.LerpTo(Square, 0.25), lerped.LerpTo(Circle, 0.5));
        Assert.Equal(Circle.LerpTo(Square, 0.25), ShapeBorder.Lerp(lerped, Circle, 0.5));

        // The lerped border can sit on either side of the call, and the target can be either endpoint of its morph, so
        // there are four orderings and each has its own direction to get backwards.
        Assert.Equal(Circle.LerpTo(Square, 0.75), lerped.LerpTo(Square, 0.5));
        Assert.Equal(Circle.LerpTo(Square, 0.25), Circle.LerpTo(lerped, 0.5));
        Assert.Equal(Circle.LerpTo(Square, 0.75), Square.LerpTo(lerped, 0.5));
    }

    [Fact]
    public void Lerp_InterpolatesBetweenTwoResultsOfTheSameMorph()
    {
        OutlinedBorder quarter = Outlined(Circle.LerpTo(Square, 0.25));
        OutlinedBorder threeQuarters = Outlined(Circle.LerpTo(Square, 0.75));

        Assert.Equal(Circle.LerpTo(Square, 0.5), quarter.LerpTo(threeQuarters, 0.5));
    }

    [Fact]
    public void Lerp_ResumesBetweenMorphsOfTheSameShapesInOppositeDirections()
    {
        OutlinedBorder forward = Outlined(Circle.LerpTo(Square, 0.25));
        OutlinedBorder backward = Outlined(Square.LerpTo(Circle, 0.25));

        // backward sits at 0.75 of the morph forward is on, so lerping between the two resumes along that shared morph
        // instead of snapping.
        Assert.Equal(Circle.LerpTo(Square, 0.5), forward.LerpTo(backward, 0.5));
        Assert.Equal(Square.LerpTo(Circle, 0.5), backward.LerpTo(forward, 0.5));
    }

    [Fact]
    public void Lerp_ResumesTheMorphForAnEqualButFreshlyBuiltShape()
    {
        OutlinedBorder lerped = Outlined(Circle.LerpTo(Square, 0.5));

        // A widget that builds its border inline hands over a new polygon on every build, so matching the endpoints by
        // identity would snap here.
        var rebuilt = new MaterialShapeBorder(
            RoundedPolygon.FromFeatures([.. MaterialShapes.Circle.Features], MaterialShapes.Circle.Center));

        Assert.NotSame(MaterialShapes.Circle, rebuilt.Shape);
        Assert.Equal(Circle.LerpTo(Square, 0.25), lerped.LerpTo(rebuilt, 0.5));
    }

    [Fact]
    public void Lerp_KeepsTheMorphAcrossASecondInterruption()
    {
        OutlinedBorder first = Outlined(Circle.LerpTo(Square, 0.5));
        OutlinedBorder second = Outlined(first.LerpTo(Circle, 0.5));

        Assert.Equal(Circle.LerpTo(Square, 0.25), second);
        // The result of the first interruption is on the morph too, so a second one resumes instead of falling off it.
        Assert.Equal(Circle.LerpTo(Square, 0.625), second.LerpTo(Square, 0.5));
    }

    [Fact]
    public void Lerp_SnapsInsteadOfThrowingWhenThereIsNoSharedMorph()
    {
        OutlinedBorder lerped = Outlined(Circle.LerpTo(Square, 0.5));
        OutlinedBorder other = Outlined(Circle.LerpTo(Triangle, 0.5));

        // A third shape is on neither end of the morph, and the two lerped borders are on different morphs. All four of
        // ShapeBorder.Lerp's attempts decline, which is what lets it reach its own fallback.
        Assert.Null(lerped.LerpTo(Triangle, 0.5));
        Assert.Null(Triangle.LerpFrom(lerped, 0.5));
        Assert.Null(lerped.LerpFrom(Triangle, 0.5));
        Assert.Null(Triangle.LerpTo(lerped, 0.5));
        Assert.Null(lerped.LerpTo(other, 0.5));

        Assert.Same(lerped, ShapeBorder.Lerp(lerped, Triangle, 0.25));
        Assert.Same(Triangle, ShapeBorder.Lerp(lerped, Triangle, 0.75));
    }

    [Fact]
    public void AnInterruptedAnimatedContainerTransitionDoesNotThrow()
    {
        using var tester = new FrameworkDartTester();

        tester.PumpWidget(BuildFrame(MaterialShapes.Circle));
        tester.PumpWidget(BuildFrame(MaterialShapes.Square));
        tester.Pump(TimeSpan.FromMilliseconds(150));

        // Each of these restarts the tween from the half-morphed border that is on screen, which is the value that used
        // to have no shape to lerp with.
        tester.PumpWidget(BuildFrame(MaterialShapes.Circle));
        tester.Pump(TimeSpan.FromMilliseconds(150));
        tester.PumpWidget(BuildFrame(MaterialShapes.Triangle));
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());

        static Widget BuildFrame(RoundedPolygon shape) => new Directionality(
            textDirection: TextDirection.Ltr,
            child: new AnimatedContainer(
                duration: TimeSpan.FromMilliseconds(300),
                width: 100,
                height: 100,
                decoration: new ShapeDecoration(
                    Color: new Color(0xFF00FF00),
                    Shape: new MaterialShapeBorder(shape))));
    }

    [Fact]
    public void Lerp_KeepsASeparateMorphForEachPairOfShapes()
    {
        ShapeBorder? toSquare = Circle.LerpTo(Square, 0.5);
        ShapeBorder? toTriangle = Circle.LerpTo(Triangle, 0.5);

        Assert.NotEqual(toSquare, toTriangle);
        // Both pairs are cached at once, and neither hands back the other's morph.
        Assert.Equal(toSquare, Circle.LerpTo(Square, 0.5));
        Assert.Equal(toTriangle, Circle.LerpTo(Triangle, 0.5));
    }

    [Fact]
    public void Lerp_KeepsASeparateMorphForEachDirection()
    {
        ShapeBorder? forward = Circle.LerpTo(Square, 0.25);
        ShapeBorder? backward = Square.LerpTo(Circle, 0.25);

        Assert.NotEqual(forward, backward);
        Assert.Equal(forward, Circle.LerpTo(Square, 0.25));
        Assert.Equal(backward, Square.LerpTo(Circle, 0.25));
    }

    [Fact]
    public void Lerp_CachesTheMorphOfAPairOfShapes()
    {
        // The tests of this class run in any order, so clear out the reverse pair an earlier one may have cached.
        PushMorphsOutOfTheCache();

        Circle.LerpTo(new MaterialShapeBorder(MaterialShapes.Heart), 0.5);

        Assert.True(MaterialShapeBorder.DebugIsMorphCached(MaterialShapes.Circle, MaterialShapes.Heart));
        // Each direction is a morph of its own.
        Assert.False(MaterialShapeBorder.DebugIsMorphCached(MaterialShapes.Heart, MaterialShapes.Circle));
    }

    // More distinct pairs than the cache holds.
    private static void PushMorphsOutOfTheCache()
    {
        foreach (RoundedPolygon shape in MaterialShapes.All.Skip(2))
        {
            Circle.LerpTo(new MaterialShapeBorder(shape), 0.5);
        }
    }

    [Fact]
    public void Lerp_StaysCorrectOnceTheMorphCacheEvictsEntries()
    {
        ShapeBorder? expected = Circle.LerpTo(Square, 0.5);

        PushMorphsOutOfTheCache();

        Assert.False(MaterialShapeBorder.DebugIsMorphCached(MaterialShapes.Circle, MaterialShapes.Square));
        Assert.Equal(expected, Circle.LerpTo(Square, 0.5));
    }

    [Fact]
    public void Lerp_TheMorphCacheEvictsTheLeastRecentlyUsedMorph()
    {
        // The cache holds 20 morphs. Filling it with fresh pairs leaves it in a known state, whatever the tests before
        // this one cached.
        const int cacheSize = 20;
        var start = new MaterialShapeBorder(MaterialShapes.Heart);
        RoundedPolygon[] ends = [.. MaterialShapes.All.Take(cacheSize + 1)];

        foreach (RoundedPolygon end in ends.Take(cacheSize))
        {
            start.LerpTo(new MaterialShapeBorder(end), 0.5);
        }

        // Using the oldest pair again makes it the most recently used one.
        start.LerpTo(new MaterialShapeBorder(ends[0]), 0.75);

        // Adding one more pair evicts a single morph: the least recently used one, which is now the second pair.
        start.LerpTo(new MaterialShapeBorder(ends[cacheSize]), 0.5);

        Assert.True(MaterialShapeBorder.DebugIsMorphCached(MaterialShapes.Heart, ends[0]));
        Assert.False(MaterialShapeBorder.DebugIsMorphCached(MaterialShapes.Heart, ends[1]));
        Assert.All(
            ends.Skip(2),
            static end => Assert.True(MaterialShapeBorder.DebugIsMorphCached(MaterialShapes.Heart, end)));
    }

    [Fact]
    public void Lerp_ResumingReusesTheMorphOfTheInterruptedBorder()
    {
        OutlinedBorder lerped = Outlined(Circle.LerpTo(Square, 0.5));

        PushMorphsOutOfTheCache();
        Assert.False(MaterialShapeBorder.DebugIsMorphCached(MaterialShapes.Circle, MaterialShapes.Square));

        // The interrupted border still carries its morph, so continuing along it neither needs the cache nor
        // repopulates it.
        ShapeBorder? resumed = lerped.LerpTo(Square, 0.5);
        Assert.False(MaterialShapeBorder.DebugIsMorphCached(MaterialShapes.Circle, MaterialShapes.Square));

        Assert.Equal(Circle.LerpTo(Square, 0.75), resumed);
    }

    [Fact]
    public void Lerp_FallsBackToTheSuperclassForOtherBorderTypes()
    {
        var border = new MaterialShapeBorder(UnitSquare, SideOf(4));

        Assert.Null(border.LerpFrom(new CircleBorder(), 0.5));
        Assert.Null(border.LerpTo(new CircleBorder(), 0.5));

        // OutlinedBorder scales towards a missing border instead of interpolating.
        Assert.Equal(border.Scale(0.25), border.LerpFrom(null, 0.25));
        Assert.Equal(border.Scale(0.75), border.LerpTo(null, 0.25));
    }

    [Fact]
    public void Lerp_ToOrFromAMissingBorderScalesDownToNothingAtItsEnds()
    {
        var border = new MaterialShapeBorder(UnitSquare, SideOf(4));
        OutlinedBorder morphing = Outlined(border.LerpTo(Circle, 0.5));

        foreach (OutlinedBorder shape in new[] { border, morphing })
        {
            Assert.Equal(shape.Scale(0), shape.LerpFrom(null, 0));
            Assert.Equal(shape.Scale(0), shape.LerpTo(null, 1));

            // Same as Flutter's own borders, which ShapeDecoration.Lerp relies on.
            Assert.Equal(shape.Scale(0), ShapeBorder.Lerp(null, shape, 0));
            Assert.Equal(shape.Scale(0), ShapeBorder.Lerp(shape, null, 1));
            Assert.Equal(
                new ShapeDecoration(Shape: shape.Scale(0)),
                ShapeDecoration.Lerp(null, new ShapeDecoration(Shape: shape), 0));
        }
    }
}
