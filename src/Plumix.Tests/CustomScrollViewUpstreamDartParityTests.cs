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

// Dart parity source: flutter/packages/flutter/test/widgets/custom_scroll_view_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CustomScrollViewUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "CustomScrollView.center update test 1")]
    public void CustomScrollViewCenterUpdateTest1()
    {
        using FrameworkDartTester tester = CreateTester();
        Key centerKey = new UniqueKey();
        StateSetter setState = null!;
        bool hasKey = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                center: centerKey,
                slivers:
                [
                    new SliverToBoxAdapter(key: new ValueKey<string>("a"), child: new SizedBox(height: 100.0)),
                    new StatefulBuilder(
                        key: centerKey,
                        builder: (context, setter) =>
                        {
                            setState = setter;
                            if (hasKey)
                            {
                                return new SliverToBoxAdapter(
                                    key: new ValueKey<string>("b"),
                                    child: new SizedBox(height: 100.0));
                            }
                            else
                            {
                                return new SliverToBoxAdapter(child: new SizedBox(height: 100.0));
                            }
                        }),
                ])));
        tester.PumpAndSettle();

        // Change the center key will trigger the old RenderObject remove and a new
        // RenderObject insert.
        setState(() => hasKey = true);

        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "CustomScrollView.center update test 2")]
    public void CustomScrollViewCenterUpdateTest2()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Widget> slivers1 =
        [
            new SliverToBoxAdapter(key: new ValueKey<string>("a"), child: new SizedBox(height: 100.0)),
            new SliverToBoxAdapter(key: new ValueKey<string>("b"), child: new SizedBox(height: 100.0)),
            new SliverToBoxAdapter(key: new ValueKey<string>("c"), child: new SizedBox(height: 100.0)),
        ];

        List<Widget> slivers2 =
        [
            new SliverToBoxAdapter(key: new ValueKey<string>("c"), child: new SizedBox(height: 100.0)),
            new SliverToBoxAdapter(key: new ValueKey<string>("d"), child: new SizedBox(height: 100.0)),
            new SliverToBoxAdapter(key: new ValueKey<string>("a"), child: new SizedBox(height: 100.0)),
        ];

        Widget BuildFrame(List<Widget> slivers, Key center)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new CustomScrollView(center: center, slivers: slivers));
        }

        tester.PumpWidget(BuildFrame(slivers1, new ValueKey<string>("b")));
        tester.PumpAndSettle();

        tester.PumpWidget(BuildFrame(slivers2, new ValueKey<string>("d")));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "CustomScrollView.center")]
    public void CustomScrollViewCenter()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverToBoxAdapter(key: new ValueKey<string>("a"), child: new SizedBox(height: 100.0)),
                    new SliverToBoxAdapter(key: new ValueKey<string>("b"), child: new SizedBox(height: 100.0)),
                ],
                center: new ValueKey<string>("a"))));
        tester.PumpAndSettle();
        Assert.Equal(
            Rect.FromLTRB(0.0, 0.0, 800.0, 100.0),
            tester.GetRect(Find.Descendant(
                of: Find.ByKey(new ValueKey<string>("a")),
                matching: Find.ByType<SizedBox>())));
        Assert.Equal(
            Rect.FromLTRB(0.0, 100.0, 800.0, 200.0),
            tester.GetRect(Find.Descendant(
                of: Find.ByKey(new ValueKey<string>("b")),
                matching: Find.ByType<SizedBox>())));
    }

    [Fact(DisplayName = "CustomScrollView.center")]
    public void CustomScrollViewCenter2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverToBoxAdapter(key: new ValueKey<string>("a"), child: new SizedBox(height: 100.0)),
                    new SliverToBoxAdapter(key: new ValueKey<string>("b"), child: new SizedBox(height: 100.0)),
                ],
                center: new ValueKey<string>("b"))));
        tester.PumpAndSettle();
        Assert.Equal(
            Rect.FromLTRB(0.0, -100.0, 800.0, 0.0),
            tester.GetRect(Find.Descendant(
                of: Find.ByKey(new ValueKey<string>("a"), skipOffstage: false),
                matching: Find.ByType<SizedBox>(skipOffstage: false))));
        Assert.Equal(
            Rect.FromLTRB(0.0, 0.0, 800.0, 100.0),
            tester.GetRect(Find.Descendant(
                of: Find.ByKey(new ValueKey<string>("b")),
                matching: Find.ByType<SizedBox>())));
    }

    [Fact(DisplayName = "CustomScrollView.anchor")]
    public void CustomScrollViewAnchor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverToBoxAdapter(key: new ValueKey<string>("a"), child: new SizedBox(height: 100.0)),
                    new SliverToBoxAdapter(key: new ValueKey<string>("b"), child: new SizedBox(height: 100.0)),
                ],
                center: new ValueKey<string>("b"),
                anchor: 1.0)));
        tester.PumpAndSettle();
        Assert.Equal(
            Rect.FromLTRB(0.0, 500.0, 800.0, 600.0),
            tester.GetRect(Find.Descendant(
                of: Find.ByKey(new ValueKey<string>("a")),
                matching: Find.ByType<SizedBox>())));
        Assert.Equal(
            Rect.FromLTRB(0.0, 600.0, 800.0, 700.0),
            tester.GetRect(Find.Descendant(
                of: Find.ByKey(new ValueKey<string>("b"), skipOffstage: false),
                matching: Find.ByType<SizedBox>(skipOffstage: false))));
    }
}
