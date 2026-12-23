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

// Dart parity source: flutter/packages/flutter/test/widgets/fractionally_sized_box_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FractionallySizedBoxUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "FractionallySizedBox")]
    public void FractionallySizedBoxTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new OverflowBox(
            minWidth: 0.0,
            maxWidth: 100.0,
            minHeight: 0.0,
            maxHeight: 100.0,
            alignment: Alignment.TopLeft,
            child: new Center(child: new FractionallySizedBox(
                widthFactor: 0.5,
                heightFactor: 0.25,
                child: new Container(key: inner)))));
        var box = (RenderBox)inner.CurrentContext!.FindRenderObject()!;
        Assert.Equal(new Size(50.0, 25.0), box.Size);
        Assert.Equal(new Offset(25.0, 37.5), box.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "FractionallySizedBox alignment")]
    public void FractionallySizedBoxAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new FractionallySizedBox(
                widthFactor: 0.5,
                heightFactor: 0.5,
                alignment: Alignment.TopRight,
                child: new Placeholder(key: inner))));
        var box = (RenderBox)inner.CurrentContext!.FindRenderObject()!;
        Assert.Equal(new Size(400.0, 300.0), box.Size);
        Assert.Equal(
            new Offset(800.0 - 400.0 / 2.0, 0.0 + 300.0 / 2.0),
            box.LocalToGlobal(box.Size.Center(Offset.Zero)));
    }

    [Fact(DisplayName = "FractionallySizedBox alignment (direction-sensitive)")]
    public void FractionallySizedBoxAlignmentDirectionSensitive()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new FractionallySizedBox(
                widthFactor: 0.5,
                heightFactor: 0.5,
                alignment: AlignmentDirectional.TopEnd,
                child: new Placeholder(key: inner))));
        var box = (RenderBox)inner.CurrentContext!.FindRenderObject()!;
        Assert.Equal(new Size(400.0, 300.0), box.Size);
        Assert.Equal(
            new Offset(0.0 + 400.0 / 2.0, 0.0 + 300.0 / 2.0),
            box.LocalToGlobal(box.Size.Center(Offset.Zero)));
    }

    [Fact(DisplayName = "OverflowBox alignment with FractionallySizedBox")]
    public void OverflowBoxAlignmentWithFractionallySizedBox()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new OverflowBox(
                minWidth: 0.0,
                maxWidth: 100.0,
                minHeight: 0.0,
                maxHeight: 100.0,
                alignment: AlignmentDirectional.TopEnd,
                child: new Center(child: new FractionallySizedBox(
                    widthFactor: 0.5,
                    heightFactor: 0.25,
                    child: new Container(key: inner))))));
        var box = (RenderBox)inner.CurrentContext!.FindRenderObject()!;
        Assert.Equal(new Size(50.0, 25.0), box.Size);
        Assert.Equal(new Offset(25.0, 37.5), box.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "FractionallySizedBox does not crash at zero area")]
    public void FractionallySizedBoxDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new FractionallySizedBox(child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<FractionallySizedBox>()));
    }
}
