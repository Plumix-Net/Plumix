using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/app_bar_utils.dart (material_ui 1.11.1)

internal static class AppBarTestHelpers
{
    public static readonly Color ScrolledColor = new(0xff00ff00);
    public static readonly Color DefaultColor = new(0xff0000ff);

    public static Finder FindAppBarMaterial() =>
        Find.Descendant(of: Find.ByType<AppBar>(), matching: Find.ByType<Material.Material>()).First;

    public static Material.Material AppBarMaterial(FrameworkDartTester tester) =>
        tester.Widget<Material.Material>(FindAppBarMaterial());

    public static Color? GetAppBarBackgroundColor(FrameworkDartTester tester) => AppBarMaterial(tester).Color;

    public static Color GetAppBarAnimatedBackgroundColor(FrameworkDartTester tester) =>
        tester.Widget<PhysicalModel>(Find.Descendant(
            of: Find.ByType<AppBar>(),
            matching: Find.ByType<PhysicalModel>()).First).Color;

    public static double AppBarHeight(FrameworkDartTester tester) =>
        tester.GetSize(Find.ByType<AppBar>(skipOffstage: false)).Height;

    public static double AppBarTop(FrameworkDartTester tester) =>
        tester.GetTopLeft(Find.ByType<AppBar>(skipOffstage: false)).Dy;

    public static double AppBarBottom(FrameworkDartTester tester) =>
        tester.GetBottomLeft(Find.ByType<AppBar>(skipOffstage: false)).Dy;

    public static double TabBarHeight(FrameworkDartTester tester) =>
        tester.GetSize(Find.ByType<TabBar>(skipOffstage: false)).Height;

    public static ScrollController PrimaryController(FrameworkDartTester tester) =>
        PrimaryScrollController.Of(tester.Element(Find.ByType<CustomScrollView>()));

    public static void VerifyTextNotClipped(Finder textFinder, FrameworkDartTester tester)
    {
        Rect clipRect = tester.GetRect(Find.Ancestor(of: textFinder, matching: Find.ByType<ClipRect>()).First);
        Rect textRect = tester.GetRect(textFinder);
        Assert.InRange(textRect.Top, clipRect.Top, clipRect.Bottom);
        Assert.InRange(textRect.Bottom, clipRect.Top, clipRect.Bottom);
        Assert.InRange(textRect.Left, clipRect.Left, clipRect.Right);
        Assert.InRange(textRect.Right, clipRect.Left, clipRect.Right);
    }

    /// <summary>A background that is green when content scrolled under the bar and blue otherwise.</summary>
    public static Color ScrolledUnderBackground() => WidgetStateColor.ResolveWith(states =>
        states.Contains(WidgetState.ScrolledUnder) ? ScrolledColor : DefaultColor);

    public static TextStyle TitleStyle(FrameworkDartTester tester, Finder title) =>
        ((TextSpan)tester.Widget<RichText>(Find.Descendant(
            of: title,
            matching: Find.ByType<RichText>())).Text).Style!;

    public static TextStyle IconStyle(FrameworkDartTester tester, IconData icon) =>
        TitleStyle(tester, Find.ByIcon(icon).First);

    /// <summary>
    /// The <c>Localizations</c> + <c>Directionality</c> + <c>MediaQuery</c> frame of the padding tests.
    /// </summary>
    public static Widget PaddedFrame(Widget child, EdgeInsets padding, TextDirection direction) =>
        new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultMaterialLocalizations.Delegate, DefaultWidgetsLocalizations.Delegate],
            child: new Directionality(
                textDirection: direction,
                child: new MediaQuery(data: new MediaQueryData(Padding: padding), child: child)));
}
