using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/tooltip_show_on_focus_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class TooltipShowOnFocusUpstreamDartParityTests : UpstreamDartTestBase
{
    // The base class restores the strategy.
    public TooltipShowOnFocusUpstreamDartParityTests() =>
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

    private static Widget BuildApp(TooltipThemeData? tooltipTheme = null, bool? showOnFocus = null) => new MaterialApp(
        theme: new ThemeData(tooltipTheme: tooltipTheme),
        home: new Scaffold(body: new Center(child: new Row(
            mainAxisSize: MainAxisSize.Min,
            children: [
                new Tooltip(
                    message: "Previous month",
                    showOnFocus: showOnFocus,
                    child: new IconButton(onPressed: () => { }, icon: new Icon(Icons.ChevronLeft))),
                new Tooltip(
                    message: "Next month",
                    showOnFocus: showOnFocus,
                    child: new IconButton(onPressed: () => { }, icon: new Icon(Icons.ChevronRight)))
            ]))));

    private static void SendKey(FrameworkDartTester tester, LogicalKeyboardKey key)
    {
        tester.SendKeyEvent(key);
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Shows on keyboard focus and moves with Tab when the theme opts in")]
    public void ShowsOnKeyboardFocusAndMovesWithTabWhenTheThemeOptsIn()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(tooltipTheme: new TooltipThemeData(ShowOnFocus: true)));

        SendKey(tester, LogicalKeyboardKey.Tab);
        Finds.OneWidget(Find.Text("Previous month"));
        Finds.Nothing(Find.Text("Next month"));

        // One Tab reaches the second button, so the tooltip adds no focus stop.
        SendKey(tester, LogicalKeyboardKey.Tab);
        Finds.Nothing(Find.Text("Previous month"));
        Finds.OneWidget(Find.Text("Next month"));
    }

    [Fact(DisplayName = "Tooltip.showOnFocus opts in without the theme")]
    public void TooltipShowOnFocusOptsInWithoutTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(showOnFocus: true));

        SendKey(tester, LogicalKeyboardKey.Tab);
        Finds.OneWidget(Find.Text("Previous month"));
    }

    [Fact(DisplayName = "Tooltip.showOnFocus false overrides the theme")]
    public void TooltipShowOnFocusFalseOverridesTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(tooltipTheme: new TooltipThemeData(ShowOnFocus: true), showOnFocus: false));

        SendKey(tester, LogicalKeyboardKey.Tab);
        Finds.Nothing(Find.Text("Previous month"));
    }

    [Fact(DisplayName = "Does not show on keyboard focus by default")]
    public void DoesNotShowOnKeyboardFocusByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp());

        SendKey(tester, LogicalKeyboardKey.Tab);
        Finds.Nothing(Find.Text("Previous month"));
    }

    [Fact(DisplayName = "Does not show for focus in touch highlight mode")]
    public void DoesNotShowForFocusInTouchHighlightMode()
    {
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTouch;
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(tooltipTheme: new TooltipThemeData(ShowOnFocus: true)));

        FocusNode node = Focus.Of(tester.Element(Find.ByIcon(Icons.ChevronLeft)));
        node.RequestFocus();
        tester.PumpAndSettle();
        Assert.True(node.HasFocus);
        Finds.Nothing(Find.Text("Previous month"));
    }

    [Fact(DisplayName = "Escape dismisses a tooltip shown for focus and keeps focus")]
    public void EscapeDismissesATooltipShownForFocusAndKeepsFocus()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(tooltipTheme: new TooltipThemeData(ShowOnFocus: true)));

        SendKey(tester, LogicalKeyboardKey.Tab);
        Finds.OneWidget(Find.Text("Previous month"));
        FocusNode focused = FocusManager.Instance.PrimaryFocus!;

        SendKey(tester, LogicalKeyboardKey.Escape);
        Finds.Nothing(Find.Text("Previous month"));
        Assert.Same(focused, FocusManager.Instance.PrimaryFocus);
    }

    [Fact(DisplayName = "Hides when focus leaves the widget")]
    public void HidesWhenFocusLeavesTheWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildApp(tooltipTheme: new TooltipThemeData(ShowOnFocus: true)));

        SendKey(tester, LogicalKeyboardKey.Tab);
        Finds.OneWidget(Find.Text("Previous month"));

        FocusManager.Instance.PrimaryFocus!.Unfocus();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Previous month"));
    }

    [Fact(DisplayName = "IconButton.tooltip shows on keyboard focus when the theme opts in")]
    public void IconButtonTooltipShowsOnKeyboardFocusWhenTheThemeOptsIn()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(tooltipTheme: new TooltipThemeData(ShowOnFocus: true)),
            home: new Scaffold(appBar: new AppBar(actions: [
                new IconButton(
                    tooltip: "Go to the next page",
                    onPressed: () => { },
                    icon: new Icon(Icons.NavigateNext))
            ]))));

        SendKey(tester, LogicalKeyboardKey.Tab);
        Finds.OneWidget(Find.Text("Go to the next page"));
    }
}
