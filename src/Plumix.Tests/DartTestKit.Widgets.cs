using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;

// Dart parity source: the helper libraries of Flutter's own tests, one member per Dart declaration:
//   flutter/packages/flutter/test/widgets/states.dart
//   flutter/packages/flutter/test/widgets/sliver_utils.dart
//   flutter/packages/flutter/test/widgets/sliver_test_utils.dart
//   flutter/packages/flutter/test/widgets/test_widgets.dart
//   flutter/packages/flutter/test/widgets/navigator_utils.dart
//   flutter/packages/flutter/test/widgets/test_page_tester.dart
//   flutter/packages/flutter/test/widgets/utils.dart
//   flutter/packages/flutter/test/widgets/test_border.dart
//   flutter/packages/flutter/test/widgets/gesture_utils.dart
//   flutter/packages/flutter/test/widgets/observer_tester.dart
//   flutter/packages/flutter/test/widgets/route_tester.dart

namespace Plumix.Tests;

internal static partial class DartTestKit
{
    internal static readonly List<string> KStates =
    [
        "Alabama",
        "Alaska",
        "Arizona",
        "Arkansas",
        "California",
        "Colorado",
        "Connecticut",
        "Delaware",
        "Florida",
        "Georgia",
        "Hawaii",
        "Idaho",
        "Illinois",
        "Indiana",
        "Iowa",
        "Kansas",
        "Kentucky",
        "Louisiana",
        "Maine",
        "Maryland",
        "Massachusetts",
        "Michigan",
        "Minnesota",
        "Mississippi",
        "Missouri",
        "Montana",
        "Nebraska",
        "Nevada",
        "New Hampshire",
        "New Jersey",
        "New Mexico",
        "New York",
        "North Carolina",
        "North Dakota",
        "Ohio",
        "Oklahoma",
        "Oregon",
        "Pennsylvania",
        "Rhode Island",
        "South Carolina",
        "South Dakota",
        "Tennessee",
        "Texas",
        "Utah",
        "Vermont",
        "Virginia",
        "Washington",
        "West Virginia",
        "Wisconsin",
        "Wyoming",
    ];

    internal static void VerifySliverGeometry(GlobalKey key, bool visible, double paintExtent)
    {
        var target = (RenderSliver)key.CurrentContext!.FindRenderObject()!;
        SliverGeometry geometry = target.Geometry!;
        Assert.Equal(visible, geometry.Visible);
        Assert.Equal(paintExtent, geometry.PaintExtent);
    }

    internal static readonly BoxDecoration KBoxDecorationA = new BoxDecoration(Color: new Color(0xFFFF0000));

    internal static readonly BoxDecoration KBoxDecorationB = new BoxDecoration(Color: new Color(0xFF00FF00));

    internal static readonly BoxDecoration KBoxDecorationC = new BoxDecoration(Color: new Color(0xFF0000FF));

    internal sealed class TestBuildCounter : StatelessWidget
    {
        public static int BuildCount { get; set; } = 0;

        public TestBuildCounter(Key? key = null) : base(key: key)
        {
        }

        public override Widget Build(BuildContext context)
        {
            BuildCount += 1;
            return new DecoratedBox(decoration: KBoxDecorationA);
        }
    }

    internal sealed class FlipWidget : StatefulWidget
    {
        public Widget Left { get; }

        public Widget Right { get; }

        public FlipWidget(Widget left, Widget right, Key? key = null) : base(key: key)
        {
            Left = left;
            Right = right;
        }

        public override State CreateState() => new FlipWidgetState();
    }

    internal sealed class FlipWidgetState : State<FlipWidget>
    {
        private bool _showLeft = true;

        public void Flip()
        {
            SetState(() => _showLeft = !_showLeft);
        }

        public override Widget Build(BuildContext context)
        {
            return _showLeft ? Widget.Left : Widget.Right;
        }
    }

    internal static void FlipStatefulWidget(FrameworkDartTester tester, bool skipOffstage = true)
    {
        tester.State<FlipWidgetState>(Find.ByType<FlipWidget>(skipOffstage: skipOffstage)).Flip();
    }

    internal static void SimulateSystemBack()
    {
        ByteData? message = new JsonMessageCodec().EncodeMessage(new Dictionary<string, object?>
        {
            ["method"] = "popRoute",
        });
        _ = ServicesBinding.Instance.DefaultBinaryMessenger.HandlePlatformMessage("flutter/navigation", message, null);
    }

    internal static Widget DefaultTransitionsBuilder(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child)
    {
        return child;
    }

    internal sealed record TestPage<T> : Page
    {
        public Widget Child { get; }

        public bool MaintainState { get; }

        public bool FullscreenDialog { get; }

        public bool AllowSnapshotting { get; }

        public RouteTransitionsBuilder TransitionsBuilder { get; }

        public TestPage(
            Widget child,
            bool maintainState = true,
            bool fullscreenDialog = false,
            bool allowSnapshotting = true,
            RouteTransitionsBuilder? transitionsBuilder = null,
            LocalKey? key = null,
            string? name = null,
            object? arguments = null,
            string? restorationId =
                null) : base(key: key, name: name, arguments: arguments, restorationId: restorationId)
        {
            transitionsBuilder ??= DefaultTransitionsBuilder;
            Child = child;
            MaintainState = maintainState;
            FullscreenDialog = fullscreenDialog;
            AllowSnapshotting = allowSnapshotting;
            TransitionsBuilder = transitionsBuilder;
        }

        public override Route CreateRoute(BuildContext context)
        {
            return new PageRouteBuilder(
                settings: this,
                maintainState: MaintainState,
                fullscreenDialog: FullscreenDialog,
                allowSnapshotting: AllowSnapshotting,
                pageBuilder: (context, animation, secondaryAnimation) => Child,
                transitionsBuilder: TransitionsBuilder);
        }
    }

    internal static Color GetTestColor(int index)
    {
        List<Color> colors =
        [
            new Color(0xFFFF0000),
            new Color(0xFF00FF00),
            new Color(0xFF0000FF),
            new Color(0xFFFFFF00),
            new Color(0xFFFF00FF),
            new Color(0xFF00FFFF),
        ];

        return colors[index % colors.Count];
    }

    internal sealed record TestBorder : ShapeBorder
    {
        public Action<string> OnLog { get; }

        public TestBorder(Action<string> onLog)
        {
            OnLog = onLog;
        }

        public override EdgeInsetsGeometry Dimensions => EdgeInsetsDirectional.Only(start: 1.0);

        public override ShapeBorder Scale(double t) => new TestBorder(OnLog);

        public override Path GetInnerPath(Rect rect, TextDirection? textDirection = null)
        {
            OnLog($"getInnerPath {rect} {UpstreamDartTestBase.DartName(textDirection!.Value)}");
            return new Path();
        }

        public override Path GetOuterPath(Rect rect, TextDirection? textDirection = null)
        {
            OnLog($"getOuterPath {rect} {UpstreamDartTestBase.DartName(textDirection!.Value)}");
            return new Path();
        }

        public override void Paint(Canvas canvas, Rect rect, TextDirection? textDirection = null)
        {
            OnLog($"paint {rect} {UpstreamDartTestBase.DartName(textDirection!.Value)}");
        }
    }

    internal static void ScrollAt(Offset position, FrameworkDartTester tester, Offset? offset = null)
    {
        Offset effectiveOffset = offset ?? new Offset(0.0, 20.0);
        var testPointer = new TestPointer(tester, 1, PointerDeviceKind.Mouse);
        // Create a hover event so that |testPointer| has a location when generating the scroll.
        testPointer.Hover(position);
        tester.SendEventToBinding(testPointer.Scroll(effectiveOffset));
    }

    internal sealed class TestObserver : NavigatorObserver
    {
        public Action<Route?, Route?>? OnPushed { get; set; }

        public Action<Route?, Route?>? OnPopped { get; set; }

        public Action<Route?, Route?>? OnRemoved { get; set; }

        public Action<Route?, Route?>? OnReplaced { get; set; }

        public Action<Route?, Route?>? OnStartUserGesture { get; set; }

        public override void DidPush(Route route, Route? previousRoute)
        {
            OnPushed?.Invoke(route, previousRoute);
        }

        public override void DidPop(Route route, Route? previousRoute)
        {
            OnPopped?.Invoke(route, previousRoute);
        }

        public override void DidRemove(Route route, Route? previousRoute)
        {
            OnRemoved?.Invoke(route, previousRoute);
        }

        public override void DidReplace(Route? oldRoute = null, Route? newRoute = null)
        {
            OnReplaced?.Invoke(newRoute, oldRoute);
        }

        public override void DidStartUserGesture(Route route, Route? previousRoute)
        {
            OnStartUserGesture?.Invoke(route, previousRoute);
        }
    }

    internal sealed record ZeroTransitionPage<T> : Page
    {
        public Widget? Child { get; }

        public WidgetBuilder? Builder { get; }

        public bool AllowSnapshotting { get; }

        public ZeroTransitionPage(
            LocalKey? key = null,
            object? arguments = null,
            string? name = null,
            Widget? child = null,
            WidgetBuilder? builder = null,
            bool allowSnapshotting = true) : base(key: key, arguments: arguments, name: name)
        {
            Child = child;
            Builder = builder;
            AllowSnapshotting = allowSnapshotting;
        }

        public override Route CreateRoute(BuildContext context)
        {
            return new TestRoute(settings: this, allowSnapshotting: AllowSnapshotting, child: Child, builder: Builder);
        }
    }
}
