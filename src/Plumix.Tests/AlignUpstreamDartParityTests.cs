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

// Dart parity source: flutter/packages/flutter/test/widgets/align_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AlignUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Align smoke test")]
    public void AlignSmokeTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Align(alignment: new Alignment(0.50, 0.50), child: new Container()));

        tester.PumpWidget(new Align(child: new Container()));

        tester.PumpWidget(new Align(alignment: Alignment.TopLeft));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Align(alignment: AlignmentDirectional.TopStart)));
        tester.PumpWidget(new Align(alignment: Alignment.TopLeft));
    }

    [Fact(DisplayName = "Align control test (LTR)")]
    public void AlignControlTestLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(
                alignment: AlignmentDirectional.TopStart,
                child: new SizedBox(width: 100.0, height: 80.0))));

        Assert.Equal(0.0, tester.GetTopLeft(Find.ByType<SizedBox>()).Dx);
        Assert.Equal(100.0, tester.GetBottomRight(Find.ByType<SizedBox>()).Dx);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(alignment: Alignment.TopLeft, child: new SizedBox(width: 100.0, height: 80.0))));

        Assert.Equal(0.0, tester.GetTopLeft(Find.ByType<SizedBox>()).Dx);
        Assert.Equal(100.0, tester.GetBottomRight(Find.ByType<SizedBox>()).Dx);
    }

    [Fact(DisplayName = "Align control test (RTL)")]
    public void AlignControlTestRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Align(
                alignment: AlignmentDirectional.TopStart,
                child: new SizedBox(width: 100.0, height: 80.0))));

        Assert.Equal(700.0, tester.GetTopLeft(Find.ByType<SizedBox>()).Dx);
        Assert.Equal(800.0, tester.GetBottomRight(Find.ByType<SizedBox>()).Dx);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Align(alignment: Alignment.TopLeft, child: new SizedBox(width: 100.0, height: 80.0))));

        Assert.Equal(0.0, tester.GetTopLeft(Find.ByType<SizedBox>()).Dx);
        Assert.Equal(100.0, tester.GetBottomRight(Find.ByType<SizedBox>()).Dx);
    }

    [Fact(DisplayName = "Shrink wraps in finite space")]
    public void ShrinkWrapsInFiniteSpace()
    {
        using FrameworkDartTester tester = CreateTester();
        var alignKey = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new SingleChildScrollView(child: new Align(
            key: alignKey,
            child: new SizedBox(width: 10.0, height: 10.0))));

        Size size = alignKey.CurrentContext!.Size!.Value;
        Assert.Equal(800.0, size.Width);
        Assert.Equal(10.0, size.Height);
    }
}
