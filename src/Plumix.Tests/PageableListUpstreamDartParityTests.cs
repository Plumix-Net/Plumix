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

// Dart parity source: flutter/packages/flutter/test/widgets/pageable_list_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PageableListUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Size PageSize = new Size(600.0, 300.0);

    private static readonly List<int> DefaultPages = [0, 1, 2, 3, 4, 5];

    private static readonly List<GlobalKey> GlobalKeys =
        DefaultPages.Select(GlobalKey (_) => new LabeledGlobalKey<State>(null)).ToList();

    private static int? CurrentPage;

    [Fact(DisplayName = "PageView default control")]
    public void PageViewDefaultControl()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new PageView())));
    }

    [Fact(DisplayName = "PageView control test (LTR)")]
    public void PageViewControlTestLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        CurrentPage = null;
        tester.PumpWidget(BuildFrame(textDirection: TextDirection.Ltr));
        Assert.Null(CurrentPage);
        PageLeft(tester);
        Assert.Equal(1, CurrentPage);

        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        PageRight(tester);
        Assert.Equal(0, CurrentPage);

        Finds.OneWidget(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        PageRight(tester);
        Assert.Equal(0, CurrentPage);
    }

    [Fact(DisplayName = "PageView with reverse (LTR)")]
    public void PageViewWithReverseLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        CurrentPage = null;
        tester.PumpWidget(BuildFrame(reverse: true, textDirection: TextDirection.Ltr));
        PageRight(tester);
        Assert.Equal(1, CurrentPage);

        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        PageLeft(tester);
        Assert.Equal(0, CurrentPage);

        Finds.OneWidget(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        PageLeft(tester);
        Assert.Equal(0, CurrentPage);

        Finds.OneWidget(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));
    }

    [Fact(DisplayName = "PageView control test (RTL)")]
    public void PageViewControlTestRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        CurrentPage = null;
        tester.PumpWidget(BuildFrame(textDirection: TextDirection.Rtl));
        PageRight(tester);
        Assert.Equal(1, CurrentPage);

        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        PageLeft(tester);
        Assert.Equal(0, CurrentPage);

        Finds.OneWidget(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        PageLeft(tester);
        Assert.Equal(0, CurrentPage);

        Finds.OneWidget(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));
    }

    [Fact(DisplayName = "PageView with reverse (RTL)")]
    public void PageViewWithReverseRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        CurrentPage = null;
        tester.PumpWidget(BuildFrame(reverse: true, textDirection: TextDirection.Rtl));
        Assert.Null(CurrentPage);
        PageLeft(tester);
        Assert.Equal(1, CurrentPage);

        Finds.Nothing(Find.Text("0"));
        Finds.OneWidget(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        PageRight(tester);
        Assert.Equal(0, CurrentPage);

        Finds.OneWidget(Find.Text("0"));
        Finds.Nothing(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        Finds.Nothing(Find.Text("3"));
        Finds.Nothing(Find.Text("4"));
        Finds.Nothing(Find.Text("5"));

        PageRight(tester);
        Assert.Equal(0, CurrentPage);
    }

    private static Widget BuildPage(int page)
    {
        return new SizedBox(
            key: GlobalKeys[page],
            width: PageSize.Width,
            height: PageSize.Height,
            child: new Text(page.ToString()));
    }

    private static Widget BuildFrame(TextDirection textDirection, bool reverse = false, List<int>? pages = null)
    {
        pages ??= DefaultPages;
        var child = new PageView(
            reverse: reverse,
            onPageChanged: page => CurrentPage = page,
            children: pages.Select<int, Widget>(BuildPage).ToList());

        // The test framework forces the frame to be 800x600, so we need to create
        // an outer container where we can change the size.
        return new Directionality(
            textDirection: textDirection,
            child: new Center(child: new SizedBox(width: PageSize.Width, height: PageSize.Height, child: child)));
    }

    private static void Page(FrameworkDartTester tester, Offset offset)
    {
        string itemText = CurrentPage != null ? $"{CurrentPage}" : "0";
        tester.Drag(Find.Text(itemText), offset);
        tester.PumpAndSettle();
    }

    private static void PageLeft(FrameworkDartTester tester)
    {
        Page(tester, new Offset(-PageSize.Width, 0.0));
    }

    private static void PageRight(FrameworkDartTester tester)
    {
        Page(tester, new Offset(PageSize.Width, 0.0));
    }
}
