using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/actions_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ActionsDartParityTests
{
    [Fact(DisplayName = "ActionDispatcher ActionDispatcher invokes actions when asked.")]
    public void ActionDispatcherInvokesActionsWhenAsked()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Container());
        bool invoked = false;
        var dispatcher = new ActionDispatcher();
        object? result = dispatcher.InvokeAction(
            new TestAction(onInvoke: intent =>
            {
                invoked = true;
                return invoked;
            }),
            new TestIntent());
        Assert.Equal(true, result);
        Assert.True(invoked);
    }

    private Intent? _invokedIntent;

    private FlutterAction? _invokedAction;

    private ActionDispatcher? _invokedDispatcher;

    private void Collect(FlutterAction? action = null, Intent? intent = null, ActionDispatcher? dispatcher = null)
    {
        _invokedIntent = intent;
        _invokedAction = action;
        _invokedDispatcher = dispatcher;
    }

    private void Clear()
    {
        _invokedIntent = null;
        _invokedAction = null;
        _invokedDispatcher = null;
    }

    private void ActionsSetUp() => Clear();

    [Fact(DisplayName = "Actions Actions widget can invoke actions with default dispatcher")]
    public void ActionsWidgetCanInvokeActionsWithDefaultDispatcher()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        var containerKey = new LabeledGlobalKey<State>(null);
        bool invoked = false;

        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                {
                    invoked = true;
                    return invoked;
                }),
            },
            child: new Container(key: containerKey)));

        tester.Pump();
        object? result = Actions.Invoke(containerKey.CurrentContext!, new TestIntent());
        Assert.Equal(true, result);
        Assert.True(invoked);
    }

    [Fact(DisplayName = "Actions Actions widget can invoke actions with default dispatcher and maybeInvoke")]
    public void ActionsWidgetCanInvokeActionsWithDefaultDispatcherAndMaybeInvoke()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        var containerKey = new LabeledGlobalKey<State>(null);
        bool invoked = false;

        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                {
                    invoked = true;
                    return invoked;
                }),
            },
            child: new Container(key: containerKey)));

        tester.Pump();
        object? result = Actions.MaybeInvoke(containerKey.CurrentContext!, new TestIntent());
        Assert.Equal(true, result);
        Assert.True(invoked);
    }

    [Fact(DisplayName = "Actions maybeInvoke returns null when no action is found")]
    public void MaybeInvokeReturnsNullWhenNoActionIsFound()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        var containerKey = new LabeledGlobalKey<State>(null);
        bool invoked = false;

        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                {
                    invoked = true;
                    return invoked;
                }),
            },
            child: new Container(key: containerKey)));

        tester.Pump();
        object? result = Actions.MaybeInvoke(containerKey.CurrentContext!, new DoNothingIntent());
        Assert.Null(result);
        Assert.False(invoked);
    }

    [Fact(DisplayName = "Actions invoke throws when no action is found")]
    public void InvokeThrowsWhenNoActionIsFound()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        var containerKey = new LabeledGlobalKey<State>(null);
        bool invoked = false;

        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = new TestAction(onInvoke: intent =>
                {
                    invoked = true;
                    return invoked;
                }),
            },
            child: new Container(key: containerKey)));

        tester.Pump();
        object? result = Actions.MaybeInvoke(containerKey.CurrentContext!, new DoNothingIntent());
        Assert.Null(result);
        Assert.False(invoked);
    }

    [Fact(DisplayName = "Actions Actions widget can invoke actions with custom dispatcher")]
    public void ActionsWidgetCanInvokeActionsWithCustomDispatcher()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        var containerKey = new LabeledGlobalKey<State>(null);
        bool invoked = false;
        var intent = new TestIntent();
        FlutterAction testAction = new TestAction(onInvoke: intent =>
        {
            invoked = true;
            return invoked;
        });

        tester.PumpWidget(new Actions(
            dispatcher: new TestDispatcher(postInvoke: Collect),
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = testAction,
            },
            child: new Container(key: containerKey)));

        tester.Pump();
        object? result = Actions.Invoke<TestIntent>(containerKey.CurrentContext!, intent);
        Assert.Equal(true, result);
        Assert.True(invoked);
        Assert.Equal(intent, _invokedIntent);
    }

    [Fact(DisplayName = "Actions Actions can invoke actions in ancestor dispatcher")]
    public void ActionsCanInvokeActionsInAncestorDispatcher()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        var containerKey = new LabeledGlobalKey<State>(null);
        bool invoked = false;
        var intent = new TestIntent();
        FlutterAction testAction = new TestAction(onInvoke: intent =>
        {
            invoked = true;
            return invoked;
        });

        tester.PumpWidget(new Actions(
            dispatcher: new TestDispatcher1(postInvoke: Collect),
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = testAction,
            },
            child: new Actions(
                dispatcher: new TestDispatcher(postInvoke: Collect),
                actions: new Dictionary<Type, FlutterAction>(),
                child: new Container(key: containerKey))));

        tester.Pump();
        object? result = Actions.Invoke<TestIntent>(containerKey.CurrentContext!, intent);
        Assert.Equal(true, result);
        Assert.True(invoked);
        Assert.Equal(intent, _invokedIntent);
        Assert.Equal(testAction, _invokedAction);
        Assert.Equal(typeof(TestDispatcher1), _invokedDispatcher!.GetType());
    }

    [Fact(DisplayName = "Actions Actions can invoke actions in ancestor dispatcher if a lower one isn't specified")]
    public void ActionsCanInvokeActionsInAncestorDispatcherIfALowerOneIsntSpecified()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        var containerKey = new LabeledGlobalKey<State>(null);
        bool invoked = false;
        var intent = new TestIntent();
        FlutterAction testAction = new TestAction(onInvoke: intent =>
        {
            invoked = true;
            return invoked;
        });

        tester.PumpWidget(new Actions(
            dispatcher: new TestDispatcher1(postInvoke: Collect),
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = testAction,
            },
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>(),
                child: new Container(key: containerKey))));

        tester.Pump();
        object? result = Actions.Invoke<TestIntent>(containerKey.CurrentContext!, intent);
        Assert.Equal(true, result);
        Assert.True(invoked);
        Assert.Equal(intent, _invokedIntent);
        Assert.Equal(testAction, _invokedAction);
        Assert.Equal(typeof(TestDispatcher1), _invokedDispatcher!.GetType());
    }

    [Fact(DisplayName = "Actions Actions widget can be found with of")]
    public void ActionsWidgetCanBeFoundWithOf()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        var containerKey = new LabeledGlobalKey<State>(null);
        ActionDispatcher testDispatcher = new TestDispatcher1(postInvoke: Collect);

        tester.PumpWidget(new Actions(
            dispatcher: testDispatcher,
            actions: new Dictionary<Type, FlutterAction>(),
            child: new Container(key: containerKey)));

        tester.Pump();
        ActionDispatcher dispatcher = Actions.Of(containerKey.CurrentContext!);
        Assert.Equal(testDispatcher, dispatcher);
    }

    [DebugOnlyFact(DisplayName = "Actions Action can be found with find")]
    public void ActionCanBeFoundWithFind()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        var containerKey = new LabeledGlobalKey<State>(null);
        ActionDispatcher testDispatcher = new TestDispatcher1(postInvoke: Collect);
        bool invoked = false;
        var testAction = new TestAction(onInvoke: intent =>
        {
            invoked = true;
            return invoked;
        });
        tester.PumpWidget(new Actions(
            dispatcher: testDispatcher,
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = testAction,
            },
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>(),
                child: new Container(key: containerKey))));

        tester.Pump();
        Assert.Equal(testAction, Actions.Find<TestIntent>(containerKey.CurrentContext!));
        Assert.ThrowsAny<AssertionError>(() => Actions.Find<DoNothingIntent>(containerKey.CurrentContext!));
        Assert.Null(Actions.MaybeFind<DoNothingIntent>(containerKey.CurrentContext!));

        tester.PumpWidget(new Actions(
            dispatcher: testDispatcher,
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = testAction,
            },
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>(),
                child: new Container(key: containerKey))));

        tester.Pump();
        Assert.Equal(testAction, Actions.Find<TestIntent>(containerKey.CurrentContext!));
        Assert.ThrowsAny<AssertionError>(() => Actions.Find<DoNothingIntent>(containerKey.CurrentContext!));
        Assert.Null(Actions.MaybeFind<DoNothingIntent>(containerKey.CurrentContext!));
    }

    [Fact(DisplayName = "Actions FocusableActionDetector keeps track of focus and hover even when disabled.")]
    public void FocusableActionDetectorKeepsTrackOfFocusAndHoverEvenWhenDisabled()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var containerKey = new LabeledGlobalKey<State>(null);
        bool invoked = false;
        Intent intent = new TestIntent();
        var focusNode = new FocusNode(debugLabel: "Test Node");
        FlutterAction testAction = new TestAction(onInvoke: intent =>
        {
            invoked = true;
            return invoked;
        });
        bool hovering = false;
        bool focusing = false;

        tester.AddTearDown(focusNode.Dispose);

        void BuildTest(bool enabled)
        {
            tester.PumpWidget(new Center(child: new Actions(
                dispatcher: new TestDispatcher1(postInvoke: Collect),
                actions: new Dictionary<Type, FlutterAction>(),
                child: new FocusableActionDetector(
                    enabled: enabled,
                    focusNode: focusNode,
                    shortcuts: new Dictionary<ShortcutActivator, Intent>
                    {
                        [new SingleActivator(LogicalKeyboardKey.Enter)] = intent,
                    },
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(TestIntent)] = testAction,
                    },
                    onShowHoverHighlight: value => hovering = value,
                    onShowFocusHighlight: value => focusing = value,
                    child: new SizedBox(width: 100.0, height: 100.0, key: containerKey)))));
            tester.Pump();
        }

        BuildTest(true);
        focusNode.RequestFocus();
        tester.Pump();
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByKey(containerKey)));
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        Assert.True(hovering);
        Assert.True(focusing);
        Assert.True(invoked);

        invoked = false;
        BuildTest(false);
        Assert.False(hovering);
        Assert.False(focusing);
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        Assert.False(invoked);
        BuildTest(true);
        Assert.False(focusing);
        Assert.True(hovering);
        BuildTest(false);
        Assert.False(focusing);
        Assert.False(hovering);
        gesture.MoveTo(Offset.Zero);
        BuildTest(true);
        Assert.False(hovering);
        Assert.False(focusing);
    }

    [DebugOnlyFact(DisplayName = "Actions FocusableActionDetector changes mouse cursor when hovered")]
    public void FocusableActionDetectorChangesMouseCursorWhenHovered()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        tester.PumpWidget(new MouseRegion(
            cursor: SystemMouseCursors.Forbidden,
            child: new FocusableActionDetector(
                mouseCursor: SystemMouseCursors.Text,
                onShowHoverHighlight: _ => { },
                onShowFocusHighlight: _ => { },
                child: new Container())));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse, pointer: 1);
        gesture.AddPointer(location: new Offset(1.0, 1.0));
        tester.Pump();

        Assert.Equal(SystemMouseCursors.Text, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));

        // Test default
        tester.PumpWidget(new MouseRegion(
            cursor: SystemMouseCursors.Forbidden,
            child: new FocusableActionDetector(
                onShowHoverHighlight: _ => { },
                onShowFocusHighlight: _ => { },
                child: new Container())));

        Assert.Equal(SystemMouseCursors.Forbidden, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    [Fact(DisplayName = "Actions Actions.invoke returns the value of Action.invoke")]
    public void ActionsInvokeReturnsTheValueOfActionInvoke()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        var containerKey = new LabeledGlobalKey<State>(null);
        object sentinel = new object();
        bool invoked = false;
        var intent = new TestIntent();
        FlutterAction testAction = new TestAction(onInvoke: intent =>
        {
            invoked = true;
            return sentinel;
        });

        tester.PumpWidget(new Actions(
            dispatcher: new TestDispatcher(postInvoke: Collect),
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = testAction,
            },
            child: new Container(key: containerKey)));

        tester.Pump();
        object? result = Actions.Invoke<TestIntent>(containerKey.CurrentContext!, intent);
        Assert.True(ReferenceEquals(result, sentinel));
        Assert.True(invoked);
    }

    [Fact(DisplayName = "Actions ContextAction can return null")]
    public void ContextActionCanReturnNull()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        var containerKey = new LabeledGlobalKey<State>(null);
        var intent = new TestIntent();
        var testAction = new TestContextAction();

        tester.PumpWidget(new Actions(
            dispatcher: new TestDispatcher1(postInvoke: Collect),
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = testAction,
            },
            child: new Container(key: containerKey)));

        tester.Pump();
        object? result = Actions.Invoke<TestIntent>(containerKey.CurrentContext!, intent);
        Assert.Null(result);
        Assert.Equal(intent, _invokedIntent);
        Assert.Equal(testAction, _invokedAction);
        Assert.Equal(typeof(TestDispatcher1), _invokedDispatcher!.GetType());
        Assert.Equal(containerKey.CurrentContext, testAction.CapturedContexts.Single());
    }

    [Fact(DisplayName = "Actions Disabled actions stop propagation to an ancestor")]
    public void DisabledActionsStopPropagationToAnAncestor()
    {
        using var tester = new FrameworkDartTester();
        ActionsSetUp();
        var containerKey = new LabeledGlobalKey<State>(null);
        bool invoked = false;
        var intent = new TestIntent();
        var enabledTestAction = new TestAction(onInvoke: intent =>
        {
            invoked = true;
            return invoked;
        });
        enabledTestAction.SetEnabled(true);
        var disabledTestAction = new TestAction(onInvoke: intent =>
        {
            invoked = true;
            return invoked;
        });
        disabledTestAction.SetEnabled(false);

        tester.PumpWidget(new Actions(
            dispatcher: new TestDispatcher1(postInvoke: Collect),
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = enabledTestAction,
            },
            child: new Actions(
                dispatcher: new TestDispatcher(postInvoke: Collect),
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(TestIntent)] = disabledTestAction,
                },
                child: new Container(key: containerKey))));

        tester.Pump();
        object? result = Actions.Invoke<TestIntent>(containerKey.CurrentContext!, intent);
        Assert.Null(result);
        Assert.False(invoked);
        Assert.Null(_invokedIntent);
        Assert.Null(_invokedAction);
        Assert.Null(_invokedDispatcher);
    }

    [Fact(DisplayName = "Listening can listen to enabled state of Actions")]
    public void CanListenToEnabledStateOfActions()
    {
        using var tester = new FrameworkDartTester();
        var containerKey = new LabeledGlobalKey<State>(null);
        bool invoked1 = false;
        bool invoked2 = false;
        bool invoked3 = false;
        var action1 = new TestAction(onInvoke: intent =>
        {
            invoked1 = true;
            return invoked1;
        });
        var action2 = new TestAction(onInvoke: intent =>
        {
            invoked2 = true;
            return invoked2;
        });
        var action3 = new TestAction(onInvoke: intent =>
        {
            invoked3 = true;
            return invoked3;
        });
        bool enabled1 = true;
        action1.AddActionListener(action => enabled1 = action.IsEnabledObject(new TestIntent(), null));
        action1.SetEnabled(false);
        Assert.False(enabled1);

        bool enabled2 = true;
        action2.AddActionListener(action => enabled2 = action.IsEnabledObject(new SecondTestIntent(), null));
        action2.SetEnabled(false);
        Assert.False(enabled2);

        bool enabled3 = true;
        action3.AddActionListener(action => enabled3 = action.IsEnabledObject(new ThirdTestIntent(), null));
        action3.SetEnabled(false);
        Assert.False(enabled3);

        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = action1,
                [typeof(SecondTestIntent)] = action2,
            },
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(ThirdTestIntent)] = action3,
                },
                child: new Container(key: containerKey))));

        object? result = Actions.MaybeInvoke(containerKey.CurrentContext!, new TestIntent());
        Assert.False(enabled1);
        Assert.Null(result);
        Assert.False(invoked1);

        action1.SetEnabled(true);
        result = Actions.Invoke(containerKey.CurrentContext!, new TestIntent());
        Assert.True(enabled1);
        Assert.Equal(true, result);
        Assert.True(invoked1);

        bool? enabledChanged = null;
        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = action1,
                [typeof(SecondTestIntent)] = action2,
            },
            child: new ActionListener(
                listener: action => enabledChanged = action.IsEnabledObject(new ThirdTestIntent(), null),
                action: action2,
                child: new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(ThirdTestIntent)] = action3,
                    },
                    child: new Container(key: containerKey)))));

        tester.Pump();
        result = Actions.MaybeInvoke<TestIntent>(containerKey.CurrentContext!, new SecondTestIntent());
        Assert.Null(enabledChanged);
        Assert.False(enabled2);
        Assert.Null(result);
        Assert.False(invoked2);

        action2.SetEnabled(true);
        Assert.True(enabledChanged);
        result = Actions.Invoke<TestIntent>(containerKey.CurrentContext!, new SecondTestIntent());
        Assert.True(enabled2);
        Assert.Equal(true, result);
        Assert.True(invoked2);

        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = action1,
            },
            child: new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(ThirdTestIntent)] = action3,
                },
                child: new Container(key: containerKey))));

        Assert.Equal(2, action1.Listeners.Count);
        Assert.Equal(1, action2.Listeners.Count);
        Assert.Equal(2, action3.Listeners.Count);

        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = action1,
                [typeof(ThirdTestIntent)] = action3,
            },
            child: new Container(key: containerKey)));

        Assert.Equal(2, action1.Listeners.Count);
        Assert.Equal(1, action2.Listeners.Count);
        Assert.Equal(2, action3.Listeners.Count);

        tester.PumpWidget(new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = action1,
            },
            child: new Container(key: containerKey)));

        Assert.Equal(2, action1.Listeners.Count);
        Assert.Equal(1, action2.Listeners.Count);
        Assert.Equal(1, action3.Listeners.Count);

        tester.PumpWidget(new Container());
        tester.Pump();

        Assert.Equal(1, action1.Listeners.Count);
        Assert.Equal(1, action2.Listeners.Count);
        Assert.Equal(1, action3.Listeners.Count);
    }

    private Intent _intent = new TestIntent();

    private bool _invoked;

    private bool _hovering;

    private bool _focusing;

    private FocusNode _focusNode = null!;

    private FlutterAction _testAction = null!;

    private void PumpTest(
        FrameworkDartTester tester,
        Key key,
        bool enabled = true,
        bool directional = false,
        bool supplyCallbacks = true)
    {
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                NavigationMode: directional ? NavigationMode.Directional : NavigationMode.Traditional),
            child: new Center(child: new Actions(
                dispatcher: new TestDispatcher1(),
                actions: new Dictionary<Type, FlutterAction>(),
                child: new FocusableActionDetector(
                    enabled: enabled,
                    focusNode: _focusNode,
                    shortcuts: new Dictionary<ShortcutActivator, Intent>
                    {
                        [new SingleActivator(LogicalKeyboardKey.Enter)] = _intent,
                    },
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(TestIntent)] = _testAction,
                    },
                    onShowHoverHighlight: supplyCallbacks ? value => _hovering = value : null,
                    onShowFocusHighlight: supplyCallbacks ? value => _focusing = value : null,
                    child: new SizedBox(width: 100.0, height: 100.0, key: key))))));
        tester.Pump();
    }

    private void FocusableActionDetectorSetUp()
    {
        _invoked = false;
        _hovering = false;
        _focusing = false;

        _focusNode = new FocusNode(debugLabel: "Test Node");
        _testAction = new TestAction(onInvoke: intent =>
        {
            _invoked = true;
            return _invoked;
        });
    }

    private void FocusableActionDetectorTearDown()
    {
        _focusNode.Dispose();
    }

    [Fact(DisplayName =
        "FocusableActionDetector FocusableActionDetector keeps track of focus and hover even when disabled.")]
    public void FocusableActionDetectorFocusableActionDetectorKeepsTrackOfFocusAndHoverEvenWhenD()
    {
        using var tester = new FrameworkDartTester();
        FocusableActionDetectorSetUp();
        tester.AddTearDown(FocusableActionDetectorTearDown);
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var containerKey = new LabeledGlobalKey<State>(null);

        PumpTest(tester, key: containerKey);
        _focusNode.RequestFocus();
        tester.Pump();
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByKey(containerKey)));
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        Assert.True(_hovering);
        Assert.True(_focusing);
        Assert.True(_invoked);

        _invoked = false;
        PumpTest(tester, enabled: false, key: containerKey);
        Assert.False(_hovering);
        Assert.False(_focusing);
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        Assert.False(_invoked);
        PumpTest(tester, key: containerKey);
        Assert.False(_focusing);
        Assert.True(_hovering);
        PumpTest(tester, enabled: false, key: containerKey);
        Assert.False(_focusing);
        Assert.False(_hovering);
        gesture.MoveTo(Offset.Zero);
        PumpTest(tester, key: containerKey);
        Assert.False(_hovering);
        Assert.False(_focusing);
    }

    [Fact(DisplayName =
        "FocusableActionDetector FocusableActionDetector shows focus highlight appropriately when focused "
        + "and disabled")]
    public void FocusableActionDetectorShowsFocusHighlightAppropriatelyWhenFocusedAndDisabled()
    {
        using var tester = new FrameworkDartTester();
        FocusableActionDetectorSetUp();
        tester.AddTearDown(FocusableActionDetectorTearDown);
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var containerKey = new LabeledGlobalKey<State>(null);

        PumpTest(tester, key: containerKey);
        tester.Pump();
        Assert.False(_focusing);

        PumpTest(tester, key: containerKey);
        _focusNode.RequestFocus();
        tester.Pump();
        Assert.True(_focusing);

        _focusing = false;
        PumpTest(tester, enabled: false, key: containerKey);
        _focusNode.RequestFocus();
        tester.Pump();
        Assert.False(_focusing);

        PumpTest(tester, enabled: false, key: containerKey);
        _focusNode.RequestFocus();
        tester.Pump();
        Assert.False(_focusing);

        // In directional navigation, focus should show, even if disabled.
        PumpTest(tester, enabled: false, key: containerKey, directional: true);
        _focusNode.RequestFocus();
        tester.Pump();
        Assert.True(_focusing);
    }

    [Fact(DisplayName = "FocusableActionDetector FocusableActionDetector can be used without callbacks")]
    public void FocusableActionDetectorCanBeUsedWithoutCallbacks()
    {
        using var tester = new FrameworkDartTester();
        FocusableActionDetectorSetUp();
        tester.AddTearDown(FocusableActionDetectorTearDown);
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var containerKey = new LabeledGlobalKey<State>(null);

        PumpTest(tester, key: containerKey, supplyCallbacks: false);
        _focusNode.RequestFocus();
        tester.Pump();
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByKey(containerKey)));
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        Assert.False(_hovering);
        Assert.False(_focusing);
        Assert.True(_invoked);

        _invoked = false;
        PumpTest(tester, enabled: false, key: containerKey, supplyCallbacks: false);
        Assert.False(_hovering);
        Assert.False(_focusing);
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        Assert.False(_invoked);
        PumpTest(tester, key: containerKey, supplyCallbacks: false);
        Assert.False(_focusing);
        Assert.False(_hovering);
        PumpTest(tester, enabled: false, key: containerKey, supplyCallbacks: false);
        Assert.False(_focusing);
        Assert.False(_hovering);
        gesture.MoveTo(Offset.Zero);
        PumpTest(tester, key: containerKey, supplyCallbacks: false);
        Assert.False(_hovering);
        Assert.False(_focusing);
    }

    [Fact(DisplayName =
        "FocusableActionDetector FocusableActionDetector can prevent its descendants from being focusable")]
    public void FocusableActionDetectorCanPreventItsDescendantsFromBeingFocusable()
    {
        using var tester = new FrameworkDartTester();
        FocusableActionDetectorSetUp();
        tester.AddTearDown(FocusableActionDetectorTearDown);
        var buttonNode = new FocusNode(debugLabel: "Test");

        tester.AddTearDown(buttonNode.Dispose);

        tester.PumpWidget(new TestWidgetsApp(home: new FocusableActionDetector(child: new TestButton(
            onPressed: () => { },
            focusNode: buttonNode,
            child: new Text("Test")))));

        // Button is focusable
        Assert.False(buttonNode.HasFocus);
        buttonNode.RequestFocus();
        tester.Pump();
        Assert.True(buttonNode.HasFocus);

        tester.PumpWidget(new TestWidgetsApp(home: new FocusableActionDetector(
            descendantsAreFocusable: false,
            child: new TestButton(onPressed: () => { }, focusNode: buttonNode, child: new Text("Test")))));

        // Button is NOT focusable
        Assert.False(buttonNode.HasFocus);
        buttonNode.RequestFocus();
        tester.Pump();
        Assert.False(buttonNode.HasFocus);
    }

    [Fact(DisplayName =
        "FocusableActionDetector FocusableActionDetector can prevent its descendants from being traversable")]
    public void FocusableActionDetectorCanPreventItsDescendantsFromBeingTraversable()
    {
        using var tester = new FrameworkDartTester();
        FocusableActionDetectorSetUp();
        tester.AddTearDown(FocusableActionDetectorTearDown);
        var buttonNode1 = new FocusNode(debugLabel: "Button Node 1");
        var buttonNode2 = new FocusNode(debugLabel: "Button Node 2");
        var skipTraversalNode = new FocusNode(skipTraversal: true);

        tester.AddTearDown(() =>
        {
            buttonNode1.Dispose();
            buttonNode2.Dispose();
            skipTraversalNode.Dispose();
        });

        tester.PumpWidget(new TestWidgetsApp(home: new FocusableActionDetector(
            focusNode: skipTraversalNode,
            child: new Column(
                children:
                [
                    new TestButton(onPressed: () => { }, focusNode: buttonNode1, child: new Text("Node 1")),
                    new TestButton(onPressed: () => { }, focusNode: buttonNode2, child: new Text("Node 2")),
                ]))));

        buttonNode1.RequestFocus();
        tester.Pump();
        Assert.True(buttonNode1.HasFocus);
        Assert.False(buttonNode2.HasFocus);
        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();
        Assert.False(buttonNode1.HasFocus);
        Assert.True(buttonNode2.HasFocus);

        tester.PumpWidget(new TestWidgetsApp(home: new FocusableActionDetector(
            focusNode: skipTraversalNode,
            descendantsAreTraversable: false,
            child: new Column(
                children:
                [
                    new TestButton(onPressed: () => { }, focusNode: buttonNode1, child: new Text("Node 1")),
                    new TestButton(onPressed: () => { }, focusNode: buttonNode2, child: new Text("Node 2")),
                ]))));

        buttonNode1.RequestFocus();
        tester.Pump();
        Assert.True(buttonNode1.HasFocus);
        Assert.False(buttonNode2.HasFocus);
        FocusManager.Instance.PrimaryFocus!.NextFocus();
        tester.Pump();
        Assert.False(buttonNode1.HasFocus);
        Assert.False(buttonNode2.HasFocus);
    }

    [Fact(DisplayName = "FocusableActionDetector FocusableActionDetector can exclude Focus semantics")]
    public void FocusableActionDetectorCanExcludeFocusSemantics()
    {
        using var tester = new FrameworkDartTester();
        FocusableActionDetectorSetUp();
        tester.AddTearDown(FocusableActionDetectorTearDown);
        tester.PumpWidget(new TestWidgetsApp(home: new FocusableActionDetector(child: new Column(
            children:
            [
                new TestButton(onPressed: () => { }, child: new Text("Button 1")),
                new TestButton(onPressed: () => { }, child: new Text("Button 2")),
            ]))));

        // With includeFocusSemantics: true (default), the Focus widget under
        // FocusableActionDetector adds isFocusable semantics.
        Focus focusWidgetIncluded = tester.Widget<Focus>(
            Find.Descendant(of: Find.ByType<FocusableActionDetector>(), matching: Find.ByType<Focus>()).First);
        Assert.True(focusWidgetIncluded.IncludeSemantics);

        // Set `includeFocusSemantics` to false to exclude semantics
        // from `Focus` widget under `FocusableActionDetector`.
        tester.PumpWidget(new TestWidgetsApp(home: new FocusableActionDetector(
            includeFocusSemantics: false,
            child: new Column(
                children:
                [
                    new TestButton(onPressed: () => { }, child: new Text("Button 1")),
                    new TestButton(onPressed: () => { }, child: new Text("Button 2")),
                ]))));

        // Semantics from the `Focus` widget will be removed.
        Focus focusWidgetExcluded = tester.Widget<Focus>(
            Find.Descendant(of: Find.ByType<FocusableActionDetector>(), matching: Find.ByType<Focus>()).First);
        Assert.False(focusWidgetExcluded.IncludeSemantics);
    }

    [Fact(DisplayName = "Action subclasses CallbackAction passes correct intent when invoked.")]
    public void CallbackActionPassesCorrectIntentWhenInvoked()
    {
        using var tester = new FrameworkDartTester();
        Intent passedIntent = null!;
        var action = new TestAction(onInvoke: intent =>
        {
            passedIntent = intent;
            return true;
        });
        var intent = new TestIntent();
        action.TestInvoke(intent);
        Assert.Equal(intent, passedIntent);
    }

    [Fact(DisplayName = "Action subclasses VoidCallbackAction")]
    public void VoidCallbackAction()
    {
        using var tester = new FrameworkDartTester();
        bool called = false;
        void TestCallback()
        {
            called = true;
        }

        var action = new VoidCallbackAction();
        var intent = new VoidCallbackIntent(TestCallback);
        action.Invoke(intent);
        Assert.True(called);
    }

    [Fact(DisplayName = "Action subclasses Base Action class default toKeyEventResult delegates to consumesKey")]
    public void BaseActionClassDefaultToKeyEventResultDelegatesToConsumesKey()
    {
        using var tester = new FrameworkDartTester();
        Assert.Equal(
            KeyEventResult.SkipRemainingHandlers,
            new DefaultToKeyEventResultAction(consumesKey: false).ToKeyEventResult(
                new DefaultToKeyEventResultIntent(),
                null));
        Assert.Equal(
            KeyEventResult.Handled,
            new DefaultToKeyEventResultAction(consumesKey: true).ToKeyEventResult(
                new DefaultToKeyEventResultIntent(),
                null));
    }

    [DebugOnlyFact(DisplayName = "Diagnostics default Intent debugFillProperties")]
    public void DefaultIntentDebugFillProperties()
    {
        using var tester = new FrameworkDartTester();
        var builder = new DiagnosticPropertiesBuilder();

        // ignore: invalid_use_of_protected_member
        new TestIntent().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()).ToList();

        Assert.Empty(description);
    }

    [DebugOnlyFact(DisplayName = "Diagnostics default Actions debugFillProperties")]
    public void DefaultActionsDebugFillProperties()
    {
        using var tester = new FrameworkDartTester();
        var builder = new DiagnosticPropertiesBuilder();

        new Actions(
            actions: new Dictionary<Type, FlutterAction>(),
            dispatcher: new ActionDispatcher(),
            child: new Container()).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()).ToList();

        Assert.Equal(2, description.Count);
        Assert.Equal(
            ["dispatcher: ActionDispatcher#00000", "actions: {}"],
            description.Select(FrameworkDartTester.IgnoringHashCodes));
    }

    [DebugOnlyFact(DisplayName = "Diagnostics Actions implements debugFillProperties")]
    public void ActionsImplementsDebugFillProperties()
    {
        using var tester = new FrameworkDartTester();
        var builder = new DiagnosticPropertiesBuilder();

        new Actions(
            key: new ValueKey<string>("foo"),
            dispatcher: new ActionDispatcher(),
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(TestIntent)] = new TestAction(onInvoke: intent => null),
            },
            child: new Container(key: new ValueKey<string>("baz"))).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()).ToList();

        Assert.Equal(2, description.Count);
        Assert.Equal(
            ["dispatcher: ActionDispatcher#00000", "actions: {TestIntent: TestAction#00000}"],
            description.Select(FrameworkDartTester.IgnoringHashCodes));
    }

    private readonly List<string> _invocations = [];

    private BuildContext? _invokingContext;

    private void ActionOverridingTearDown()
    {
        _invocations.Clear();
        _invokingContext = null;
    }

    [Fact(DisplayName = "Action overriding Basic usage")]
    public void BasicUsage()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        BuildContext invokingContext2 = null!;
        BuildContext invokingContext3 = null!;
        tester.PumpWidget(new Builder(builder: context1 => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationAction(actionName: "action1"),
                    context: context1),
            },
            child: new Builder(builder: context2 =>
            {
                invokingContext2 = context2;
                return new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                            defaultAction: new LogInvocationAction(actionName: "action2"),
                            context: context2),
                    },
                    child: new Builder(builder: context3 =>
                    {
                        invokingContext3 = context3;
                        return new Actions(
                            actions: new Dictionary<Type, FlutterAction>
                            {
                                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                                    defaultAction: new LogInvocationAction(actionName: "action3"),
                                    context: context3),
                            },
                            child: new Builder(builder: context4 =>
                            {
                                _invokingContext = context4;
                                return new SizedBox();
                            }));
                    }));
            }))));

        Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        Assert.Equal(
            (string[])
            [
                "action1.invokeAsOverride-pre-super",
                "action2.invokeAsOverride-pre-super",
                "action3.invoke",
                "action2.invokeAsOverride-post-super",
                "action1.invokeAsOverride-post-super",
            ],
            _invocations);

        _invocations.Clear();
        // Invoke from a different (higher) context.
        Actions.Invoke(invokingContext3, new LogIntent(log: _invocations));
        Assert.Equal(
            (string[])["action1.invokeAsOverride-pre-super", "action2.invoke", "action1.invokeAsOverride-post-super"],
            _invocations);

        _invocations.Clear();
        // Invoke from a different (higher) context.
        Actions.Invoke(invokingContext2, new LogIntent(log: _invocations));
        Assert.Equal((string[])["action1.invoke"], _invocations);
    }

    [Fact(DisplayName = "Action overriding Does not break after use")]
    public void DoesNotBreakAfterUse()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        BuildContext invokingContext2 = null!;
        BuildContext invokingContext3 = null!;
        tester.PumpWidget(new Builder(builder: context1 => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationAction(actionName: "action1"),
                    context: context1),
            },
            child: new Builder(builder: context2 =>
            {
                invokingContext2 = context2;
                return new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                            defaultAction: new LogInvocationAction(actionName: "action2"),
                            context: context2),
                    },
                    child: new Builder(builder: context3 =>
                    {
                        invokingContext3 = context3;
                        return new Actions(
                            actions: new Dictionary<Type, FlutterAction>
                            {
                                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                                    defaultAction: new LogInvocationAction(actionName: "action3"),
                                    context: context3),
                            },
                            child: new Builder(builder: context4 =>
                            {
                                _invokingContext = context4;
                                return new SizedBox();
                            }));
                    }));
            }))));

        // Invoke a bunch of times and verify it still produces the same result.
        List<BuildContext> randomContexts =
        [
            _invokingContext!,
            invokingContext2,
            _invokingContext!,
            invokingContext3,
            invokingContext3,
            invokingContext3,
            invokingContext2,
        ];

        foreach (var randomContext in randomContexts)
        {
            Actions.Invoke(randomContext, new LogIntent(log: _invocations));
        }

        _invocations.Clear();
        Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        Assert.Equal(
            (string[])
            [
                "action1.invokeAsOverride-pre-super",
                "action2.invokeAsOverride-pre-super",
                "action3.invoke",
                "action2.invokeAsOverride-post-super",
                "action1.invokeAsOverride-post-super",
            ],
            _invocations);
    }

    [Fact(DisplayName = "Action overriding Does not override if not overridable")]
    public void DoesNotOverrideIfNotOverridable()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        tester.PumpWidget(new Builder(builder: context1 => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationAction(actionName: "action1"),
                    context: context1),
            },
            child: new Builder(builder: context2 => new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(LogIntent)] = new LogInvocationAction(actionName: "action2"),
                },
                child: new Builder(builder: context3 => new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                            defaultAction: new LogInvocationAction(actionName: "action3"),
                            context: context3),
                    },
                    child: new Builder(builder: context4 =>
                    {
                        _invokingContext = context4;
                        return new SizedBox();
                    }))))))));

        Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        Assert.Equal(
            (string[])["action2.invokeAsOverride-pre-super", "action3.invoke", "action2.invokeAsOverride-post-super"],
            _invocations);
    }

    [Fact(DisplayName = "Action overriding The final override controls isEnabled")]
    public void TheFinalOverrideControlsIsEnabled()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        tester.PumpWidget(new Builder(builder: context1 => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationAction(actionName: "action1"),
                    context: context1),
            },
            child: new Builder(builder: context2 => new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                        defaultAction: new LogInvocationAction(actionName: "action2", enabled: false),
                        context: context2),
                },
                child: new Builder(builder: context3 => new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                            defaultAction: new LogInvocationAction(actionName: "action3"),
                            context: context3),
                    },
                    child: new Builder(builder: context4 =>
                    {
                        _invokingContext = context4;
                        return new SizedBox();
                    }))))))));

        Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        Assert.Equal(
            (string[])
            [
                "action1.invokeAsOverride-pre-super",
                "action2.invokeAsOverride-pre-super",
                "action3.invoke",
                "action2.invokeAsOverride-post-super",
                "action1.invokeAsOverride-post-super",
            ],
            _invocations);

        _invocations.Clear();
        tester.PumpWidget(new Builder(builder: context1 => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationAction(actionName: "action1", enabled: false),
                    context: context1),
            },
            child: new Builder(builder: context2 => new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                        defaultAction: new LogInvocationAction(actionName: "action2"),
                        context: context2),
                },
                child: new Builder(builder: context3 => new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                            defaultAction: new LogInvocationAction(actionName: "action3"),
                            context: context3),
                    },
                    child: new Builder(builder: context4 =>
                    {
                        _invokingContext = context4;
                        return new SizedBox();
                    }))))))));

        Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        Assert.Equal((string[])[], _invocations);
    }

    [Fact(DisplayName = "Action overriding The override can choose to defer isActionEnabled to the overridable")]
    public void TheOverrideCanChooseToDeferIsActionEnabledToTheOverridable()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        tester.PumpWidget(new Builder(builder: context1 => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationButDeferIsEnabledAction(actionName: "action1"),
                    context: context1),
            },
            child: new Builder(builder: context2 => new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                        defaultAction: new LogInvocationAction(actionName: "action2", enabled: false),
                        context: context2),
                },
                child: new Builder(builder: context3 => new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                            defaultAction: new LogInvocationAction(actionName: "action3"),
                            context: context3),
                    },
                    child: new Builder(builder: context4 =>
                    {
                        _invokingContext = context4;
                        return new SizedBox();
                    }))))))));

        Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        // Nothing since the final override defers its isActionEnabled state to action2,
        // which is disabled.
        Assert.Equal((string[])[], _invocations);

        _invocations.Clear();
        tester.PumpWidget(new Builder(builder: context1 => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationAction(actionName: "action1"),
                    context: context1),
            },
            child: new Builder(builder: context2 => new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                        defaultAction: new LogInvocationButDeferIsEnabledAction(actionName: "action2"),
                        context: context2),
                },
                child: new Builder(builder: context3 => new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                            defaultAction: new LogInvocationAction(actionName: "action3", enabled: false),
                            context: context3),
                    },
                    child: new Builder(builder: context4 =>
                    {
                        _invokingContext = context4;
                        return new SizedBox();
                    }))))))));

        Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        // The final override (action1) is enabled so all 3 actions are enabled.
        Assert.Equal(
            (string[])
            [
                "action1.invokeAsOverride-pre-super",
                "action2.invokeAsOverride-pre-super",
                "action3.invoke",
                "action2.invokeAsOverride-post-super",
                "action1.invokeAsOverride-post-super",
            ],
            _invocations);
    }

    [DebugOnlyFact(DisplayName = "Action overriding Throws on infinite recursions")]
    public void ThrowsOnInfiniteRecursions()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        StateSetter setState = null!;
        BuildContext? action2LookupContext = null;
        tester.PumpWidget(new Builder(builder: context1 => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationAction(actionName: "action1"),
                    context: context1),
            },
            child: new StatefulBuilder(builder: (context2, stateSetter) =>
            {
                setState = stateSetter;
                return new Actions(
                    actions: action2LookupContext == null
                        ? []
                        : new Dictionary<Type, FlutterAction>
                        {
                            [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                                defaultAction: new LogInvocationAction(actionName: "action2"),
                                context: action2LookupContext),
                        },
                    child: new Builder(builder: context3 => new Actions(
                        actions: new Dictionary<Type, FlutterAction>
                        {
                            [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                                defaultAction: new LogInvocationAction(actionName: "action3"),
                                context: context3),
                        },
                        child: new Builder(builder: context4 =>
                        {
                            _invokingContext = context4;
                            return new SizedBox();
                        }))));
            }))));

        // Let action2 look up its override using a context below itself, so it
        // will find action3 as its override.
        Assert.Null(tester.TakeException());
        setState(() => action2LookupContext = _invokingContext);

        tester.Pump();
        Assert.Null(tester.TakeException());

        object? exception = null;
        try
        {
            Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        }
        catch (Exception e)
        {
            exception = e;
        }
        Assert.Contains("debugAssertIsEnabledMutuallyRecursive", exception?.ToString());
    }

    [DebugOnlyFact(DisplayName = "Action overriding Throws on invoking invalid override")]
    public void ThrowsOnInvokingInvalidOverride()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        tester.PumpWidget(new Builder(builder: context => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = new TestContextAction(),
            },
            child: new Builder(builder: context => new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                        defaultAction: new LogInvocationAction(actionName: "action1"),
                        context: context),
                },
                child: new Builder(builder: context1 =>
                {
                    _invokingContext = context1;
                    return new SizedBox();
                }))))));

        object? exception = null;
        try
        {
            Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        }
        catch (Exception e)
        {
            exception = e;
        }
        Assert.Contains("cannot be handled by TestContextAction: ", exception?.ToString());
    }

    [Fact(DisplayName = "Action overriding Contravariant action override")]
    public void ContravariantActionOverride()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        tester.PumpWidget(new Builder(builder: context => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = new DoNothingAction(),
            },
            child: new Builder(builder: context => new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                        defaultAction: new LogInvocationAction(actionName: "action1"),
                        context: context),
                },
                child: new Builder(builder: context1 =>
                {
                    _invokingContext = context1;
                    return new SizedBox();
                }))))));

        object? exception = null;
        try
        {
            Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        }
        catch (Exception e)
        {
            exception = e;
        }
        Assert.Empty(_invocations);
        Assert.Null(exception);
    }

    [Fact(DisplayName = "Action overriding Contravariant action override")]
    public void ActionOverridingContravariantActionOverride()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        tester.PumpWidget(new Builder(builder: context => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationAction(actionName: "action1", shouldCallSuper: false),
                    context: context),
            },
            child: new Builder(builder: context => new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(LogIntent)] = FlutterAction.Overridable<Intent>(
                        defaultAction: new DoNothingAction(),
                        context: context),
                },
                child: new Builder(builder: context1 =>
                {
                    _invokingContext = context1;
                    return new SizedBox();
                }))))));

        object? exception = null;
        try
        {
            Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        }
        catch (Exception e)
        {
            exception = e;
        }
        Assert.Equal((string[])["action1.invoke"], _invocations);
        Assert.Null(exception);
    }

    [DebugOnlyFact(DisplayName = "Action overriding error message when Actions.maybeFind can not cast Action")]
    public void ErrorMessageWhenActionsMaybeFindCanNotCastAction()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        tester.PumpWidget(new Builder(builder: context => new Builder(builder: context => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = new DoNothingAction(),
            },
            child: new Builder(builder: context1 =>
            {
                _invokingContext = context1;
                return new SizedBox();
            })))));

        object? exception = null;
        try
        {
            Actions.MaybeFind(_invokingContext!, intent: new LogIntent(log: _invocations));
        }
        catch (Exception e)
        {
            exception = e;
        }
        Assert.Contains("This is a current limitation of the Actions widget", exception!.ToString());
    }

    [Fact(DisplayName = "Action overriding Make an overridable action overridable")]
    public void MakeAnOverridableActionOverridable()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        tester.PumpWidget(new Builder(builder: context1 => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationAction(actionName: "action1"),
                    context: context1),
            },
            child: new Builder(builder: context2 => new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                        defaultAction: new LogInvocationAction(actionName: "action2"),
                        context: context2),
                },
                child: new Builder(builder: context3 => new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                            defaultAction: FlutterAction.Overridable<LogIntent>(
                                defaultAction: FlutterAction.Overridable<LogIntent>(
                                    defaultAction: new LogInvocationAction(actionName: "action3"),
                                    context: context1),
                                context: context2),
                            context: context3),
                    },
                    child: new Builder(builder: context4 =>
                    {
                        _invokingContext = context4;
                        return new SizedBox();
                    }))))))));

        Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        Assert.Equal(
            (string[])
            [
                "action1.invokeAsOverride-pre-super",
                "action2.invokeAsOverride-pre-super",
                "action3.invoke",
                "action2.invokeAsOverride-post-super",
                "action1.invokeAsOverride-post-super",
            ],
            _invocations);
    }

    [Fact(DisplayName = "Action overriding Overriding Actions can change the intent")]
    public void OverridingActionsCanChangeTheIntent()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        List<string> newLogChannel = [];
        tester.PumpWidget(new Builder(builder: context1 => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationAction(actionName: "action1"),
                    context: context1),
            },
            child: new Builder(builder: context2 => new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                        defaultAction: new RedirectOutputAction(actionName: "action2", newLog: newLogChannel),
                        context: context2),
                },
                child: new Builder(builder: context3 => new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                            defaultAction: new LogInvocationAction(actionName: "action3"),
                            context: context3),
                    },
                    child: new Builder(builder: context4 =>
                    {
                        _invokingContext = context4;
                        return new SizedBox();
                    }))))))));

        Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        Assert.Equal(
            (string[])["action1.invokeAsOverride-pre-super", "action1.invokeAsOverride-post-super"],
            _invocations);
        Assert.Equal(
            (string[])["action2.invokeAsOverride-pre-super", "action3.invoke", "action2.invokeAsOverride-post-super"],
            newLogChannel);
    }

    [Fact(DisplayName = "Action overriding Override non-context overridable Actions with a ContextAction")]
    public void OverrideNonContextOverridableActionsWithAContextAction()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        tester.PumpWidget(new Builder(builder: context1 => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationContextAction(actionName: "action1"),
                    context: context1),
            },
            child: new Builder(builder: context2 => new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                        defaultAction: new LogInvocationAction(actionName: "action2", enabled: false),
                        context: context2),
                },
                child: new Builder(builder: context3 => new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                            defaultAction: new LogInvocationAction(actionName: "action3"),
                            context: context3),
                    },
                    child: new Builder(builder: context4 =>
                    {
                        _invokingContext = context4;
                        return new SizedBox();
                    }))))))));

        Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        Assert.Equal(
            (string[])
            [
                "action1.invokeAsOverride-pre-super",
                "action2.invokeAsOverride-pre-super",
                "action3.invoke",
                "action2.invokeAsOverride-post-super",
                "action1.invokeAsOverride-post-super",
            ],
            _invocations);

        // Action1 is a ContextAction and action2 & action3 are not.
        // They should not lose information.
        Assert.NotNull(LogInvocationContextAction.InvokeContext);
        Assert.Equal(_invokingContext, LogInvocationContextAction.InvokeContext);
    }

    [Fact(DisplayName = "Action overriding Override a ContextAction with a regular Action")]
    public void OverrideAContextActionWithARegularAction()
    {
        using var tester = new FrameworkDartTester();
        tester.AddTearDown(ActionOverridingTearDown);
        tester.PumpWidget(new Builder(builder: context1 => new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                    defaultAction: new LogInvocationAction(actionName: "action1"),
                    context: context1),
            },
            child: new Builder(builder: context2 => new Actions(
                actions: new Dictionary<Type, FlutterAction>
                {
                    [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                        defaultAction: new LogInvocationContextAction(actionName: "action2", enabled: false),
                        context: context2),
                },
                child: new Builder(builder: context3 => new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(LogIntent)] = FlutterAction.Overridable<LogIntent>(
                            defaultAction: new LogInvocationAction(actionName: "action3"),
                            context: context3),
                    },
                    child: new Builder(builder: context4 =>
                    {
                        _invokingContext = context4;
                        return new SizedBox();
                    }))))))));

        Actions.Invoke(_invokingContext!, new LogIntent(log: _invocations));
        Assert.Equal(
            (string[])
            [
                "action1.invokeAsOverride-pre-super",
                "action2.invokeAsOverride-pre-super",
                "action3.invoke",
                "action2.invokeAsOverride-post-super",
                "action1.invokeAsOverride-post-super",
            ],
            _invocations);

        // Action2 is a ContextAction and action1 & action2 are regular actions.
        // Invoking action2 from action3 should still supply a non-null
        // BuildContext.
        Assert.NotNull(LogInvocationContextAction.InvokeContext);
        Assert.Equal(_invokingContext, LogInvocationContextAction.InvokeContext);
    }

    private delegate void PostInvokeCallback(FlutterAction action, Intent intent, ActionDispatcher dispatcher);

    private class TestIntent : Intent
    {
        public TestIntent()
        {
        }
    }

    private class SecondTestIntent : TestIntent
    {
        public SecondTestIntent()
        {
        }
    }

    private sealed class ThirdTestIntent : SecondTestIntent
    {
        public ThirdTestIntent()
        {
        }
    }

    private sealed class TestAction : CallbackAction<TestIntent>
    {
        private bool _enabled = true;

        public List<Action<FlutterAction>> Listeners { get; set; } = [];

        public TestAction(Func<Intent, object?> onInvoke) : base(onInvoke: onInvoke)
        {
        }

        public override bool IsEnabled(TestIntent intent) => Enabled;

        public bool Enabled => _enabled;

        // setter
        public void SetEnabled(bool value)
        {
            if (_enabled == value)
            {
                return;
            }
            _enabled = value;
            NotifyActionListeners();
        }

        public override void AddActionListener(Action<FlutterAction> listener)
        {
            base.AddActionListener(listener);
            Listeners.Add(listener);
        }

        public override void RemoveActionListener(Action<FlutterAction> listener)
        {
            base.RemoveActionListener(listener);
            Listeners.Remove(listener);
        }

        public void TestInvoke(TestIntent intent) => Invoke(intent);
    }

    private class TestDispatcher : ActionDispatcher
    {
        public PostInvokeCallback? PostInvoke { get; }

        public TestDispatcher(PostInvokeCallback? postInvoke = null)
        {
            PostInvoke = postInvoke;
        }

        public override object? InvokeAction(FlutterAction action, Intent intent, BuildContext? context = null)
        {
            object? result = base.InvokeAction(action, intent, context);
            PostInvoke?.Invoke(action: action, intent: intent, dispatcher: this);
            return result;
        }
    }

    private sealed class TestDispatcher1 : TestDispatcher
    {
        public TestDispatcher1(PostInvokeCallback? postInvoke = null) : base(postInvoke: postInvoke)
        {
        }
    }

    private sealed class TestContextAction : ContextAction<TestIntent>
    {
        public List<BuildContext?> CapturedContexts { get; set; } = [];

        public override object? Invoke(TestIntent intent, BuildContext? context)
        {
            CapturedContexts.Add(context);
            return null;
        }
    }

    private sealed class LogIntent : Intent
    {
        public List<string> Log { get; }

        public LogIntent(List<string> log)
        {
            Log = log;
        }
    }

    private class LogInvocationAction : FlutterAction<LogIntent>
    {
        public string ActionName { get; }

        public bool Enabled { get; }

        public bool ShouldCallSuper { get; }

        public LogInvocationAction(string actionName, bool enabled = true, bool shouldCallSuper = true)
        {
            ActionName = actionName;
            Enabled = enabled;
            ShouldCallSuper = shouldCallSuper;
        }

        public override bool IsActionEnabled => Enabled;

        public override object? Invoke(LogIntent intent)
        {
            FlutterAction<LogIntent>? callingAction = ShouldCallSuper ? this.CallingAction : null;
            if (callingAction == null)
            {
                intent.Log.Add($"{ActionName}.invoke");
            }
            else
            {
                intent.Log.Add($"{ActionName}.invokeAsOverride-pre-super");
                callingAction.Invoke(intent);
                intent.Log.Add($"{ActionName}.invokeAsOverride-post-super");
            }
            return null;
        }

        public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
        {
            base.DebugFillProperties(properties);
            properties.Add(new StringProperty("actionName", ActionName));
        }
    }

    private sealed class LogInvocationContextAction : ContextAction<LogIntent>
    {
        public static BuildContext? InvokeContext { get; set; }

        public string ActionName { get; }

        public bool Enabled { get; }

        public LogInvocationContextAction(string actionName, bool enabled = true)
        {
            ActionName = actionName;
            Enabled = enabled;
        }

        public override bool IsActionEnabled => Enabled;

        public override object? Invoke(LogIntent intent, BuildContext? context)
        {
            InvokeContext = context;
            FlutterAction<LogIntent>? callingAction = this.CallingAction;
            if (callingAction == null)
            {
                intent.Log.Add($"{ActionName}.invoke");
            }
            else
            {
                intent.Log.Add($"{ActionName}.invokeAsOverride-pre-super");
                callingAction.Invoke(intent);
                intent.Log.Add($"{ActionName}.invokeAsOverride-post-super");
            }
            return null;
        }

        public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
        {
            base.DebugFillProperties(properties);
            properties.Add(new StringProperty("actionName", ActionName));
        }
    }

    private sealed class LogInvocationButDeferIsEnabledAction : LogInvocationAction
    {
        public LogInvocationButDeferIsEnabledAction(string actionName) : base(actionName: actionName)
        {
        }

        public override bool IsActionEnabled => CallingAction?.IsActionEnabled ?? false;
    }

    private sealed class RedirectOutputAction : LogInvocationAction
    {
        public List<string> NewLog { get; }

        public RedirectOutputAction(string actionName, List<string> newLog,
            bool enabled = true) : base(actionName: actionName, enabled: enabled)
        {
            NewLog = newLog;
        }

        public override object? Invoke(LogIntent intent) => base.Invoke(new LogIntent(log: NewLog));
    }

    private sealed class DefaultToKeyEventResultIntent : Intent
    {
        public DefaultToKeyEventResultIntent()
        {
        }
    }

    private sealed class DefaultToKeyEventResultAction : FlutterAction<DefaultToKeyEventResultIntent>
    {
        private readonly bool _consumesKey;

        public DefaultToKeyEventResultAction(bool consumesKey)
        {
            _consumesKey = consumesKey;
        }

        public override bool ConsumesKey(DefaultToKeyEventResultIntent intent) => _consumesKey;

        public override object? Invoke(DefaultToKeyEventResultIntent intent) => null;
    }
}
