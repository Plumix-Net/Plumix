using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/bottom_tab_bar_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoBottomTabBarUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "BottomNavigationBar.label will create a text widget")]
    public void BottomNavigationBarLabelWillCreateATextWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpWidgetWithBoilerplate(
            tester,
            new MediaQuery(
                data: new MediaQueryData(),
                child: new CupertinoTabBar(
                    items: [
                        new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Search), label: "Tab 1"),
                        new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Settings), label: "Tab 2")
                    ],
                    currentIndex: 1)));

        Finds.OneWidget(Find.Text("Tab 1"));
        Finds.OneWidget(Find.Text("Tab 2"));
    }

    [Fact(DisplayName = "Ensure bar height will not change when toggle keyboard")]
    public void EnsureBarHeightWillNotChangeWhenToggleKeyboard()
    {
        using FrameworkDartTester tester = CreateTester();
        double tabBarHeight = 56.0;
        var tabBar = new CupertinoTabBar(
            height: tabBarHeight,
            items: [
                new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Search), label: "Aka"),
                new BottomNavigationBarItem(icon: new Icon(CupertinoIcons.Settings), label: "Shiro")
            ]);

        double bottomPadding = 34.0;

        // Test the height is correct when keyboard not showing.
        // So viewInset should be 0.0.
        PumpWidgetWithBoilerplate(
            tester,
            new MediaQuery(
                data: new MediaQueryData(
                    Padding: EdgeInsets.Only(bottom: bottomPadding),
                    ViewPadding: EdgeInsets.Only(bottom: bottomPadding)),
                child: new CupertinoTabScaffold(
                    tabBar: tabBar,
                    tabBuilder: (_, _) =>
                    {
                        return new Placeholder();
                    })));
        Assert.Equal(tabBarHeight + bottomPadding, tester.GetSize(Find.ByType<CupertinoTabBar>()).Height);

        // Now show keyboard, and test the bar height will not change.
        PumpWidgetWithBoilerplate(
            tester,
            new MediaQuery(
                data: new MediaQueryData(
                    ViewPadding: EdgeInsets.Only(bottom: bottomPadding),
                    ViewInsets: EdgeInsets.Only(bottom: 336.0)),
                child: new CupertinoTabScaffold(
                    tabBar: tabBar,
                    tabBuilder: (_, _) =>
                    {
                        return new Placeholder();
                    })));

        // Expect the bar height should not change.
        Assert.Equal(tabBarHeight + bottomPadding, tester.GetSize(Find.ByType<CupertinoTabBar>()).Height);
    }

    private static void PumpWidgetWithBoilerplate(FrameworkDartTester tester, Widget widget)
    {
        tester.PumpWidget(new Localizations(
            locale: new Locale("en", "US"),
            delegates: [DefaultWidgetsLocalizations.Delegate, DefaultCupertinoLocalizations.Delegate],
            child: new Directionality(textDirection: TextDirection.Ltr, child: widget)));
    }
}
