using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/badge_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class BadgeThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "BadgeThemeData copyWith, ==, hashCode basics")]
    public void BadgeThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new BadgeThemeData().CopyWith(), new BadgeThemeData());
        Assert.Equal(new BadgeThemeData().CopyWith().GetHashCode(), new BadgeThemeData().GetHashCode());
    }

    [Fact(DisplayName = "BadgeThemeData lerp special cases")]
    public void BadgeThemeDataLerpSpecialCases()
    {
        Assert.Equal(new BadgeThemeData(), BadgeThemeData.Lerp(null, null, 0));
        var data = new BadgeThemeData();
        Assert.Same(data, BadgeThemeData.Lerp(data, data, 0.5));
    }

    [Fact(DisplayName = "BadgeThemeData defaults")]
    public void BadgeThemeDataDefaults()
    {
        var themeData = new BadgeThemeData();
        Assert.Null(themeData.BackgroundColor);
        Assert.Null(themeData.TextColor);
        Assert.Null(themeData.SmallSize);
        Assert.Null(themeData.LargeSize);
        Assert.Null(themeData.TextStyle);
        Assert.Null(themeData.Padding);
        Assert.Null(themeData.Alignment);
        Assert.Null(themeData.Offset);
    }

    [DebugOnlyFact(DisplayName = "Default BadgeThemeData debugFillProperties")]
    public void DefaultBadgeThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new BadgeThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "BadgeThemeData implements debugFillProperties")]
    public void BadgeThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new BadgeThemeData(
            BackgroundColor: new Color(0xfffffff0),
            TextColor: new Color(0xfffffff1),
            SmallSize: 1,
            LargeSize: 2,
            TextStyle: new TextStyle(FontSize: 4),
            Padding: EdgeInsets.All(5),
            Alignment: new AlignmentDirectional(6, 7),
            Offset: Offset.Zero).DebugFillProperties(
            builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            new string[]
            {
                $"backgroundColor: {new Color(0xfffffff0)}",
                $"textColor: {new Color(0xfffffff1)}",
                "smallSize: 1.0",
                "largeSize: 2.0",
                "textStyle: TextStyle(inherit: true, size: 4.0)",
                "padding: EdgeInsets.all(5.0)",
                "alignment: AlignmentDirectional(6.0, 7.0)",
                "offset: Offset(0.0, 0.0)",
            },
            description);
    }

    [Fact(DisplayName = "Badge uses ThemeData badge theme")]
    public void BadgeUsesThemeDataBadgeTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var green = new Color(0xff00ff00);
        var black = new Color(0xff000000);
        var badgeTheme = new BadgeThemeData(
            BackgroundColor: green,
            TextColor: black,
            SmallSize: 5,
            LargeSize: 20,
            TextStyle: new TextStyle(FontSize: 12),
            Padding: EdgeInsets.Symmetric(horizontal: 5),
            Alignment: Alignment.TopRight,
            Offset: new Offset(24, 0));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(badgeTheme: badgeTheme),
            home: new Scaffold(body: new Badge(label: new Text("1234"), child: new Icon(Icons.Add)))));

        // text width = 48 = fontSize * 4, text height = fontSize
        Assert.Equal(new Size(48, 12), tester.GetSize(Find.Text("1234")));

        Assert.Equal(new Offset(33, 2), tester.GetTopLeft(Find.Text("1234")));

        Assert.Equal(new Size(24, 24), tester.GetSize(Find.ByType<Badge>())); // default Icon size
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Badge>()));

        TextStyle textStyle = tester.RenderObject<RenderParagraph>(Find.Text("1234")).Text.Style!;
        Assert.Equal(12, textStyle.FontSize);
        Assert.Equal(black, textStyle.Color);

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Badge>());
        PaintAssert.Paints(
            box,
            PaintPattern.Paints.RRect(rrect: RRect.FromLTRBR(28, -2, 86, 18, Radius.Circular(10)), color: green));
    }

    // This test is essentially the same as 'Badge uses ThemeData badge theme'. In
    // this case the theme is introduced with the BadgeTheme widget instead of
    // ThemeData.badgeTheme.
    [Fact(DisplayName = "Badge uses BadgeTheme")]
    public void BadgeUsesBadgeTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var green = new Color(0xff00ff00);
        var black = new Color(0xff000000);
        var badgeTheme = new BadgeThemeData(
            BackgroundColor: green,
            TextColor: black,
            SmallSize: 5,
            LargeSize: 20,
            TextStyle: new TextStyle(FontSize: 12),
            Padding: EdgeInsets.Symmetric(horizontal: 5),
            Alignment: Alignment.TopRight,
            Offset: new Offset(24, 0));

        tester.PumpWidget(new MaterialApp(
            home: new BadgeTheme(
                data: badgeTheme,
                child: new Scaffold(body: new Badge(label: new Text("1234"), child: new Icon(Icons.Add))))));

        Assert.Equal(new Size(48, 12), tester.GetSize(Find.Text("1234")));
        Assert.Equal(new Offset(33, 2), tester.GetTopLeft(Find.Text("1234")));
        Assert.Equal(new Size(24, 24), tester.GetSize(Find.ByType<Badge>())); // default Icon size
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Badge>()));
        TextStyle textStyle = tester.RenderObject<RenderParagraph>(Find.Text("1234")).Text.Style!;
        Assert.Equal(12, textStyle.FontSize);
        Assert.Equal(black, textStyle.Color);
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Badge>());
        PaintAssert.Paints(
            box,
            PaintPattern.Paints.RRect(rrect: RRect.FromLTRBR(28, -2, 86, 18, Radius.Circular(10)), color: green));
    }
}
