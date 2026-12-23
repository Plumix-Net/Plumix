using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/gestures/lsq_solver_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LsqSolverUpstreamDartParityTests : UpstreamDartTestBase
{
    private static bool Approx(double value, double expectation)
    {
        const double eps = 1e-6;
        return Math.Abs((value - expectation)) < eps;
    }

    [Fact(DisplayName = "Least-squares fit: linear polynomial to line")]
    public void LeastSquaresFitLinearPolynomialToLine()
    {
        List<double> x = [0.0, 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0];
        List<double> y = [1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0];
        List<double> w = [1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0];

        var solver = new LeastSquaresSolver(x, y, w);
        PolynomialFit fit = solver.Solve(1)!;

        Assert.Equal(2, fit.Coefficients.Length);
        Assert.True(Approx(fit.Coefficients[0], 1.0));
        Assert.True(Approx(fit.Coefficients[1], 0.0));
        Assert.True(Approx(fit.Confidence, 1.0));
    }

    [Fact(DisplayName = "Least-squares fit: linear polynomial to sloped line")]
    public void LeastSquaresFitLinearPolynomialToSlopedLine()
    {
        List<double> x = [0.0, 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0];
        List<double> y = [1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0];
        List<double> w = [1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0];

        var solver = new LeastSquaresSolver(x, y, w);
        PolynomialFit fit = solver.Solve(1)!;

        Assert.Equal(2, fit.Coefficients.Length);
        Assert.True(Approx(fit.Coefficients[0], 1.0));
        Assert.True(Approx(fit.Coefficients[1], 1.0));
        Assert.True(Approx(fit.Confidence, 1.0));
    }

    [Fact(DisplayName = "Least-squares fit: quadratic polynomial to line")]
    public void LeastSquaresFitQuadraticPolynomialToLine()
    {
        List<double> x = [0.0, 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0];
        List<double> y = [1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0];
        List<double> w = [1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0];

        var solver = new LeastSquaresSolver(x, y, w);
        PolynomialFit fit = solver.Solve(2)!;

        Assert.Equal(3, fit.Coefficients.Length);
        Assert.True(Approx(fit.Coefficients[0], 1.0));
        Assert.True(Approx(fit.Coefficients[1], 0.0));
        Assert.True(Approx(fit.Coefficients[2], 0.0));
        Assert.True(Approx(fit.Confidence, 1.0));
    }

    [Fact(DisplayName = "Least-squares fit: quadratic polynomial to sloped line")]
    public void LeastSquaresFitQuadraticPolynomialToSlopedLine()
    {
        List<double> x = [0.0, 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0];
        List<double> y = [1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0];
        List<double> w = [1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0];

        var solver = new LeastSquaresSolver(x, y, w);
        PolynomialFit fit = solver.Solve(2)!;

        Assert.Equal(3, fit.Coefficients.Length);
        Assert.True(Approx(fit.Coefficients[0], 1.0));
        Assert.True(Approx(fit.Coefficients[1], 1.0));
        Assert.True(Approx(fit.Coefficients[2], 0.0));
        Assert.True(Approx(fit.Confidence, 1.0));
    }

    [Fact(DisplayName = "Least-squares fit: toString")]
    public void LeastSquaresFitToString()
    {
        var fit = new PolynomialFit(2);
        fit.Coefficients[0] = 123.45;
        fit.Coefficients[1] = 54.321;
        fit.Coefficients[2] = 1.3579;
        fit.Confidence = 0.9876;
        Assert.Equal("PolynomialFit([123, 54.3, 1.36], confidence: 0.988)", fit.ToString());
    }
}
