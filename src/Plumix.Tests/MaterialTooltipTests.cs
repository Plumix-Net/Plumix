using Avalonia.Media;
using Plumix;
using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MaterialTooltipTests
{
    [Fact]
    public void Tooltip_ValidatesOnlyFlutterConstructorAssertions()
    {
        Assert.Throws<ArgumentException>(() => new Tooltip(
            message: "tip",
            height: 24,
            constraints: new BoxConstraints(MinHeight: 24)));
        Assert.Throws<ArgumentException>(() => new TooltipThemeData(
            Height: 24,
            Constraints: new BoxConstraints(MinHeight: 24)));

        var tooltip = new Tooltip(
            message: "tip",
            verticalOffset: -1,
            waitDuration: TimeSpan.FromMilliseconds(-1));
        Assert.Equal(-1, tooltip.VerticalOffset);
        Assert.Equal(TimeSpan.FromMilliseconds(-1), tooltip.WaitDuration);
    }

    [Fact]
    public void Tooltip_RequiresExactlyOneOfMessageAndRichMessage()
    {
        Assert.Throws<ArgumentException>(() => new Tooltip(child: new SizedBox()));
        Assert.Throws<ArgumentException>(() => new Tooltip(
            message: "tip",
            richMessage: new TextSpan(text: "tip"),
            child: new SizedBox()));
    }

    [Fact]
    public void Tooltip_RichMessage_RendersTheSuppliedSpanAndItsPlainSemanticsText()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                ThemeData.Light,
                new Tooltip(
                    richMessage: new TextSpan(
                        text: "Save ",
                        children:
                        [
                            new TextSpan(
                                text: "now",
                                style: new TextStyle(FontWeight: FontWeight.Bold)),
                        ]),
                    child: new SizedBox(width: 24, height: 24))));
        harness.Pump(new Size(200, 120));

        var state = harness.FindState<TooltipState>();
        Assert.True(state.EnsureTooltipVisible());
        SchedulerBinding.PumpFrameForTests();
        harness.Pump(new Size(200, 120));

        RenderParagraph bubble = Assert.Single(
            FindDescendants<RenderParagraph>(harness.RenderView),
            paragraph => paragraph.PlainText == "Save now");
        var root = Assert.IsType<TextSpan>(bubble.Text);
        InlineSpan supplied = Assert.Single(root.Children!);
        Assert.Equal("Save now", supplied.ToPlainText());
    }

    [Fact]
    public void Tooltip_PlainAndRichMessagesResolveSourcePointerDefaults()
    {
        using var plainHarness = new WidgetRenderHarness(
            new Theme(
                ThemeData.Light,
                new Tooltip(message: "Plain", child: new SizedBox(width: 24, height: 24))));
        plainHarness.Pump(new Size(160, 80));
        RawTooltip plain = Assert.Single(plainHarness.FindWidgets<RawTooltip>());
        Assert.True(plain.IgnorePointer);
        // The tooltip's regions contribute no cursor of their own; `_ExclusiveMouseRegion` is a
        // `MouseRegion` subclass, so both show up here.
        Assert.All(
            plainHarness.FindWidgets<MouseRegion>(),
            region => Assert.Equal(MouseCursor.Defer, region.Cursor));

        using var richHarness = new WidgetRenderHarness(
            new Theme(
                ThemeData.Light,
                new Tooltip(
                    richMessage: new TextSpan(text: "Rich"),
                    child: new SizedBox(width: 24, height: 24))));
        richHarness.Pump(new Size(160, 80));
        RawTooltip rich = Assert.Single(richHarness.FindWidgets<RawTooltip>());
        Assert.False(rich.IgnorePointer);
    }

    [Fact]
    public void TooltipThemeData_CopyLerpDiagnosticsAndInheritedCaptureMatchSource()
    {
        var shape = new ShapeDecoration(new StadiumBorder(), Color: Colors.Teal);
        var source = new TooltipThemeData(
            Height: 20,
            Padding: EdgeInsetsGeometry.DirectionalOnly(start: 4, end: 12),
            Margin: EdgeInsetsGeometry.All(3),
            VerticalOffset: 6,
            PreferBelow: false,
            ExcludeFromSemantics: true,
            Decoration: shape,
            TextStyle: new TextStyle(Color: Colors.Orange, FontSize: 10),
            TextAlign: TextAlign.Center,
            WaitDuration: TimeSpan.FromMilliseconds(100),
            ShowDuration: TimeSpan.FromMilliseconds(200),
            ExitDuration: TimeSpan.FromMilliseconds(300),
            TriggerMode: TooltipTriggerMode.Tap,
            EnableFeedback: true);

        TooltipThemeData copy = source.CopyWith(verticalOffset: 10);
        Assert.Equal(10, copy.VerticalOffset);
        Assert.Same(shape, copy.Decoration);
        Assert.Equal(source.ExitDuration, copy.ExitDuration);
        Assert.Null(copy.IgnorePointer);
        Assert.False(source.CopyWith(ignorePointer: false).IgnorePointer);

        Assert.Null(TooltipThemeData.Lerp(null, null, 0.5));
        Assert.Same(source, TooltipThemeData.Lerp(source, source, 0.5));
        TooltipThemeData midpoint = TooltipThemeData.Lerp(
            source,
            new TooltipThemeData(Height: 40, VerticalOffset: 14, PreferBelow: true),
            0.5)!;
        Assert.Equal(30, midpoint.Height);
        Assert.Equal(10, midpoint.VerticalOffset);
        Assert.True(midpoint.PreferBelow);
        Assert.Null(midpoint.WaitDuration);
        Assert.Null(midpoint.ShowDuration);
        Assert.Null(midpoint.ExitDuration);
        Assert.Null(midpoint.TriggerMode);
        Assert.Null(midpoint.EnableFeedback);

        var defaultDiagnostics = new DiagnosticPropertiesBuilder();
        new TooltipThemeData().DebugFillProperties(defaultDiagnostics);
        Assert.DoesNotContain(
            defaultDiagnostics.Properties,
            node => !node.IsFiltered(DiagnosticLevel.Info));

        var theme = new TooltipTheme(source, new SizedBox());
        Assert.IsAssignableFrom<InheritedTheme>(theme);
        var wrapped = Assert.IsType<TooltipTheme>(theme.Wrap(null!, new Text("wrapped")));
        Assert.Same(source, wrapped.Data);
    }

    // Flutter: 'TooltipThemeData.lerp' switches the discrete fields at t == 0.5.
    [Theory]
    [InlineData(0.25)]
    [InlineData(0.75)]
    public void TooltipThemeData_LerpCarriesDurationsTriggerFeedbackAndIgnorePointer(double t)
    {
        var a = new TooltipThemeData(
            WaitDuration: TimeSpan.FromMilliseconds(100),
            ShowDuration: TimeSpan.FromMilliseconds(200),
            ExitDuration: TimeSpan.FromMilliseconds(300),
            TriggerMode: TooltipTriggerMode.Tap,
            EnableFeedback: true,
            IgnorePointer: true);
        var b = new TooltipThemeData(
            WaitDuration: TimeSpan.FromMilliseconds(400),
            ShowDuration: TimeSpan.FromMilliseconds(500),
            ExitDuration: TimeSpan.FromMilliseconds(600),
            TriggerMode: TooltipTriggerMode.LongPress,
            EnableFeedback: false,
            IgnorePointer: false);
        Assert.Equal(t < 0.5 ? a : b, TooltipThemeData.Lerp(a, b, t));
    }

    // Flutter: 'TooltipThemeData implements debugFillProperties' lists 'ignorePointer: false'.
    [DebugOnlyFact]
    public void TooltipThemeData_DebugFillPropertiesListsIgnorePointer()
    {
        var properties = new DiagnosticPropertiesBuilder();
        new TooltipThemeData(IgnorePointer: false).DebugFillProperties(properties);
        Assert.Contains(
            properties.Properties,
            node => !node.IsFiltered(DiagnosticLevel.Info) && node.ToString() == "ignorePointer: false");
    }

    // Flutter: 'Tooltip respects ignorePointer from the ambient theme'
    [Fact]
    public void Tooltip_RespectsIgnorePointerFromTheAmbientTheme()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                ThemeData.Light with { TooltipTheme = new TooltipThemeData(IgnorePointer: false) },
                new Tooltip(message: "Tip", child: new SizedBox(width: 24, height: 24))));
        harness.Pump(new Size(160, 80));
        Assert.False(Assert.Single(harness.FindWidgets<RawTooltip>()).IgnorePointer);
    }

    [Fact]
    public void Tooltip_UsesDirectionalInsetsAndArbitraryDecoration()
    {
        var decoration = new ShapeDecoration(new StadiumBorder(), Color: Colors.Teal);
        using var harness = new WidgetRenderHarness(
            new Theme(
                ThemeData.Light,
                new Directionality(
                    TextDirection.Rtl,
                    new Tooltip(
                        message: "Directional",
                        decoration: decoration,
                        padding: EdgeInsetsGeometry.DirectionalOnly(start: 12, top: 3, end: 2, bottom: 4),
                        margin: EdgeInsetsGeometry.DirectionalOnly(start: 7, end: 1),
                        child: new SizedBox(width: 24, height: 24)))));
        harness.Pump(new Size(220, 100));
        Assert.True(harness.FindState<TooltipState>().EnsureTooltipVisible());
        harness.Pump(new Size(220, 100));

        Assert.Contains(
            FindDescendants<RenderDecoratedBox>(harness.RenderView),
            box => box.Decoration is ShapeDecoration
            {
                Color: var color,
                Shape: StadiumBorder,
            } && color == Colors.Teal);
        Assert.Contains(
            FindDescendants<RenderPadding>(harness.RenderView),
            padding => padding.Padding.Resolve(padding.TextDirection ?? TextDirection.Ltr)
                == EdgeInsets.FromLTRB(2, 3, 12, 4));
        Assert.Contains(
            FindDescendants<RenderPadding>(harness.RenderView),
            padding => padding.Padding.Resolve(padding.TextDirection ?? TextDirection.Ltr)
                == EdgeInsets.FromLTRB(1, 0, 7, 0));
    }

    [Fact]
    public void Tooltip_ShowEmitsTooltipSemanticsEventAndSourceDiagnostics()
    {
        SemanticsService.ResetForTests();
        try
        {
            TooltipSemanticsEvent? received = null;
            SemanticsService.SemanticsEventRequested += semanticsEvent =>
            {
                received = semanticsEvent as TooltipSemanticsEvent;
            };
            var tooltip = new Tooltip(message: "Semantic event", child: new SizedBox(width: 24, height: 24));

            // `debugFillProperties` is an assert-only body in Dart, so it fills nothing outside a
            // debug build; the semantics event below is emitted in every build.
            if (Constants.KDebugMode)
            {
                var diagnostics = new DiagnosticPropertiesBuilder();
                tooltip.DebugFillProperties(diagnostics);
                DiagnosticsNode diagnostic = Assert.Single(
                    diagnostics.Properties,
                    node => !node.IsFiltered(DiagnosticLevel.Info));
                Assert.Equal("message", diagnostic.Name);
                Assert.False(diagnostic.ShowName);
                Assert.Equal("\"Semantic event\"", diagnostic.ToDescription());
                Assert.Equal("\"Semantic event\"", diagnostic.ToString());

                var richDiagnostics = new DiagnosticPropertiesBuilder();
                new Tooltip(richMessage: new TextSpan(text: "Rich diagnostic"))
                    .DebugFillProperties(richDiagnostics);
                DiagnosticsNode richDiagnostic = Assert.Single(
                    richDiagnostics.Properties,
                    node => !node.IsFiltered(DiagnosticLevel.Info));
                Assert.Equal("richMessage", richDiagnostic.Name);
                Assert.Equal("\"Rich diagnostic\"", richDiagnostic.ToDescription());
            }

            using var harness = new WidgetRenderHarness(new Theme(ThemeData.Light, tooltip));
            harness.Pump(new Size(160, 80));
            Assert.True(harness.FindState<TooltipState>().EnsureTooltipVisible());
            Assert.Equal("Semantic event", Assert.IsType<TooltipSemanticsEvent>(received).Message);
        }
        finally
        {
            SemanticsService.ResetForTests();
        }
    }

    [Fact]
    public void Tooltip_EmptyMessage_ReturnsChildWithoutTriggerWrapper()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                ThemeData.Light,
                new Tooltip(message: string.Empty, child: new Text("child"))));

        harness.Pump(new Size(120, 60));

        Assert.NotNull(FindParagraph(harness.RenderView, "child"));
        Assert.DoesNotContain(
            FindDescendants<RenderMouseRegion>(harness.RenderView),
            listener => listener.OnEnter is not null && listener.OnExit is not null);
    }

    [Fact]
    public void TooltipVisibility_DisablesProgrammaticPointerAndSemanticTooltipOutput()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                ThemeData.Light,
                new TooltipVisibility(
                    visible: false,
                    child: new Tooltip(message: "Hidden tip", child: new SizedBox(width: 24, height: 24)))));

        harness.Pump(new Size(120, 60));

        var state = harness.FindState<TooltipState>();
        Assert.False(state.EnsureTooltipVisible());
        // An invisible tooltip builds no `RawTooltip`, so there is no `_ExclusiveMouseRegion` and
        // no hover plumbing at all.
        Assert.Null(FindTooltipListener(harness.RenderView));
        Assert.Empty(harness.FindWidgets<RawTooltip>());
        SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(AnimationPump.CurrentSeconds + 0.2));
        harness.Pump(new Size(120, 60));

        Assert.Null(FindParagraph(harness.RenderView, "Hidden tip"));
        Assert.Null(
            FindSemantics(
                harness.PumpAndGetSemantics(new Size(120, 60)),
                node => node.Tooltip == "Hidden tip"));
    }

    [Fact]
    public void TooltipVisibility_ClosestScopeWins()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                ThemeData.Light,
                new TooltipVisibility(
                    visible: false,
                    child: new TooltipVisibility(
                        visible: true,
                        child: new Tooltip(message: "Inner tip", child: new SizedBox(width: 24, height: 24))))));

        harness.Pump(new Size(120, 60));

        Assert.True(harness.FindState<TooltipState>().EnsureTooltipVisible());
        harness.Pump(new Size(120, 60));
        Assert.NotNull(FindParagraph(harness.RenderView, "Inner tip"));
    }

    [Fact]
    public void Tooltip_DefaultDesktopAppearance_UsesPlatformMetricsAndBrightnessColors()
    {
        SchedulerBinding.ResetForTests();
        try
        {
            var theme = ThemeData.Light with { Platform = TargetPlatform.Windows };
            using var harness = new WidgetRenderHarness(
                new Theme(theme, new Tooltip(message: "Desktop tip", child: new SizedBox(width: 24, height: 24))));
            harness.Pump(new Size(160, 80));

            Assert.True(harness.FindState<TooltipState>().EnsureTooltipVisible());
            harness.Pump(new Size(160, 80));

            var paragraph = FindParagraph(harness.RenderView, "Desktop tip");
            Assert.NotNull(paragraph);
            Assert.Equal(12, paragraph!.FontSize);
            Assert.Equal(Colors.White, Assert.IsType<SolidColorBrush>(paragraph.Foreground).Color.ToPlumix());
            Assert.Contains(
                FindDescendants<RenderConstrainedBox>(harness.RenderView),
                box => box.AdditionalConstraints.MinHeight == 24);
            Assert.Contains(
                FindDescendants<RenderDecoratedBox>(harness.RenderView),
                box => box.AsBoxDecoration.Color == Color.FromARGB(0xE6, 0x61, 0x61, 0x61));
        }
        finally
        {
            SchedulerBinding.ResetForTests();
        }
    }

    [Fact]
    public void Tooltip_WidgetOverridesLocalAndGlobalThemeValues()
    {
        SchedulerBinding.ResetForTests();
        try
        {
            var globalTheme = ThemeData.Light with
            {
                TooltipTheme = new TooltipThemeData(
                    Constraints: new BoxConstraints(MinHeight: 28),
                    Decoration: new BoxDecoration(Color: Colors.DarkGreen),
                    TextStyle: new TextStyle(Color: Colors.Gold, FontSize: 10)),
            };
            var localTheme = new TooltipThemeData(
                Constraints: new BoxConstraints(MinHeight: 30),
                Decoration: new BoxDecoration(Color: Colors.Purple),
                TextStyle: new TextStyle(Color: Colors.Orange, FontSize: 11));
            using var harness = new WidgetRenderHarness(
                new Theme(
                    globalTheme,
                    new TooltipTheme(
                        localTheme,
                        new Tooltip(
                            message: "Override tip",
                            constraints: new BoxConstraints(MinHeight: 34),
                            decoration: new BoxDecoration(Color: Colors.Navy),
                            textStyle: new TextStyle(Color: Colors.LimeGreen, FontSize: 13),
                            child: new SizedBox(width: 24, height: 24)))));
            harness.Pump(new Size(180, 80));
            harness.FindState<TooltipState>().EnsureTooltipVisible();
            harness.Pump(new Size(180, 80));

            var paragraph = FindParagraph(harness.RenderView, "Override tip");
            Assert.NotNull(paragraph);
            Assert.Equal(13, paragraph!.FontSize);
            Assert.Equal(Colors.LimeGreen, Assert.IsType<SolidColorBrush>(paragraph.Foreground).Color.ToPlumix());
            Assert.Contains(
                FindDescendants<RenderConstrainedBox>(harness.RenderView),
                box => box.AdditionalConstraints.MinHeight == 34);
            Assert.Contains(
                FindDescendants<RenderDecoratedBox>(harness.RenderView),
                box => box.AsBoxDecoration.Color == Colors.Navy);
        }
        finally
        {
            SchedulerBinding.ResetForTests();
        }
    }

    [Fact]
    public void Tooltip_HoverHonorsWaitAndExitDurationsAndTriggeredCallback()
    {
        SchedulerBinding.ResetForTests();
        try
        {
            int triggered = 0;
            using var timers = new FakeGestureTimers();
            using var harness = new WidgetRenderHarness(
                new Theme(
                    ThemeData.Light,
                    new Tooltip(
                        message: "Delayed tip",
                        waitDuration: TimeSpan.FromMilliseconds(300),
                        exitDuration: TimeSpan.FromMilliseconds(200),
                        onTriggered: () => triggered++,
                        child: new SizedBox(width: 24, height: 24))));
            harness.Pump(new Size(160, 80));

            var listener = FindTooltipListener(harness.RenderView);
            Assert.NotNull(listener);
            listener!.OnEnter?.Invoke(PointerEnter(1));
            double clock = AnimationPump.CurrentSeconds;
            AnimationPump.Prime();
            timers.Elapse(TimeSpan.FromMilliseconds(200));
            SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(clock + 0.20));
            harness.Pump(new Size(160, 80));
            Assert.Null(FindParagraph(harness.RenderView, "Delayed tip"));

            timers.Elapse(TimeSpan.FromMilliseconds(200));
            SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(clock + 0.40));
            harness.Pump(new Size(160, 80));
            Assert.NotNull(FindParagraph(harness.RenderView, "Delayed tip"));
            Assert.Equal(0, triggered);

            listener = FindTooltipListener(harness.RenderView);
            listener!.OnExit?.Invoke(PointerExit(1));
            clock = AnimationPump.CurrentSeconds;
            AnimationPump.Prime();
            timers.Elapse(TimeSpan.FromMilliseconds(100));
            SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(clock + 0.10));
            harness.Pump(new Size(160, 80));
            Assert.NotNull(FindParagraph(harness.RenderView, "Delayed tip"));

            timers.Elapse(TimeSpan.FromMilliseconds(200));
            SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(clock + 0.30));
            SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(clock + 0.50));
            harness.Pump(new Size(160, 80));
            Assert.Null(FindParagraph(harness.RenderView, "Delayed tip"));
        }
        finally
        {
            SchedulerBinding.ResetForTests();
        }
    }

    [Fact]
    public void Tooltip_ContributesMessageSemanticsBeforeOverlayIsVisible()
    {
        using var harness = new WidgetRenderHarness(
            new Theme(
                ThemeData.Light,
                new Tooltip(message: "Semantic tip", child: new SizedBox(width: 24, height: 24))));

        var semantics = harness.PumpAndGetSemantics(new Size(100, 60));

        Assert.NotNull(FindSemantics(semantics, node => node.Tooltip == "Semantic tip"));
        Assert.Null(FindParagraph(harness.RenderView, "Semantic tip"));
    }

    [Fact]
    public void Tooltip_PositionPolicyFlipsAboveAndCustomDelegateReceivesResolvedValues()
    {
        TooltipPositionContext? received = null;
        using var harness = new WidgetRenderHarness(
            new Theme(
                ThemeData.Light,
                new Align(
                    alignment: Alignment.BottomCenter,
                    child: new Tooltip(
                        message: "Positioned tip",
                        constraints: new BoxConstraints(
                            MinWidth: 50,
                            MaxWidth: 50,
                            MinHeight: 20,
                            MaxHeight: 20),
                        verticalOffset: 10,
                        preferBelow: true,
                        positionDelegate: context =>
                        {
                            received = context;
                            return RawTooltipPositionLayoutDelegate.PositionDependentBox(
                                context.OverlaySize,
                                context.TooltipSize,
                                context.Target,
                                context.PreferBelow,
                                context.VerticalOffset);
                        },
                        child: new SizedBox(width: 20, height: 20)))));

        harness.Pump(new Size(200, 100));
        Assert.True(harness.FindState<TooltipState>().EnsureTooltipVisible());
        harness.Pump(new Size(200, 100));

        Assert.NotNull(received);
        Assert.Equal(10, received!.VerticalOffset);
        Assert.True(received.PreferBelow);
        Assert.Equal(new Offset(100, 90), received.Target);
        RenderCustomSingleChildLayoutBox layout =
            Assert.Single(FindDescendants<RenderCustomSingleChildLayoutBox>(harness.RenderView));
        Assert.Equal(
            60,
            Assert.IsType<BoxParentData>(layout.Child!.parentData).offset.Dy,
            precision: 3);
    }

    [Fact]
    public void Tooltip_DismissAllToolTips_ClosesVisibleInstances()
    {
        SchedulerBinding.ResetForTests();
        try
        {
            using var harness = new WidgetRenderHarness(
                new Theme(
                    ThemeData.Light,
                    new Row(
                        children:
                        [
                            new Tooltip(message: "One", child: new SizedBox(width: 24, height: 24)),
                            new Tooltip(message: "Two", child: new SizedBox(width: 24, height: 24)),
                        ])));
            harness.Pump(new Size(120, 60));
            IReadOnlyList<TooltipState> tooltipStates = harness.FindStates<TooltipState>();
            Assert.Equal(2, tooltipStates.Count);
            foreach (TooltipState state in tooltipStates)
            {
                Assert.True(state.EnsureTooltipVisible());
            }
            harness.Pump(new Size(120, 60));
            List<RenderParagraph> paragraphs = FindDescendants<RenderParagraph>(harness.RenderView);
            Assert.Contains(paragraphs, paragraph => paragraph.PlainText == "One");
            Assert.Contains(paragraphs, paragraph => paragraph.PlainText == "Two");

            Assert.True(Tooltip.DismissAllToolTips());
            SchedulerBinding.PumpFrameForTests(TimeSpan.FromSeconds(AnimationPump.CurrentSeconds + 0.20));
            harness.Pump(new Size(120, 60));
            Assert.Null(FindParagraph(harness.RenderView, "One"));
            Assert.Null(FindParagraph(harness.RenderView, "Two"));
        }
        finally
        {
            SchedulerBinding.ResetForTests();
        }
    }

    private static PointerEnterEvent PointerEnter(int pointer) => new(
        pointer, PointerDeviceKind.Mouse, new Offset(5, 5), PointerButtons.None, DateTime.UtcNow);

    private static PointerExitEvent PointerExit(int pointer) => new(
        pointer, PointerDeviceKind.Mouse, new Offset(100, 5), PointerButtons.None, DateTime.UtcNow);

    private static RenderMouseRegion? FindTooltipListener(RenderObject? root)
    {
        return FindDescendants<RenderMouseRegion>(root)
            .FirstOrDefault(listener => listener.OnEnter is not null && listener.OnExit is not null);
    }

    private static RenderParagraph? FindParagraph(RenderObject? root, string text)
    {
        return FindDescendants<RenderParagraph>(root).FirstOrDefault(paragraph => paragraph.PlainText == text);
    }

    private static List<T> FindDescendants<T>(RenderObject? root) where T : RenderObject
    {
        var result = new List<T>();
        if (root is null) return result;
        if (root is T target) result.Add(target);
        root.VisitChildren(child => result.AddRange(FindDescendants<T>(child)));
        return result;
    }

    private static SemanticsNode? FindSemantics(SemanticsNode? node, Func<SemanticsNode, bool> predicate)
    {
        if (node is null || predicate(node)) return node;
        foreach (var child in node.Children)
        {
            var result = FindSemantics(child, predicate);
            if (result is not null) return result;
        }
        return null;
    }

    private sealed class WidgetRenderHarness : IDisposable
    {
        private readonly BuildOwner _owner = TestBuildOwner.Create();
        private readonly HarnessRootElement _rootElement;
        private readonly PipelineOwner _pipeline;
        private readonly IDisposable _viewRegistration;

        public WidgetRenderHarness(Widget rootWidget)
        {
            RenderView = new RenderView(new FlutterView(new Size(800, 600)));
            _pipeline = new PipelineOwner(RenderView);
            _pipeline.Attach(RenderView);
            _rootElement = new HarnessRootElement(
                RenderView,
                new Directionality(TextDirection.Ltr, child: Overlay.Wrap(rootWidget)));
            _rootElement.Attach(_owner);
            _owner.BuildScope(_rootElement, () => _rootElement.Mount(parent: null, newSlot: null));
            _owner.PumpFrame();
            _viewRegistration = new TestRenderViewRegistration(RenderView);
        }

        public RenderView RenderView { get; }

        public void Pump(Size size)
        {
            _owner.PumpFrame(_pipeline, size);
        }

        public SemanticsNode? PumpAndGetSemantics(Size size)
        {
            _owner.PumpFrame(_pipeline, size, semantics: true);
            return _pipeline.SemanticsOwner!.RootNode;
        }

        public T FindState<T>() where T : State => FindStates<T>().Single();

        public IReadOnlyList<T> FindStates<T>() where T : State
        {
            var states = new List<T>();
            CollectStates(_rootElement, states);
            return states;
        }

        public IReadOnlyList<T> FindWidgets<T>() where T : Widget
        {
            var widgets = new List<T>();
            CollectWidgets(_rootElement, widgets);
            return widgets;
        }

        public void Dispose()
        {
            try
            {
                _rootElement.UnmountRoot();
            }
            finally
            {
                _viewRegistration.Dispose();
            }
        }

        private static void CollectStates<T>(Element element, List<T> states) where T : State
        {
            if (element is StatefulElement stateful && stateful.State is T state) states.Add(state);
            element.VisitChildren(child => CollectStates(child, states));
        }

        private static void CollectWidgets<T>(Element element, List<T> widgets) where T : Widget
        {
            if (element.Widget is T widget)
            {
                widgets.Add(widget);
            }

            element.VisitChildren(child => CollectWidgets(child, widgets));
        }

        private sealed class HarnessRootElement : Element, IRenderObjectHost
        {
            private readonly RenderView _renderView;
            private Element? _child;
            public HarnessRootElement(RenderView renderView, Widget widget) : base(widget) => _renderView = renderView;
            public override RenderObject? RenderObject => _child?.RenderObject;
            public override Element? RenderObjectAttachingChild => _child;
            protected override void OnMount() { base.OnMount(); Rebuild(); }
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
            public override void ForgetChild(Element child) { if (ReferenceEquals(_child, child)) _child = null; }
            public override void VisitChildren(Action<Element> visitor) { if (_child is not null) visitor(_child); }
            public void InsertRenderObjectChild(RenderObject child, object? slot) => _renderView.Child = (RenderBox)child;
            public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot) { }
            public void RemoveRenderObjectChild(RenderObject child, object? slot) { if (ReferenceEquals(_renderView.Child, child)) _renderView.Child = null; }
        }
    }
}
