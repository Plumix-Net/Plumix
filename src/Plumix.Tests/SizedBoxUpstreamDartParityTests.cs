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

// Dart parity source: flutter/packages/flutter/test/widgets/sized_box_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SizedBoxUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "SizedBox constructors")]
    public void SizedBoxConstructors()
    {
        using FrameworkDartTester tester = CreateTester();
        var a = new SizedBox();
        Assert.Null(a.Width);
        Assert.Null(a.Height);

        var b = new SizedBox(width: 10.0);
        Assert.Equal(10.0, b.Width);
        Assert.Null(b.Height);

        var c = new SizedBox(width: 10.0, height: 20.0);
        Assert.Equal(10.0, c.Width);
        Assert.Equal(20.0, c.Height);

        var d = SizedBox.FromSize();
        Assert.Null(d.Width);
        Assert.Null(d.Height);

        var e = SizedBox.FromSize(size: new Size(1.0, 2.0));
        Assert.Equal(1.0, e.Width);
        Assert.Equal(2.0, e.Height);

        var f = SizedBox.Expand();
        Assert.Equal(double.PositiveInfinity, f.Width);
        Assert.Equal(double.PositiveInfinity, f.Height);

        var g = SizedBox.Shrink();
        Assert.Equal(0.0, g.Width);
        Assert.Equal(0.0, g.Height);
    }

    [Fact(DisplayName = "SizedBox - no child")]
    public void SizedBoxNoChild()
    {
        using FrameworkDartTester tester = CreateTester();
        var patient = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Center(child: new SizedBox(key: patient)));
        Assert.Equal(Size.Zero, patient.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: new SizedBox(key: patient, height: 0.0)));
        Assert.Equal(Size.Zero, patient.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: SizedBox.Shrink(key: patient)));
        Assert.Equal(Size.Zero, patient.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: new SizedBox(key: patient, width: 100.0, height: 100.0)));
        Assert.Equal(new Size(100.0, 100.0), patient.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: new SizedBox(key: patient, width: 1000.0, height: 1000.0)));
        Assert.Equal(new Size(800.0, 600.0), patient.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: SizedBox.Expand(key: patient)));
        Assert.Equal(new Size(800.0, 600.0), patient.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: SizedBox.Shrink(key: patient)));
        Assert.Equal(Size.Zero, patient.CurrentContext!.Size);
    }

    [Fact(DisplayName = "SizedBox - container child")]
    public void SizedBoxContainerChild()
    {
        using FrameworkDartTester tester = CreateTester();
        var patient = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Center(child: new SizedBox(key: patient, child: new Container())));
        Assert.Equal(new Size(800.0, 600.0), patient.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: new SizedBox(key: patient, height: 0.0, child: new Container())));
        Assert.Equal(new Size(800.0, 0.0), patient.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: SizedBox.Shrink(key: patient, child: new Container())));
        Assert.Equal(Size.Zero, patient.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: new SizedBox(
            key: patient,
            width: 100.0,
            height: 100.0,
            child: new Container())));
        Assert.Equal(new Size(100.0, 100.0), patient.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: new SizedBox(
            key: patient,
            width: 1000.0,
            height: 1000.0,
            child: new Container())));
        Assert.Equal(new Size(800.0, 600.0), patient.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: SizedBox.Expand(key: patient, child: new Container())));
        Assert.Equal(new Size(800.0, 600.0), patient.CurrentContext!.Size);

        tester.PumpWidget(new Center(child: SizedBox.Shrink(key: patient, child: new Container())));
        Assert.Equal(Size.Zero, patient.CurrentContext!.Size);
    }

    [Fact(DisplayName = "SizedBox.square tests")]
    public void SizedBoxSquareTests()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(SizedBox.Square(dimension: 100.0, child: SizedBox.Shrink()));

        Assert.Equal(
            BoxConstraints.Tight(Size.Square(100.0)),
            tester.RenderObject<RenderConstrainedBox>(Find.ByType<SizedBox>().First).AdditionalConstraints);
    }

    [Fact(DisplayName = "SizedBox does not crash at zero area")]
    public void SizedBoxDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SizedBox>()));
    }
}
