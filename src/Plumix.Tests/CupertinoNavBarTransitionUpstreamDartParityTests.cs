using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/nav_bar_transition_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoNavBarTransitionUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "First appearance of back chevron fades in from the left in RTL")]
    public void FirstAppearanceOfBackChevronFadesInFromTheLeftInRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            builder: (_, navigator) =>
            {
                return new Directionality(textDirection: TextDirection.Rtl, child: navigator!);
            },
            home: ScaffoldForNavBar(null)));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).Push(new CupertinoPageRoute<object?>(
            title: "Page 1",
            builder: _ => ScaffoldForNavBar(null)!));

        tester.Pump();
        tester.Pump(Ms(50));

        Finder backChevron = Flying(tester, Find.Text(char.ConvertFromUtf32(CupertinoIcons.Back.CodePoint)));

        Finds.OneWidget(backChevron);

        // Come in from the right and fade in.
        CheckOpacity(tester, backChevron, 0.0);
        Near(706.66, tester.GetTopRight(backChevron).Dx, 0.01);
        Near(14.5, tester.GetTopRight(backChevron).Dy, 0.01);

        tester.Pump(Ms(200));
        CheckOpacity(tester, backChevron, 0.167);
        Near(760.41, tester.GetTopRight(backChevron).Dx, 0.01);
        Near(7.0, tester.GetTopRight(backChevron).Dy, 0.01);
    }

    private static CupertinoPageScaffold? ScaffoldForNavBar(Widget? navBar)
    {
        switch (navBar)
        {
            case null:
            case IObstructingPreferredSizeWidget:
                return new CupertinoPageScaffold(
                    navigationBar: (IObstructingPreferredSizeWidget?)navBar ?? new CupertinoNavigationBar(),
                    child: new Placeholder());
            case CupertinoSliverNavigationBar:
                return new CupertinoPageScaffold(child: new CustomScrollView(slivers: [
                    navBar,
                    new SliverToBoxAdapter(child: new Placeholder(fallbackHeight: 1000.0))
                ]));
            default:
                Assert.True(false);
                return null;
        }
    }

    private static Finder Flying(FrameworkDartTester tester, Finder finder)
    {
        RenderOverlayTheater theater = tester.AllRenderObjects.OfType<RenderOverlayTheater>().First();
        Finder lastOverlayFinder = Find.ByElementPredicate(element =>
        {
            return element is RenderObjectElement && Equals(element.RenderObject, theater.LastChild);
        });

        Assert.True(Find.Descendant(
            of: lastOverlayFinder,
            matching: Find.ByWidgetPredicate(widget => widget is NavigationBarTransition)).Evaluate().Count == 1);

        return Find.Descendant(of: lastOverlayFinder, matching: finder);
    }

    private static void CheckOpacity(FrameworkDartTester tester, Finder finder, double opacity)
    {
        Near(
            opacity,
            tester.FirstRenderObject<RenderAnimatedOpacity>(Find.Ancestor(
                of: finder,
                matching: Find.ByType<FadeTransition>())).Opacity.Value,
            0.001);
    }
}
