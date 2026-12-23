using System.Collections;
using System.Text.Json;
using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/{route_tester,test_page_tester,observer_tester,
// radio_tester,radio_group_tester,checkbox_tester,navigator_utils}.dart, and the matchers of
// flutter/packages/flutter_test/lib/src/matchers.dart the widget tests share.

namespace Plumix.Tests;

/// <summary>Flutter's <c>TestRoute</c>: a <see cref="PageRoute"/> with no transitions by default.</summary>
internal class TestRoute : PageRoute
{
    private readonly Widget? _child;
    private readonly WidgetBuilder? _builder;
    private readonly PageTransitionsBuilder? _transitionsBuilder;

    public TestRoute(
        Widget? child = null,
        WidgetBuilder? builder = null,
        RouteSettings? settings = null,
        Color? barrierColor = null,
        bool maintainState = false,
        TimeSpan transitionDuration = default,
        TimeSpan reverseTransitionDuration = default,
        PageTransitionsBuilder? transitionsBuilder = null,
        bool fullscreenDialog = false,
        bool allowSnapshotting = true) : base(
            settings: settings ?? new RouteSettings(),
            fullscreenDialog: fullscreenDialog,
            allowSnapshotting: allowSnapshotting)
    {
        _child = child;
        _builder = builder;
        BarrierColor = barrierColor;
        MaintainState = maintainState;
        TransitionDuration = transitionDuration;
        ReverseTransitionDuration = reverseTransitionDuration;
        _transitionsBuilder = transitionsBuilder;
    }

    public override TimeSpan TransitionDuration { get; }

    public override TimeSpan ReverseTransitionDuration { get; }

    public override Color? BarrierColor { get; }

    public override string? BarrierLabel => null;

    public override bool MaintainState { get; }

    public override Widget BuildPage(BuildContext context) =>
        _child ?? _builder?.Invoke(context) ?? SizedBox.Shrink();

    public override Widget BuildTransitions(
        BuildContext context,
        Animation<double> animation,
        Animation<double> secondaryAnimation,
        Widget child) =>
        _transitionsBuilder?.BuildTransitions(this, context, animation, secondaryAnimation, child) ?? child;
}

/// <summary>Flutter's <c>ZeroTransitionPage</c>: a page whose route takes no time to transition.</summary>
internal sealed record ZeroTransitionPage : Page
{
    private readonly Widget? _child;
    private readonly WidgetBuilder? _builder;
    private readonly bool _allowSnapshotting;

    public ZeroTransitionPage(
        LocalKey? key = null,
        object? arguments = null,
        string? name = null,
        Widget? child = null,
        WidgetBuilder? builder = null,
        bool allowSnapshotting = true) : base(key: key, arguments: arguments, name: name)
    {
        _child = child;
        _builder = builder;
        _allowSnapshotting = allowSnapshotting;
    }

    public override Route CreateRoute(BuildContext context) =>
        new TestRoute(settings: this, allowSnapshotting: _allowSnapshotting, child: _child, builder: _builder);
}

/// <summary>Flutter's <c>TestPage</c>: a page that shows a child with no transition by default.</summary>
internal sealed record TestPage : Page
{
    private readonly Widget _child;
    private readonly bool _maintainState;
    private readonly bool _fullscreenDialog;
    private readonly bool _allowSnapshotting;
    private readonly RouteTransitionsBuilder _transitionsBuilder;

    public TestPage(
        Widget child,
        bool maintainState = true,
        bool fullscreenDialog = false,
        bool allowSnapshotting = true,
        RouteTransitionsBuilder? transitionsBuilder = null,
        LocalKey? key = null,
        string? name = null,
        object? arguments = null,
        string? restorationId = null) : base(
            key: key,
            name: name,
            arguments: arguments,
            restorationId: restorationId)
    {
        _child = child;
        _maintainState = maintainState;
        _fullscreenDialog = fullscreenDialog;
        _allowSnapshotting = allowSnapshotting;
        _transitionsBuilder = transitionsBuilder ?? ((_, _, _, routeChild) => routeChild);
    }

    public override Route CreateRoute(BuildContext context) => new PageRouteBuilder(
        settings: this,
        maintainState: _maintainState,
        fullscreenDialog: _fullscreenDialog,
        allowSnapshotting: _allowSnapshotting,
        pageBuilder: (_, _, _) => _child,
        transitionsBuilder: _transitionsBuilder);
}

/// <summary>Flutter's <c>TestObserver</c>.</summary>
internal sealed class TestObserver : NavigatorObserver
{
    public Action<Route?, Route?>? OnPushed { get; set; }

    public Action<Route?, Route?>? OnPopped { get; set; }

    public Action<Route?, Route?>? OnRemoved { get; set; }

    public Action<Route?, Route?>? OnReplaced { get; set; }

    public Action<Route?, Route?>? OnStartUserGesture { get; set; }

    public override void DidPush(Route route, Route? previousRoute) => OnPushed?.Invoke(route, previousRoute);

    public override void DidPop(Route route, Route? previousRoute) => OnPopped?.Invoke(route, previousRoute);

    public override void DidRemove(Route route, Route? previousRoute) => OnRemoved?.Invoke(route, previousRoute);

    public override void DidReplace(Route? newRoute, Route? oldRoute) => OnReplaced?.Invoke(newRoute, oldRoute);

    public override void DidStartUserGesture(Route route, Route? previousRoute) =>
        OnStartUserGesture?.Invoke(route, previousRoute);
}

/// <summary>
/// rendering_tester.dart's <c>TestClipPaintingContext</c>: records the clip behavior and paints nothing.
/// </summary>
internal sealed class TestClipPaintingContext() : PaintingContext(new OffsetLayer(), default)
{
    public Clip ClipBehavior { get; private set; } = Clip.None;

    public override ClipRectLayer? PushClipRect(
        bool needsCompositing,
        Offset offset,
        Rect clipRect,
        PaintingContextCallback painter,
        Clip clipBehavior = Clip.HardEdge,
        ClipRectLayer? oldLayer = null)
    {
        ClipBehavior = clipBehavior;
        return null;
    }
}

/// <summary>flutter_test's <c>TransitionDurationObserver</c>: the duration of the last route transition.</summary>
internal sealed class TransitionDurationObserver : NavigatorObserver
{
    private TimeSpan? _transitionDuration;

    public TimeSpan TransitionDuration => _transitionDuration ?? throw new FlutterError(
        "No route transition has occurred, but the transition duration was requested.");

    /// <summary>Pumps one frame to start the transition and one just past its end.</summary>
    public void PumpPastTransition(FrameworkDartTester tester)
    {
        tester.Pump();
        tester.Pump(TransitionDuration + TimeSpan.FromMilliseconds(1));
    }

    public override void DidPush(Route route, Route? previousRoute)
    {
        if (route is TransitionRoute transitionRoute)
        {
            _transitionDuration = transitionRoute.TransitionDuration;
        }
    }

    public override void DidPop(Route route, Route? previousRoute)
    {
        if (route is TransitionRoute transitionRoute)
        {
            _transitionDuration = transitionRoute.ReverseTransitionDuration;
        }
    }

    public override void DidReplace(Route? newRoute, Route? oldRoute)
    {
        if (newRoute is TransitionRoute transitionRoute)
        {
            _transitionDuration = transitionRoute.TransitionDuration;
        }
    }
}

/// <summary>Flutter's <c>TestRadio</c>: a radio with no Material dependency.</summary>
internal sealed class TestRadio<T> : StatefulWidget
{
    public TestRadio(T value, FocusNode? focusNode = null, bool enabled = true, Key? key = null) : base(key)
    {
        Value = value;
        FocusNode = focusNode;
        Enabled = enabled;
    }

    public T Value { get; }

    public FocusNode? FocusNode { get; }

    public bool Enabled { get; }

    public override State CreateState() => new TestRadioState();

    private sealed class TestRadioState : State<TestRadio<T>>
    {
        private FocusNode? _internalFocusNode;

        private FocusNode EffectiveFocusNode => Widget.FocusNode ?? (_internalFocusNode ??= new FocusNode());

        public override void Dispose()
        {
            _internalFocusNode?.Dispose();
            base.Dispose();
        }

        public override Widget Build(BuildContext context) => new RawRadio<T>(
            value: Widget.Value,
            mouseCursor: WidgetStateProperty<MouseCursor>.All(SystemMouseCursors.Click),
            toggleable: false,
            focusNode: EffectiveFocusNode,
            autofocus: false,
            groupRegistry: Widget.Enabled ? RadioGroup<T>.MaybeOf(context) : null,
            enabled: Widget.Enabled,
            builder: (_, state) => new SizedBox(
                width: 18,
                height: 18,
                child: new Center(
                    child: new Container(
                        width: 10,
                        height: 10,
                        decoration: new BoxDecoration(
                            Shape: BoxShape.Circle,
                            Color: state.Value ?? false ? new Color(0xFF000000) : new Color(0x00000000))))));
    }
}

/// <summary>Flutter's <c>TestRadioGroupRegistry</c>.</summary>
internal sealed class TestRadioGroupRegistry<T> : RadioGroupRegistry<T>
{
    public HashSet<RadioClient<T>> Clients { get; } = [];

    public T? GroupValue => GroupValueField;

    public T? GroupValueField { get; set; }

    public Action<T?> OnChanged => newValue => GroupValueField = newValue;

    public void RegisterClient(RadioClient<T> radio) => Clients.Add(radio);

    public void UnregisterClient(RadioClient<T> radio) => Clients.Remove(radio);
}

/// <summary>Flutter's <c>TestRadioGroup</c>: hosts a <see cref="RadioGroup{T}"/> with a mutable value.</summary>
internal sealed class TestRadioGroup<T> : StatefulWidget
{
    public TestRadioGroup(Widget child, Key? key = null) : base(key)
    {
        Child = child;
    }

    public Widget Child { get; }

    public override State CreateState() => new TestRadioGroupState<T>();
}

/// <summary>Flutter's <c>TestRadioGroupState</c>.</summary>
internal sealed class TestRadioGroupState<T> : State<TestRadioGroup<T>>
{
    public T? GroupValue { get; set; }

    public override Widget Build(BuildContext context) => new RadioGroup<T>(
        onChanged: newValue => SetState(() => GroupValue = newValue),
        groupValue: GroupValue,
        child: Widget.Child);
}

/// <summary>Flutter's <c>TestCheckbox</c>: a checkbox with no Material dependency.</summary>
internal sealed class TestCheckbox : StatelessWidget
{
    private const double TapTargetSize = 48.0;
    private const double BoxSize = 18.0;

    private readonly bool? _value;
    private readonly Action<bool?>? _onChanged;
    private readonly bool _tristate;

    public TestCheckbox(bool? value, Action<bool?>? onChanged, bool tristate = false, Key? key = null) : base(key)
    {
        _value = value;
        _onChanged = onChanged;
        _tristate = tristate;
    }

    public override Widget Build(BuildContext context) => new GestureDetector(
        behavior: HitTestBehavior.Opaque,
        onTap: _onChanged is null ? null : HandleTap,
        child: new Semantics(
            @checked: _value ?? false,
            mixed: _tristate && _value is null,
            enabled: _onChanged is not null,
            child: new SizedBox(
                width: TapTargetSize,
                height: TapTargetSize,
                child: new Center(
                    child: new SizedBox(
                        width: BoxSize,
                        height: BoxSize,
                        child: new DecoratedBox(
                            decoration: new BoxDecoration(
                                Border: Border.All(),
                                Color: _value ?? false ? new Color(0xFF000000) : new Color(0xFFFFFFFF))))))));

    private void HandleTap() => _onChanged!(_value switch
    {
        false => true,
        true => _tristate ? null : false,
        null => false,
    });
}

internal static class WidgetsTestUtils
{
    /// <summary>editable_text_utils.dart's <c>findRenderEditable</c>.</summary>
    public static RenderEditable FindRenderEditable(FrameworkDartTester tester, int index = 0) =>
        tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>(skipOffstage: false).At(index))
            .RenderEditableObject;

    /// <summary>editable_text_utils.dart's <c>textOffsetToPosition</c>.</summary>
    public static Offset TextOffsetToPosition(FrameworkDartTester tester, int offset, int index = 0)
    {
        RenderEditable renderEditable = FindRenderEditable(tester, index);
        TextSelectionPoint endpoint = Assert.Single(
            renderEditable.GetEndpointsForSelection(TextSelection.Collapsed(offset)));
        return renderEditable.LocalToGlobal(endpoint.Point) + new Offset(0.0, -2.0);
    }

    /// <summary>Dart's <c>List.removeAt</c> and <c>List.removeLast</c>, which return the element.</summary>
    public static T TakeAt<T>(this IList<T> list, Index index)
    {
        int offset = index.GetOffset(list.Count);
        T item = list[offset];
        list.RemoveAt(offset);
        return item;
    }

    /// <summary>keyboard_utils.dart's <c>sendKeyCombination</c>.</summary>
    public static void SendKeyCombination(FrameworkDartTester tester, SingleActivator activator)
    {
        List<LogicalKeyboardKey> modifiers = [];
        if (activator.Control)
        {
            modifiers.Add(LogicalKeyboardKey.Control);
        }

        if (activator.Shift)
        {
            modifiers.Add(LogicalKeyboardKey.Shift);
        }

        if (activator.Alt)
        {
            modifiers.Add(LogicalKeyboardKey.Alt);
        }

        if (activator.Meta)
        {
            modifiers.Add(LogicalKeyboardKey.Meta);
        }

        foreach (LogicalKeyboardKey modifier in modifiers)
        {
            tester.SendKeyDownEvent(modifier);
        }

        tester.SendKeyDownEvent(activator.Trigger);
        tester.SendKeyUpEvent(activator.Trigger);
        tester.Pump();
        foreach (LogicalKeyboardKey modifier in Enumerable.Reverse(modifiers))
        {
            tester.SendKeyUpEvent(modifier);
        }
    }

    /// <summary>navigator_utils.dart's <c>simulateSystemBack</c>.</summary>
    public static void SimulateSystemBack() => HandlePlatformMessage(
        "flutter/navigation",
        new JsonMethodCodec().EncodeMethodCall(new MethodCall("popRoute")),
        _ => { });

    /// <summary>flutter_test's <c>TestDefaultBinaryMessenger.handlePlatformMessage</c>.</summary>
    public static void HandlePlatformMessage(string channel, ByteData? data, Action<ByteData?>? callback)
    {
        UpstreamDartTestExtensions.Await(FrameworkDartTester.RequireCurrent().Binding.DefaultBinaryMessenger
            .HandlePlatformMessage(channel, data, callback is null ? null : reply => callback(reply)));
    }

    /// <summary>Dart's <c>Uri.parse</c>.</summary>
    public static Uri ParseUri(string uri) => new(uri, UriKind.RelativeOrAbsolute);

    /// <summary>Dart's <c>Uri(path:, queryParameters:, fragment:)</c>.</summary>
    public static Uri MakeUri(
        string? path = null,
        IEnumerable<KeyValuePair<string, object?>>? queryParameters = null,
        string? fragment = null)
    {
        string text = path ?? string.Empty;
        if (queryParameters is not null)
        {
            IEnumerable<string> pairs = queryParameters.SelectMany(
                entry => entry.Value is IEnumerable values and not string
                ? values.Cast<object?>().Select(value => Pair(entry.Key, value))
                : [Pair(entry.Key, entry.Value)]);
            text += "?" + string.Join('&', pairs);
        }

        return ParseUri(fragment is null ? text : text + "#" + fragment);

        static string Pair(string key, object? value) =>
            Uri.EscapeDataString(key) + "=" + Uri.EscapeDataString(value?.ToString() ?? string.Empty);
    }

    /// <summary>Dart's <c>Uri.path</c>.</summary>
    public static string DartPath(this Uri uri) => uri.IsAbsoluteUri
        ? uri.AbsolutePath
        : uri.OriginalString.Split('#')[0].Split('?')[0];

    /// <summary>
    /// <c>TestDefaultBinaryMessenger.setMockMethodCallHandler</c> for the running test: the handler goes with the
    /// tester, so it cannot answer the calls of the next test.
    /// </summary>
    public static void SetMockMethodCallHandler(this MethodChannel channel, Func<MethodCall, object?>? handler)
    {
        if (handler is null)
        {
            channel.SetPlatformMethodCallHandler(null);
            return;
        }

        channel.SetPlatformMethodCallHandler(call =>
        {
            object? result = handler(call);
            return result as Task<object?> ?? Task.FromResult(result);
        });
        FrameworkDartTester.Current?.AddTearDown(() => channel.SetPlatformMethodCallHandler(null));
    }

    /// <summary>Dart's <c>Uri.fragment</c>, which also answers for a relative reference.</summary>
    public static string DartFragment(this Uri uri)
    {
        int hash = uri.OriginalString.IndexOf('#');
        return hash < 0 ? string.Empty : uri.OriginalString[(hash + 1)..];
    }

    /// <summary>Dart's <c>Uri.queryParametersAll</c>.</summary>
    public static Dictionary<string, List<string>> DartQueryParametersAll(this Uri uri)
    {
        string text = uri.OriginalString.Split('#')[0];
        int start = text.IndexOf('?', StringComparison.Ordinal);
        var result = new Dictionary<string, List<string>>();
        if (start < 0)
        {
            return result;
        }

        foreach (string pair in text[(start + 1)..].Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] parts = pair.Split('=', 2);
            string key = Uri.UnescapeDataString(parts[0]);
            if (!result.TryGetValue(key, out List<string>? values))
            {
                result[key] = values = [];
            }

            values.Add(parts.Length > 1 ? Uri.UnescapeDataString(parts[1]) : string.Empty);
        }

        return result;
    }

    /// <summary>Dart's <c>Uri.queryParameters</c>.</summary>
    public static Dictionary<string, string> DartQueryParameters(this Uri uri) =>
        uri.DartQueryParametersAll().ToDictionary(entry => entry.Key, entry => entry.Value[^1]);

    /// <summary>flutter_test's <c>isMethodCall(name, arguments:)</c>.</summary>
    public static void AssertMethodCall(string method, object? arguments, MethodCall? call)
    {
        Assert.NotNull(call);
        Assert.Equal(method, call.Method);
        Assert.Equal(Describe(arguments), Describe(call.Arguments));
    }

    /// <summary>The structure of a channel payload, so that maps and lists of any generic type compare.</summary>
    public static string Describe(object? value) => value switch
    {
        null => "null",
        string text => JsonSerializer.Serialize(text),
        bool flag => flag ? "true" : "false",
        IDictionary map => "{" + string.Join(", ", map.Keys.Cast<object>()
            .OrderBy(Describe, StringComparer.Ordinal)
            .Select(key => $"{Describe(key)}: {Describe(map[key])}")) + "}",
        IEnumerable list => "[" + string.Join(", ", list.Cast<object?>().Select(Describe)) + "]",
        IFormattable number => number.ToString(null, System.Globalization.CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty,
    };

    /// <summary>flutter_test's <c>isOffstage</c>.</summary>
    public static void AssertIsOffstage(Finder finder) =>
        Assert.True(
            HasAncestor(finder, widget => widget is Offstage { IsOffstage: true }),
            $"{finder} is not offstage");

    /// <summary>flutter_test's <c>isOnstage</c>.</summary>
    public static void AssertIsOnstage(Finder finder)
    {
        Element element = Assert.Single(finder.Evaluate());
        bool result = true;
        element.VisitAncestorElements(ancestor =>
        {
            if (ancestor.Widget is Offstage offstage)
            {
                result = !offstage.IsOffstage;
                return false;
            }

            return true;
        });
        Assert.True(result, $"{finder} is not onstage");
    }

    /// <summary>flutter_test's <c>isInCard</c>.</summary>
    public static void AssertIsInCard(Finder finder) =>
        Assert.True(HasAncestor(finder, widget => widget is Card), $"{finder} is not in a card");

    /// <summary>flutter_test's <c>isNotInCard</c>.</summary>
    public static void AssertIsNotInCard(Finder finder) =>
        Assert.False(HasAncestor(finder, widget => widget is Card), $"{finder} is in a card");

    /// <summary>flutter_test's <c>isSystemTextScaler(withScaleFactor:)</c>.</summary>
    public static void AssertIsSystemTextScaler(TextScaler? scaler, double? withScaleFactor = null)
    {
        SystemTextScaler system = Assert.IsType<SystemTextScaler>(scaler);
        if (withScaleFactor is { } factor)
        {
            Assert.Equal(factor, system.TextScaleFactor);
        }
    }

    private static bool HasAncestor(Finder finder, Func<Widget, bool> predicate)
    {
        IReadOnlyList<Element> nodes = finder.Evaluate();
        if (nodes.Count != 1)
        {
            return false;
        }

        bool result = false;
        nodes[0].VisitAncestorElements(ancestor =>
        {
            result = predicate(ancestor.Widget);
            return !result;
        });
        return result;
    }
}
