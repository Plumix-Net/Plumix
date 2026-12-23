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

// Dart parity source: flutter/packages/flutter/test/widgets/layout_builder_mutations_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LayoutBuilderMutationsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Moving a global key from another LayoutBuilder at layout time")]
    public void MovingAGlobalKeyFromAnotherLayoutBuilderAtLayoutTime()
    {
        using FrameworkDartTester tester = CreateTester();
        var victimKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Row(
            textDirection: TextDirection.Ltr,
            children:
            [
                new Wrapper(child: new LayoutBuilder(builder: (context, constraints) => new SizedBox())),
                new Wrapper(child: new Wrapper(child: new LayoutBuilder(builder: (context,
                    constraints) => new Wrapper(child: new SizedBox(
                    key: victimKey))))),
            ]));

        tester.PumpWidget(new Row(
            textDirection: TextDirection.Ltr,
            children:
            [
                new Wrapper(child: new LayoutBuilder(builder: (context, constraints) => new Wrapper(child: new SizedBox(
                    key: victimKey)))),
                new Wrapper(child: new Wrapper(child: new LayoutBuilder(
                    builder: (context, constraints) => new SizedBox()))),
            ]));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Moving a global key from another SliverLayoutBuilder at layout time")]
    public void MovingAGlobalKeyFromAnotherSliverLayoutBuilderAtLayoutTime()
    {
        using FrameworkDartTester tester = CreateTester();
        var victimKey1 = new LabeledGlobalKey<State>(null);
        var victimKey2 = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverLayoutBuilder(builder: (context, constraint) => new SliverPadding(
                        key: victimKey1,
                        padding: EdgeInsets.FromLTRB(1.0, 2.0, 3.0, 4.0))),
                    new SliverLayoutBuilder(builder: (context, constraint) => new SliverPadding(
                        key: victimKey2,
                        padding: EdgeInsets.FromLTRB(5.0, 7.0, 11.0, 13.0))),
                    new SliverLayoutBuilder(builder: (context,
                        constraint) => new SliverPadding(padding: EdgeInsets.FromLTRB(
                        5.0,
                        7.0,
                        11.0,
                        13.0))),
                ])));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CustomScrollView(
                slivers:
                [
                    new SliverLayoutBuilder(builder: (context, constraint) => new SliverPadding(
                        key: victimKey2,
                        padding: EdgeInsets.FromLTRB(1.0, 2.0, 3.0, 4.0))),
                    new SliverLayoutBuilder(builder: (context,
                        constraint) => new SliverPadding(padding: EdgeInsets.FromLTRB(
                        5.0,
                        7.0,
                        11.0,
                        13.0))),
                    new SliverLayoutBuilder(builder: (context, constraint) => new SliverPadding(
                        key: victimKey1,
                        padding: EdgeInsets.FromLTRB(5.0, 7.0, 11.0, 13.0))),
                ])));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "LayoutBuilder does not layout twice")]
    public void LayoutBuilderDoesNotLayoutTwice()
    {
        using FrameworkDartTester tester = CreateTester();
        // This widget marks itself dirty when the closest MediaQuery changes.
        var widget = new LayoutCount();
        StateSetter setState = null!;
        bool updated = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new StatefulBuilder(builder: (context, setter) =>
            {
                setState = setter;
                return new MediaQuery(
                    data: updated ? new MediaQueryData(PlatformBrightness: Brightness.Dark) : new MediaQueryData(),
                    child: new LayoutBuilder(builder: (context, constraints) => new Center(child: SizedBox.Square(
                        dimension: 20.0,
                        child: new Center(child: SizedBox.Square(dimension: updated ? 10.0 : 20.0, child: widget))))));
            })));

        Assert.True(widget._renderObject.LayoutCount == 1);
        setState(() => updated = true);

        tester.Pump();
        Assert.Equal(2, widget._renderObject.LayoutCount);
    }

    private sealed class Wrapper : StatelessWidget
    {
        public Widget Child { get; }

        public Wrapper(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override Widget Build(BuildContext context) => Child;
    }

    private sealed class LayoutCount : LeafRenderObjectWidget
    {
        internal RenderLayoutCount _renderObject = null!;

        public override RenderObject CreateRenderObject(BuildContext context)
        {
            return _renderObject = new RenderLayoutCount(MediaQuery.Of(context));
        }

        public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
        {
            ((RenderLayoutCount)renderObject).MediaQuery = MediaQuery.Of(context);
        }
    }

    private sealed class RenderLayoutCount : RenderProxyBox
    {
        public int LayoutCount { get; set; } = 0;

        private MediaQueryData _mediaQuery;

        public RenderLayoutCount(MediaQueryData mediaQuery)
        {
            _mediaQuery = mediaQuery;
        }

        public MediaQueryData MediaQuery
        {
            get => _mediaQuery;
            set
            {
                if (!Equals(value, _mediaQuery))
                {
                    _mediaQuery = value;
                    MarkNeedsLayout();
                }
            }
        }

        protected override bool SizedByParent => true;

        protected override void PerformLayout()
        {
            LayoutCount += 1;
        }
    }
}
