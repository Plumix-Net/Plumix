using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/navigator_on_did_remove_page_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class NavigatorOnDidRemovePageUpstreamDartParityTests
{
    private static void BuildPages(
        IReadOnlyList<Page> pages,
        FrameworkDartTester tester,
        List<Page> removedPage,
        GlobalKey<NavigatorState>? navKey = null)
    {
        tester.PumpWidget(new MediaQuery(
            data: MediaQueryData.FromView(tester.View),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Navigator(key: navKey, pages: pages, onDidRemovePage: removedPage.Add))));
    }

    [Fact(DisplayName = "Page API will not call onDidRemovePage")]
    public void PageAPIWillNotCallOnDidRemovePage()
    {
        using var tester = new FrameworkDartTester();
        List<Page> removedPages = [];

        var page = new TestPage(key: new ValueKey<string>("page"), child: new Text("page"));
        var page1 = new TestPage(key: new ValueKey<string>("page1"), child: new Text("page1"));
        var page2 = new TestPage(key: new ValueKey<string>("page2"), child: new Text("page2"));
        var page3 = new TestPage(key: new ValueKey<string>("page3"), child: new Text("page3"));
        var page4 = new TestPage(key: new ValueKey<string>("page4"), child: new Text("page4"));
        var page5 = new TestPage(key: new ValueKey<string>("page5"), child: new Text("page5"));
        var page6 = new TestPage(key: new ValueKey<string>("page6"), child: new Text("page6"));
        BuildPages([page], tester, removedPage: removedPages);

        Finds.OneWidget(Find.Text("page"));

        BuildPages([page, page1, page2, page3], tester, removedPage: removedPages);
        BuildPages([page, page4, page5, page6], tester, removedPage: removedPages);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page6"));
        Assert.Empty(removedPages);

        BuildPages([page, page4, page5], tester, removedPage: removedPages);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page5"));
        Assert.Empty(removedPages);

        BuildPages([page], tester, removedPage: removedPages);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page"));
        Assert.Empty(removedPages);
    }

    [Fact(DisplayName = "pop calls onDidRemovePage")]
    public void PopCallsOnDidRemovePage()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        List<Page> removedPage = [];

        var page = new TestPage(key: new ValueKey<string>("page"), child: new Text("page"));
        var page1 = new TestPage(key: new ValueKey<string>("page1"), child: new Text("page1"));
        BuildPages([page, page1], tester, removedPage: removedPage, navKey: key);

        Finds.OneWidget(Find.Text("page1"));

        key.CurrentState!.Pop();

        // The page is removed from the pages list immediately to stop the pages
        // list from going out-of-sync if the widget is rebuilt during the
        // animation.
        tester.Pump();
        Assert.Equal((Page[])[page1], removedPage);

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("page"));
        Assert.Equal((Page[])[page1], removedPage);
    }

    [Fact(DisplayName = "pushReplacement calls onDidRemovePage")]
    public void PushReplacementCallsOnDidRemovePage()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        List<Page> removedPage = [];

        var page = new TestPage(key: new ValueKey<string>("page"), child: new Text("page"));
        var page1 = new TestPage(key: new ValueKey<string>("page1"), child: new Text("page1"));
        BuildPages([page, page1], tester, removedPage: removedPage, navKey: key);

        Finds.OneWidget(Find.Text("page1"));

        key.CurrentState!.PushReplacement(new PageRouteBuilder(
            pageBuilder: (_, _, _) => new Text("new page"),
            transitionsBuilder: (_, _, _, child) => child));

        // The page is removed from the pages list immediately to stop the pages
        // list from going out-of-sync if the widget is rebuilt during the
        // animation.
        tester.Pump();
        Assert.Equal((Page[])[page1], removedPage);

        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("new page"));
        Assert.Equal((Page[])[page1], removedPage);
    }
}
