using System.Linq;
using Plumix;
using Plumix.Cupertino;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

public sealed class MaterialRadioTests
{
    [Fact]
    public void Radio_DefaultM3_Selected_UsesPrimaryColorForBorderAndDot()
    {
        var owner = TestBuildOwner.Create();
        var theme = ThemeData.Light with
        {
            ColorScheme = ThemeData.Light.ColorScheme.CopyWith(primary: Colors.Coral)
        };

        var root = new TestRootElement(
            new Theme(
                data: theme,
                child: new Radio<string>(
                    value: "first",
                    groupValue: "first",
                    onChanged: _ => { })));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        var renderRoot = RequireRenderObject<RenderObject>(root.ChildElement);
        RadioPainter painter = FindRadioPainter(renderRoot);

        Assert.Equal(Colors.Coral, painter.ActiveSide.Color);
        Assert.Equal(2, painter.ActiveSide.Width);
        Assert.Equal(Colors.Coral, painter.ActiveColor);
    }

    [Fact]
    public void Radio_DefaultM3_Unselected_UsesOnSurfaceVariantBorderAndNoDot()
    {
        var owner = TestBuildOwner.Create();
        var theme = ThemeData.Light with
        {
            ColorScheme = ThemeData.Light.ColorScheme.CopyWith(onSurfaceVariant: Colors.CadetBlue)
        };

        var root = new TestRootElement(
            new Theme(
                data: theme,
                child: new Radio<string>(
                    value: "first",
                    groupValue: "second",
                    onChanged: _ => { })));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        var renderRoot = RequireRenderObject<RenderObject>(root.ChildElement);
        RadioPainter painter = FindRadioPainter(renderRoot);

        Assert.Equal(Colors.CadetBlue, painter.InactiveSide.Color);
    }

    [Fact]
    public void Radio_DefaultM3_DisabledSelected_UsesOnSurfaceOpacityForBorderAndDot()
    {
        var owner = TestBuildOwner.Create();
        var theme = ThemeData.Light with
        {
            ColorScheme = ThemeData.Light.ColorScheme.CopyWith(onSurface: Colors.Brown)
        };

        var root = new TestRootElement(
            new Theme(
                data: theme,
                child: new Radio<string>(
                    value: "first",
                    groupValue: "first",
                    onChanged: null)));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        var renderRoot = RequireRenderObject<RenderObject>(root.ChildElement);
        RadioPainter painter = FindRadioPainter(renderRoot);
        var expected = ApplyOpacity(Colors.Brown, 0.38);

        Assert.Equal(expected, painter.ActiveSide.Color);
        Assert.Equal(expected, painter.ActiveColor);
    }

    [Fact]
    public void Radio_WidgetFillColor_PrecedesActiveColorAndThemeFillColor()
    {
        var owner = TestBuildOwner.Create();
        var root = new TestRootElement(
            new Theme(
                data: ThemeData.Light with
                {
                    RadioTheme = new RadioThemeData(
                        FillColor: WidgetStateProperty<Color?>.All(Colors.MediumPurple))
                },
                child: new Radio<string>(
                    value: "first",
                    groupValue: "first",
                    onChanged: _ => { },
                    activeColor: Colors.Orange,
                    fillColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                    {
                        return states.Contains(WidgetState.Selected)
                            ? Colors.ForestGreen
                            : Colors.SlateGray;
                    }))));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        var renderRoot = RequireRenderObject<RenderObject>(root.ChildElement);
        RadioPainter painter = FindRadioPainter(renderRoot);

        Assert.Equal(Colors.ForestGreen, painter.ActiveSide.Color);
        Assert.Equal(Colors.ForestGreen, painter.ActiveColor);
    }

    [Fact]
    public void Radio_ThemeFillColor_Applies_WhenWidgetFillColorIsMissing()
    {
        var owner = TestBuildOwner.Create();
        var root = new TestRootElement(
            new Theme(
                data: ThemeData.Light with
                {
                    RadioTheme = new RadioThemeData(
                        FillColor: WidgetStateProperty<Color?>.All(Colors.MediumPurple))
                },
                child: new Radio<string>(
                    value: "first",
                    groupValue: "first",
                    onChanged: _ => { })));

        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();

        var renderRoot = RequireRenderObject<RenderObject>(root.ChildElement);
        RadioPainter painter = FindRadioPainter(renderRoot);

        Assert.Equal(Colors.MediumPurple, painter.ActiveSide.Color);
        Assert.Equal(Colors.MediumPurple, painter.ActiveColor);
    }

    [Fact]
    public void Radio_KeyboardActivation_Unselected_CallsOnChangedWithValue()
    {
        FocusManager.Instance.ResetForTests();
        try
        {
            var owner = TestBuildOwner.Create();
            string? nextValue = null;
            var focusNode = new FocusNode();
            var root = new TestRootElement(
                KeyboardShortcuts(new Theme(
                    data: ThemeData.Light,
                    child: new Radio<string>(
                        value: "first",
                        groupValue: "second",
                        focusNode: focusNode,
                        onChanged: value => nextValue = value))));

            root.Attach(owner);
            owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
            owner.PumpFrame();

            focusNode.RequestFocus();
            EventLoop.FlushMicrotasks();

            bool handled = FocusManager.Instance.HandleKeyEvent(KeySim.Down(LogicalKeyboardKey.Space));
            Assert.True(handled);
            owner.PumpFrame();

            Assert.Equal("first", nextValue);
            focusNode.Dispose();
        }
        finally
        {
            FocusManager.Instance.ResetForTests();
        }
    }

    [Fact]
    public void Radio_KeyboardActivation_SelectedToggleable_CallsOnChangedWithNull()
    {
        FocusManager.Instance.ResetForTests();
        try
        {
            var owner = TestBuildOwner.Create();
            string? nextValue = "first";
            var focusNode = new FocusNode();
            var root = new TestRootElement(
                KeyboardShortcuts(new Theme(
                    data: ThemeData.Light,
                    child: new Radio<string>(
                        value: "first",
                        groupValue: "first",
                        toggleable: true,
                        focusNode: focusNode,
                        onChanged: value => nextValue = value))));

            root.Attach(owner);
            owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
            owner.PumpFrame();

            focusNode.RequestFocus();
            EventLoop.FlushMicrotasks();

            bool handled = FocusManager.Instance.HandleKeyEvent(KeySim.Down(LogicalKeyboardKey.Space));
            Assert.True(handled);
            owner.PumpFrame();

            Assert.Null(nextValue);
            focusNode.Dispose();
        }
        finally
        {
            FocusManager.Instance.ResetForTests();
        }
    }

    [Fact]
    public void Radio_DefaultTapTarget_Padded_ExpandsHitArea()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                data: ThemeData.Light,
                child: new SizedBox(
                    width: 120,
                    child: new Radio<string>(
                        value: "first",
                        groupValue: "second",
                        onChanged: _ => { }))));

        harness.Pump(new Size(220, 120));

        var hitResult = new BoxHitTestResult();
        Assert.True(harness.RenderView.Child!.HitTest(hitResult, new Offset(60, 46)));
    }

    [Fact]
    public void Radio_ThemeTapTarget_ShrinkWrap_DoesNotExpandHitArea()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                data: ThemeData.Light with { MaterialTapTargetSize = MaterialTapTargetSize.ShrinkWrap },
                child: new SizedBox(
                    width: 120,
                    child: new Radio<string>(
                        value: "first",
                        groupValue: "second",
                        onChanged: _ => { }))));

        harness.Pump(new Size(220, 120));

        var hitResult = new BoxHitTestResult();
        Assert.False(harness.RenderView.Child!.HitTest(hitResult, new Offset(60, 46)));
    }

    [Fact]
    public void Radio_AdaptiveIOS_Selected_UsesCupertinoDefaults()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                data: ThemeData.Light with
                {
                    Platform = TargetPlatform.IOS,
                    PrimaryColor = Colors.Coral
                },
                child: Radio<string>.Adaptive(
                    value: "first",
                    groupValue: "first",
                    onChanged: _ => { })));

        harness.Pump(new Size(220, 120));

        CupertinoRadioPainter painter = FindCupertinoRadioPainter(harness.RenderView);
        ColorMatchers.AssertSameColorAs(Color.FromARGB(255, 0, 122, 255), painter.ActiveColor);
        ColorMatchers.AssertSameColorAs(Colors.White, painter.FillColor);
        Assert.Equal(MaterialColors.Transparent, painter.BorderColor);
        Assert.True(painter.IsActive);
        Assert.Equal(true, painter.Value);
    }

    [Fact]
    public void Radio_AdaptiveIOS_FillColorParameter_IsIgnored()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                data: ThemeData.Light with
                {
                    Platform = TargetPlatform.IOS
                },
                child: Radio<string>.Adaptive(
                    value: "first",
                    groupValue: "first",
                    onChanged: _ => { },
                    activeColor: Colors.Orange,
                    fillColor: WidgetStateProperty<Color?>.All(Colors.MediumPurple))));

        harness.Pump(new Size(220, 120));

        CupertinoRadioPainter painter = FindCupertinoRadioPainter(harness.RenderView);
        Assert.Equal(Colors.Orange, painter.ActiveColor);
        ColorMatchers.AssertSameColorAs(Colors.White, painter.FillColor);
    }

    [Fact]
    public void Radio_AdaptiveIOS_UseCheckmarkStyle_ReachesTheCupertinoPainter()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                data: ThemeData.Light with
                {
                    Platform = TargetPlatform.IOS
                },
                child: Radio<string>.Adaptive(
                    value: "first",
                    groupValue: "first",
                    useCupertinoCheckmarkStyle: true,
                    onChanged: _ => { })));

        harness.Pump(new Size(220, 120));

        CupertinoRadioPainter painter = FindCupertinoRadioPainter(harness.RenderView);
        Assert.True(painter.CheckmarkStyle);
        Assert.Equal(true, painter.Value);
        Assert.Empty(FindDescendants<RenderDecoratedBox>(harness.RenderView));
    }

    [Fact]
    public void Radio_AdaptiveMacOS_UsesCupertinoVisualWidth()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                data: ThemeData.Light with
                {
                    Platform = TargetPlatform.MacOS
                },
                child: Radio<string>.Adaptive(
                    value: "first",
                    groupValue: "second",
                    onChanged: _ => { })));

        harness.Pump(new Size(220, 120));

        RenderCustomPaint customPaint = Assert.Single(
            FindDescendants<RenderCustomPaint>(harness.RenderView));
        Assert.IsType<CupertinoRadioPainter>(customPaint.Painter);
        Assert.Equal(new Size(18.0, 18.0), customPaint.Size);
    }

    [Fact]
    public void Radio_DefaultM2_UsesSecondaryUnselectedAndDisabledColors()
    {
        var selectedColor = Colors.Orange;
        var unselectedColor = Colors.SlateGray;
        var disabledColor = Colors.Brown;
        ThemeData theme = ThemeData.Light with
        {
            UseMaterial3 = false,
            ColorScheme = ThemeData.Light.ColorScheme.CopyWith(secondary: selectedColor),
            UnselectedWidgetColor = unselectedColor,
            DisabledColor = disabledColor
        };

        using var enabledHarness = new WidgetRenderHarness(
            new Theme(
                data: theme,
                child: new Radio<string>(
                    value: "a",
                    groupValue: "a",
                    onChanged: _ => { })));
        enabledHarness.Pump(new Size(80, 80));
        RadioPainter enabledPainter = FindRadioPainter(enabledHarness.RenderView);

        Assert.Equal(selectedColor, enabledPainter.ActiveColor);
        Assert.Equal(unselectedColor, enabledPainter.InactiveColor);

        using var disabledHarness = new WidgetRenderHarness(
            new Theme(
                data: theme,
                child: new Radio<string>(
                    value: "a",
                    groupValue: "a")));
        disabledHarness.Pump(new Size(80, 80));
        RadioPainter disabledPainter = FindRadioPainter(disabledHarness.RenderView);

        Assert.Equal(disabledColor, disabledPainter.ActiveColor);
        Assert.Equal(disabledColor, disabledPainter.InactiveColor);
    }

    [Fact]
    public void Radio_StatefulBackgroundSideAndInnerRadius_ResolveAllSelectionStates()
    {
        var activeBackground = Colors.Pink;
        var inactiveBackground = Colors.Beige;
        var activeSide = new BorderSide(Colors.Green, 4.0);
        var inactiveSide = new BorderSide(Colors.Blue, 3.0);
        using var harness = new WidgetRenderHarness(
            new Theme(
                data: ThemeData.Light,
                child: new Radio<string>(
                    value: "a",
                    groupValue: "a",
                    onChanged: _ => { },
                    backgroundColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                        states.Contains(WidgetState.Selected) ? activeBackground : inactiveBackground),
                    side: WidgetStateBorderSide.ResolveWith(states =>
                        states.Contains(WidgetState.Selected) ? activeSide : inactiveSide),
                    innerRadius: WidgetStateProperty<double?>.ResolveWith(states =>
                        states.Contains(WidgetState.Selected) ? 6.0 : 2.0))));

        harness.Pump(new Size(80, 80));
        RadioPainter painter = FindRadioPainter(harness.RenderView);

        Assert.Equal(activeBackground, painter.ActiveBackgroundColor);
        Assert.Equal(inactiveBackground, painter.InactiveBackgroundColor);
        Assert.Equal(activeSide, painter.ActiveSide);
        Assert.Equal(inactiveSide, painter.InactiveSide);
        Assert.Equal(6.0, painter.InnerRadius);
    }

    [Fact]
    public void Radio_PlainSide_AppliesOnlyToUnselectedState()
    {
        var side = new BorderSide(Colors.Orange, 5.0);
        using var harness = new WidgetRenderHarness(
            new Theme(
                data: ThemeData.Light,
                child: new Radio<string>(
                    value: "a",
                    groupValue: "a",
                    side: side,
                    onChanged: _ => { })));

        harness.Pump(new Size(80, 80));
        RadioPainter painter = FindRadioPainter(harness.RenderView);

        Assert.Equal(side, painter.InactiveSide);
        Assert.NotEqual(side, painter.ActiveSide);
        Assert.Equal(2.0, painter.ActiveSide.Width);
    }

    [Fact]
    public void Radio_VisualDensity_AdjustsPaddedTargetSize()
    {
        (VisualDensity density, Size expected)[] cases =
        [
            (VisualDensity.Standard, new Size(48.0, 48.0)),
            (new VisualDensity(3.0, 3.0), new Size(60.0, 60.0)),
            (new VisualDensity(-3.0, -3.0), new Size(36.0, 36.0)),
            (new VisualDensity(3.0, -3.0), new Size(60.0, 36.0)),
        ];

        foreach ((VisualDensity density, Size expected) in cases)
        {
            using var harness = new WidgetRenderHarness(
                new Theme(
                    data: ThemeData.Light,
                    child: new Radio<string>(
                        value: "a",
                        groupValue: "b",
                        visualDensity: density,
                        onChanged: _ => { })));
            harness.Pump(new Size(100, 100));

            RenderCustomPaint customPaint = Assert.Single(
                FindDescendants<RenderCustomPaint>(harness.RenderView));
            Assert.Equal(expected, customPaint.Size);
        }
    }

    [Fact]
    public void RadioThemeData_CopyWithAndLerp_CoverCompleteThemeSurface()
    {
        var cursor = WidgetStateProperty<MouseCursor?>.All(SystemMouseCursors.Click);
        var fill = WidgetStateProperty<Color?>.All(Colors.Red);
        var overlay = WidgetStateProperty<Color?>.All(Colors.Blue);
        var background = WidgetStateProperty<Color?>.All(Colors.Green);
        var innerRadius = WidgetStateProperty<double?>.All(3.0);
        var side = WidgetStateBorderSide.All(new BorderSide(Colors.Purple, 2.0));
        var data = new RadioThemeData(
            MouseCursor: cursor,
            FillColor: fill,
            OverlayColor: overlay,
            SplashRadius: 24.0,
            MaterialTapTargetSize: MaterialTapTargetSize.ShrinkWrap,
            VisualDensity: new VisualDensity(1.0, -1.0),
            BackgroundColor: background,
            Side: side,
            InnerRadius: innerRadius);

        Assert.Equal(data, data.CopyWith());
        Assert.Same(data, RadioThemeData.Lerp(data, data, 0.25));

        RadioThemeData midpoint = RadioThemeData.Lerp(
            new RadioThemeData(
                SplashRadius: 10.0,
                Side: WidgetStateBorderSide.All(new BorderSide(Colors.Red, 1.0))),
            new RadioThemeData(
                SplashRadius: 30.0,
                Side: WidgetStateBorderSide.All(new BorderSide(Colors.Blue, 3.0))),
            0.5);
        Assert.Equal(20.0, midpoint.SplashRadius);
        BorderSide midpointSide = midpoint.Side!.Resolve(new HashSet<WidgetState>())!.Value;
        Assert.Equal(2.0, midpointSide.Width);
    }

    [Fact]
    public void LocalRadioTheme_OverridesGlobalThemeAndWidgetOverridesLocal()
    {
        using var themedHarness = new WidgetRenderHarness(
            new Theme(
                data: ThemeData.Light with
                {
                    RadioTheme = new RadioThemeData(
                        FillColor: WidgetStateProperty<Color?>.All(Colors.Red))
                },
                child: new RadioTheme(
                    data: new RadioThemeData(
                        FillColor: WidgetStateProperty<Color?>.All(Colors.Blue)),
                    child: new Radio<string>(
                        value: "a",
                        groupValue: "a",
                        onChanged: _ => { }))));
        themedHarness.Pump(new Size(80, 80));
        Assert.Equal(Colors.Blue, FindRadioPainter(themedHarness.RenderView).ActiveColor);

        using var widgetHarness = new WidgetRenderHarness(
            new Theme(
                data: ThemeData.Light,
                child: new RadioTheme(
                    data: new RadioThemeData(
                        FillColor: WidgetStateProperty<Color?>.All(Colors.Blue)),
                    child: new Radio<string>(
                        value: "a",
                        groupValue: "a",
                        fillColor: WidgetStateProperty<Color?>.All(Colors.Green),
                        onChanged: _ => { }))));
        widgetHarness.Pump(new Size(80, 80));
        Assert.Equal(Colors.Green, FindRadioPainter(widgetHarness.RenderView).ActiveColor);
    }

    [Fact]
    public void Radio_DoesNotCrashAtZeroArea()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                data: ThemeData.Light,
                child: new SizedBox(
                    width: 0.0,
                    height: 0.0,
                    child: new Radio<string>(
                        value: "a",
                        groupValue: "b",
                        onChanged: _ => { }))));

        var zeroSize = new Size(0.0, 0.0);
        harness.Pump(zeroSize);
        RenderCustomPaint customPaint = Assert.Single(
            FindDescendants<RenderCustomPaint>(harness.RenderView));
        Assert.Equal(zeroSize, customPaint.Size);
    }

    /// WidgetsApp's shortcuts turn the keys into the ActivateIntent that the controls answer.
    private static Widget KeyboardShortcuts(Widget child) => new Shortcuts(
        shortcuts: WidgetsApp.DefaultShortcuts,
        child: child);

    private static T RequireRenderObject<T>(Element? element) where T : RenderObject
    {
        Assert.NotNull(element);
        Assert.NotNull(element!.RenderObject);
        return Assert.IsAssignableFrom<T>(element.RenderObject);
    }

    private static RenderDecoratedBox? FindDecoratedBoxBySize(
        RenderObject root,
        double width,
        double height,
        double tolerance = 0.01)
    {
        return FindDescendants<RenderDecoratedBox>(root)
            .FirstOrDefault(box =>
                Math.Abs(box.Size.Width - width) <= tolerance
                && Math.Abs(box.Size.Height - height) <= tolerance);
    }

    private static RenderDecoratedBox? FindOuterDecoration(RenderObject root)
    {
        return FindDescendants<RenderDecoratedBox>(root)
            .FirstOrDefault(box => box.AsBoxDecoration.Border is not null);
    }

    private static RenderDecoratedBox? FindInnerDotDecoration(RenderObject root)
    {
        return FindDescendants<RenderDecoratedBox>(root)
            .FirstOrDefault(box =>
                box.AsBoxDecoration.Border is null
                && box.AsBoxDecoration.Color != null
                && box.AsBoxDecoration.Color!.Alpha > 0
                && box.AsBoxDecoration.Color! != MaterialColors.Transparent);
    }

    private static RadioPainter FindRadioPainter(RenderObject root)
    {
        RenderCustomPaint customPaint = Assert.IsType<RenderCustomPaint>(
            FindDescendants<RenderCustomPaint>(root).Single());
        return Assert.IsType<RadioPainter>(customPaint.Painter);
    }

    private static CupertinoRadioPainter FindCupertinoRadioPainter(RenderObject root)
    {
        RenderCustomPaint customPaint = Assert.Single(FindDescendants<RenderCustomPaint>(root));
        return Assert.IsType<CupertinoRadioPainter>(customPaint.Painter);
    }

    private static List<T> FindDescendants<T>(RenderObject? root) where T : RenderObject
    {
        var results = new List<T>();
        CollectDescendants(root, results);
        return results;
    }

    private static void CollectDescendants<T>(RenderObject? root, List<T> results) where T : RenderObject
    {
        if (root is null)
        {
            return;
        }

        if (root is T typed)
        {
            results.Add(typed);
        }

        root.VisitChildren(child => CollectDescendants(child, results));
    }

    private static RenderPointerListener? FindFocusPointerListener(RenderObject? root)
    {
        if (root is null)
        {
            return null;
        }

        if (root is RenderPointerListener listener
            && listener.OnPointerDown != null
            && listener.OnPointerUp == null
            && listener.OnPointerCancel == null)
        {
            return listener;
        }

        RenderPointerListener? result = null;
        root.VisitChildren(child =>
        {
            if (result is not null)
            {
                return;
            }

            result = FindFocusPointerListener(child);
        });

        return result;
    }

    private static Color ApplyOpacity(Color color, double opacity)
    {
        byte alpha = (byte)Math.Clamp((int)Math.Round(255 * opacity), 0, 255);
        return Color.FromARGB(alpha, color.Red, color.Green, color.Blue);
    }

    private sealed class TestRootElement : Element, IRenderObjectHost
    {
        private Element? _child;

        public TestRootElement(Widget widget) : base(new Material.Material(child: widget))
        {
        }

        public Element? ChildElement => _child;

        protected override void OnMount()
        {
            base.OnMount();
            Rebuild();
        }

        protected override void PerformRebuild()
        {
            base.PerformRebuild();
            _child = UpdateChild(_child, Widget, Slot);
        }

        public override void Update(Widget newWidget)
        {
            base.Update(newWidget);
            Owner!.BuildScope(this, () => Rebuild(force: true));
        }

        public override void VisitChildren(Action<Element> visitor)
        {
            if (_child != null)
            {
                visitor(_child);
            }
        }

        public override void ForgetChild(Element child)
        {
            if (ReferenceEquals(_child, child))
            {
                _child = null;
            }
        }


        public void InsertRenderObjectChild(RenderObject child, object? slot)
        {
            if (slot != null)
            {
                throw new InvalidOperationException("TestRootElement expects null slot.");
            }
        }

        public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot)
        {
            if (!Equals(oldSlot, newSlot))
            {
                throw new InvalidOperationException("TestRootElement does not support slot moves.");
            }
        }

        public void RemoveRenderObjectChild(RenderObject child, object? slot)
        {
            if (slot != null)
            {
                throw new InvalidOperationException("TestRootElement expects null slot.");
            }
        }
    }

    private sealed class WidgetRenderHarness : IDisposable
    {
        private readonly BuildOwner _owner = TestBuildOwner.Create();
        private readonly HarnessRootElement _rootElement;
        private readonly PipelineOwner _pipeline;

        public WidgetRenderHarness(Widget rootWidget)
        {
            rootWidget = new Material.Material(child: rootWidget);
            RenderView = new RenderView(new FlutterView(new Size(800, 600)));
            _pipeline = new PipelineOwner(RenderView);
            _pipeline.Attach(RenderView);

            _rootElement = new HarnessRootElement(RenderView, rootWidget);
            _rootElement.Attach(_owner);
            _owner.BuildScope(_rootElement, () => _rootElement.Mount(parent: null, newSlot: null));
            _owner.PumpFrame();
        }

        public RenderView RenderView { get; }

        public void Pump(Size size)
        {
            _owner.PumpFrame(_pipeline, size);
        }

        public void Dispose()
        {
            _rootElement.UnmountRoot();
        }

        private sealed class HarnessRootElement : Element, IRenderObjectHost
        {
            private readonly RenderView _renderView;
            private Element? _child;

            public HarnessRootElement(RenderView renderView, Widget widget) : base(widget)
            {
                _renderView = renderView;
            }

            public override RenderObject? RenderObject => _child?.RenderObject;

            public override Element? RenderObjectAttachingChild => _child;

            protected override void OnMount()
            {
                base.OnMount();
                Rebuild();
            }

            protected override void PerformRebuild()
            {
                base.PerformRebuild();
                _child = UpdateChild(_child, Widget, Slot);
            }

            public override void Update(Widget newWidget)
            {
                base.Update(newWidget);
                Owner!.BuildScope(this, () => Rebuild(force: true));
            }

            public override void ForgetChild(Element child)
            {
                if (ReferenceEquals(_child, child))
                {
                    _child = null;
                }
            }

            public override void VisitChildren(Action<Element> visitor)
            {
                if (_child != null)
                {
                    visitor(_child);
                }
            }

            public void InsertRenderObjectChild(RenderObject child, object? slot)
            {
                if (slot != null)
                {
                    throw new InvalidOperationException("HarnessRootElement expects null slot.");
                }

                if (child is not RenderBox renderBox)
                {
                    throw new InvalidOperationException("HarnessRootElement can host only RenderBox.");
                }

                _renderView.Child = renderBox;
            }

            public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot)
            {
            }

            public void RemoveRenderObjectChild(RenderObject child, object? slot)
            {
                if (ReferenceEquals(_renderView.Child, child))
                {
                    _renderView.Child = null;
                }
            }
        }
    }
}
