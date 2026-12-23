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

// Dart parity source: flutter/packages/flutter/test/widgets/placeholder_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PlaceholderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Placeholder")]
    public void PlaceholderTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Placeholder());
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Placeholder>()).Size);
        tester.PumpWidget(new Center(child: new Placeholder()));
        Assert.Equal(new Size(800.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Placeholder>()).Size);
        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children: [new Positioned(top: 0.0, bottom: 0.0, child: new Placeholder())]));
        Assert.Equal(new Size(400.0, 600.0), tester.RenderObject<RenderBox>(Find.ByType<Placeholder>()).Size);
        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children: [new Positioned(left: 0.0, right: 0.0, child: new Placeholder())]));
        Assert.Equal(new Size(800.0, 400.0), tester.RenderObject<RenderBox>(Find.ByType<Placeholder>()).Size);
        tester.PumpWidget(new Stack(
            textDirection: TextDirection.Ltr,
            children:
            [
                new Positioned(top: 0.0, child: new Placeholder(fallbackWidth: 200.0, fallbackHeight: 300.0)),
            ]));
        Assert.Equal(new Size(200.0, 300.0), tester.RenderObject<RenderBox>(Find.ByType<Placeholder>()).Size);
    }

    [Fact(DisplayName = "Placeholder color")]
    public void PlaceholderColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Placeholder());
        PaintAssert.Paints(
            tester.RenderObject<RenderObject>(Find.ByType<Placeholder>()),
            PaintPattern.Paints.Path(color: new Color(0xFF455A64)));
        tester.PumpWidget(new Placeholder(color: new Color(0xFF00FF00)));
        PaintAssert.Paints(
            tester.RenderObject<RenderObject>(Find.ByType<Placeholder>()),
            PaintPattern.Paints.Path(color: new Color(0xFF00FF00)));
    }

    [Fact(DisplayName = "Placeholder stroke width")]
    public void PlaceholderStrokeWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Placeholder());
        PaintAssert.Paints(
            tester.RenderObject<RenderObject>(Find.ByType<Placeholder>()),
            PaintPattern.Paints.Path(strokeWidth: 2.0));
        tester.PumpWidget(new Placeholder(strokeWidth: 10.0));
        PaintAssert.Paints(
            tester.RenderObject<RenderObject>(Find.ByType<Placeholder>()),
            PaintPattern.Paints.Path(strokeWidth: 10.0));
    }

    [Fact(DisplayName = "Placeholder child widget")]
    public void PlaceholderChildWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Placeholder());
        Finds.Nothing(Find.Text("Label"));
        tester.PumpWidget(new Placeholder(child: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Text("Label"))));
        Finds.OneWidget(Find.Text("Label"));
    }

    [Fact(DisplayName = "Placeholder does not crash at zero area")]
    public void PlaceholderDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new Placeholder()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Placeholder>()));
    }
}
