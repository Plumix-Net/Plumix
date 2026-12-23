using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: the helper libraries of Flutter's own tests, one member per Dart declaration:
//   flutter/packages/flutter/test/widgets/two_dimensional_utils.dart

namespace Plumix.Tests;

internal static partial class DartTestKit
{
    internal static readonly Color KAmber100 = new Color(0xFFFFF8E1);

    internal static readonly Color KBlueAccent100 = new Color(0xFF82B1FF);

    internal static readonly TwoDimensionalChildBuilderDelegate BuilderDelegate =
        new TwoDimensionalChildBuilderDelegate(
        maxXIndex: 5,
        maxYIndex: 5,
        builder: (context, vicinity) => new Container(
            key: new ValueKey<ChildVicinity>(vicinity),
            color: vicinity.XIndex % 2 == 0 && vicinity.YIndex % 2 == 0
                ? KAmber100
                : (vicinity.XIndex % 2 != 0 && vicinity.YIndex % 2 != 0 ? KBlueAccent100 : null),
            height: 200.0,
            width: 200.0,
            child: new Center(child: new Text($"R{vicinity.XIndex}:C{vicinity.YIndex}"))));

    internal static readonly List<List<Widget>> Children = Enumerable.Range(0, 100).Select<int, List<Widget>>(
        xIndex => Enumerable.Range(0, 100).Select<int, Widget>(yIndex => new Container(
            color: xIndex % 2 == 0 && yIndex % 2 == 0
                ? KAmber100
                : (xIndex % 2 != 0 && yIndex % 2 != 0 ? KBlueAccent100 : null),
            height: 200.0,
            width: 200.0,
            child: new Center(child: new Text($"R{xIndex}:C{yIndex}")))).ToList()).ToList();

    private static ScrollCacheExtent CacheExtentOf(double cacheExtent, CacheExtentStyle? style) =>
        style == CacheExtentStyle.Viewport
            ? ScrollCacheExtent.Viewport(cacheExtent)
            : ScrollCacheExtent.Pixels(cacheExtent);

    internal static Widget SimpleBuilderTest(
        Axis mainAxis = Axis.Vertical,
        bool? primary = null,
        ScrollableDetails? verticalDetails = null,
        ScrollableDetails? horizontalDetails = null,
        TwoDimensionalChildBuilderDelegate? @delegate = null,
        double? cacheExtent = null,
        CacheExtentStyle? cacheExtentStyle = null,
        DiagonalDragBehavior? diagonalDrag = null,
        Clip? clipBehavior = null,
        string? restorationID = null,
        bool useCacheExtent = false,
        bool applyDimensions = true,
        bool forgetToLayoutChild = false,
        bool setLayoutOffset = true)
    {
        return new TestWidgetsApp(
            restorationScopeId: restorationID,
            home: new Align(child: new SimpleBuilderTableView(
                mainAxis: mainAxis,
                verticalDetails: verticalDetails ?? ScrollableDetails.Vertical(),
                horizontalDetails: horizontalDetails ?? ScrollableDetails.Horizontal(),
                scrollCacheExtent: cacheExtent is null ? null : CacheExtentOf(cacheExtent.Value, cacheExtentStyle),
                useCacheExtent: useCacheExtent,
                diagonalDragBehavior: diagonalDrag ?? DiagonalDragBehavior.None,
                clipBehavior: clipBehavior ?? Clip.HardEdge,
                @delegate: @delegate ?? BuilderDelegate,
                applyDimensions: applyDimensions,
                forgetToLayoutChild: forgetToLayoutChild,
                setLayoutOffset: setLayoutOffset)));
    }

    internal static Widget SimpleListTest(
        Axis mainAxis = Axis.Vertical,
        bool? primary = null,
        ScrollableDetails? verticalDetails = null,
        ScrollableDetails? horizontalDetails = null,
        TwoDimensionalChildListDelegate? @delegate = null,
        DiagonalDragBehavior? diagonalDrag = null,
        Clip? clipBehavior = null)
    {
        return new TestWidgetsApp(home: new Align(child: new SimpleListTableView(
            mainAxis: mainAxis,
            verticalDetails: verticalDetails ?? ScrollableDetails.Vertical(),
            horizontalDetails: horizontalDetails ?? ScrollableDetails.Horizontal(),
            diagonalDragBehavior: diagonalDrag ?? DiagonalDragBehavior.None,
            clipBehavior: clipBehavior ?? Clip.HardEdge,
            @delegate: @delegate ?? new TwoDimensionalChildListDelegate(children: Children))));
    }

    internal sealed class KeepAliveCheckBox : StatefulWidget
    {
        public KeepAliveCheckBox(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new KeepAliveCheckBoxState();
    }

    // Dart mixes in ToggleableStateMixin as well; a tap that toggles the value is all the tests need of it.
    internal sealed class KeepAliveCheckBoxState : AutomaticKeepAliveClientMixin<KeepAliveCheckBox>
    {
        public bool CheckValue { get; private set; }

        public bool WantsKeepAlive => WantKeepAlive;

        protected override bool WantKeepAlive => CheckValue;

        public override Widget Build(BuildContext context) => new GestureDetector(
            onTap: () => SetState(() =>
            {
                CheckValue = !CheckValue;
                UpdateKeepAlive();
            }),
            behavior: HitTestBehavior.Opaque,
            child: new SizedBox(width: 48.0, height: 48.0));
    }

    internal sealed class KeepAliveOnlyWhenHovered : StatefulWidget
    {
        public Widget Child { get; }

        public KeepAliveOnlyWhenHovered(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override State CreateState() => new KeepAliveOnlyWhenHoveredState();
    }

    internal sealed class KeepAliveOnlyWhenHoveredState : AutomaticKeepAliveClientMixin<KeepAliveOnlyWhenHovered>
    {
        private bool _hovered = false;

        protected override bool WantKeepAlive => _hovered;

        public override Widget Build(BuildContext context)
        {
            base.Build(context);
            return new MouseRegion(
                onEnter: _ => SetState(() =>
                {
                    _hovered = true;
                    UpdateKeepAlive();
                }),
                onExit: _ => SetState(() =>
                {
                    _hovered = false;
                    UpdateKeepAlive();
                }),
                child: Widget.Child);
        }
    }
}
