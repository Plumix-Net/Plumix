using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/grid_tile.dart
// Mirrors material-ui-src/test/grid_title_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class GridTileDartParityTests : IDisposable
{
    public GridTileDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
    }

    public void Dispose()
    {
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static FrameworkDartTester CreateTester() =>
        new(fakeGestureTimers: true, semanticsEnabled: true, registerTestTextInput: true);

    // Flutter: 'GridTile with header and footer sizes itself to its child when the width is unbounded'
    [Fact]
    public void SizesItselfToItsChildWhenTheWidthIsUnbounded()
    {
        // Regression test for https://github.com/flutter/flutter/issues/82055
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: new SizedBox(
                    height: 100.0,
                    child: ListView.Builder(
                        scrollDirection: Axis.Horizontal,
                        itemCount: 1,
                        itemBuilder: (_, _) => new GridTile(
                            header: new Text("Header"),
                            footer: new Text("Footer"),
                            child: new Container(height: 100.0, width: 80.0, color: Colors.Red)))))));

        Assert.Null(tester.TakeException());
        Assert.Equal(new Size(80.0, 100.0), tester.GetSize(Find.ByType<GridTile>()));
        Finds.OneWidget(Find.Text("Header"));
        Finds.OneWidget(Find.Text("Footer"));
    }

    // Flutter: 'GridTile child fills the tile when the constraints are tight'
    [Fact]
    public void ChildFillsTheTileWhenTheConstraintsAreTight()
    {
        using FrameworkDartTester tester = CreateTester();
        Key childKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: new SizedBox(
                    width: 200.0,
                    height: 150.0,
                    child: new GridTile(
                        header: new Text("Header"),
                        footer: new Text("Footer"),
                        child: new ColoredBox(Colors.Red, key: childKey))))));

        Assert.Equal(new Size(200.0, 150.0), tester.GetSize(Find.ByType<GridTile>()));
        Assert.Equal(new Size(200.0, 150.0), tester.GetSize(Find.ByKey(childKey)));
    }

    // Flutter: 'GridTile child fills the tile when the constraints are bounded but loose'
    [Fact]
    public void ChildFillsTheTileWhenTheConstraintsAreBoundedButLoose()
    {
        using FrameworkDartTester tester = CreateTester();
        Key childKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: new ConstrainedBox(
                    new BoxConstraints(MaxWidth: 200.0, MaxHeight: 150.0),
                    new GridTile(
                        header: new Text("Header"),
                        footer: new Text("Footer"),
                        child: new Container(key: childKey, width: 80.0, height: 100.0, color: Colors.Red))))));

        Assert.Equal(new Size(200.0, 150.0), tester.GetSize(Find.ByType<GridTile>()));
        Assert.Equal(new Size(200.0, 150.0), tester.GetSize(Find.ByKey(childKey)));
    }

    // Flutter: 'GridTile dry baseline matches its baseline when the constraints are bounded but loose'
    [Fact]
    public void DryBaselineMatchesItsBaselineWhenTheConstraintsAreBoundedButLoose()
    {
        using FrameworkDartTester tester = CreateTester();
        var constraints = new BoxConstraints(MaxWidth: 200.0, MaxHeight: 150.0);
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: new ConstrainedBox(
                    constraints,
                    new GridTile(
                        footer: new Text("Footer"),
                        // Shrink-wraps the text vertically under loose constraints, but centers it
                        // vertically when forced to fill the tile.
                        child: new Align(
                            alignment: Alignment.CenterLeft,
                            heightFactor: 1.0,
                            child: new Text("X")))))));

        // The tile's baseline is the baseline of the child's text, which is above the footer's.
        RenderBox text = tester.RenderObject<RenderBox>(Find.Text("X"));
        double expectedBaseline = tester.GetTopLeft(Find.Text("X")).Dy
                                  - tester.GetTopLeft(Find.ByType<GridTile>()).Dy
                                  + text.GetDryBaseline(new BoxConstraints(), TextBaseline.Alphabetic)!.Value;
        Assert.Equal(new Size(200.0, 150.0), tester.GetSize(Find.ByType<GridTile>()));

        RenderBox tile = tester.RenderObject<RenderBox>(
            Find.Descendant(of: Find.ByType<GridTile>(), matching: Find.ByType<Stack>()));
        Assert.Equal(expectedBaseline, tile.GetDryBaseline(constraints, TextBaseline.Alphabetic)!.Value, 6);
    }

    // Flutter: 'GridTile with header and footer reports zero intrinsic sizes'
    [Fact]
    public void WithHeaderAndFooterReportsZeroIntrinsicSizes()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new GridTile(
                header: new Text("Header"),
                footer: new Text("Footer"),
                child: new SizedBox(width: 80.0, height: 100.0))));

        RenderBox tile = tester.RenderObject<RenderBox>(Find.ByType<GridTile>());
        Assert.Equal(0.0, tile.GetMinIntrinsicWidth(150.0));
        Assert.Equal(0.0, tile.GetMaxIntrinsicWidth(150.0));
        Assert.Equal(0.0, tile.GetMinIntrinsicHeight(200.0));
        Assert.Equal(0.0, tile.GetMaxIntrinsicHeight(200.0));
    }

    // Flutter: 'GridTile dry layout does not query its child when both axes are bounded'
    [Fact]
    public void DryLayoutDoesNotQueryItsChildWhenBothAxesAreBounded()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new GridTile(
                header: new Text("Header"),
                footer: new Text("Footer"),
                child: new LayoutBuilder((_, _) => new SizedBox()))));

        RenderBox tile = tester.RenderObject<RenderBox>(Find.ByType<GridTile>());
        Assert.Equal(
            new Size(200.0, 150.0),
            tile.GetDryLayout(new BoxConstraints(MaxWidth: 200.0, MaxHeight: 150.0)));
        Assert.Equal(
            new Size(200.0, 150.0),
            tile.GetDryLayout(BoxConstraints.TightFor(width: 200.0, height: 150.0)));
    }
}
