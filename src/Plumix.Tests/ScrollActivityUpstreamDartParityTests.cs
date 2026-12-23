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

// Dart parity source: flutter/packages/flutter/test/widgets/scroll_activity_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollActivityUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Scrolling with list view changes, leaving the overscroll")]
    public void ScrollingWithListViewChangesLeavingTheOverscroll()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(new TestWidgetsApp(home: new ListView(controller: controller, children: Children(30))));
        double thirty = controller.Position.MaxScrollExtent;
        controller.JumpTo(thirty);
        tester.Pump();
        controller.JumpTo(thirty + 100.0);
        // past the end
        tester.Pump();
        tester.PumpWidget(new TestWidgetsApp(home: new ListView(controller: controller, children: Children(31))));
        Assert.Equal(thirty + 100.0, controller.Position.Pixels);
        // has the same position, but no longer overscrolled
        Assert.Equal(1, tester.PumpAndSettle());
        // doesn't have ballistic animation...
        Assert.Equal(thirty + 100.0, controller.Position.Pixels);
    }

    [Fact(DisplayName = "Scrolling with list view changes, remaining overscrolled")]
    public void ScrollingWithListViewChangesRemainingOverscrolled()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new ScrollController();
        tester.PumpWidget(new TestWidgetsApp(home: new ListView(controller: controller, children: Children(30))));
        double thirty = controller.Position.MaxScrollExtent;
        controller.JumpTo(thirty);
        tester.Pump();
        controller.JumpTo(thirty + 200.0);
        // past the end
        tester.Pump();
        tester.PumpWidget(new TestWidgetsApp(home: new ListView(controller: controller, children: Children(31))));
        Assert.Equal(thirty + 200.0, controller.Position.Pixels);
        // has the same position, still overscrolled
        Assert.Equal(8, tester.PumpAndSettle());
        // now it goes ballistic...
        Assert.Equal(thirty + 100.0, controller.Position.Pixels);
    }

    [Fact(DisplayName = "Ability to keep a PageView at the end manually (issue 62209)")]
    public void AbilityToKeepAPageViewAtTheEndManuallyIssue62209()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new TestWidgetsApp(home: new PageView62209()));
        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 100"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(-800.0, 0.0));
        tester.Pump();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 2"));
        Finds.Nothing(Find.Text("Page 100"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(-800.0, 0.0));
        tester.Pump();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 3"));
        Finds.Nothing(Find.Text("Page 100"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(-800.0, 0.0));
        tester.Pump();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 4"));
        Finds.Nothing(Find.Text("Page 100"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(-800.0, 0.0));
        tester.Pump();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 5"));
        Finds.Nothing(Find.Text("Page 100"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(-800.0, 0.0));
        tester.Pump();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 5"));
        Finds.OneWidget(Find.Text("Page 100"));
        tester.Tap(Find.ByType<TestButton>());
        // 6
        tester.Pump();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 6"));
        Finds.Nothing(Find.Text("Page 5"));
        Finds.OneWidget(Find.Text("Page 100"));
        tester.Tap(Find.ByType<TestButton>());
        // 7
        tester.Pump();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 6"));
        Finds.Nothing(Find.Text("Page 7"));
        Finds.Nothing(Find.Text("Page 5"));
        Finds.OneWidget(Find.Text("Page 100"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(800.0, 0.0));
        tester.Pump();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 5"));
        Finds.Nothing(Find.Text("Page 100"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(800.0, 0.0));
        tester.Pump();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.OneWidget(Find.Text("Page 4"));
        Finds.Nothing(Find.Text("Page 5"));
        Finds.Nothing(Find.Text("Page 100"));
        tester.Tap(Find.ByType<TestButton>());
        // 8
        tester.Pump();
        Finds.Nothing(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 8"));
        Finds.OneWidget(Find.Text("Page 4"));
        Finds.Nothing(Find.Text("Page 5"));
        Finds.Nothing(Find.Text("Page 100"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(800.0, 0.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Page 3"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(800.0, 0.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Page 2"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(800.0, 0.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Page 6"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(800.0, 0.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Page 7"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(800.0, 0.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Page 8"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(800.0, 0.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Page 1"));
        tester.Tap(Find.ByType<TestButton>());
        // 9
        tester.Pump();
        Finds.OneWidget(Find.Text("Page 1"));
        Finds.Nothing(Find.Text("Page 9"));
        tester.Drag(Find.ByType<PageView62209>(), new Offset(-800.0, 0.0));
        tester.Pump();
        Finds.OneWidget(Find.Text("Page 9"));
    }

    private static List<Widget> Children(int n)
    {
        return Enumerable.Range(0, n).Select<int, Widget>(i => new SizedBox(height: 100.0, child: new Text($"{i}")))
            .ToList();
    }

    private sealed class PageView62209 : StatefulWidget
    {
        public PageView62209(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new PageView62209State();
    }

    private sealed class PageView62209State : State<PageView62209>
    {
        private int _nextPageNum = 1;

        private readonly List<Carousel62209Page> _pages = [];

        public override void InitState()
        {
            base.InitState();
            for (int i = 0; i < 5; i++)
            {
                _pages.Add(new Carousel62209Page(
                    key: new ValueKey<string>($"{_nextPageNum}"),
                    number: _nextPageNum++));
            }
            _pages.Add(new Carousel62209Page(number: 100));
        }

        public override Widget Build(BuildContext context)
        {
            return new Column(
                children:
                [
                    new Expanded(child: new Carousel62209(pages: _pages)),
                    new TestButton(
                        child: new Text("ADD PAGE"),
                        onPressed: () => SetState(() => _pages.Insert(
                            1,
                            new Carousel62209Page(
                                key: new ValueKey<string>($"{_nextPageNum}"),
                                number: _nextPageNum++)))),
                ]);
        }
    }

    private sealed class Carousel62209Page : StatelessWidget
    {
        public int Number { get; }

        public Carousel62209Page(int number, Key? key = null) : base(key: key)
        {
            Number = number;
        }

        public override Widget Build(BuildContext context)
        {
            return new Center(child: new Text($"Page {Number}"));
        }
    }

    private sealed class Carousel62209 : StatefulWidget
    {
        public List<Carousel62209Page> Pages { get; }

        public Carousel62209(List<Carousel62209Page> pages, Key? key = null) : base(key: key)
        {
            Pages = pages;
        }

        public override State CreateState() => new Carousel62209State();
    }

    private sealed class Carousel62209State : State<Carousel62209>
    {
        private PageController _pageController = null!;

        private int _currentPage = 0;

        private List<Carousel62209Page> _pages = null!;

        private bool _jumpingToPage = false;

        public override void InitState()
        {
            base.InitState();
            _pages = Widget.Pages.ToList();
            _pageController = new PageController(keepPage: false);
        }

        public override void DidUpdateWidget(Carousel62209 oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            if (!_jumpingToPage)
            {
                int newPage = -1;
                for (int i = 0; i < Widget.Pages.Count; i++)
                {
                    if (Widget.Pages[i].Number == _pages[_currentPage].Number)
                    {
                        newPage = i;
                    }
                }
                if (newPage == _currentPage)
                {
                    _pages = Widget.Pages.ToList();
                }
                else
                {
                    _jumpingToPage = true;
                    SchedulerBinding.Instance.AddPostFrameCallback(_ =>
                    {
                        if (Mounted)
                        {
                            SetState(() =>
                            {
                                _pages = Widget.Pages.ToList();
                                _currentPage = newPage;
                                _pageController.JumpToPage(_currentPage);
                                SchedulerBinding.Instance.AddPostFrameCallback(_ => _jumpingToPage = false);
                            });
                        }
                    });
                }
            }
        }

        public override void Dispose()
        {
            _pageController.Dispose();
            base.Dispose();
        }

        private bool HandleScrollNotification(ScrollNotification notification)
        {
            if (notification is ScrollUpdateNotification)
            {
                int page = (int)Math.Round(_pageController.Page!.Value);
                if (!_jumpingToPage && _currentPage != page)
                {
                    _currentPage = page;
                }
            }
            return true;
        }

        public override Widget Build(BuildContext context)
        {
            return new NotificationListener<ScrollNotification>(
                onNotification: HandleScrollNotification,
                child: PageView.Builder(
                    controller: _pageController,
                    itemCount: _pages.Count,
                    itemBuilder: (context, index) => _pages[index]));
        }
    }
}
