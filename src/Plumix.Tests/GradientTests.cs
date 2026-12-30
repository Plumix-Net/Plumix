using Plumix.Rendering;
using Plumix.UI;
using Xunit;
using TileMode = Plumix.Rendering.TileMode;

namespace Plumix.Tests;

// Dart parity source: flutter/packages/flutter/test/painting/gradient_test.dart
public sealed class GradientTests
{
    private static Color Argb(uint value) => new Color(value);

    [Fact]
    public void LinearGradient_ScaleTest()
    {
        var gradient = new LinearGradient(
            begin: Alignment.BottomRight,
            end: new Alignment(0.7, 1.0),
            colors: [Argb(0x00FFFFFF), Argb(0x11777777), Argb(0x44444444)]);

        LinearGradient? scaled = LinearGradient.Lerp(null, gradient, 0.25);

        Assert.NotNull(scaled);
        Assert.Equal((AlignmentGeometry)Alignment.BottomRight, scaled.Begin);
        Assert.Equal((AlignmentGeometry)new Alignment(0.7, 1.0), scaled.End);
        ColorMatchers.AssertSameColorsAs(
            [Argb(0x00FFFFFF), Argb(0x04777777), Argb(0x11444444)],
            scaled.Colors,
            1.0 / 255);
    }

    [Fact]
    public void LinearGradient_LerpTest()
    {
        var from = new LinearGradient(
            begin: Alignment.TopLeft,
            end: Alignment.BottomLeft,
            colors: [Argb(0x33333333), Argb(0x66666666)]);
        var to = new LinearGradient(
            begin: Alignment.TopRight,
            end: Alignment.TopLeft,
            colors: [Argb(0x44444444), Argb(0x88888888)]);

        LinearGradient? middle = LinearGradient.Lerp(from, to, 0.5);

        Assert.NotNull(middle);
        Assert.Equal((AlignmentGeometry)Alignment.TopCenter, middle.Begin);
        Assert.Equal((AlignmentGeometry)Alignment.CenterLeft, middle.End);
        ColorMatchers.AssertSameColorsAs([Argb(0x3B3B3B3B), Argb(0x77777777)], middle.Colors, 1.0 / 255);
        Assert.Equal([0.0, 1.0], middle.Stops);
    }

    [Fact]
    public void LinearGradient_Lerp_IdenticalEndpoints()
    {
        Assert.Null(LinearGradient.Lerp(null, null, 0.0));

        var gradient = new LinearGradient(colors: [Argb(0x33333333), Argb(0x66666666)]);
        Assert.Same(gradient, LinearGradient.Lerp(gradient, gradient, 0.5));
    }

    [Fact]
    public void LinearGradient_LerpTest_WithStops()
    {
        var from = new LinearGradient(
            colors: [Argb(0x33333333), Argb(0x66666666)],
            stops: [0.0, 0.5]);
        var to = new LinearGradient(
            colors: [Argb(0x44444444), Argb(0x88888888)],
            stops: [0.5, 1.0]);

        LinearGradient? middle = LinearGradient.Lerp(from, to, 0.5);

        Assert.NotNull(middle);
        ColorMatchers.AssertSameColorsAs(
            [Argb(0x3B3B3B3B), Argb(0x55555555), Argb(0x77777777)],
            middle.Colors,
            1.0 / 255);
        Assert.Equal([0.0, 0.5, 1.0], middle.Stops);
    }

    [Fact]
    public void LinearGradient_LerpTest_WithUnequalNumberOfColors()
    {
        var from = new LinearGradient(colors: [Argb(0x22222222), Argb(0x66666666)]);
        var to = new LinearGradient(colors: [Argb(0x44444444), Argb(0x66666666), Argb(0x88888888)]);

        LinearGradient? middle = LinearGradient.Lerp(from, to, 0.5);

        Assert.NotNull(middle);
        ColorMatchers.AssertSameColorsAs(
            [Argb(0x33333333), Argb(0x55555555), Argb(0x77777777)],
            middle.Colors,
            1.0 / 255);
        Assert.Equal([0.0, 0.5, 1.0], middle.Stops);
    }

    [Fact]
    public void LinearGradient_LerpTest_WithStopsAndUnequalNumberOfColors()
    {
        var from = new LinearGradient(
            colors: [Argb(0x33333333), Argb(0x66666666)],
            stops: [0.0, 0.5]);
        var to = new LinearGradient(
            colors: [Argb(0x44444444), Argb(0x48484848), Argb(0x88888888)],
            stops: [0.5, 0.7, 1.0]);

        LinearGradient? middle = LinearGradient.Lerp(from, to, 0.5);

        Assert.NotNull(middle);
        ColorMatchers.AssertSameColorsAs(
            [Argb(0x3B3B3B3B), Argb(0x55555555), Argb(0x57575757), Argb(0x77777777)],
            middle.Colors,
            1.0 / 255);
        Assert.Equal([0.0, 0.5, 0.7, 1.0], middle.Stops);
    }

    [Fact]
    public void LinearGradient_LerpTest_WithTransforms()
    {
        var from = new LinearGradient(
            colors: [Argb(0x33333333), Argb(0x66666666)],
            transform: new GradientRotation(Math.PI / 4));
        var to = new LinearGradient(
            colors: [Argb(0x44444444), Argb(0x88888888)],
            transform: new GradientRotation(Math.PI / 2));

        Assert.Equal(from.Transform, LinearGradient.Lerp(from, to, 0.0)!.Transform);
        Assert.Equal(to.Transform, LinearGradient.Lerp(from, to, 0.5)!.Transform);
        Assert.Equal(to.Transform, LinearGradient.Lerp(from, to, 1.0)!.Transform);
    }

    [Fact]
    public void LinearGradient_ToStringAndEquality()
    {
        var gradient = new LinearGradient(
            begin: Alignment.TopLeft,
            end: Alignment.BottomLeft,
            colors: [Argb(0x33333333), Argb(0x66666666)],
            transform: new GradientRotation(1.6));

        Assert.Equal(
            "LinearGradient(begin: Alignment.topLeft, end: Alignment.bottomLeft, "
            + $"colors: [{new Color(0x33333333)}, {new Color(0x66666666)}], tileMode: TileMode.clamp, "
            + "transform: GradientRotation(radians: 1.6))",
            gradient.ToString());

        var same = new LinearGradient(
            begin: Alignment.TopLeft,
            end: Alignment.BottomLeft,
            colors: [Argb(0x33333333), Argb(0x66666666)],
            transform: new GradientRotation(1.6));
        var different = new LinearGradient(
            begin: Alignment.TopLeft,
            end: Alignment.BottomLeft,
            colors: [Argb(0x33333333), Argb(0x66666666)],
            transform: new GradientRotation(Math.PI / 2));

        Assert.Equal(gradient, same);
        Assert.Equal(gradient.GetHashCode(), same.GetHashCode());
        Assert.NotEqual(gradient, different);
    }

    [Fact]
    public void LinearGradient_WithAlignmentDirectional_RequiresTextDirection()
    {
        var rect = Rect.FromLTWH(1.0, 2.0, 3.0, 4.0);
        var directional = new LinearGradient(
            begin: AlignmentDirectional.TopStart,
            colors: [Colors.Red, Colors.Blue]);

        Assert.ThrowsAny<Exception>(() => directional.CreateShader(rect));
        Assert.NotNull(directional.CreateShader(rect, TextDirection.Rtl));
        Assert.NotNull(directional.CreateShader(rect, TextDirection.Ltr));

        var physical = new LinearGradient(begin: Alignment.TopLeft, colors: [Colors.Red, Colors.Blue]);
        Assert.NotNull(physical.CreateShader(rect));
    }

    [Fact]
    public void LinearGradient_WithOpacity_ReplacesAlphaAndPreservesTransform()
    {
        var gradient = new LinearGradient(
            colors: [Argb(0xFFFFFFFF), Argb(0xAF777777), Argb(0x44444444)],
            transform: new GradientRotation(1));

        LinearGradient faded = gradient.WithOpacity(0.5);

        // The alpha is not rounded to 8 bits.
        Assert.Equal(
            [
                Argb(0xFFFFFFFF).WithValues(alpha: 0.5),
                Argb(0xFF777777).WithValues(alpha: 0.5),
                Argb(0xFF444444).WithValues(alpha: 0.5),
            ],
            faded.Colors);
        Assert.Equal(new GradientRotation(1), faded.Transform);
    }

    [Fact]
    public void LinearGradient_FromColor_ReplacesColorsAndPreservesGeometry()
    {
        var gradient = new LinearGradient(
            begin: Alignment.BottomRight,
            end: Alignment.TopCenter,
            colors: [Colors.Red, Colors.Blue, Colors.Green],
            stops: [0.0, 0.3, 1.0],
            tileMode: TileMode.Mirror,
            transform: new GradientRotation(1));

        LinearGradient replaced = gradient.FromColor(Argb(0xFF00FF00));

        Assert.Equal([Argb(0xFF00FF00), Argb(0xFF00FF00), Argb(0xFF00FF00)], replaced.Colors);
        Assert.Equal((AlignmentGeometry)Alignment.BottomRight, replaced.Begin);
        Assert.Equal((AlignmentGeometry)Alignment.TopCenter, replaced.End);
        Assert.Equal([0.0, 0.3, 1.0], replaced.Stops);
        Assert.Equal(TileMode.Mirror, replaced.TileMode);
        Assert.Equal(new GradientRotation(1), replaced.Transform);
    }

    [Fact]
    public void LinearGradient_Scale_PreservesTransform()
    {
        var gradient = new LinearGradient(
            colors: [Argb(0xFFFF0000), Argb(0xFF00FF00), Argb(0xFF0000FF)],
            stops: [0.0, 0.5, 1.0],
            tileMode: TileMode.Decal,
            transform: new GradientRotation(Math.PI / 4));

        LinearGradient scaled = gradient.Scale(0.5);

        ColorMatchers.AssertSameColorsAs(
            [Argb(0x80FF0000), Argb(0x8000FF00), Argb(0x800000FF)],
            scaled.Colors,
            1.0 / 255);
        Assert.Equal([0.0, 0.5, 1.0], scaled.Stops);
        Assert.Equal(TileMode.Decal, scaled.TileMode);
        Assert.Equal(new GradientRotation(Math.PI / 4), scaled.Transform);
    }

    [Fact]
    public void RadialGradient_LerpTest()
    {
        var from = new RadialGradient(
            center: Alignment.TopLeft,
            radius: 20.0,
            colors: [Argb(0x33333333), Argb(0x66666666)]);
        var to = new RadialGradient(
            center: Alignment.TopRight,
            radius: 10.0,
            colors: [Argb(0x44444444), Argb(0x88888888)]);

        RadialGradient? middle = RadialGradient.Lerp(from, to, 0.5);

        Assert.NotNull(middle);
        Assert.Equal((AlignmentGeometry)Alignment.TopCenter, middle.Center);
        Assert.Equal(15.0, middle.Radius);
        ColorMatchers.AssertSameColorsAs([Argb(0x3B3B3B3B), Argb(0x77777777)], middle.Colors, 1.0 / 255);
        Assert.Equal([0.0, 1.0], middle.Stops);
        Assert.Null(middle.Focal);
    }

    [Fact]
    public void RadialGradient_LerpTest_WithFocal()
    {
        var from = new RadialGradient(
            center: Alignment.TopLeft,
            focal: Alignment.CenterLeft,
            radius: 20.0,
            focalRadius: 10.0,
            colors: [Argb(0x33333333), Argb(0x66666666)]);
        var to = new RadialGradient(
            center: Alignment.TopRight,
            focal: Alignment.CenterRight,
            radius: 10.0,
            focalRadius: 5.0,
            colors: [Argb(0x44444444), Argb(0x88888888)]);

        RadialGradient? middle = RadialGradient.Lerp(from, to, 0.5);

        Assert.NotNull(middle);
        Assert.Equal((AlignmentGeometry)Alignment.TopCenter, middle.Center);
        Assert.Equal((AlignmentGeometry)Alignment.Center, middle.Focal);
        Assert.Equal(15.0, middle.Radius);
        Assert.Equal(7.5, middle.FocalRadius);

        var withoutFocal = new RadialGradient(
            center: Alignment.TopRight,
            radius: 10.0,
            colors: [Argb(0x44444444), Argb(0x88888888)]);
        RadialGradient? mixed = RadialGradient.Lerp(from, withoutFocal, 0.5);

        Assert.NotNull(mixed);
        Assert.Equal((AlignmentGeometry)new Alignment(-0.5, 0.0), mixed.Focal);
        Assert.Equal(5.0, mixed.FocalRadius);
        Assert.Equal(15.0, mixed.Radius);
    }

    [Fact]
    public void RadialGradient_Lerp_IdenticalEndpointsAndStops()
    {
        Assert.Null(RadialGradient.Lerp(null, null, 0.0));

        var gradient = new RadialGradient(colors: [Argb(0x33333333), Argb(0x66666666)]);
        Assert.Same(gradient, RadialGradient.Lerp(gradient, gradient, 0.5));

        var from = new RadialGradient(colors: [Argb(0x33333333), Argb(0x66666666)], stops: [0.0, 0.5]);
        var to = new RadialGradient(colors: [Argb(0x44444444), Argb(0x88888888)], stops: [0.5, 1.0]);
        RadialGradient? middle = RadialGradient.Lerp(from, to, 0.5);

        Assert.NotNull(middle);
        ColorMatchers.AssertSameColorsAs(
            [Argb(0x3B3B3B3B), Argb(0x55555555), Argb(0x77777777)],
            middle.Colors,
            1.0 / 255);
        Assert.Equal([0.0, 0.5, 1.0], middle.Stops);
    }

    [Fact]
    public void RadialGradient_FromColor_PreservesGeometry()
    {
        var gradient = new RadialGradient(
            center: Alignment.TopLeft,
            radius: 0.25,
            colors: [Colors.Red, Colors.Blue],
            focal: Alignment.CenterRight,
            focalRadius: 0.1,
            tileMode: TileMode.Mirror,
            transform: new GradientRotation(1));

        RadialGradient replaced = gradient.FromColor(Argb(0xFF00FF00));

        Assert.Equal([Argb(0xFF00FF00), Argb(0xFF00FF00)], replaced.Colors);
        Assert.Equal((AlignmentGeometry)Alignment.TopLeft, replaced.Center);
        Assert.Equal(0.25, replaced.Radius);
        Assert.Equal((AlignmentGeometry)Alignment.CenterRight, replaced.Focal);
        Assert.Equal(0.1, replaced.FocalRadius);
        Assert.Equal(TileMode.Mirror, replaced.TileMode);
        Assert.Equal(new GradientRotation(1), replaced.Transform);
    }

    [Fact]
    public void RadialGradient_WithAlignmentDirectional_RequiresTextDirection()
    {
        var rect = Rect.FromLTWH(1.0, 2.0, 3.0, 4.0);
        var directional = new RadialGradient(
            center: AlignmentDirectional.TopStart,
            colors: [Colors.Red, Colors.Blue]);

        Assert.ThrowsAny<Exception>(() => directional.CreateShader(rect));
        Assert.NotNull(directional.CreateShader(rect, TextDirection.Rtl));
    }

    [Fact]
    public void SweepGradient_LerpTest()
    {
        var from = new SweepGradient(
            center: Alignment.TopLeft,
            endAngle: Math.PI / 2,
            colors: [Argb(0x33333333), Argb(0x66666666)]);
        var to = new SweepGradient(
            center: Alignment.TopRight,
            startAngle: Math.PI / 2,
            endAngle: Math.PI,
            colors: [Argb(0x44444444), Argb(0x88888888)]);

        SweepGradient? middle = SweepGradient.Lerp(from, to, 0.5);

        Assert.NotNull(middle);
        Assert.Equal((AlignmentGeometry)Alignment.TopCenter, middle.Center);
        Assert.Equal(Math.PI / 4, middle.StartAngle);
        Assert.Equal(Math.PI * 3 / 4, middle.EndAngle);
        ColorMatchers.AssertSameColorsAs([Argb(0x3B3B3B3B), Argb(0x77777777)], middle.Colors, 1.0 / 255);
        Assert.Equal([0.0, 1.0], middle.Stops);
    }

    [Fact]
    public void SweepGradient_ScaleAndFromColor()
    {
        var gradient = new SweepGradient(
            center: Alignment.TopLeft,
            startAngle: 0.1,
            endAngle: 2.0,
            colors: [Argb(0xFF333333), Argb(0xFF666666)],
            tileMode: TileMode.Repeated,
            transform: new GradientRotation(1));

        SweepGradient scaled = gradient.Scale(0.5);
        ColorMatchers.AssertSameColorsAs([Argb(0x80333333), Argb(0x80666666)], scaled.Colors, 1.0 / 255);
        Assert.Equal(0.1, scaled.StartAngle);
        Assert.Equal(2.0, scaled.EndAngle);

        SweepGradient replaced = gradient.FromColor(Argb(0xFF00FF00));
        Assert.Equal([Argb(0xFF00FF00), Argb(0xFF00FF00)], replaced.Colors);
        Assert.Equal((AlignmentGeometry)Alignment.TopLeft, replaced.Center);
        Assert.Equal(TileMode.Repeated, replaced.TileMode);
        Assert.Equal(new GradientRotation(1), replaced.Transform);
    }

    [Fact]
    public void SweepGradient_Lerp_IdenticalEndpoints()
    {
        Assert.Null(SweepGradient.Lerp(null, null, 0.0));

        var gradient = new SweepGradient(colors: [Argb(0x33333333), Argb(0x66666666)]);
        Assert.Same(gradient, SweepGradient.Lerp(gradient, gradient, 0.5));
        Assert.Equal(Math.PI * 2, gradient.EndAngle);
    }

    [Fact]
    public void Gradient_Lerp_SameKindInterpolatesSymmetrically()
    {
        var from = new RadialGradient(
            center: Alignment.TopLeft,
            radius: 20.0,
            colors: [Argb(0x33333333), Argb(0x66666666)]);
        var to = new RadialGradient(
            center: Alignment.TopRight,
            radius: 10.0,
            colors: [Argb(0x44444444), Argb(0x88888888)]);

        var start = Assert.IsType<RadialGradient>(Gradient.Lerp(from, to, 0.0));
        Assert.Equal(from.Colors, start.Colors);
        Assert.Equal(from.Center, start.Center);
        Assert.Equal(from.Radius, start.Radius);

        var end = Assert.IsType<RadialGradient>(Gradient.Lerp(from, to, 1.0));
        Assert.Equal(to.Colors, end.Colors);
        Assert.Equal(to.Center, end.Center);
        Assert.Equal(to.Radius, end.Radius);

        var expected = new RadialGradient(
            center: Alignment.TopCenter,
            radius: 15.0,
            colors: [Argb(0x3B3B3B3B), Argb(0x77777777)],
            stops: [0.0, 1.0]);
        foreach (Gradient? middle in new[] { Gradient.Lerp(from, to, 0.5), Gradient.Lerp(to, from, 0.5) })
        {
            // gradient_test.dart's `_matchesRadialGradient`: colours within 1/255.
            var radial = Assert.IsType<RadialGradient>(middle);
            Assert.Equal(expected.Center, radial.Center);
            Assert.Equal(expected.Radius, radial.Radius);
            Assert.Equal(expected.Stops, radial.Stops);
            ColorMatchers.AssertSameColorsAs(expected.Colors, radial.Colors, 1.0 / 255);
        }
    }

    [Fact]
    public void Gradient_Lerp_DifferentKindsCrossFade()
    {
        var linear = new LinearGradient(colors: [Argb(0x33333333), Argb(0x66666666)]);
        var radial = new RadialGradient(colors: [Argb(0x44444444), Argb(0x88888888)]);

        Assert.Equal(linear, Gradient.Lerp(linear, radial, 0.0));
        Assert.Equal(radial, Gradient.Lerp(linear, radial, 1.0));
        Assert.Equal(radial.Scale(0.0), Gradient.Lerp(linear, radial, 0.5));
    }

    [Fact]
    public void Gradient_CreateShader_HandlesMissingStopsAndReportsMismatchedStops()
    {
        var rect = Rect.FromLTWH(1.0, 2.0, 3.0, 4.0);
        var linear = new LinearGradient(colors: [Colors.Red, Colors.Green, Colors.Blue]);
        var radial = new RadialGradient(colors: [Colors.Red, Colors.Green, Colors.Blue]);

        Assert.NotNull(linear.CreateShader(rect));
        Assert.NotNull(radial.CreateShader(rect));

        var badLinear = new LinearGradient(
            colors: [Colors.Red, Colors.Green, Colors.Blue],
            stops: [0.0, 1.0]);
        var badRadial = new RadialGradient(
            colors: [Colors.Red, Colors.Green, Colors.Blue],
            stops: [0.0, 1.0]);

        Assert.Throws<ArgumentException>(() => badLinear.CreateShader(rect));
        Assert.Throws<ArgumentException>(() => badRadial.CreateShader(rect));
    }

    [DebugOnlyFact]
    public void Gradient_ImpliedStops_RequireTwoColors()
    {
        var single = new LinearGradient(colors: [Colors.Red]);
        Assert.Throws<Plumix.Foundation.AssertionError>(() => single.CreateShader(Rect.FromLTWH(0, 0, 10, 10)));
    }

    [Fact]
    public void LinearGradient_CreateShader_MapsEndpointsAndTileMode()
    {
        var gradient = new LinearGradient(
            begin: Alignment.TopLeft,
            end: Alignment.BottomRight,
            colors: [Colors.Red, Colors.Blue],
            tileMode: TileMode.Repeated);

        var brush = Assert.IsType<GradientShader>(gradient.CreateShader(Rect.FromLTWH(0, 0, 100, 50)));

        Assert.Equal(new Offset(0, 0), brush.Start);
        Assert.Equal(new Offset(100, 50), brush.End);
        Assert.Equal(TileMode.Repeated, brush.TileMode);
        Assert.Equal(2, brush.Stops.Count);
        Assert.Equal(0.0, brush.Stops[0]);
        Assert.Equal(1.0, brush.Stops[1]);
    }

    [Fact]
    public void RadialGradient_CreateShader_UsesShortestSideRadiusAndFocalOrigin()
    {
        var gradient = new RadialGradient(
            center: Alignment.Center,
            radius: 0.5,
            colors: [Colors.Red, Colors.Blue],
            focal: Alignment.TopLeft);

        var brush = Assert.IsType<GradientShader>(gradient.CreateShader(Rect.FromLTWH(0, 0, 100, 40)));

        Assert.Equal(new Offset(50, 20), brush.End);
        Assert.Equal(new Offset(0, 0), brush.Start);
        Assert.Equal(GradientKind.Conical, brush.Kind);
        Assert.Equal(20.0, brush.Radius);
        Assert.Equal(0.0, brush.FocalRadius);
    }

    [Fact]
    public void SweepGradient_CreateShader_PreservesSectorAndStops()
    {
        var gradient = new SweepGradient(
            colors: [Colors.Red, Colors.Blue],
            startAngle: Math.PI / 2,
            endAngle: Math.PI);

        var brush = Assert.IsType<GradientShader>(gradient.CreateShader(Rect.FromLTWH(0, 0, 60, 60)));

        Assert.Equal(Math.PI / 2, brush.StartAngle);
        Assert.Equal(Math.PI, brush.EndAngle);
        Assert.Equal(new Offset(30, 30), brush.End);
        Assert.Equal(0.0, brush.Stops[0], 6);
        Assert.Equal(1.0, brush.Stops[1], 6);
    }

    [Fact]
    public void Gradient_CreateShader_UsesAbsoluteBoundsForTheTransform()
    {
        var gradient = new LinearGradient(
            colors: [Colors.Red, Colors.Blue],
            transform: new GradientRotation(Math.PI / 2));

        var brush = Assert.IsType<GradientShader>(gradient.CreateShader(Rect.FromLTWH(10, 20, 40, 40)));

        // The local shader matrix maps the absolute top-left onto the absolute top-right.
        float[] m = brush.LocalMatrix!;
        Assert.Equal(50.0, (m[0] * 10) + (m[1] * 20) + m[2], 4);
        Assert.Equal(20.0, (m[3] * 10) + (m[4] * 20) + m[5], 4);
    }

    [Fact]
    public void BoxDecoration_Lerp_Gradients()
    {
        var from = new BoxDecoration();
        var to = new BoxDecoration(
            Gradient: new LinearGradient(colors: [Argb(0x00000000), Argb(0xFFFFFFFF)]));

        Assert.Equal(
            [Argb(0x00000000), Argb(0x00FFFFFF)],
            RequireLinear(BoxDecoration.Lerp(from, to, -1.0)).Colors);
        Assert.Null(((BoxDecoration)BoxDecoration.Lerp(from, to, 0.0)!).Gradient);
        Assert.Equal(
            [Argb(0x00000000), Argb(0x33FFFFFF)],
            RequireLinear(BoxDecoration.Lerp(from, to, 0.2)).Colors);
        Assert.Equal(
            [Argb(0x00000000), Argb(0x55FFFFFF)],
            RequireLinear(BoxDecoration.Lerp(from, to, 1.0 / 3.0)).Colors);
        Assert.Equal(
            [Argb(0x00000000), Argb(0xFFFFFFFF)],
            RequireLinear(BoxDecoration.Lerp(from, to, 1.0)).Colors);
        Assert.Equal(
            [Argb(0x00000000), Argb(0xFFFFFFFF)],
            RequireLinear(BoxDecoration.Lerp(from, to, 2.0)).Colors);
    }

    [Fact]
    public void ShapeDecoration_Lerp_BetweenGradientAndColorIsSmooth()
    {
        var colored = new ShapeDecoration(Shape: new CircleBorder(), Color: Colors.Red);
        var gradientDecoration = new ShapeDecoration(
            Shape: new CircleBorder(),
            Gradient: new LinearGradient(colors: [Colors.Blue, Colors.Green]));

        foreach (double t in new[] { 0.1, 0.25, 0.49, 0.5, 0.51, 0.75, 0.9 })
        {
            var forward = (ShapeDecoration)ShapeDecoration.Lerp(colored, gradientDecoration, t)!;
            Assert.Null(forward.Color);
            Assert.IsType<LinearGradient>(forward.Gradient);

            var backward = (ShapeDecoration)ShapeDecoration.Lerp(gradientDecoration, colored, t)!;
            Assert.Null(backward.Color);
            Assert.IsType<LinearGradient>(backward.Gradient);
        }

        var almostRed = (ShapeDecoration)ShapeDecoration.Lerp(colored, gradientDecoration, 0.001)!;
        LinearGradient gradient = Assert.IsType<LinearGradient>(almostRed.Gradient);
        foreach (Color color in gradient.Colors)
        {
            Assert.InRange(color.Red, 240, 255);
            Assert.InRange(color.Green, 0, 15);
            Assert.InRange(color.Blue, 0, 15);
        }
    }

    [Fact]
    public void ShapeDecoration_Lerp_UsesEndpointsWhenBothAreColors()
    {
        var from = new ShapeDecoration(Shape: new CircleBorder(), Color: Argb(0xFF000000));
        var to = new ShapeDecoration(Shape: new CircleBorder(), Color: Argb(0xFFFFFFFF));

        var middle = (ShapeDecoration)ShapeDecoration.Lerp(from, to, 0.5)!;

        Assert.Null(middle.Gradient);
        ColorMatchers.AssertSameColorAs(Argb(0xFF7F7F7F), middle.Color);
    }

    private static LinearGradient RequireLinear(Decoration? decoration)
    {
        var box = Assert.IsType<BoxDecoration>(decoration);
        return Assert.IsType<LinearGradient>(box.Gradient);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void EveryKind_RetainsGeometryAcrossScaleAndOpacityAndPicksTheSecondTransform(int kind)
    {
        Gradient from = Create(kind, [Argb(0xFFFFFFFF), Argb(0x44777777)], [0.0, 0.5],
            new GradientRotation(0.5));
        Gradient to = Create(kind, [Argb(0xFF444444), Argb(0xFF888888)], [0.5, 1.0],
            new GradientRotation(1.0));
        Gradient scaled = from.Scale(0.5);
        Gradient opaque = from.WithOpacity(0.5);
        Assert.Equal(from.Transform, scaled.Transform);
        Assert.Equal(from.Transform, opaque.Transform);
        Assert.Equal(from.Stops, scaled.Stops);
        Assert.Equal(from.Stops, opaque.Stops);
        Color[] halfOpaque = kind == 0
            ? [Argb(0xFFFFFFFF).WithValues(alpha: 0.5), Argb(0xFF777777).WithValues(alpha: 0.5)]
            : [Argb(0x80FFFFFF), Argb(0x80777777)];
        Assert.Equal(halfOpaque, opaque.Colors);
        Assert.Equal(from.FromColor(Colors.Red), scaled.FromColor(Colors.Red));
        Assert.Equal(from.FromColor(Colors.Red), opaque.FromColor(Colors.Red));
        Gradient middle = Gradient.Lerp(from, to, 0.5)!;
        Assert.Equal([0.0, 0.5, 1.0], middle.Stops);
        Assert.Equal(to.Transform, middle.Transform);
        Assert.Equal(from.Transform, Gradient.Lerp(from, to, 0.49)!.Transform);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void RadialAndSweep_ResampleUnequalColorListsAndExplicitStops(int kind)
    {
        Gradient from = Create(kind, [Argb(0x33333333), Argb(0x66666666)], [0.0, 0.5]);
        Gradient to = Create(kind, [Argb(0x44444444), Argb(0x48484848), Argb(0x88888888)], [0.5, 0.7, 1.0]);
        Gradient middle = Gradient.Lerp(from, to, 0.5)!;
        Assert.Equal([0.0, 0.5, 0.7, 1.0], middle.Stops);
        ColorMatchers.AssertSameColorsAs(
            [Argb(0x3B3B3B3B), Argb(0x55555555), Argb(0x57575757), Argb(0x77777777)],
            middle.Colors, 1.0 / 255);
        Gradient uniform = Gradient.Lerp(
            Create(kind, [Argb(0x22222222), Argb(0x66666666)]),
            Create(kind, [Argb(0x44444444), Argb(0x66666666), Argb(0x88888888)]), 0.5)!;
        Assert.Equal([0.0, 0.5, 1.0], uniform.Stops);
        ColorMatchers.AssertSameColorsAs([Argb(0x33333333), Argb(0x55555555), Argb(0x77777777)],
            uniform.Colors, 1.0 / 255);
    }

    [Fact]
    public void DefaultsAndDirectionalSweepAndExtrapolationMatchDart()
    {
        var linear = new LinearGradient(colors: [Colors.Red, Colors.Blue]);
        Assert.Equal((AlignmentGeometry)Alignment.CenterLeft, linear.Begin);
        Assert.Equal((AlignmentGeometry)Alignment.CenterRight, linear.End);
        Assert.Equal(TileMode.Clamp, linear.TileMode);
        var radial = new RadialGradient(colors: [Colors.Red, Colors.Blue]);
        Assert.Equal((AlignmentGeometry)Alignment.Center, radial.Center);
        Assert.Equal(0.5, radial.Radius);
        Assert.Equal(0.0, radial.FocalRadius);
        Assert.Null(radial.Focal);
        var sweep = new SweepGradient(colors: [Colors.Red, Colors.Blue], center: AlignmentDirectional.TopStart);
        Assert.Equal(0.0, sweep.StartAngle);
        Assert.Equal(Math.PI * 2.0, sweep.EndAngle);
        Assert.ThrowsAny<Exception>(() => sweep.CreateShader(Rect.FromLTWH(0, 0, 100, 100)));
        var ltr = Assert.IsType<GradientShader>(
            sweep.CreateShader(Rect.FromLTWH(10, 20, 100, 50), TextDirection.Ltr));
        var rtl = Assert.IsType<GradientShader>(
            sweep.CreateShader(Rect.FromLTWH(10, 20, 100, 50), TextDirection.Rtl));
        Assert.Equal(new Offset(10, 20), ltr.End);
        Assert.Equal(new Offset(110, 20), rtl.End);
        var smaller = new RadialGradient(colors: [Colors.Red, Colors.Blue], radius: 0.1);
        Assert.Equal(0.0, RadialGradient.Lerp(radial, smaller, 2.0)!.Radius);
        Assert.Equal(0.0, SweepGradient.Lerp(
            new SweepGradient(colors: [Colors.Red, Colors.Blue], startAngle: 1, endAngle: 2),
            new SweepGradient(colors: [Colors.Red, Colors.Blue], startAngle: 0.1, endAngle: 0.2), 2.0)!.EndAngle);
    }

    private static Gradient Create(int kind, IReadOnlyList<Color> colors, IReadOnlyList<double>? stops = null,
        GradientTransform? transform = null) => kind switch
    {
        0 => new LinearGradient(colors, stops: stops, tileMode: TileMode.Decal, transform: transform),
        1 => new RadialGradient(colors, stops: stops, focal: Alignment.TopLeft, focalRadius: 0.1,
            tileMode: TileMode.Decal, transform: transform),
        _ => new SweepGradient(colors, stops: stops, startAngle: 0.5, endAngle: 3.0,
            tileMode: TileMode.Decal, transform: transform),
    };
}
