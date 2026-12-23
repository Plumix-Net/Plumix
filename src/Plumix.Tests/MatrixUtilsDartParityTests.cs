using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/painting/matrix_utils_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MatrixUtilsDartParityTests
{
    [Fact(DisplayName = "MatrixUtils.transformRect handles very large finite values")]
    public void MatrixUtilsTransformRectHandlesVeryLargeFiniteValues()
    {
        var evilRect = Rect.FromLTRB(0.0, -1.7976931348623157e+308, 800.0, 1.7976931348623157e+308);
        var transform = Matrix4.Identity();
        transform.TranslateByDouble(10.0, 0.0, 0.0, 1.0);
        Rect transformedRect = MatrixUtils.TransformRect(transform, evilRect);
        Assert.True(transformedRect.IsFinite);
    }

    [Fact(DisplayName = "MatrixUtils.multiplyInPlace stores result in the second argument")]
    public void MatrixUtilsMultiplyInPlaceStoresResultInTheSecondArgument()
    {
        var originalA = Matrix4.Identity();
        originalA.TranslateByDouble(10.0, 0.0, 0.0, 1.0);
        Matrix4 a = originalA.Clone();
        var b = Matrix4.Identity();
        b.TranslateByDouble(20.0, 0.0, 0.0, 1.0);
        Matrix4 result = a.Multiplied(b);
        MatrixUtils.MultiplyInPlace(a, b);
        Assert.Equal(originalA.Storage, a.Storage);
        Assert.Equal(result.Storage, b.Storage);
        Assert.NotEqual(20.0, b.GetTranslation().X);
    }

    [Fact(DisplayName = "MatrixUtils.getAsTranslation()")]
    public void MatrixUtilsGetAsTranslation()
    {
        Matrix4 test = null!;
        test = Matrix4.Identity();
        Assert.Equal(Offset.Zero, MatrixUtils.GetAsTranslation(test));
        test = Matrix4.Zero();
        Assert.Null(MatrixUtils.GetAsTranslation(test));
        test = Matrix4.RotationX(1.0);
        Assert.Null(MatrixUtils.GetAsTranslation(test));
        test = Matrix4.RotationZ(1.0);
        Assert.Null(MatrixUtils.GetAsTranslation(test));
        test = Matrix4.TranslationValues(1.0, 2.0, 0.0);
        Assert.Equal(new Offset(1.0, 2.0), MatrixUtils.GetAsTranslation(test));
        test = Matrix4.TranslationValues(1.0, 2.0, 3.0);
        Assert.Null(MatrixUtils.GetAsTranslation(test));

        test = Matrix4.Identity();
        Assert.Equal(Offset.Zero, MatrixUtils.GetAsTranslation(test));
        test.RotateX(2.0);
        Assert.Null(MatrixUtils.GetAsTranslation(test));

        test = Matrix4.Identity();
        Assert.Equal(Offset.Zero, MatrixUtils.GetAsTranslation(test));
        test.ScaleByDouble(2.0, 2.0, 2.0, 1.0);
        Assert.Null(MatrixUtils.GetAsTranslation(test));

        test = Matrix4.Identity();
        Assert.Equal(Offset.Zero, MatrixUtils.GetAsTranslation(test));
        test.TranslateByDouble(2.0, -2.0, 0.0, 1.0);
        Assert.Equal(new Offset(2.0, -2.0), MatrixUtils.GetAsTranslation(test));
        test.TranslateByDouble(4.0, 8.0, 0.0, 1.0);
        Assert.Equal(new Offset(6.0, 6.0), MatrixUtils.GetAsTranslation(test));
    }

    [Fact(DisplayName = "cylindricalProjectionTransform identity")]
    public void CylindricalProjectionTransformIdentity()
    {
        Matrix4 initialState = MatrixUtils.CreateCylindricalProjectionTransform(
            radius: 0.0,
            angle: 0.0,
            perspective: 0.0);

        Assert.Equal(Matrix4.Identity(), initialState);
    }

    [Fact(DisplayName = "cylindricalProjectionTransform rotate with no radius")]
    public void CylindricalProjectionTransformRotateWithNoRadius()
    {
        Matrix4 simpleRotate = MatrixUtils.CreateCylindricalProjectionTransform(
            radius: 0.0,
            angle: Math.PI / 2.0,
            perspective: 0.0);

        Assert.Equal(Matrix4.RotationX(Math.PI / 2.0), simpleRotate);
    }

    [Fact(DisplayName = "cylindricalProjectionTransform radius does not change scale")]
    public void CylindricalProjectionTransformRadiusDoesNotChangeScale()
    {
        Matrix4 noRotation = MatrixUtils.CreateCylindricalProjectionTransform(
            radius: 1000000.0,
            angle: 0.0,
            perspective: 0.0);

        Assert.Equal(Matrix4.Identity(), noRotation);
    }

    [Fact(DisplayName = "cylindricalProjectionTransform calculation spot check")]
    public void CylindricalProjectionTransformCalculationSpotCheck()
    {
        Matrix4 actual = MatrixUtils.CreateCylindricalProjectionTransform(radius: 100.0, angle: Math.PI / 3.0);

        double[] expected =
        [
            1.0, 0.0, 0.0, 0.0,
            0.0, 0.5, 0.8660254037844386, -0.0008660254037844386,
            0.0, -0.8660254037844386, 0.5, -0.0005,
            0.0, -86.60254037844386, -50.0, 1.05,
        ];
        for (int i = 0; i < expected.Length; i += 1)
        {
            Assert.Equal(expected[i], actual.Storage[i], 1e-10);
        }
    }

    [Fact(DisplayName = "forceToPoint")]
    public void ForceToPoint()
    {
        var forcedOffset = new Offset(20.0, -30.0);
        Matrix4 forcedTransform = MatrixUtils.ForceToPoint(forcedOffset);

        Assert.Equal(forcedOffset, MatrixUtils.TransformPoint(forcedTransform, forcedOffset));

        Assert.Equal(forcedOffset, MatrixUtils.TransformPoint(forcedTransform, Offset.Zero));

        Assert.Equal(forcedOffset, MatrixUtils.TransformPoint(forcedTransform, new Offset(1.0, 1.0)));

        Assert.Equal(forcedOffset, MatrixUtils.TransformPoint(forcedTransform, new Offset(-1.0, -1.0)));

        Assert.Equal(forcedOffset, MatrixUtils.TransformPoint(forcedTransform, new Offset(-20.0, 30.0)));

        Assert.Equal(forcedOffset, MatrixUtils.TransformPoint(forcedTransform, new Offset(-1.2344, 1422434.23)));
    }

    [Fact(DisplayName = "transformRect with no perspective (w = 1)")]
    public void TransformRectWithNoPerspectiveW1()
    {
        var rectangle20x20 = Rect.FromLTRB(10.0, 20.0, 30.0, 40.0);

        // Identity
        Assert.Equal(rectangle20x20, MatrixUtils.TransformRect(Matrix4.Identity(), rectangle20x20));

        // 2D Scaling
        Assert.Equal(
            Rect.FromLTRB(20.0, 40.0, 60.0, 80.0),
            MatrixUtils.TransformRect(Matrix4.Diagonal3Values(2.0, 2.0, 2.0), rectangle20x20));

        // Rotation
        DartMatchers.Near(
            Rect.FromLTRB(-40.0, 10.0, -20.0, 30.0),
            MatrixUtils.TransformRect(Matrix4.RotationZ(Math.PI / 2.0), rectangle20x20),
            0.00001);
    }

    [Fact(DisplayName = "transformRect with perspective (w != 1)")]
    public void TransformRectWithPerspectiveW1()
    {
        Matrix4 transform = MatrixUtils.CreateCylindricalProjectionTransform(
            radius: 10.0,
            angle: Math.PI / 8.0,
            perspective: 0.3);

        for (int i = 1; i < 10000; i++)
        {
            var rect = Rect.FromLTRB(11.0 * i, 12.0 * i, 15.0 * i, 18.0 * i);
            Rect golden = VectorWiseTransformRect(transform, rect);
            DartMatchers.Near(golden, MatrixUtils.TransformRect(transform, rect), 0.00001);
        }
    }

    private static Offset TransformPoint(Matrix4 transform, Offset point)
    {
        var position3 = new Vector3(point.Dx, point.Dy, 0.0);
        Vector3 transformed3 = transform.PerspectiveTransform(position3);
        return new Offset(transformed3.X, transformed3.Y);
    }

    private static Rect VectorWiseTransformRect(Matrix4 transform, Rect rect)
    {
        Offset point1 = TransformPoint(transform, rect.TopLeft);
        Offset point2 = TransformPoint(transform, rect.TopRight);
        Offset point3 = TransformPoint(transform, rect.BottomLeft);
        Offset point4 = TransformPoint(transform, rect.BottomRight);
        return Rect.FromLTRB(
            Min4(point1.Dx, point2.Dx, point3.Dx, point4.Dx),
            Min4(point1.Dy, point2.Dy, point3.Dy, point4.Dy),
            Max4(point1.Dx, point2.Dx, point3.Dx, point4.Dx),
            Max4(point1.Dy, point2.Dy, point3.Dy, point4.Dy));
    }

    private static double Min4(double a, double b, double c, double d)
    {
        return Math.Min(a, Math.Min(b, Math.Min(c, d)));
    }

    private static double Max4(double a, double b, double c, double d)
    {
        return Math.Max(a, Math.Max(b, Math.Max(c, d)));
    }
}
