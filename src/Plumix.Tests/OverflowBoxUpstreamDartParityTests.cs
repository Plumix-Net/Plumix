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

// Dart parity source: flutter/packages/flutter/test/widgets/overflow_box_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class OverflowBoxUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "OverflowBox control test")]
    public void OverflowBoxControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Align(
            alignment: Alignment.BottomRight,
            child: new SizedBox(
                width: 10.0,
                height: 20.0,
                child: new OverflowBox(
                    minWidth: 0.0,
                    maxWidth: 100.0,
                    minHeight: 0.0,
                    maxHeight: 50.0,
                    child: new Container(key: inner)))));
        var box = (RenderBox)inner.CurrentContext!.FindRenderObject()!;
        Assert.Equal(new Offset(745.0, 565.0), box.LocalToGlobal(Offset.Zero));
        Assert.Equal(new Size(100.0, 50.0), box.Size);
    }

    [Theory(DisplayName =
        "when fit is OverflowBoxFit.deferToChild OverflowBox behavior with long and short content contentSuperLong=X")]
    [InlineData(false)]
    [InlineData(true)]
    public void ContentSuperLongX(bool contentSuperLong)
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);

        var child = new Column(
            mainAxisSize: MainAxisSize.Min,
            children: [new SizedBox(width: 100.0, height: contentSuperLong ? 10000.0 : 100.0)]);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                children:
                [
                    new Container(
                        key: key,
                        child: new OverflowBox(maxHeight: 1000000.0, fit: OverflowBoxFit.DeferToChild, child: child)),
                ])));

        Assert.Equal(contentSuperLong ? 600 : 100, tester.GetBottomLeft(Find.ByKey(key)).Dy);
    }

    [Fact(DisplayName = "when fit is OverflowBoxFit.deferToChild no child")]
    public void NoChild()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(
                children:
                [
                    new Container(
                        key: key,
                        child: new OverflowBox(maxHeight: 1000000.0, fit: OverflowBoxFit.DeferToChild)),
                ])));

        Assert.Equal(0.0, tester.GetBottomLeft(Find.ByKey(key)).Dy);
    }

    [DebugOnlyFact(DisplayName = "OverflowBox implements debugFillProperties")]
    public void OverflowBoxImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new OverflowBox(minWidth: 1.0, maxWidth: 2.0, minHeight: 3.0, maxHeight: 4.0).DebugFillProperties(builder);
        List<string> description = builder.Properties.Where(n => !n.IsFiltered(DiagnosticLevel.Info)).Select(
            n => n.ToString()).ToList();
        Assert.Equal(
            (string[])
            [
                "alignment: Alignment.center",
                "minWidth: 1.0",
                "maxWidth: 2.0",
                "minHeight: 3.0",
                "maxHeight: 4.0",
                "fit: max",
            ],
            description);
    }

    [Fact(DisplayName = "SizedOverflowBox alignment")]
    public void SizedOverflowBoxAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Center(child: new SizedOverflowBox(
                size: new Size(100.0, 100.0),
                alignment: Alignment.TopRight,
                child: new SizedBox(height: 50.0, width: 50.0, key: inner)))));
        var box = (RenderBox)inner.CurrentContext!.FindRenderObject()!;
        Assert.Equal(new Size(50.0, 50.0), box.Size);
        Assert.Equal(
            new Offset((800.0 - 100.0) / 2.0 + 100.0 - 50.0 / 2.0, (600.0 - 100.0) / 2.0 + 0.0 + 50.0 / 2.0),
            box.LocalToGlobal(box.Size.Center(Offset.Zero)));
    }

    [Fact(DisplayName = "SizedOverflowBox alignment (direction-sensitive)")]
    public void SizedOverflowBoxAlignmentDirectionSensitive()
    {
        using FrameworkDartTester tester = CreateTester();
        var inner = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Center(child: new SizedOverflowBox(
                size: new Size(100.0, 100.0),
                alignment: AlignmentDirectional.BottomStart,
                child: new SizedBox(height: 50.0, width: 50.0, key: inner)))));
        var box = (RenderBox)inner.CurrentContext!.FindRenderObject()!;
        Assert.Equal(new Size(50.0, 50.0), box.Size);
        Assert.Equal(
            new Offset((800.0 - 100.0) / 2.0 + 100.0 - 50.0 / 2.0, (600.0 - 100.0) / 2.0 + 100.0 - 50.0 / 2.0),
            box.LocalToGlobal(box.Size.Center(Offset.Zero)));
    }

    [Fact(DisplayName = "SizedOverflowBox does not crash at zero area")]
    public void SizedOverflowBoxDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedOverflowBox(size: new Size(100.0, 100.0), child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<SizedOverflowBox>()));
    }
}
