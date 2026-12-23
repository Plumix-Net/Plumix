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

// Dart parity source: flutter/packages/flutter/test/widgets/overflow_bar_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class OverflowBarUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "OverflowBar documented defaults")]
    public void OverflowBarDocumentedDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var bar = new OverflowBar();
        Assert.Equal(0.0, bar.Spacing);
        Assert.Null(bar.Alignment);
        Assert.Equal(0.0, bar.OverflowSpacing);
        Assert.Equal(VerticalDirection.Down, bar.OverflowDirection);
        Assert.Null(bar.TextDirection);
        Assert.Equal((Widget[])[], bar.Children);
    }

    [Fact(DisplayName = "Empty OverflowBar")]
    public void EmptyOverflowBar()
    {
        using FrameworkDartTester tester = CreateTester();
        var size = new Size(16.0, 24.0);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new ConstrainedBox(
                constraints: BoxConstraints.Tight(size),
                child: new OverflowBar()))));

        Assert.Equal(size, tester.GetSize(Find.ByType<OverflowBar>()));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new OverflowBar())));

        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<OverflowBar>()));
    }

    [Fact(DisplayName = "OverflowBar horizontal layout")]
    public void OverflowBarHorizontalLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Key child1Key = new UniqueKey();
        Key child2Key = new UniqueKey();
        Key child3Key = new UniqueKey();

        Widget BuildFrame(double spacing, TextDirection textDirection)
        {
            return new Directionality(
                textDirection: textDirection,
                child: new Align(
                    alignment: Alignment.TopLeft,
                    child: new OverflowBar(
                        spacing: spacing,
                        children:
                        [
                            new SizedBox(width: 48.0, height: 48.0, key: child1Key),
                            new SizedBox(width: 64.0, height: 64.0, key: child2Key),
                            new SizedBox(width: 32.0, height: 32.0, key: child3Key),
                        ])));
        }

        // Children are vertically centered, start at x=0
        tester.PumpWidget(BuildFrame(spacing: 0.0, textDirection: TextDirection.Ltr));
        Assert.Equal(Rect.FromLTRB(0.0, 8.0, 48.0, 56.0), tester.GetRect(Find.ByKey(child1Key)));
        Assert.Equal(Rect.FromLTRB(48.0, 0.0, 112.0, 64.0), tester.GetRect(Find.ByKey(child2Key)));
        Assert.Equal(Rect.FromLTRB(112.0, 16.0, 144.0, 48.0), tester.GetRect(Find.ByKey(child3Key)));

        // Children are vertically centered, start at x=0
        tester.PumpWidget(BuildFrame(spacing: 10.0, textDirection: TextDirection.Ltr));
        Assert.Equal(Rect.FromLTRB(0.0, 8.0, 48.0, 56.0), tester.GetRect(Find.ByKey(child1Key)));
        Assert.Equal(Rect.FromLTRB(10.0 + 48.0, 0.0, 10.0 + 112.0, 64.0), tester.GetRect(Find.ByKey(child2Key)));
        Assert.Equal(
            Rect.FromLTRB(10.0 + 112.0 + 10.0, 16.0, 10.0 + 10.0 + 144.0, 48.0),
            tester.GetRect(Find.ByKey(child3Key)));

        // Children appear in reverse order for RTL
        tester.PumpWidget(BuildFrame(spacing: 0.0, textDirection: TextDirection.Rtl));
        Assert.Equal(Rect.FromLTRB(0.0, 16.0, 32.0, 48.0), tester.GetRect(Find.ByKey(child3Key)));
        Assert.Equal(Rect.FromLTRB(32.0, 0.0, 96.0, 64.0), tester.GetRect(Find.ByKey(child2Key)));
        Assert.Equal(Rect.FromLTRB(96.0, 8.0, 144.0, 56.0), tester.GetRect(Find.ByKey(child1Key)));

        // Children appear in reverse order for RTL
        tester.PumpWidget(BuildFrame(spacing: 10.0, textDirection: TextDirection.Rtl));
        Assert.Equal(Rect.FromLTRB(0.0, 16.0, 32.0, 48.0), tester.GetRect(Find.ByKey(child3Key)));
        Assert.Equal(Rect.FromLTRB(10.0 + 32.0, 0.0, 10.0 + 96.0, 64.0), tester.GetRect(Find.ByKey(child2Key)));
        Assert.Equal(
            Rect.FromLTRB(10.0 + 96.0 + 10.0, 8.0, 10.0 + 10.0 + 144.0, 56.0),
            tester.GetRect(Find.ByKey(child1Key)));
    }

    [Fact(DisplayName = "OverflowBar vertical layout")]
    public void OverflowBarVerticalLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Key child1Key = new UniqueKey();
        Key child2Key = new UniqueKey();
        Key child3Key = new UniqueKey();

        Widget BuildFrame(
            double overflowSpacing = 0.0,
            VerticalDirection overflowDirection = VerticalDirection.Down,
            OverflowBarAlignment overflowAlignment = OverflowBarAlignment.Start,
            TextDirection textDirection = TextDirection.Ltr)
        {
            return new Directionality(
                textDirection: textDirection,
                child: new Align(
                    alignment: Alignment.TopLeft,
                    child: new ConstrainedBox(
                        constraints: BoxConstraints.Loose(new Size(100.0, double.PositiveInfinity)),
                        child: new OverflowBar(
                            overflowSpacing: overflowSpacing,
                            overflowAlignment: overflowAlignment,
                            overflowDirection: overflowDirection,
                            children:
                            [
                                new SizedBox(width: 48.0, height: 48.0, key: child1Key),
                                new SizedBox(width: 64.0, height: 64.0, key: child2Key),
                                new SizedBox(width: 32.0, height: 32.0, key: child3Key),
                            ]))));
        }

        // Children are left aligned
        tester.PumpWidget(BuildFrame());
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 48.0, 48.0), tester.GetRect(Find.ByKey(child1Key)));
        Assert.Equal(Rect.FromLTRB(0.0, 48.0, 64.0, 112.0), tester.GetRect(Find.ByKey(child2Key)));
        Assert.Equal(Rect.FromLTRB(0.0, 112.0, 32.0, 144.0), tester.GetRect(Find.ByKey(child3Key)));

        // Children are left aligned
        tester.PumpWidget(BuildFrame(overflowAlignment: OverflowBarAlignment.End, textDirection: TextDirection.Rtl));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 48.0, 48.0), tester.GetRect(Find.ByKey(child1Key)));
        Assert.Equal(Rect.FromLTRB(0.0, 48.0, 64.0, 112.0), tester.GetRect(Find.ByKey(child2Key)));
        Assert.Equal(Rect.FromLTRB(0.0, 112.0, 32.0, 144.0), tester.GetRect(Find.ByKey(child3Key)));

        // Spaced children are left aligned
        tester.PumpWidget(BuildFrame(overflowSpacing: 10.0));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 48.0, 48.0), tester.GetRect(Find.ByKey(child1Key)));
        Assert.Equal(Rect.FromLTRB(0.0, 10.0 + 48.0, 64.0, 10.0 + 112.0), tester.GetRect(Find.ByKey(child2Key)));
        Assert.Equal(
            Rect.FromLTRB(0.0, 10.0 + 112.0 + 10.0, 32.0, 10.0 + 10.0 + 144.0),
            tester.GetRect(Find.ByKey(child3Key)));

        // Left-aligned children appear in reverse order for VerticalDirection.up
        tester.PumpWidget(BuildFrame(overflowDirection: VerticalDirection.Up));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 32.0, 32.0), tester.GetRect(Find.ByKey(child3Key)));
        Assert.Equal(Rect.FromLTRB(0.0, 32.0, 64.0, 96.0), tester.GetRect(Find.ByKey(child2Key)));
        Assert.Equal(Rect.FromLTRB(0.0, 96.0, 48.0, 144.0), tester.GetRect(Find.ByKey(child1Key)));

        // Left-aligned spaced children appear in reverse order for VerticalDirection.up
        tester.PumpWidget(BuildFrame(overflowSpacing: 10.0, overflowDirection: VerticalDirection.Up));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 32.0, 32.0), tester.GetRect(Find.ByKey(child3Key)));
        Assert.Equal(Rect.FromLTRB(0.0, 10.0 + 32.0, 64.0, 10.0 + 96.0), tester.GetRect(Find.ByKey(child2Key)));
        Assert.Equal(
            Rect.FromLTRB(0.0, 10.0 + 10.0 + 96.0, 48.0, 10.0 + 10.0 + 144.0),
            tester.GetRect(Find.ByKey(child1Key)));

        // Children are right aligned
        tester.PumpWidget(BuildFrame(overflowAlignment: OverflowBarAlignment.End));
        Assert.Equal(Rect.FromLTRB(100.0 - 48.0, 0.0, 100.0, 48.0), tester.GetRect(Find.ByKey(child1Key)));
        Assert.Equal(Rect.FromLTRB(100.0 - 64.0, 48.0, 100.0, 112.0), tester.GetRect(Find.ByKey(child2Key)));
        Assert.Equal(Rect.FromLTRB(100.0 - 32.0, 112.0, 100.0, 144.0), tester.GetRect(Find.ByKey(child3Key)));

        // Children are right aligned
        tester.PumpWidget(BuildFrame(textDirection: TextDirection.Rtl));
        Assert.Equal(Rect.FromLTRB(100.0 - 48.0, 0.0, 100.0, 48.0), tester.GetRect(Find.ByKey(child1Key)));
        Assert.Equal(Rect.FromLTRB(100.0 - 64.0, 48.0, 100.0, 112.0), tester.GetRect(Find.ByKey(child2Key)));
        Assert.Equal(Rect.FromLTRB(100.0 - 32.0, 112.0, 100.0, 144.0), tester.GetRect(Find.ByKey(child3Key)));

        // Children are centered
        tester.PumpWidget(BuildFrame(overflowAlignment: OverflowBarAlignment.Center));
        Assert.Equal(
            Rect.FromLTRB(100.0 / 2.0 - (double)48 / 2, 0.0, 100.0 / 2.0 + (double)48 / 2, 48.0),
            tester.GetRect(Find.ByKey(child1Key)));
        Assert.Equal(
            Rect.FromLTRB(100.0 / 2.0 - (double)64 / 2, 48.0, 100.0 / 2.0 + (double)64 / 2, 112.0),
            tester.GetRect(Find.ByKey(child2Key)));
        Assert.Equal(
            Rect.FromLTRB(100.0 / 2.0 - (double)32 / 2, 112.0, 100.0 / 2.0 + (double)32 / 2, 144.0),
            tester.GetRect(Find.ByKey(child3Key)));
    }

    [Fact(DisplayName = "OverflowBar intrinsic width")]
    public void OverflowBarIntrinsicWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(double width)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Container(
                    width: width,
                    alignment: Alignment.TopLeft,
                    child: new IntrinsicWidth(child: new OverflowBar(
                        spacing: 4.0,
                        overflowSpacing: 8.0,
                        children:
                        [
                            new SizedBox(width: 48.0, height: 50.0),
                            new SizedBox(width: 64.0, height: 25.0),
                            new SizedBox(width: 32.0, height: 75.0),
                        ])))));
        }

        tester.PumpWidget(BuildFrame(width: 800.0));
        Assert.Equal(152.0, tester.GetSize(Find.ByType<OverflowBar>()).Width);
        // 152 = 48 + 4 + 64 + 4 + 32
        tester.PumpWidget(BuildFrame(width: 150.0));
        Assert.Equal(150.0, tester.GetSize(Find.ByType<OverflowBar>()).Width);
    }

    [Fact(DisplayName = "OverflowBar intrinsic height")]
    public void OverflowBarIntrinsicHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(double maxWidth)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Container(
                    width: maxWidth,
                    alignment: Alignment.TopLeft,
                    child: new IntrinsicHeight(child: new OverflowBar(
                        spacing: 4.0,
                        overflowSpacing: 8.0,
                        children:
                        [
                            new SizedBox(width: 48.0, height: 50.0),
                            new SizedBox(width: 64.0, height: 25.0),
                            new SizedBox(width: 32.0, height: 75.0),
                        ])))));
        }

        tester.PumpWidget(BuildFrame(maxWidth: 800.0));
        Assert.Equal(75.0, tester.GetSize(Find.ByType<OverflowBar>()).Height);
        // 75 = max(50, 25, 75)
        tester.PumpWidget(BuildFrame(maxWidth: 150.0));
        Assert.Equal(166.0, tester.GetSize(Find.ByType<OverflowBar>()).Height);
    }

    [Fact(DisplayName = "OverflowBar is wider that its intrinsic width")]
    public void OverflowBarIsWiderThatItsIntrinsicWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key0 = new UniqueKey();
        Key key1 = new UniqueKey();
        Key key2 = new UniqueKey();

        Widget BuildFrame(TextDirection textDirection)
        {
            return new Directionality(
                textDirection: textDirection,
                child: new SizedBox(
                    width: 800.0,
                    child: new OverflowBar(
                        spacing: 10.0,
                        children:
                        [
                            new SizedBox(key: key0, width: 50.0, height: 50.0),
                            new SizedBox(key: key1, width: 60.0, height: 50.0),
                            new SizedBox(key: key2, width: 70.0, height: 50.0),
                        ])));
        }

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByType<OverflowBar>()));
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByKey(key0)).Dx);
        Assert.Equal(60.0, tester.GetTopLeft(Find.ByKey(key1)).Dx);
        Assert.Equal(130.0, tester.GetTopLeft(Find.ByKey(key2)).Dx);

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));
        Assert.Equal(new Size(800.0, 600.0), tester.GetSize(Find.ByType<OverflowBar>()));
        Assert.Equal(750.0, tester.GetTopLeft(Find.ByKey(key0)).Dx);
        Assert.Equal(680.0, tester.GetTopLeft(Find.ByKey(key1)).Dx);
        Assert.Equal(600.0, tester.GetTopLeft(Find.ByKey(key2)).Dx);
    }

    [Fact(DisplayName = "OverflowBar with alignment should match Row with mainAxisAlignment")]
    public void OverflowBarWithAlignmentShouldMatchRowWithMainAxisAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key0 = new UniqueKey();
        Key key1 = new UniqueKey();
        Key key2 = new UniqueKey();

        // This list of children appears in a Row and an OverflowBar, so each
        // find.byKey() for key0, key1, key2 returns two widgets.
        List<Widget> children =
        [
            new SizedBox(key: key0, width: 50.0, height: 50.0),
            new SizedBox(key: key1, width: 70.0, height: 50.0),
            new SizedBox(key: key2, width: 80.0, height: 50.0),
        ];

        List<MainAxisAlignment> allAlignments =
        [
            MainAxisAlignment.Start,
            MainAxisAlignment.Center,
            MainAxisAlignment.End,
            MainAxisAlignment.SpaceBetween,
            MainAxisAlignment.SpaceAround,
            MainAxisAlignment.SpaceEvenly,
        ];

        List<TextDirection> allTextDirections = [TextDirection.Ltr, TextDirection.Rtl];

        Widget BuildFrame(MainAxisAlignment alignment, TextDirection textDirection)
        {
            return new Directionality(
                textDirection: textDirection,
                child: new Column(
                    children:
                    [
                        new OverflowBar(alignment: alignment, children: children),
                        new Row(mainAxisAlignment: alignment, children: children),
                    ]));
        }

        // Each key from key0, key1, key2 maps to one child in the OverflowBar
        // and a matching child in the Row. We expect the children to be the
        // same size and for their left and right edges to align.
        void TestLayout()
        {
            Assert.Equal(new Size(800.0, 50.0), tester.GetSize(Find.ByType<OverflowBar>()));
            foreach (var key in (Key[])[key0, key1, key2])
            {
                Finder matchingChildren = Find.ByKey(key);
                Assert.Equal(2, matchingChildren.Evaluate().Count());
                Rect rect0 = tester.GetRect(matchingChildren.First);
                Rect rect1 = tester.GetRect(matchingChildren.Last);
                Assert.Equal(rect1.Size, rect0.Size);
                Assert.Equal(rect1.Left, rect0.Left);
                Assert.Equal(rect1.Right, rect0.Right);
            }
        }

        foreach (var alignment in allAlignments)
        {
            foreach (var textDirection in allTextDirections)
            {
                tester.PumpWidget(BuildFrame(alignment, textDirection));
                TestLayout();
            }
        }
    }

    [Fact(DisplayName = "OverflowBar does not crash at zero area")]
    public void OverflowBarDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new OverflowBar(
                children: [new Text("X"), new Text("Y")])))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<OverflowBar>()));
    }
}
