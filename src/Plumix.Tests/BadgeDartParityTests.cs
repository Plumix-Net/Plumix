using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/badge_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class BadgeDartParityTests
{
    private static Widget App(Widget badge, TextDirection textDirection = TextDirection.Ltr) => new MaterialApp(
        home: new Directionality(
            textDirection: textDirection,
            child: new Align(alignment: Alignment.TopLeft, child: badge)));

    private static RenderObject BadgeBox(FrameworkDartTester tester) =>
        tester.RenderObject<RenderObject>(Find.ByType<Badge>());

    [Theory]
    [InlineData(TextDirection.Ltr, false)]
    [InlineData(TextDirection.Ltr, true)]
    [InlineData(TextDirection.Rtl, false)]
    public void LargeBadgeDefaults(TextDirection textDirection, bool count)
    {
        using var tester = new FrameworkDartTester();
        var icon = new Icon(Icons.Add);
        tester.PumpWidget(App(
            count ? Badge.Count(count: 0, child: icon) : new Badge(label: new Text("0"), child: icon),
            textDirection));
        ThemeData theme = Theme.Of(tester.Element(Find.ByType<Badge>()));
        var paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("0"),
            matching: Find.ByType<RichText>()));
        Assert.Equal(
            theme.TextTheme.LabelSmall!.CopyWith(color: theme.ColorScheme.OnError),
            paragraph.Text.Style);

        Assert.Equal(new Size(24, 24), tester.GetSize(Find.ByType<Badge>()));
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Badge>()));
        double left = textDirection == TextDirection.Ltr ? 12 : -4;
        Assert.Equal(new Offset(left + 4, -4), tester.GetTopLeft(Find.Text("0")));

        // The stadium ends 4 pixels after the label.
        double right = tester.GetRect(Find.Text("0")).Right + 4;
        PaintAssert.Paints(BadgeBox(tester), PaintPattern.Paints.RRect(
            rrect: RRect.FromLTRBR(left, -4, right, 12, Radius.Circular(8)),
            color: theme.ColorScheme.Error));
    }

    [Theory]
    [InlineData(TextDirection.Ltr, 18.0)]
    [InlineData(TextDirection.Rtl, 0.0)]
    public void SmallBadgeDefaults(TextDirection textDirection, double left)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new Badge(child: new Icon(Icons.Add)), textDirection));
        Assert.Equal(new Size(24, 24), tester.GetSize(Find.ByType<Badge>()));
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Badge>()));
        PaintAssert.Paints(BadgeBox(tester), PaintPattern.Paints.RRect(
            rrect: RRect.FromLTRBR(left, 0, left + 6, 6, Radius.Circular(3)),
            color: new ThemeData().ColorScheme.Error));
    }

    [Fact]
    public void LargeBadgeTextStyleAndColors()
    {
        using var tester = new FrameworkDartTester();
        var green = new Color(0xff00ff00);
        var black = new Color(0xff000000);
        tester.PumpWidget(App(new Badge(
            textColor: green,
            backgroundColor: black,
            textStyle: new TextStyle(FontSize: 10),
            label: new Text("0"),
            child: new Icon(Icons.Add))));
        TextStyle style = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("0"),
            matching: Find.ByType<RichText>())).Text.Style!;
        Assert.Equal(10, style.FontSize);
        Assert.Equal<Color?>(green, style.Color);
        PaintAssert.Paints(BadgeBox(tester), PaintPattern.Paints.RRect(color: black));
    }

    [Fact]
    public void IsLabelVisible()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new Badge(
            label: new Text("0"),
            isLabelVisible: false,
            child: new Icon(Icons.Add))));
        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.ByType<Icon>());
        Assert.Equal(new Size(24, 24), tester.GetSize(Find.ByType<Badge>()));
        PaintAssert.DoesNotPaint(BadgeBox(tester), PaintPattern.Paints.RRect());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void BadgeAlignment(bool large)
    {
        using var tester = new FrameworkDartTester();
        double size = large ? 16 : 6;
        foreach (Offset offset in new[] { Offset.Zero, new Offset(5, 10) })
        {
            foreach (Alignment alignment in new[]
                     {
                         Alignment.TopLeft, Alignment.TopCenter, Alignment.TopRight, Alignment.CenterLeft,
                         Alignment.CenterRight, Alignment.BottomLeft, Alignment.BottomCenter, Alignment.BottomRight,
                     })
            {
                tester.PumpWidget(App(new Badge(
                    label: large ? new Container(width: 8, height: 8, color: MaterialColors.Blue) : null,
                    alignment: alignment,
                    offset: offset,
                    child: new Container(color: new Color(0xFF00FF00), width: 200, height: 200))));

                // The offset is not used for small badges.
                Offset shift = large ? offset : Offset.Zero;
                double left = (1 + alignment.X) / 2 * (200 - size) + shift.Dx;
                double top = (1 + alignment.Y) / 2 * 200 + shift.Dy;
                PaintAssert.Paints(BadgeBox(tester), PaintPattern.Paints.RRect(
                    rrect: RRect.FromLTRBR(left, top, left + size, top + size, Radius.Circular(size / 2))));
            }
        }
    }

    [Fact]
    public void BadgeLargerThanLargeSize()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new Badge(
            label: new Container(width: 30, height: 30, color: MaterialColors.Blue),
            alignment: Alignment.TopLeft,
            offset: Offset.Zero,
            child: new Container(color: new Color(0xFF00FF00), width: 200, height: 200))));
        PaintAssert.Paints(BadgeBox(tester), PaintPattern.Paints.RRect(
            rrect: RRect.FromLTRBR(0, -7, 30 + 8, 23, Radius.Circular(15))));
    }

    [Fact]
    public void BadgeRendersAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Center(
            child: SizedBox.Shrink(child: new Badge(label: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.Text("X")));
    }

    [Theory]
    [InlineData(0, 5, "0")]
    [InlineData(5, 99, "5")]
    [InlineData(99, 99, "99")]
    [InlineData(100, 99, "99+")]
    [InlineData(999, 999, "999")]
    [InlineData(1000, 999, "999+")]
    [InlineData(1001, null, "999+")]
    public void BadgeCountMaxCountLimitsDisplayedValue(int count, int? maxCount, string expected)
    {
        using var tester = new FrameworkDartTester();
        var icon = new Icon(Icons.Add);
        tester.PumpWidget(App(maxCount is { } max
            ? Badge.Count(count: count, maxCount: max, child: icon)
            : Badge.Count(count: count, child: icon)));
        Finds.OneWidget(Find.Text(expected));
    }

    [Fact]
    public void BadgeDryLayoutBaselineAndIntrinsicsMatchTheLayout()
    {
        // C#-only: the dry protocol of `_RenderBadge` and `_RenderIntrinsicHorizontalStadium`.
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new Badge(
            label: new Text("0"),
            child: new SizedBox(width: 200, height: 200))));
        var badge = tester.RenderObject<RenderBadge>(Find.ByType<BadgeOverlay>());
        Assert.Equal(badge.Size, badge.GetDryLayout(badge.Constraints));
        Assert.NotNull(badge.GetDryBaseline(badge.Constraints, TextBaseline.Alphabetic));

        var stadium = tester.RenderObject<RenderIntrinsicHorizontalStadium>(
            Find.ByType<IntrinsicHorizontalStadium>());
        Assert.Equal(stadium.Size, stadium.GetDryLayout(stadium.Constraints));
        Assert.Equal(16.0, stadium.GetMinIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(stadium.Size.Width, stadium.GetMinIntrinsicWidth(double.PositiveInfinity));
    }
}
