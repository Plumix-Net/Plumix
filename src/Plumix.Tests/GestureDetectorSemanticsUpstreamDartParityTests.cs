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

// Dart parity source: flutter/packages/flutter/test/widgets/gesture_detector_semantics_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class GestureDetectorSemanticsUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "All registered handlers for the gesture kind are called")]
    public void AllRegisteredHandlersForTheGestureKindAreCalled()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        HashSet<string> logs = [];
        var detectorKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new Center(child: new GestureDetector(
            key: detectorKey,
            onHorizontalDragStart: _ => logs.Add("horizontal"),
            onPanStart: _ => logs.Add("pan"),
            child: new Container())));

        int detectorId = detectorKey.CurrentContext!.FindRenderObject()!.DebugSemantics!.Id;
        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.ScrollLeft);
        Assert.Equal(["horizontal", "pan"], logs);

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName = "Replacing recognizers should update semantic handlers")]
    public void ReplacingRecognizersShouldUpdateSemanticHandlers()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        // How the test is set up:
        //
        //  * In the base state, RawGestureDetector's recognizer is a HorizontalGR
        //  * Calling `introduceLayoutPerformer()` adds a `_TestLayoutPerformer` as
        //    child of RawGestureDetector, which invokes a given callback during
        //    layout phase.
        //  * The aforementioned callback replaces the detector's recognizer with a
        //    TapGR.
        //  * This test makes sure the replacement correctly updates semantics.
        HashSet<string> logs = [];
        var detectorKey = new LabeledGlobalKey<RawGestureDetectorState>(null);
        void PerformLayout()
        {
            detectorKey.CurrentState!.ReplaceGestureRecognizers(new Dictionary<Type, IGestureRecognizerFactory>
            {
                [typeof(TapGestureRecognizer)] = new GestureRecognizerFactoryWithHandlers<TapGestureRecognizer>(
                    () => new TapGestureRecognizer(),
                    instance => instance.OnTap = () => logs.Add("tap")),
            });
        }

        bool hasLayoutPerformer = false;
        Action introduceLayoutPerformer = null!;
        tester.PumpWidget(new StatefulBuilder(builder: (context, setter) =>
        {
            introduceLayoutPerformer = () => setter(() => hasLayoutPerformer = true);
            return new Center(child: new RawGestureDetector(
                key: detectorKey,
                gestures: new Dictionary<Type, IGestureRecognizerFactory>
                {
                    [typeof(HorizontalDragGestureRecognizer)] =
                        new GestureRecognizerFactoryWithHandlers<HorizontalDragGestureRecognizer>(
                        () => new HorizontalDragGestureRecognizer(),
                        instance => instance.OnStart = _ => logs.Add("horizontal")),
                },
                child: hasLayoutPerformer ? new TestLayoutPerformer(performLayout: PerformLayout) : null));
        }));

        int detectorId = detectorKey.CurrentContext!.FindRenderObject()!.DebugSemantics!.Id;
        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.ScrollLeft);
        Assert.Equal(["horizontal"], logs);
        logs.Clear();

        introduceLayoutPerformer();
        tester.PumpAndSettle();

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.ScrollLeft);
        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.Tap);
        Assert.Equal(["tap"], logs);
        logs.Clear();

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "RawGestureDetector's custom semantics delegate should update semantics notations when switching "
        + "from a different custom delegate")]
    public void ShouldUpdateSemanticsNotationsWhenSwitchingFromADifferentCustomDelegate()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        Dictionary<Type, IGestureRecognizerFactory> gestures = BuildGestureMap(
            () => new LongPressGestureRecognizer(),
            null);
        AddAll(gestures, BuildGestureMap(() => new TapGestureRecognizer(), null));
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            gestures: gestures,
            semantics: new TestSemanticsGestureDelegate(onTap: () => { }),
            child: new Container())));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.Tap);

        tester.PumpWidget(new Center(child: new RawGestureDetector(
            gestures: gestures,
            semantics: new TestSemanticsGestureDelegate(onLongPress: () => { }),
            child: new Container())));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.LongPress);

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName = "RawGestureDetector's custom semantics delegate should correctly call callbacks")]
    public void ShouldCorrectlyCallCallbacks()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        List<string> logs = [];
        var detectorKey = new LabeledGlobalKey<RawGestureDetectorState>(null);
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            key: detectorKey,
            semantics: new TestSemanticsGestureDelegate(
                onTap: () => logs.Add("tap"),
                onLongPress: () => logs.Add("longPress"),
                onHorizontalDragUpdate: _ => logs.Add("horizontal"),
                onVerticalDragUpdate: _ => logs.Add("vertical")),
            child: new Container())));

        int detectorId = detectorKey.CurrentContext!.FindRenderObject()!.DebugSemantics!.Id;
        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.Tap);
        Assert.Equal((string[])["tap"], logs);
        logs.Clear();

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.LongPress);
        Assert.Equal((string[])["longPress"], logs);
        logs.Clear();

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.ScrollLeft);
        Assert.Equal((string[])["horizontal"], logs);
        logs.Clear();

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.ScrollUp);
        Assert.Equal((string[])["vertical"], logs);
        logs.Clear();

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "RawGestureDetector's default semantics delegate should map onTap to null when there is no TapGR")]
    public void NullWhenThereIsNoTapGR()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            gestures: BuildGestureMap<GestureRecognizer>(null, null),
            child: new Container())));

        Assert.False(semantics.IncludesNodeWith(actions: SemanticsActions.Tap | SemanticsActions.Focus));

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "RawGestureDetector's default semantics delegate should map onTap to non-null when there is TapGR "
        + "with no callbacks")]
    public void NonNullWhenThereIsTapGRWithNoCallbacks()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            gestures: BuildGestureMap(() => new TapGestureRecognizer(), null),
            child: new Container())));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.Tap);

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName =
        "RawGestureDetector's default semantics delegate should map onTap to a callback that correctly "
        + "calls callbacks")]
    public void ACallbackThatCorrectlyCallsCallbacks()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var detectorKey = new LabeledGlobalKey<State>(null);
        List<string> logs = [];
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            key: detectorKey,
            gestures: BuildGestureMap(
                () => new TapGestureRecognizer(),
                tap =>
                {
                    tap.OnTap = () => logs.Add("tap");
                    tap.OnTapUp = _ => logs.Add("tapUp");
                    tap.OnTapDown = _ => logs.Add("tapDown");
                    tap.OnTapCancel = () => logs.Add("WRONG");
                    tap.OnSecondaryTapDown = _ => logs.Add("WRONG");
                    tap.OnTertiaryTapDown = _ => logs.Add("WRONG");
                }),
            child: new Container())));

        int detectorId = detectorKey.CurrentContext!.FindRenderObject()!.DebugSemantics!.Id;
        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.Tap);
        Assert.Equal((string[])["tapDown", "tapUp", "tap"], logs);

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "RawGestureDetector's default semantics delegate should map onLongPress to null when there is no LongPressGR ")]
    public void NullWhenThereIsNoLongPressGR()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            gestures: BuildGestureMap<GestureRecognizer>(null, null),
            child: new Container())));

        Assert.False(semantics.IncludesNodeWith(actions: SemanticsActions.LongPress));

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "RawGestureDetector's default semantics delegate should map onLongPress to non-null when there is "
        + "LongPressGR with no callbacks")]
    public void NonNullWhenThereIsLongPressGRWithNoCallbacks()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            gestures: BuildGestureMap(() => new LongPressGestureRecognizer(), null),
            child: new Container())));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.LongPress);

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName =
        "RawGestureDetector's default semantics delegate should map onLongPress to a callback that "
        + "correctly calls callbacks")]
    public void RawGestureDetectorsDefaultSemanticsDelegateShouldMapOnLongPressToACallbackThatCo()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var detectorKey = new LabeledGlobalKey<State>(null);
        List<string> logs = [];
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            key: detectorKey,
            gestures: BuildGestureMap(
                () => new LongPressGestureRecognizer(),
                longPress =>
                {
                    longPress.OnLongPress = () => logs.Add("LP");
                    longPress.OnLongPressStart = _ => logs.Add("LPStart");
                    longPress.OnLongPressUp = () => logs.Add("LPUp");
                    longPress.OnLongPressEnd = _ => logs.Add("LPEnd");
                    longPress.OnLongPressMoveUpdate = _ => logs.Add("WRONG");
                }),
            child: new Container())));

        int detectorId = detectorKey.CurrentContext!.FindRenderObject()!.DebugSemantics!.Id;
        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.LongPress);
        Assert.Equal((string[])["LPStart", "LP", "LPEnd", "LPUp"], logs);

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "RawGestureDetector's default semantics delegate should map onHorizontalDragUpdate to non-null when "
        + "there is either matching recognizer with no callbacks")]
    public void NonNullWhenThereIsEitherMatchingRecognizerWithNoCallbacks()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            gestures: BuildGestureMap(() => new HorizontalDragGestureRecognizer(), null),
            child: new Container())));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.ScrollLeft | SemanticsActions.ScrollRight);

        tester.PumpWidget(new Center(child: new RawGestureDetector(
            gestures: BuildGestureMap(() => new PanGestureRecognizer(), null),
            child: new Container())));

        semantics.ExpectIncludesNodeWith(
            actions: SemanticsActions.ScrollLeft
                | SemanticsActions.ScrollRight
                | SemanticsActions.ScrollDown
                | SemanticsActions.ScrollUp);

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName =
        "RawGestureDetector's default semantics delegate should map onHorizontalDragUpdate to a callback "
        + "that correctly calls callbacks")]
    public void RawGestureDetectorsDefaultSemanticsDelegateShouldMapOnHorizontalDragUpdateToACal()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var detectorKey = new LabeledGlobalKey<State>(null);
        List<string> logs = [];
        Dictionary<Type, IGestureRecognizerFactory> gestures = BuildGestureMap(
            () => new HorizontalDragGestureRecognizer(),
            horizontal =>
            {
                horizontal.OnStart = _ => logs.Add("HStart");
                horizontal.OnDown = _ => logs.Add("HDown");
                horizontal.OnEnd = _ => logs.Add("HEnd");
                horizontal.OnUpdate = _ => logs.Add("HUpdate");
                horizontal.OnCancel = () => logs.Add("WRONG");
            });
        AddAll(gestures, BuildGestureMap(
            () => new PanGestureRecognizer(),
            pan =>
            {
                pan.OnStart = _ => logs.Add("PStart");
                pan.OnDown = _ => logs.Add("PDown");
                pan.OnEnd = _ => logs.Add("PEnd");
                pan.OnUpdate = _ => logs.Add("PUpdate");
                pan.OnCancel = () => logs.Add("WRONG");
            }));
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            key: detectorKey,
            gestures: gestures,
            child: new Container())));

        int detectorId = detectorKey.CurrentContext!.FindRenderObject()!.DebugSemantics!.Id;
        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.ScrollLeft);
        Assert.Equal((string[])["HDown", "HStart", "HUpdate", "HEnd", "PDown", "PStart", "PUpdate", "PEnd"], logs);
        logs.Clear();

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.ScrollLeft);
        Assert.Equal((string[])["HDown", "HStart", "HUpdate", "HEnd", "PDown", "PStart", "PUpdate", "PEnd"], logs);

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "RawGestureDetector's default semantics delegate should map onVerticalDragUpdate to non-null when "
        + "there is either matching recognizer with no callbacks")]
    public void RawGestureDetectorsDefaultSemanticsDelegateShouldMapOnVerticalDragUpdateToNonNul()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            gestures: BuildGestureMap(() => new VerticalDragGestureRecognizer(), null),
            child: new Container())));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.ScrollUp | SemanticsActions.ScrollDown);

        // Pan has bene tested in Horizontal
        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName =
        "RawGestureDetector's default semantics delegate should map onVerticalDragUpdate to a callback that "
        + "correctly calls callbacks")]
    public void RawGestureDetectorsDefaultSemanticsDelegateShouldMapOnVerticalDragUpdateToACallb()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var detectorKey = new LabeledGlobalKey<State>(null);
        List<string> logs = [];
        Dictionary<Type, IGestureRecognizerFactory> gestures = BuildGestureMap(
            () => new VerticalDragGestureRecognizer(),
            horizontal =>
            {
                horizontal.OnStart = _ => logs.Add("VStart");
                horizontal.OnDown = _ => logs.Add("VDown");
                horizontal.OnEnd = _ => logs.Add("VEnd");
                horizontal.OnUpdate = _ => logs.Add("VUpdate");
                horizontal.OnCancel = () => logs.Add("WRONG");
            });
        AddAll(gestures, BuildGestureMap(
            () => new PanGestureRecognizer(),
            pan =>
            {
                pan.OnStart = _ => logs.Add("PStart");
                pan.OnDown = _ => logs.Add("PDown");
                pan.OnEnd = _ => logs.Add("PEnd");
                pan.OnUpdate = _ => logs.Add("PUpdate");
                pan.OnCancel = () => logs.Add("WRONG");
            }));
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            key: detectorKey,
            gestures: gestures,
            child: new Container())));

        int detectorId = detectorKey.CurrentContext!.FindRenderObject()!.DebugSemantics!.Id;
        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.ScrollUp);
        Assert.Equal((string[])["VDown", "VStart", "VUpdate", "VEnd", "PDown", "PStart", "PUpdate", "PEnd"], logs);
        logs.Clear();

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(detectorId, SemanticsActions.ScrollDown);
        Assert.Equal((string[])["VDown", "VStart", "VUpdate", "VEnd", "PDown", "PStart", "PUpdate", "PEnd"], logs);

        semantics.Dispose();
    }

    [Fact(DisplayName =
        "RawGestureDetector's default semantics delegate should update semantics notations when receiving "
        + "new gestures")]
    public void ShouldUpdateSemanticsNotationsWhenReceivingNewGestures()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Center(child: new RawGestureDetector(
            gestures: BuildGestureMap(() => new LongPressGestureRecognizer(), null),
            child: new Container())));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.LongPress);

        tester.PumpWidget(new Center(child: new RawGestureDetector(
            gestures: BuildGestureMap(() => new TapGestureRecognizer(), null),
            child: new Container())));

        semantics.ExpectIncludesNodeWith(actions: SemanticsActions.Tap);

        semantics.Dispose();
    }

    private sealed class TestLayoutPerformer : SingleChildRenderObjectWidget
    {
        public Action PerformLayout { get; }

        public TestLayoutPerformer(Action performLayout)
        {
            PerformLayout = performLayout;
        }

        public override RenderTestLayoutPerformer CreateRenderObject(BuildContext context)
        {
            return new RenderTestLayoutPerformer(performLayout: PerformLayout);
        }
    }

    private sealed class RenderTestLayoutPerformer : RenderBox
    {
        private readonly Action _performLayout;

        public RenderTestLayoutPerformer(Action performLayout)
        {
            _performLayout = performLayout;
        }

        protected override Size ComputeDryLayout(BoxConstraints constraints)
        {
            return new Size(1.0, 1.0);
        }

        protected override void PerformLayout()
        {
            Size = new Size(1.0, 1.0);
            _performLayout();
        }
    }

    private static Dictionary<Type, IGestureRecognizerFactory> BuildGestureMap<T>(
        Func<T>? constructor,
        Action<T>? initializer)
        where T : GestureRecognizer
    {
        if (constructor == null)
        {
            return new Dictionary<Type, IGestureRecognizerFactory>();
        }
        return new Dictionary<Type, IGestureRecognizerFactory>
        {
            [typeof(T)] = new GestureRecognizerFactoryWithHandlers<T>(constructor, initializer ?? ((T o) => { })),
        };
    }

    // Dart's `Map.addAll`.
    private static void AddAll(
        Dictionary<Type, IGestureRecognizerFactory> gestures,
        Dictionary<Type, IGestureRecognizerFactory> other)
    {
        foreach ((Type type, IGestureRecognizerFactory factory) in other)
        {
            gestures[type] = factory;
        }
    }

    private sealed class TestSemanticsGestureDelegate : SemanticsGestureDelegate
    {
        public Action? OnTap { get; }

        public Action? OnLongPress { get; }

        public Action<DragUpdateDetails>? OnHorizontalDragUpdate { get; }

        public Action<DragUpdateDetails>? OnVerticalDragUpdate { get; }

        public TestSemanticsGestureDelegate(
            Action? onTap = null,
            Action? onLongPress = null,
            Action<DragUpdateDetails>? onHorizontalDragUpdate = null,
            Action<DragUpdateDetails>? onVerticalDragUpdate = null)
        {
            OnTap = onTap;
            OnLongPress = onLongPress;
            OnHorizontalDragUpdate = onHorizontalDragUpdate;
            OnVerticalDragUpdate = onVerticalDragUpdate;
        }

        public override void AssignSemantics(RenderSemanticsGestureHandler renderObject)
        {
            renderObject.OnTap = OnTap;
            renderObject.OnLongPress = OnLongPress;
            renderObject.OnHorizontalDragUpdate = OnHorizontalDragUpdate;
            renderObject.OnVerticalDragUpdate = OnVerticalDragUpdate;
        }
    }
}
