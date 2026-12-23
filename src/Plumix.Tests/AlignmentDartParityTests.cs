using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/painting/alignment_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AlignmentDartParityTests
{
    [Fact(DisplayName = "Alignment control test")]
    public void AlignmentControlTest()
    {
        var alignment = new Alignment(0.5, 0.25);

        DartMatchers.HasOneLineDescription(alignment.ToString());
        Assert.Equal(new Alignment(0.5, 0.25).GetHashCode(), alignment.GetHashCode());

        Assert.Equal(new Alignment(0.25, 0.125), alignment / 2.0);
        Assert.Equal(Alignment.Center, alignment.TruncateDivide(2.0));
        Assert.Equal(new Alignment(0.5, 0.25), alignment % 5.0);
    }

    [Fact(DisplayName = "Alignment.lerp()")]
    public void AlignmentLerp()
    {
        Alignment a = Alignment.TopLeft;
        Alignment b = Alignment.TopCenter;
        Assert.Equal(new Alignment(-0.75, -1.0), Alignment.Lerp(a, b, 0.25));

        Assert.Null(Alignment.Lerp(null, null, 0.25));
        Assert.Equal(new Alignment(0.0, -0.25), Alignment.Lerp(null, b, 0.25));
        Assert.Equal(new Alignment(-0.75, -0.75), Alignment.Lerp(a, null, 0.25));
    }

    [Fact(DisplayName = "Alignment.lerp identical a,b")]
    public void AlignmentLerpIdenticalAB()
    {
        Assert.Null(Alignment.Lerp(null, null, 0.0));
        Alignment alignment = Alignment.TopLeft;
        Assert.Equal(alignment, Alignment.Lerp(alignment, alignment, 0.5));
    }

    [Fact(DisplayName = "AlignmentGeometry.lerp identical a,b")]
    public void AlignmentGeometryLerpIdenticalAB()
    {
        Assert.Null(AlignmentGeometry.Lerp(null, null, 0.0));
        AlignmentGeometry alignment = Alignment.TopLeft;
        Assert.Equal(alignment, AlignmentGeometry.Lerp(alignment, alignment, 0.5));
    }

    [Fact(DisplayName = "AlignmentDirectional.lerp identical a,b")]
    public void AlignmentDirectionalLerpIdenticalAB()
    {
        Assert.Null(AlignmentDirectional.Lerp(null, null, 0.0));
        AlignmentDirectional alignment = AlignmentDirectional.TopStart;
        Assert.Equal(alignment, AlignmentDirectional.Lerp(alignment, alignment, 0.5));
    }

    [Fact(DisplayName = "AlignmentGeometry invariants")]
    public void AlignmentGeometryInvariants()
    {
        AlignmentDirectional topStart = AlignmentDirectional.TopStart;
        AlignmentDirectional topEnd = AlignmentDirectional.TopEnd;
        Alignment center = Alignment.Center;
        Alignment topLeft = Alignment.TopLeft;
        Alignment topRight = Alignment.TopRight;
        List<double> numbers = [0.0, 1.0, -1.0, 2.0, 0.25, 0.5, 100.0, -999.75];

        Assert.Equal(center, (topEnd * 0.0).Add(topRight * 0.0));
        Assert.Equal((topEnd * 0.0).Add(topRight * 0.0), topEnd.Add(topRight) * 0.0);
        Assert.Equal(topLeft.Add(topStart), topStart.Add(topLeft));
        Assert.Equal(
            (topStart.Resolve(TextDirection.Ltr)) + topLeft,
            topStart.Add(topLeft).Resolve(TextDirection.Ltr));
        Assert.Equal(
            (topStart.Resolve(TextDirection.Rtl)) + topLeft,
            topStart.Add(topLeft).Resolve(TextDirection.Rtl));
        Assert.Equal(
            topStart.Resolve(TextDirection.Ltr).Add(topLeft),
            topStart.Add(topLeft).Resolve(TextDirection.Ltr));
        Assert.Equal(
            topStart.Resolve(TextDirection.Rtl).Add(topLeft),
            topStart.Add(topLeft).Resolve(TextDirection.Rtl));
        Assert.Equal(topLeft, topStart.Resolve(TextDirection.Ltr));
        Assert.Equal(topRight, topStart.Resolve(TextDirection.Rtl));
        Assert.Equal<AlignmentGeometry>(center, topEnd * 0.0);
        Assert.Equal(center, topLeft * 0.0);
        Assert.Equal(topStart, topStart * 1.0);
        Assert.Equal(topEnd, topEnd * 1.0);
        Assert.Equal(topLeft, topLeft * 1.0);
        Assert.Equal(topRight, topRight * 1.0);
        foreach (double n in numbers)
        {
            Assert.Equal(topStart * (n + 1.0), (topStart * n).Add(topStart));
            Assert.Equal(topEnd * (n + 1.0), (topEnd * n).Add(topEnd));
            foreach (double m in numbers)
            {
                Assert.Equal(topStart * (n + m), (topStart * n).Add(topStart * m));
            }
        }
        Assert.Equal(topStart * 3.0, topStart + topStart + topStart);
        // without using "add"
        foreach (TextDirection x in Enum.GetValues<TextDirection>())
        {
            Assert.Equal(center.Add(center).Resolve(x), (topEnd * 0.0).Add(topRight * 0.0).Resolve(x));
            Assert.Equal(center.Add(topLeft).Resolve(x), (topEnd * 0.0).Add(topLeft).Resolve(x));
            Assert.Equal(center.Resolve(x).Add(topLeft.Resolve(x)), (topEnd * 0.0).Resolve(x).Add(topLeft.Resolve(x)));
            Assert.Equal(center.Resolve(x).Add(topLeft), (topEnd * 0.0).Resolve(x).Add(topLeft));
            Assert.Equal(center.Resolve(x), (topEnd * 0.0).Resolve(x));
        }
        Assert.NotEqual<AlignmentGeometry>(topLeft, topStart);
        Assert.NotEqual<AlignmentGeometry>(topLeft, topEnd);
        Assert.NotEqual<AlignmentGeometry>(topRight, topStart);
        Assert.NotEqual<AlignmentGeometry>(topRight, topEnd);
        Assert.NotEqual<AlignmentGeometry>(topLeft, topStart.Add(topLeft));
        Assert.NotEqual<AlignmentGeometry>(topStart, topStart.Add(topLeft));
    }

    [Fact(DisplayName = "AlignmentGeometry.resolve()")]
    public void AlignmentGeometryResolve()
    {
        Assert.Equal(new Alignment(0.25, 0.3), new AlignmentDirectional(0.25, 0.3).Resolve(TextDirection.Ltr));
        Assert.Equal(new Alignment(-0.25, 0.3), new AlignmentDirectional(0.25, 0.3).Resolve(TextDirection.Rtl));
        Assert.Equal(new Alignment(-0.25, 0.3), new AlignmentDirectional(-0.25, 0.3).Resolve(TextDirection.Ltr));
        Assert.Equal(new Alignment(0.25, 0.3), new AlignmentDirectional(-0.25, 0.3).Resolve(TextDirection.Rtl));
        Assert.Equal(new Alignment(1.25, 0.3), new AlignmentDirectional(1.25, 0.3).Resolve(TextDirection.Ltr));
        Assert.Equal(new Alignment(-1.25, 0.3), new AlignmentDirectional(1.25, 0.3).Resolve(TextDirection.Rtl));
        Assert.Equal(new Alignment(0.5, -0.3), new AlignmentDirectional(0.5, -0.3).Resolve(TextDirection.Ltr));
        Assert.Equal(new Alignment(-0.5, -0.3), new AlignmentDirectional(0.5, -0.3).Resolve(TextDirection.Rtl));
        Assert.Equal(Alignment.Center, AlignmentDirectional.Center.Resolve(TextDirection.Ltr));
        Assert.Equal(Alignment.Center, AlignmentDirectional.Center.Resolve(TextDirection.Rtl));
        Assert.Equal(Alignment.BottomRight, AlignmentDirectional.BottomEnd.Resolve(TextDirection.Ltr));
        Assert.Equal(Alignment.BottomLeft, AlignmentDirectional.BottomEnd.Resolve(TextDirection.Rtl));
        Assert.Equal(new AlignmentDirectional(1.0, 2.0), new AlignmentDirectional(1.0, 2.0));
        Assert.NotEqual(new AlignmentDirectional(2.0, 1.0), new AlignmentDirectional(1.0, 2.0));
        Assert.Equal(
            AlignmentDirectional.CenterEnd.Resolve(TextDirection.Rtl),
            AlignmentDirectional.CenterStart.Resolve(TextDirection.Ltr));
        Assert.NotEqual(
            AlignmentDirectional.CenterEnd.Resolve(TextDirection.Ltr),
            AlignmentDirectional.CenterStart.Resolve(TextDirection.Ltr));
        Assert.NotEqual(
            AlignmentDirectional.CenterEnd.Resolve(TextDirection.Rtl),
            AlignmentDirectional.CenterEnd.Resolve(TextDirection.Ltr));
    }

    [Fact(DisplayName = "AlignmentGeometry.lerp ad hoc tests")]
    public void AlignmentGeometryLerpAdHocTests()
    {
        AlignmentGeometry mixed1 = new Alignment(10.0, 20.0).Add(new AlignmentDirectional(30.0, 50.0));
        AlignmentGeometry mixed2 = new Alignment(70.0, 110.0).Add(new AlignmentDirectional(130.0, 170.0));
        AlignmentGeometry mixed3 = new Alignment(25.0, 42.5).Add(new AlignmentDirectional(55.0, 80.0));

        foreach (TextDirection direction in Enum.GetValues<TextDirection>())
        {
            Assert.Equal(
                mixed1.Resolve(direction),
                AlignmentGeometry.Lerp(mixed1, mixed2, 0.0)!.Value.Resolve(direction));
            Assert.Equal(
                mixed2.Resolve(direction),
                AlignmentGeometry.Lerp(mixed1, mixed2, 1.0)!.Value.Resolve(direction));
            Assert.Equal(
                mixed3.Resolve(direction),
                AlignmentGeometry.Lerp(mixed1, mixed2, 0.25)!.Value.Resolve(direction));
        }
    }

    [Fact(DisplayName = "lerp commutes with resolve")]
    public void LerpCommutesWithResolve()
    {
        List<AlignmentGeometry?> offsets =
        [
            Alignment.TopLeft,
            Alignment.TopCenter,
            Alignment.TopRight,
            AlignmentDirectional.TopStart,
            AlignmentDirectional.TopCenter,
            AlignmentDirectional.TopEnd,
            Alignment.CenterLeft,
            Alignment.Center,
            Alignment.CenterRight,
            AlignmentDirectional.CenterStart,
            AlignmentDirectional.Center,
            AlignmentDirectional.CenterEnd,
            Alignment.BottomLeft,
            Alignment.BottomCenter,
            Alignment.BottomRight,
            AlignmentDirectional.BottomStart,
            AlignmentDirectional.BottomCenter,
            AlignmentDirectional.BottomEnd,
            new Alignment(-1.0, 0.65),
            new AlignmentDirectional(-1.0, 0.45),
            new AlignmentDirectional(0.125, 0.625),
            new Alignment(0.25, 0.875),
            new Alignment(0.0625, 0.5625).Add(new AlignmentDirectional(0.1875, 0.6875)),
            new AlignmentDirectional(2.0, 3.0),
            new Alignment(2.0, 3.0),
            new Alignment(2.0, 3.0).Add(new AlignmentDirectional(5.0, 3.0)),
            new Alignment(10.0, 20.0).Add(new AlignmentDirectional(30.0, 50.0)),
            new Alignment(70.0, 110.0).Add(new AlignmentDirectional(130.0, 170.0)),
            new Alignment(25.0, 42.5).Add(new AlignmentDirectional(55.0, 80.0)),
            null,
        ];

        List<double> times = [0.25, 0.5, 0.75];

        foreach (TextDirection direction in Enum.GetValues<TextDirection>())
        {
            Alignment defaultValue = AlignmentDirectional.Center.Resolve(direction);
            foreach (var a in offsets)
            {
                Alignment resolvedA = a?.Resolve(direction) ?? defaultValue;
                foreach (var b in offsets)
                {
                    Alignment resolvedB = b?.Resolve(direction) ?? defaultValue;
                    ApproxExpect(Alignment.Lerp(resolvedA, resolvedB, 0.0)!.Value, resolvedA);
                    ApproxExpect(Alignment.Lerp(resolvedA, resolvedB, 1.0)!.Value, resolvedB);
                    ApproxExpect((AlignmentGeometry.Lerp(a, b, 0.0) ?? defaultValue).Resolve(direction), resolvedA);
                    ApproxExpect((AlignmentGeometry.Lerp(a, b, 1.0) ?? defaultValue).Resolve(direction), resolvedB);
                    foreach (double t in times)
                    {
                        Assert.True(t > 0.0);
                        Assert.True(t < 1.0);
                        Alignment value = (AlignmentGeometry.Lerp(a, b, t) ?? defaultValue).Resolve(direction);
                        ApproxExpect(value, Alignment.Lerp(resolvedA, resolvedB, t)!.Value);
                        double minDX = Math.Min(resolvedA.X, resolvedB.X);
                        double maxDX = Math.Max(resolvedA.X, resolvedB.X);
                        double minDY = Math.Min(resolvedA.Y, resolvedB.Y);
                        double maxDY = Math.Max(resolvedA.Y, resolvedB.Y);
                        Assert.InRange(value.X, minDX, maxDX);
                        Assert.InRange(value.Y, minDY, maxDY);
                    }
                }
            }
        }
    }

    [Fact(DisplayName = "AlignmentGeometry add/subtract")]
    public void AlignmentGeometryAddSubtract()
    {
        AlignmentGeometry directional = new AlignmentDirectional(1.0, 2.0);
        AlignmentGeometry normal = new Alignment(3.0, 5.0);
        Assert.Equal(new Alignment(4.0, 7.0), directional.Add(normal).Resolve(TextDirection.Ltr));
        Assert.Equal(new Alignment(2.0, 7.0), directional.Add(normal).Resolve(TextDirection.Rtl));
        Assert.Equal(normal * 2.0, normal.Add(normal));
        Assert.Equal(directional * 2.0, directional.Add(directional));
    }

    [Fact(DisplayName = "AlignmentGeometry operators")]
    public void AlignmentGeometryOperators()
    {
        Assert.Equal(new AlignmentDirectional(2.0, 4.0), new AlignmentDirectional(1.0, 2.0) * 2.0);
        Assert.Equal(new AlignmentDirectional(0.5, 1.0), new AlignmentDirectional(1.0, 2.0) / 2.0);
        Assert.Equal(AlignmentDirectional.CenterEnd, new AlignmentDirectional(1.0, 2.0) % 2.0);
        Assert.Equal(AlignmentDirectional.BottomCenter, new AlignmentDirectional(1.0, 2.0).TruncateDivide(2.0));
        foreach (TextDirection direction in Enum.GetValues<TextDirection>())
        {
            Assert.Equal(
                new AlignmentDirectional(2.0, 4.0).Resolve(direction),
                Alignment.Center.Add(new AlignmentDirectional(1.0, 2.0) * 2.0).Resolve(direction));
            Assert.Equal(
                new AlignmentDirectional(0.5, 1.0).Resolve(direction),
                Alignment.Center.Add(new AlignmentDirectional(1.0, 2.0) / 2.0).Resolve(direction));
            Assert.Equal(
                AlignmentDirectional.CenterEnd.Resolve(direction),
                Alignment.Center.Add(new AlignmentDirectional(1.0, 2.0) % 2.0).Resolve(direction));
            Assert.Equal(
                AlignmentDirectional.BottomCenter.Resolve(direction),
                Alignment.Center.Add(new AlignmentDirectional(1.0, 2.0).TruncateDivide(2.0)).Resolve(direction));
        }
        Assert.Equal(new Alignment(2.0, 4.0), new Alignment(1.0, 2.0) * 2.0);
        Assert.Equal(new Alignment(0.5, 1.0), new Alignment(1.0, 2.0) / 2.0);
        Assert.Equal(Alignment.CenterRight, new Alignment(1.0, 2.0) % 2.0);
        Assert.Equal(Alignment.BottomCenter, new Alignment(1.0, 2.0).TruncateDivide(2.0));
    }

    [Fact(DisplayName = "AlignmentGeometry operators")]
    public void AlignmentGeometryOperators2()
    {
        Assert.Equal(new Alignment(4.0, 7.0), new Alignment(1.0, 2.0) + new Alignment(3.0, 5.0));
        Assert.Equal(new Alignment(-2.0, -3.0), new Alignment(1.0, 2.0) - new Alignment(3.0, 5.0));
        Assert.Equal(
            new AlignmentDirectional(4.0, 7.0),
            new AlignmentDirectional(1.0, 2.0) + new AlignmentDirectional(3.0, 5.0));
        Assert.Equal(
            new AlignmentDirectional(-2.0, -3.0),
            new AlignmentDirectional(1.0, 2.0) - new AlignmentDirectional(3.0, 5.0));
    }

    [Fact(DisplayName = "AlignmentGeometry toString")]
    public void AlignmentGeometryToString()
    {
        Assert.Equal("Alignment(1.0, 2.0)", new Alignment(1.0001, 2.0001).ToString());
        Assert.Equal("Alignment.center", Alignment.Center.ToString());
        Assert.Equal(
            "Alignment.bottomLeft + AlignmentDirectional.centerEnd",
            Alignment.BottomLeft.Add(AlignmentDirectional.CenterEnd).ToString());
        Assert.Equal("Alignment(0.0, 0.0)", new Alignment(0.0001, 0.0001).ToString());
        Assert.Equal("Alignment.center", Alignment.Center.ToString());
        Assert.Equal("AlignmentDirectional.center", AlignmentDirectional.Center.ToString());
        Assert.Equal(
            "Alignment(1.0, 2.0) + AlignmentDirectional.centerEnd",
            Alignment.BottomRight.Add(AlignmentDirectional.BottomEnd).ToString());
    }

    [Fact(DisplayName = "AlignmentGeometry factories")]
    public void AlignmentGeometryFactories()
    {
        Assert.Equal(new Alignment(4.0, 5.0), AlignmentGeometry.Xy(4.0, 5.0));
        Assert.Equal(new AlignmentDirectional(4.0, 5.0), AlignmentGeometry.Directional(4.0, 5.0));
    }

    [Fact(DisplayName = "AlignmentGeometry static members")]
    public void AlignmentGeometryStaticMembers()
    {
        Assert.Equal(Alignment.TopLeft, AlignmentGeometry.TopLeft);
        Assert.Equal(Alignment.TopCenter, AlignmentGeometry.TopCenter);
        Assert.Equal(Alignment.TopRight, AlignmentGeometry.TopRight);
        Assert.Equal(AlignmentDirectional.TopStart, AlignmentGeometry.TopStart);
        Assert.Equal(AlignmentDirectional.TopEnd, AlignmentGeometry.TopEnd);
        Assert.Equal(Alignment.CenterLeft, AlignmentGeometry.CenterLeft);
        Assert.Equal(Alignment.Center, AlignmentGeometry.Center);
        Assert.Equal(Alignment.CenterRight, AlignmentGeometry.CenterRight);
        Assert.Equal(AlignmentDirectional.CenterStart, AlignmentGeometry.CenterStart);
        Assert.Equal(AlignmentDirectional.CenterEnd, AlignmentGeometry.CenterEnd);
        Assert.Equal(Alignment.BottomLeft, AlignmentGeometry.BottomLeft);
        Assert.Equal(Alignment.BottomCenter, AlignmentGeometry.BottomCenter);
        Assert.Equal(Alignment.BottomRight, AlignmentGeometry.BottomRight);
        Assert.Equal(AlignmentDirectional.BottomStart, AlignmentGeometry.BottomStart);
        Assert.Equal(AlignmentDirectional.BottomEnd, AlignmentGeometry.BottomEnd);
    }

    [DebugOnlyFact(DisplayName = "AlignmentDirectional.resolve with null TextDirection asserts")]
    public void AlignmentDirectionalResolveWithNullTextDirectionAsserts()
    {
        var alignmentDirectional = new AlignmentDirectional(1.0, 2.0);

        Assert.ThrowsAny<FlutterError>(() => alignmentDirectional.Resolve(null));
    }

    [DebugOnlyFact(DisplayName = "AlignmentDirectional.resolve with null TextDirection asserts")]
    public void AlignmentDirectionalResolveWithNullTextDirectionAsserts2()
    {
        var a = new Alignment(5.0, 6.0);
        var b = new AlignmentDirectional(15.0, 16.0);

        Assert.ThrowsAny<FlutterError>(() => a.Add(b).Resolve(null));
    }

    private static void ApproxExpect(Alignment a, Alignment b)
    {
        Assert.Equal(b.X, a.X, 1e-10);
        Assert.Equal(b.Y, a.Y, 1e-10);
    }
}
