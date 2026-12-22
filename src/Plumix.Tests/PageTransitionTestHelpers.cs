using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Tests;

// C#-only test infrastructure shared by the ports of page_test.dart, page_transitions_theme_test.dart and
// predictive_back_page_transitions_builder_test.dart.

/// <summary>flutter_test's <c>TargetPlatformVariant</c>: overrides the default platform for one test.</summary>
internal sealed class PlatformScope : IDisposable
{
    private readonly TargetPlatform? _previous = PlatformDefaults.DebugTargetPlatformOverride;

    public PlatformScope(TargetPlatform platform) => PlatformDefaults.DebugTargetPlatformOverride = platform;

    public void Dispose() => PlatformDefaults.DebugTargetPlatformOverride = _previous;
}

internal static class PageTransitionTestHelpers
{
    public static TimeSpan Ms(double milliseconds) => TimeSpan.FromMilliseconds(milliseconds);

    public static ThemeData ThemeWith(PageTransitionsBuilder builder) =>
        new(pageTransitionsTheme: new PageTransitionsTheme(Everywhere(builder)));

    public static Dictionary<TargetPlatform, PageTransitionsBuilder> Everywhere(PageTransitionsBuilder builder) =>
        Enum.GetValues<TargetPlatform>().ToDictionary(platform => platform, _ => builder);

    /// <summary>The `/` → `/b` app most of the upstream tests pump.</summary>
    public static Dictionary<string, WidgetBuilder> PushRoutes() => new()
    {
        ["/"] = context => new Material.Material(child: new TextButton(
            child: new Text("push"),
            onPressed: () => Navigator.Of(context).PushNamed("/b"))),
        ["/b"] = _ => new Text("page b"),
    };

    public static NavigatorState NavigatorOf(FrameworkDartTester tester) =>
        tester.State<NavigatorState>(Find.ByType<Navigator>());

    public static Finder Transition<T>() where T : Widget => Find.Descendant(
        of: Find.ByType<MaterialApp>(),
        matching: Find.ByType<T>());

    /// <summary>flutter_test's <c>layerListOf</c>.</summary>
    public static List<Layer> LayerListOf(FrameworkDartTester tester, Finder finder)
    {
        RenderObject current = tester.Element(finder).FindRenderObject()!;
        while (current.DebugLayer is null)
        {
            current = current.Parent!;
        }

        return WalkLayers(current.DebugLayer).ToList();
    }

    public static IEnumerable<Layer> WalkLayers(Layer layer)
    {
        yield return layer;
        if (layer is not ContainerLayer container)
        {
            yield break;
        }

        for (Layer? child = container.FirstChild; child is not null; child = child.NextSibling)
        {
            foreach (Layer descendant in WalkLayers(child))
            {
                yield return descendant;
            }
        }
    }

    public static List<Layer> SnapshotLayers(FrameworkDartTester tester, Finder of) =>
        LayerListOf(tester, Find.Ancestor(of: of, matching: Find.ByType<SnapshotWidget>()).First);

    /// <summary>Whether any <see cref="SnapshotWidget"/> above the text is currently snapshotting.</summary>
    public static bool IsSnapshotting(FrameworkDartTester tester, string text) => tester
        .WidgetList<SnapshotWidget>(Find.Ancestor(of: Find.Text(text), matching: Find.ByType<SnapshotWidget>()))
        .Any(widget => widget.Controller.AllowSnapshotting);

    public static void StartBackGesture() => BackGesture("startBackGesture", 5.0, 0.0);

    public static void UpdateBackGesture(double progress = 0.35, double x = 100.0) =>
        BackGesture("updateBackGestureProgress", x, progress);

    public static void CommitBackGesture() => Send(SystemChannels.BackGesture, new MethodCall("commitBackGesture"));

    public static void CancelBackGesture() => Send(SystemChannels.BackGesture, new MethodCall("cancelBackGesture"));

    public static void SystemPop() => Send(SystemChannels.Navigation, new MethodCall("popRoute"));

    private static void BackGesture(string method, double x, double progress) => Send(
        SystemChannels.BackGesture,
        new MethodCall(method, new Dictionary<string, object?>
        {
            ["touchOffset"] = new List<object?> { x, 300.0 },
            ["progress"] = progress,
            ["swipeEdge"] = 0,
        }));

    // Upstream awaits the message, which also runs the microtasks an asynchronous pop needs.
    private static void Send(MethodChannel channel, MethodCall call)
    {
        _ = channel.BinaryMessenger.HandlePlatformMessage(
            channel.Name,
            channel.Codec.EncodeMethodCall(call),
            _ => { });
        EventLoop.FlushMicrotasks();
    }
}
