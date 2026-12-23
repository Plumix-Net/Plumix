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

// Dart parity source: flutter/packages/flutter/test/widgets/sliver_semantics_widget_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SliverSemanticsWidgetUpstreamDartParityTests : UpstreamDartTestBase
{
    private void SetUp()
    {
        SemanticsNode.DebugResetSemanticsIdCounter();
    }

    [Fact(DisplayName = "SliverSemantics Semantics shutdown and restart")]
    public void SliverSemanticsSemanticsShutdownAndRestart()
    {
        using FrameworkDartTester tester = CreateTester(semanticsEnabled: false);
        SetUp();
        SemanticsTester? semantics = new SemanticsTester(tester);

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    textDirection: TextDirection.Ltr,
                                    label: "test1"),
                            ]),
                    ]),
            ]);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    label: "test1",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);

        semantics.Dispose();
        semantics = null;
        tester.Pump();

        Assert.False(tester.Binding.HasScheduledFrame);
        semantics = new SemanticsTester(tester);
        Assert.True(tester.Binding.HasScheduledFrame);
        tester.Pump();

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics tag only applies to immediate child")]
    public void SliverSemanticsTagOnlyAppliesToImmediateChild()
    {
        using FrameworkDartTester tester = CreateTester(semanticsEnabled: false);
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverMainAxisGroup(
                    slivers:
                    [
                        new SliverToBoxAdapter(child: new Container(padding: EdgeInsets.Only(top: 20.0))),
                        new SliverToBoxAdapter(child: new Text("label")),
                    ]),
            ]));

        Assert.False(semantics.IncludesNodeWith(
            flags: SemanticsFlags.HasImplicitScrolling,
            tags: new HashSet<SemanticsTag>((SemanticsTag[])[RenderViewport.UseTwoPaneSemantics])));

        tester.Pump();
        // Semantics should stay the same after a frame update.
        Assert.False(semantics.IncludesNodeWith(
            flags: SemanticsFlags.HasImplicitScrolling,
            tags: new HashSet<SemanticsTag>((SemanticsTag[])[RenderViewport.UseTwoPaneSemantics])));

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics Detach and reattach assert")]
    public void SliverSemanticsDetachAndReattachAssert()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        var key = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    label: "test1",
                    sliver: new SliverSemantics(
                        key: key,
                        container: true,
                        label: "test2a",
                        sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0)))),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    label: "test1",
                                    children: [new TestSemantics(label: "test2a")]),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    label: "test1",
                    sliver: new SliverSemantics(
                        container: true,
                        label: "middle",
                        sliver: new SliverSemantics(
                            key: key,
                            container: true,
                            label: "test2b",
                            sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))))),
            ]));

        expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    label: "test1",
                                    children:
                                    [
                                        new TestSemantics(
                                            label: "middle",
                                            children: [new TestSemantics(label: "test2b")]),
                                    ]),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics Semantics and Directionality - RTL")]
    public void SliverSemanticsSemanticsAndDirectionalityRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: BoilerPlate(
                wrapWithDirectionality: false,
                slivers:
                [
                    new SliverSemantics(
                        label: "test1",
                        sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                ])));

        semantics.ExpectIncludesNodeWith(label: "test1", textDirection: TextDirection.Rtl);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics Semantics and Directionality - LTR")]
    public void SliverSemanticsSemanticsAndDirectionalityLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(label: "test1", sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        semantics.ExpectIncludesNodeWith(label: "test1", textDirection: TextDirection.Ltr);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics Semantics and Directionality - cannot override RTL with LTR")]
    public void SliverSemanticsSemanticsAndDirectionalityCannotOverrideRTLWithLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: BoilerPlate(
                wrapWithDirectionality: false,
                slivers:
                [
                    new SliverSemantics(
                        label: "test1",
                        textDirection: TextDirection.Ltr,
                        sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                ])));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    textDirection: TextDirection.Ltr,
                                    label: "test1"),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics Semantics and Directionality - cannot override LTR with RTL")]
    public void SliverSemanticsSemanticsAndDirectionalityCannotOverrideLTRWithRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    label: "test1",
                    textDirection: TextDirection.Rtl,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    textDirection: TextDirection.Rtl,
                                    label: "test1"),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics label and hint")]
    public void SliverSemanticsLabelAndHint()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    label: "label",
                    hint: "hint",
                    value: "value",
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    label: "label",
                                    hint: "hint",
                                    value: "value",
                                    textDirection: TextDirection.Ltr),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics hints can merge")]
    public void SliverSemanticsHintsCanMerge()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    sliver: new SliverMainAxisGroup(
                        slivers:
                        [
                            new SliverSemantics(
                                hint: "hint one",
                                sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                            new SliverSemantics(
                                hint: "hint two",
                                sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                        ])),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    textDirection: TextDirection.Ltr,
                                    hint: "hint one\n" + "hint two"),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics hints can merge with Semantics widget")]
    public void SliverSemanticsHintsCanMergeWithSemanticsWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    sliver: SliverList.FromChildren(
                        children:
                        [
                            new Semantics(hint: "hint one", child: new SizedBox(height: 10.0)),
                            new Semantics(hint: "hint two", child: new SizedBox(height: 10.0)),
                        ])),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    textDirection: TextDirection.Ltr,
                                    hint: "hint one\n" + "hint two"),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics values do not merge")]
    public void SliverSemanticsValuesDoNotMerge()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    sliver: new SliverMainAxisGroup(
                        slivers:
                        [
                            new SliverSemantics(
                                value: "value one",
                                sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                            new SliverSemantics(
                                value: "value two",
                                sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                        ])),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    children:
                                    [
                                        new TestSemantics(value: "value one", textDirection: TextDirection.Ltr),
                                        new TestSemantics(value: "value two", textDirection: TextDirection.Ltr),
                                    ]),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics values do not merge with Semantics widget")]
    public void SliverSemanticsValuesDoNotMergeWithSemanticsWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    sliver: SliverList.FromChildren(
                        children:
                        [
                            new Semantics(value: "value one", child: new SizedBox(height: 10.0)),
                            new Semantics(value: "value two", child: new SizedBox(height: 10.0)),
                        ])),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    children:
                                    [
                                        new TestSemantics(value: "value one", textDirection: TextDirection.Ltr),
                                        new TestSemantics(value: "value two", textDirection: TextDirection.Ltr),
                                    ]),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics value and hint can merge")]
    public void SliverSemanticsValueAndHintCanMerge()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    sliver: new SliverMainAxisGroup(
                        slivers:
                        [
                            new SliverSemantics(
                                hint: "hint",
                                sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                            new SliverSemantics(
                                value: "value",
                                sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                        ])),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    hint: "hint",
                                    value: "value"),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics value and hint can merge with Semantics widget")]
    public void SliverSemanticsValueAndHintCanMergeWithSemanticsWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    sliver: SliverList.FromChildren(
                        children:
                        [
                            new Semantics(hint: "hint", child: new SizedBox(height: 10.0)),
                            new Semantics(value: "value", child: new SizedBox(height: 10.0)),
                        ])),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    hint: "hint",
                                    value: "value"),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics tagForChildren works")]
    public void SliverSemanticsTagForChildrenWorks()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    sliver: new SliverMainAxisGroup(
                        slivers:
                        [
                            new SliverSemantics(
                                container: true,
                                sliver: new SliverToBoxAdapter(child: new Text("child 1"))),
                            new SliverSemantics(
                                container: true,
                                sliver: new SliverToBoxAdapter(child: new Text("child 2"))),
                        ])),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    children:
                                    [
                                        new TestSemantics(label: "child 1", textDirection: TextDirection.Ltr),
                                        new TestSemantics(label: "child 2", textDirection: TextDirection.Ltr),
                                    ]),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics tagForChildren works with Semantics widget")]
    public void SliverSemanticsTagForChildrenWorksWithSemanticsWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    sliver: SliverList.FromChildren(
                        children:
                        [
                            new Semantics(container: true, child: new Text("child 1")),
                            new Semantics(container: true, child: new Text("child 2")),
                        ])),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    children:
                                    [
                                        new TestSemantics(label: "child 1", textDirection: TextDirection.Ltr),
                                        new TestSemantics(label: "child 2", textDirection: TextDirection.Ltr),
                                    ]),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics supports all actions")]
    public void SliverSemanticsSupportsAllActions()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        List<SemanticsActions> performedActions = [];

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    onDismiss: () => performedActions.Add(SemanticsActions.Dismiss),
                    onTap: () => performedActions.Add(SemanticsActions.Tap),
                    onLongPress: () => performedActions.Add(SemanticsActions.LongPress),
                    onScrollLeft: () => performedActions.Add(SemanticsActions.ScrollLeft),
                    onScrollRight: () => performedActions.Add(SemanticsActions.ScrollRight),
                    onScrollUp: () => performedActions.Add(SemanticsActions.ScrollUp),
                    onScrollDown: () => performedActions.Add(SemanticsActions.ScrollDown),
                    onIncrease: () => performedActions.Add(SemanticsActions.Increase),
                    onDecrease: () => performedActions.Add(SemanticsActions.Decrease),
                    onCopy: () => performedActions.Add(SemanticsActions.Copy),
                    onCut: () => performedActions.Add(SemanticsActions.Cut),
                    onPaste: () => performedActions.Add(SemanticsActions.Paste),
                    onMoveCursorForwardByCharacter: _ => performedActions.Add(
                        SemanticsActions.MoveCursorForwardByCharacter),
                    onMoveCursorBackwardByCharacter: _ => performedActions.Add(
                        SemanticsActions.MoveCursorBackwardByCharacter),
                    onSetSelection: _ => performedActions.Add(SemanticsActions.SetSelection),
                    onSetText: _ => performedActions.Add(SemanticsActions.SetText),
                    onDidGainAccessibilityFocus: () => performedActions.Add(SemanticsActions.DidGainAccessibilityFocus),
                    onDidLoseAccessibilityFocus: () => performedActions.Add(SemanticsActions.DidLoseAccessibilityFocus),
                    onFocus: () => performedActions.Add(SemanticsActions.Focus),
                    onExpand: () => performedActions.Add(SemanticsActions.Expand),
                    onCollapse: () => performedActions.Add(SemanticsActions.Collapse),
                    sliver: new SliverList(@delegate: new SliverChildBuilderDelegate(
                        (context, index) => new Padding(
                            insets: EdgeInsets.All(8.0),
                            child: new Text($"Lorem Ipsum {index}")),
                        childCount: 1))),
            ]));

        HashSet<SemanticsActions> allActions = SemanticsActionValues.ToHashSet();
        allActions.Remove(SemanticsActions.MoveCursorForwardByWord);
        allActions.Remove(SemanticsActions.MoveCursorBackwardByWord);
        allActions.Remove(SemanticsActions.CustomAction);
        allActions.Remove(SemanticsActions.ShowOnScreen);
        allActions.Remove(SemanticsActions.ScrollToOffset);
        // scrollToOffset is not user-exposed.
        const int expectedId = 2;
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    id: expectedId,
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    actions: SemanticsActions.Tap
                                        | SemanticsActions.LongPress
                                        | SemanticsActions.ScrollLeft
                                        | SemanticsActions.ScrollRight
                                        | SemanticsActions.ScrollUp
                                        | SemanticsActions.ScrollDown
                                        | SemanticsActions.Increase
                                        | SemanticsActions.Decrease
                                        | SemanticsActions.MoveCursorForwardByCharacter
                                        | SemanticsActions.MoveCursorBackwardByCharacter
                                        | SemanticsActions.SetSelection
                                        | SemanticsActions.Copy
                                        | SemanticsActions.Cut
                                        | SemanticsActions.Paste
                                        | SemanticsActions.DidGainAccessibilityFocus
                                        | SemanticsActions.DidLoseAccessibilityFocus
                                        | SemanticsActions.Dismiss
                                        | SemanticsActions.SetText
                                        | SemanticsActions.Focus
                                        | SemanticsActions.Expand
                                        | SemanticsActions.Collapse,
                                    label: "Lorem Ipsum 0",
                                    textDirection: TextDirection.Ltr),
                            ]),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);

        // Do the actions work?
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        int expectedLength = 1;
        foreach (var action in allActions)
        {
            switch (action)
            {
                case SemanticsActions.MoveCursorBackwardByCharacter:
                case SemanticsActions.MoveCursorForwardByCharacter:
                {
                    semanticsOwner.PerformAction(expectedId, action, true);
                    break;
                }
                case SemanticsActions.SetSelection:
                {
                    semanticsOwner.PerformAction(
                        expectedId,
                        action,
                        new Dictionary<object, object>
                        {
                            ["base"] = 4,
                            ["extent"] = 5,
                        });
                    break;
                }
                case SemanticsActions.SetText:
                {
                    semanticsOwner.PerformAction(expectedId, action, "text");
                    break;
                }
                case SemanticsActions.Copy:
                case SemanticsActions.CustomAction:
                case SemanticsActions.Cut:
                case SemanticsActions.Decrease:
                case SemanticsActions.DidGainAccessibilityFocus:
                case SemanticsActions.DidLoseAccessibilityFocus:
                case SemanticsActions.Dismiss:
                case SemanticsActions.Increase:
                case SemanticsActions.LongPress:
                case SemanticsActions.MoveCursorBackwardByWord:
                case SemanticsActions.MoveCursorForwardByWord:
                case SemanticsActions.Paste:
                case SemanticsActions.ScrollDown:
                case SemanticsActions.ScrollLeft:
                case SemanticsActions.ScrollRight:
                case SemanticsActions.ScrollUp:
                case SemanticsActions.ScrollToOffset:
                case SemanticsActions.ShowOnScreen:
                case SemanticsActions.Tap:
                case SemanticsActions.Focus:
                case SemanticsActions.Expand:
                case SemanticsActions.Collapse:
                {
                    semanticsOwner.PerformAction(expectedId, action);
                    break;
                }
            }
            Assert.Equal(expectedLength, performedActions.Count);
            Assert.Equal(action, performedActions[^1]);
            expectedLength += 1;
        }

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics supports all flags")]
    public void SliverSemanticsSupportsAllFlags()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        // Checked state and toggled state are mutually exclusive.
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    key: new ValueKey<string>("a"),
                    container: true,
                    explicitChildNodes: true,
                    enabled: true,
                    hidden: true,
                    @checked: true,
                    selected: true,
                    button: true,
                    slider: true,
                    keyboardKey: true,
                    link: true,
                    textField: true,
                    readOnly: true,
                    focused: true,
                    focusable: true,
                    inMutuallyExclusiveGroup: true,
                    header: true,
                    obscured: true,
                    multiline: true,
                    scopesRoute: true,
                    namesRoute: true,
                    image: true,
                    liveRegion: true,
                    expanded: true,
                    isRequired: true,
                    sliver: new SliverList(@delegate: new SliverChildBuilderDelegate(
                        (context, index) => new Padding(
                            insets: EdgeInsets.All(8.0),
                            child: new Text($"Lorem Ipsum {index}")),
                        childCount: 1))),
            ]));
        List<SemanticsFlags> flags = SemanticsFlagValues.ToList();
        flags.Remove(SemanticsFlags.HasToggledState);
        flags.Remove(SemanticsFlags.IsToggled);
        flags.Remove(SemanticsFlags.HasImplicitScrolling);
        flags.Remove(SemanticsFlags.IsCheckStateMixed);

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    flags: flags.Aggregate((a, b) => a | b),
                                    children:
                                    [
                                        new TestSemantics(label: "Lorem Ipsum 0", textDirection: TextDirection.Ltr),
                                    ]),
                            ]),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    key: new ValueKey<string>("b"),
                    container: true,
                    scopesRoute: false,
                    sliver: new SliverList(@delegate: new SliverChildBuilderDelegate(
                        (context, index) => new Padding(
                            insets: EdgeInsets.All(8.0),
                            child: new Text($"Lorem Ipsum {index}")),
                        childCount: 1))),
            ]));
        expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    flags: SemanticsFlags.None,
                                    label: "Lorem Ipsum 0",
                                    textDirection: TextDirection.Ltr),
                            ]),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    key: new ValueKey<string>("c"),
                    toggled: true,
                    sliver: new SliverList(@delegate: new SliverChildBuilderDelegate(
                        (context, index) => new Padding(
                            insets: EdgeInsets.All(8.0),
                            child: new Text($"Lorem Ipsum {index}")),
                        childCount: 1))),
            ]));

        expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    flags: SemanticsFlags.HasToggledState | SemanticsFlags.IsToggled,
                                    label: "Lorem Ipsum 0",
                                    textDirection: TextDirection.Ltr),
                            ]),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    key: new ValueKey<string>("a"),
                    container: true,
                    explicitChildNodes: true,
                    enabled: true,
                    hidden: true,
                    @checked: false,
                    mixed: true,
                    selected: true,
                    button: true,
                    slider: true,
                    keyboardKey: true,
                    link: true,
                    textField: true,
                    readOnly: true,
                    focused: true,
                    focusable: true,
                    inMutuallyExclusiveGroup: true,
                    header: true,
                    obscured: true,
                    multiline: true,
                    scopesRoute: true,
                    namesRoute: true,
                    image: true,
                    liveRegion: true,
                    expanded: true,
                    isRequired: true,
                    sliver: new SliverList(@delegate: new SliverChildBuilderDelegate(
                        (context, index) => new Padding(
                            insets: EdgeInsets.All(8.0),
                            child: new Text($"Lorem Ipsum {index}")),
                        childCount: 1))),
            ]));
        flags.Remove(SemanticsFlags.IsChecked);
        flags.Add(SemanticsFlags.IsCheckStateMixed);
        semantics.Dispose();
        expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    flags: flags.Aggregate((a, b) => a | b),
                                    children:
                                    [
                                        new TestSemantics(label: "Lorem Ipsum 0", textDirection: TextDirection.Ltr),
                                    ]),
                            ]),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
    }

    [Fact(DisplayName = "SliverSemantics supports tooltip")]
    public void SliverSemanticsSupportsTooltip()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(tags: [new SemanticsTag("RenderViewport.twoPane")], tooltip: "test1"),
                            ]),
                    ]),
            ]);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    tooltip: "test1",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics actions can be replaced without triggering semantics update")]
    public void SliverSemanticsActionsCanBeReplacedWithoutTriggeringSemanticsUpdate()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        int semanticsUpdateCount = 0;
        tester.Binding.PipelineOwner.SemanticsOwner!.AddListener(() => semanticsUpdateCount += 1);

        List<string> performedActions = [];

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    onTap: () => performedActions.Add("first"),
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        const int expectedId = 2;
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    id: 1,
                    children:
                    [
                        new TestSemantics(
                            id: 3,
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    id: expectedId,
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    actions: SemanticsActions.Tap),
                            ]),
                    ]),
            ]);

        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;

        semantics.ExpectHasSemantics(expectedSemantics, ignoreRect: true, ignoreTransform: true);
        semanticsOwner.PerformAction(expectedId, SemanticsActions.Tap);
        Assert.Equal(1, semanticsUpdateCount);
        Assert.Equal((string[])["first"], performedActions);

        semanticsUpdateCount = 0;
        performedActions.Clear();

        // Updating existing handler should not trigger semantics update.
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    onTap: () => performedActions.Add("second"),
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        semantics.ExpectHasSemantics(expectedSemantics, ignoreRect: true, ignoreTransform: true);
        semanticsOwner.PerformAction(expectedId, SemanticsActions.Tap);
        Assert.Equal(0, semanticsUpdateCount);
        Assert.Equal((string[])["second"], performedActions);

        semanticsUpdateCount = 0;
        performedActions.Clear();

        // Adding a handler works.
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    onTap: () => performedActions.Add("second"),
                    onLongPress: () => performedActions.Add("longPress"),
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        var expectedSemanticsWithLongPress = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    id: 1,
                    children:
                    [
                        new TestSemantics(
                            id: 3,
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    id: expectedId,
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    actions: SemanticsActions.Tap | SemanticsActions.LongPress),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemanticsWithLongPress, ignoreRect: true, ignoreTransform: true);
        semanticsOwner.PerformAction(expectedId, SemanticsActions.LongPress);
        Assert.Equal(1, semanticsUpdateCount);
        Assert.Equal((string[])["longPress"], performedActions);

        semanticsUpdateCount = 0;
        performedActions.Clear();

        // Removing a handler works.
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    onTap: () => performedActions.Add("second"),
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        semantics.ExpectHasSemantics(expectedSemantics, ignoreRect: true, ignoreTransform: true);
        Assert.Equal(1, semanticsUpdateCount);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics supports CustomSemanticsActions")]
    public void SliverSemanticsSupportsCustomSemanticsActions()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        SemanticsHandle semantics = tester.EnsureSemantics();

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    customSemanticsActions: new Dictionary<CustomSemanticsAction, Action>
                    {
                        [new CustomSemanticsAction(label: "foo")] = () => { },
                        [new CustomSemanticsAction(label: "bar")] = () => { },
                    },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByType<SliverSemantics>()),
            SemanticsMatchers.MatchesSemantics(
                customActions: [new CustomSemanticsAction(label: "bar"), new CustomSemanticsAction(label: "foo")]));
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics increased/decreased values are annotated")]
    public void SliverSemanticsIncreasedDecreasedValuesAreAnnotated()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    value: "10s",
                    increasedValue: "11s",
                    decreasedValue: "9s",
                    onIncrease: () => { },
                    onDecrease: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    actions: SemanticsActions.Increase | SemanticsActions.Decrease,
                                    textDirection: TextDirection.Ltr,
                                    value: "10s",
                                    increasedValue: "11s",
                                    decreasedValue: "9s"),
                            ]),
                    ]),
            ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics slivers built in a widget tree are sorted properly")]
    public void SliverSemanticsSliversBuiltInAWidgetTreeAreSortedProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        int semanticsUpdateCount = 0;
        tester.Binding.PipelineOwner.SemanticsOwner!.AddListener(() => semanticsUpdateCount += 1);
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    sortKey: new CustomSortKey(0.0),
                    explicitChildNodes: true,
                    sliver: new SliverMainAxisGroup(
                        slivers:
                        [
                            new SliverSemantics(
                                sortKey: new CustomSortKey(3.0),
                                sliver: new SliverToBoxAdapter(child: new Text("Label 1"))),
                            new SliverSemantics(
                                sortKey: new CustomSortKey(2.0),
                                sliver: new SliverToBoxAdapter(child: new Text("Label 2"))),
                            new SliverSemantics(
                                sortKey: new CustomSortKey(1.0),
                                explicitChildNodes: true,
                                sliver: new SliverCrossAxisGroup(
                                    slivers:
                                    [
                                        new SliverSemantics(
                                            sortKey: new OrdinalSortKey(3.0),
                                            sliver: new SliverToBoxAdapter(child: new Text("Label 3"))),
                                        new SliverSemantics(
                                            sortKey: new OrdinalSortKey(2.0),
                                            sliver: new SliverToBoxAdapter(child: new Text("Label 4"))),
                                        new SliverSemantics(
                                            sortKey: new OrdinalSortKey(1.0),
                                            sliver: new SliverToBoxAdapter(child: new Text("Label 5"))),
                                    ])),
                        ])),
            ]));
        Assert.Equal(1, semanticsUpdateCount);
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    id: 1,
                    children:
                    [
                        new TestSemantics(
                            id: 9,
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(
                                    id: 2,
                                    tags: [new SemanticsTag("RenderViewport.twoPane")],
                                    children:
                                    [
                                        new TestSemantics(
                                            id: 5,
                                            children:
                                            [
                                                new TestSemantics(
                                                    id: 8,
                                                    label: "Label 5",
                                                    textDirection: TextDirection.Ltr),
                                                new TestSemantics(
                                                    id: 7,
                                                    label: "Label 4",
                                                    textDirection: TextDirection.Ltr),
                                                new TestSemantics(
                                                    id: 6,
                                                    label: "Label 3",
                                                    textDirection: TextDirection.Ltr),
                                            ]),
                                        new TestSemantics(id: 4, label: "Label 2", textDirection: TextDirection.Ltr),
                                        new TestSemantics(id: 3, label: "Label 1", textDirection: TextDirection.Ltr),
                                    ]),
                            ]),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreRect: true, ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics Semantics widgets built with explicit sort orders are sorted properly")]
    public void SliverSemanticsSemanticsWidgetsBuiltWithExplicitSortOrdersAreSortedProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        int semanticsUpdateCount = 0;
        tester.Binding.PipelineOwner.SemanticsOwner!.AddListener(() => semanticsUpdateCount += 1);
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverCrossAxisGroup(
                    slivers:
                    [
                        new SliverSemantics(
                            sortKey: new CustomSortKey(3.0),
                            sliver: new SliverToBoxAdapter(child: new Text("Label 1"))),
                        new SliverSemantics(
                            sortKey: new CustomSortKey(1.0),
                            sliver: new SliverToBoxAdapter(child: new Text("Label 2"))),
                        new SliverSemantics(
                            sortKey: new CustomSortKey(2.0),
                            sliver: new SliverToBoxAdapter(child: new Text("Label 3"))),
                    ]),
            ]));
        Assert.Equal(1, semanticsUpdateCount);
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    id: 1,
                    children:
                    [
                        new TestSemantics(
                            id: 5,
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(id: 3, label: "Label 2", textDirection: TextDirection.Ltr),
                                new TestSemantics(id: 4, label: "Label 3", textDirection: TextDirection.Ltr),
                                new TestSemantics(id: 2, label: "Label 1", textDirection: TextDirection.Ltr),
                            ]),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics slivers without sort orders are sorted properly")]
    public void SliverSemanticsSliversWithoutSortOrdersAreSortedProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        int semanticsUpdateCount = 0;
        tester.Binding.PipelineOwner.SemanticsOwner!.AddListener(() => semanticsUpdateCount += 1);
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverMainAxisGroup(
                    slivers:
                    [
                        new SliverToBoxAdapter(child: new Text("Label 1")),
                        new SliverToBoxAdapter(child: new Text("Label 2")),
                        new SliverCrossAxisGroup(
                            slivers:
                            [
                                new SliverToBoxAdapter(child: new Text("Label 3")),
                                new SliverToBoxAdapter(child: new Text("Label 4")),
                                new SliverToBoxAdapter(child: new Text("Label 5")),
                            ]),
                    ]),
            ]));
        Assert.Equal(1, semanticsUpdateCount);
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(label: "Label 1", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Label 2", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Label 3", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Label 4", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Label 5", textDirection: TextDirection.Ltr),
                            ]),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics Can change handlers")]
    public void SliverSemanticsCanChangeHandlers()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onTap: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", hasTapAction: true, textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onDismiss: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasDismissAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onLongPress: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasLongPressAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onScrollLeft: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasScrollLeftAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onScrollRight: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasScrollRightAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onScrollUp: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasScrollUpAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onScrollDown: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasScrollDownAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onIncrease: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasIncreaseAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onDecrease: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasDecreaseAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onCopy: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", hasCopyAction: true, textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onCut: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", hasCutAction: true, textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onPaste: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", hasPasteAction: true, textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onSetSelection: _ => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasSetSelectionAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onDidGainAccessibilityFocus: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasDidGainAccessibilityFocusAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    onDidLoseAccessibilityFocus: () => { },
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(
                label: "foo",
                hasDidLoseAccessibilityFocusAction: true,
                textDirection: TextDirection.Ltr));

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    container: true,
                    label: "foo",
                    textDirection: TextDirection.Ltr,
                    sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
            ]));

        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.BySemanticsLabel("foo")),
            SemanticsMatchers.MatchesSemantics(label: "foo", textDirection: TextDirection.Ltr));
    }

    [Fact(DisplayName = "SliverSemantics blocking user interaction works on explicit child node")]
    public void SliverSemanticsBlockingUserInteractionWorksOnExplicitChildNode()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    blockUserActions: true,
                    explicitChildNodes: true,
                    sliver: new SliverMainAxisGroup(
                        slivers:
                        [
                            new SliverSemantics(
                                key: key1,
                                label: "label1",
                                onTap: () => { },
                                sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                            new SliverSemantics(
                                key: key2,
                                label: "label2",
                                onTap: () => { },
                                sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                        ])),
            ]));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key1)),
            SemanticsMatchers.MatchesSemantics(label: "label1"));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key2)),
            SemanticsMatchers.MatchesSemantics(label: "label2"));
    }

    [Fact(DisplayName = "SliverSemantics blocking user interaction works on explicit child node with Semantics widget")]
    public void SliverSemanticsBlockingUserInteractionWorksOnExplicitChildNodeWithSemanticsWidge()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    blockUserActions: true,
                    explicitChildNodes: true,
                    sliver: SliverList.FromChildren(
                        children:
                        [
                            new Semantics(
                                key: key1,
                                label: "label1",
                                onTap: () => { },
                                child: new SizedBox(height: 10.0)),
                            new Semantics(
                                key: key2,
                                label: "label2",
                                onTap: () => { },
                                child: new SizedBox(height: 10.0)),
                        ])),
            ]));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key1)),
            SemanticsMatchers.MatchesSemantics(label: "label1"));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key2)),
            SemanticsMatchers.MatchesSemantics(label: "label2"));
    }

    [Fact(DisplayName = "SliverSemantics blocking user interaction on a merged child")]
    public void SliverSemanticsBlockingUserInteractionOnAMergedChild()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var key = new UniqueKey();
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    key: key,
                    container: true,
                    sliver: new SliverMainAxisGroup(
                        slivers:
                        [
                            new SliverSemantics(
                                blockUserActions: true,
                                label: "label1",
                                onTap: () => { },
                                sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                            new SliverSemantics(
                                label: "label2",
                                onLongPress: () => { },
                                sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                        ])),
            ]));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key)),
            SemanticsMatchers.MatchesSemantics(label: "label1\n" + "label2", hasLongPressAction: true));
    }

    [Fact(DisplayName = "SliverSemantics blocking user interaction on a merged child with Semantics widget")]
    public void SliverSemanticsBlockingUserInteractionOnAMergedChildWithSemanticsWidget()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var key = new UniqueKey();
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    key: key,
                    container: true,
                    sliver: SliverList.FromChildren(
                        children:
                        [
                            new Semantics(
                                blockUserActions: true,
                                label: "label1",
                                onTap: () => { },
                                child: new SizedBox(height: 10.0)),
                            new Semantics(label: "label2", onLongPress: () => { }, child: new SizedBox(height: 10.0)),
                        ])),
            ]));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key)),
            SemanticsMatchers.MatchesSemantics(label: "label1\n" + "label2", hasLongPressAction: true));
    }

    [Fact(DisplayName = "SliverSemantics does not merge conflicting actions even if one of them is blocked")]
    public void SliverSemanticsDoesNotMergeConflictingActionsEvenIfOneOfThemIsBlocked()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var key = new UniqueKey();
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    key: key,
                    container: true,
                    sliver: new SliverMainAxisGroup(
                        slivers:
                        [
                            new SliverSemantics(
                                blockUserActions: true,
                                label: "label1",
                                onTap: () => { },
                                sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                            new SliverSemantics(
                                label: "label2",
                                onTap: () => { },
                                sliver: new SliverToBoxAdapter(child: new SizedBox(height: 10.0))),
                        ])),
            ]));
        SemanticsNode node = tester.GetSemantics(Find.ByKey(key));
        SemanticsMatchers.ExpectSemantics(
            node,
            SemanticsMatchers.MatchesSemantics(
                children:
                [
                    SemanticsMatchers.ContainsSemantics(label: "label1"),
                    SemanticsMatchers.ContainsSemantics(label: "label2"),
                ]));
    }

    [Fact(DisplayName =
        "SliverSemantics does not merge conflicting actions even if one of them is blocked with Semantics widget")]
    public void SliverSemanticsDoesNotMergeConflictingActionsEvenIfOneOfThemIsBlockedWithSemanti()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var key = new UniqueKey();
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverSemantics(
                    key: key,
                    container: true,
                    sliver: new SliverToBoxAdapter(child: new Column(
                        children:
                        [
                            new Semantics(
                                blockUserActions: true,
                                label: "label1",
                                onTap: () => { },
                                child: new SizedBox(width: 10.0, height: 10.0)),
                            new Semantics(
                                label: "label2",
                                onTap: () => { },
                                child: new SizedBox(width: 10.0, height: 10.0)),
                        ]))),
            ]));
        SemanticsNode node = tester.GetSemantics(Find.ByKey(key));
        SemanticsMatchers.ExpectSemantics(
            node,
            SemanticsMatchers.MatchesSemantics(
                children:
                [
                    SemanticsMatchers.ContainsSemantics(label: "label1"),
                    SemanticsMatchers.ContainsSemantics(label: "label2"),
                ]));
    }

    [Fact(DisplayName = "SliverSemantics RenderSliverSemanticsAnnotations provides validation result")]
    public void SliverSemanticsRenderSliverSemanticsAnnotationsProvidesValidationResult()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        SemanticsConfiguration PumpValidationResult(SemanticsValidationResult result)
        {
            var key = new ValueKey<string>($"validation-{result}");
            tester.PumpWidget(BoilerPlate(
                slivers:
                [
                    new SliverSemantics(
                        key: key,
                        validationResult: result,
                        sliver: new SliverToBoxAdapter(child: new Text(
                            $"Validation result {result}",
                            textDirection: TextDirection.Ltr))),
                ]));
            RenderSliverSemanticsAnnotations @object = tester.RenderObject<RenderSliverSemanticsAnnotations>(Find.ByKey(
                key));
            var config = new SemanticsConfiguration();
            @object.InvokeDescribeSemanticsConfiguration(config);
            return config;
        }

        SemanticsConfiguration noneResult = PumpValidationResult(SemanticsValidationResult.None);
        Assert.Equal(SemanticsValidationResult.None, noneResult.ValidationResult);

        SemanticsConfiguration validResult = PumpValidationResult(SemanticsValidationResult.Valid);
        Assert.Equal(SemanticsValidationResult.Valid, validResult.ValidationResult);

        SemanticsConfiguration invalidResult = PumpValidationResult(SemanticsValidationResult.Invalid);
        Assert.Equal(SemanticsValidationResult.Invalid, invalidResult.ValidationResult);

        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics validation result precedence")]
    public void SliverSemanticsValidationResultPrecedence()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        void ExpectValidationResult(
            SemanticsValidationResult outer,
            SemanticsValidationResult inner,
            SemanticsValidationResult expected)
        {
            var key = new ValueKey<string>("validated-widget");
            tester.PumpWidget(BoilerPlate(
                slivers:
                [
                    new SliverSemantics(
                        validationResult: outer,
                        sliver: new SliverSemantics(
                            validationResult: inner,
                            sliver: new SliverToBoxAdapter(child: new Text(
                                $"Outer = {outer}; inner = {inner}",
                                key: key,
                                textDirection: TextDirection.Ltr)))),
                ]));
            SemanticsNode result = tester.GetSemantics(Find.ByKey(key));
            SemanticsMatchers.ExpectSemantics(
                result,
                SemanticsMatchers.ContainsSemantics(
                    label: $"Outer = {outer}; inner = {inner}",
                    validationResult: expected));
        }

        // Outer is none.
        ExpectValidationResult(
            outer: SemanticsValidationResult.None,
            inner: SemanticsValidationResult.None,
            expected: SemanticsValidationResult.None);
        ExpectValidationResult(
            outer: SemanticsValidationResult.None,
            inner: SemanticsValidationResult.Valid,
            expected: SemanticsValidationResult.Valid);
        ExpectValidationResult(
            outer: SemanticsValidationResult.None,
            inner: SemanticsValidationResult.Invalid,
            expected: SemanticsValidationResult.Invalid);

        // Outer is valid.
        ExpectValidationResult(
            outer: SemanticsValidationResult.Valid,
            inner: SemanticsValidationResult.None,
            expected: SemanticsValidationResult.Valid);
        ExpectValidationResult(
            outer: SemanticsValidationResult.Valid,
            inner: SemanticsValidationResult.Valid,
            expected: SemanticsValidationResult.Valid);
        ExpectValidationResult(
            outer: SemanticsValidationResult.Valid,
            inner: SemanticsValidationResult.Invalid,
            expected: SemanticsValidationResult.Invalid);

        // Outer is invalid.
        ExpectValidationResult(
            outer: SemanticsValidationResult.Invalid,
            inner: SemanticsValidationResult.None,
            expected: SemanticsValidationResult.Invalid);
        ExpectValidationResult(
            outer: SemanticsValidationResult.Invalid,
            inner: SemanticsValidationResult.Valid,
            expected: SemanticsValidationResult.Invalid);
        ExpectValidationResult(
            outer: SemanticsValidationResult.Invalid,
            inner: SemanticsValidationResult.Invalid,
            expected: SemanticsValidationResult.Invalid);

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName = "SliverSemantics supports heading levels")]
    public void SliverSemanticsSupportsHeadingLevels()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        // Default: not a heading.
        Assert.Null(
            new SliverSemantics(sliver: new SliverToBoxAdapter(child: new Text("dummy text"))).Properties.HeadingLevel);

        // Headings level 1-6.
        for (int level = 1; level <= 6; level++)
        {
            var semantics = new SliverSemantics(
                headingLevel: level,
                sliver: new SliverToBoxAdapter(child: new Text("dummy text")));
            Assert.Equal(level, semantics.Properties.HeadingLevel);
        }

        // Invalid heading levels.
        foreach (int badLevel in (int[])[-1, 0, 7, 8, 9])
        {
            Assert.ThrowsAny<AssertionError>(() => new SliverSemantics(
                headingLevel: badLevel,
                sliver: new SliverToBoxAdapter(child: new Text("dummy text"))));
        }
    }

    [DebugOnlyFact(DisplayName = "SliverSemantics applies heading semantics to semantics tree")]
    public void SliverSemanticsAppliesHeadingSemanticsToSemanticsTree()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverMainAxisGroup(
                    slivers:
                    [
                        .. Enumerable.Range(1, 6 + 1 - 1).Select(level => new SliverSemantics(
                            key: new ValueKey<string>($"heading-{level}"),
                            headingLevel: level,
                            sliver: new SliverToBoxAdapter(child: new Text($"Heading level {level}")))),
                        new SliverToBoxAdapter(child: new Text("This is not a heading")),
                    ]),
            ]));

        for (int level = 1; level <= 6; level++)
        {
            var key = new ValueKey<string>($"heading-{level}");
            SemanticsNode node = tester.GetSemantics(Find.ByKey(key));
            Assert.Contains($"headingLevel: {level}", $"{node}");
        }

        SemanticsNode notHeading = tester.GetSemantics(Find.Text("This is not a heading"));
        Assert.DoesNotContain("headingLevel", notHeading.ToString());

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName = "SliverSemantics sliver with zero transform gets dropped")]
    public void SliverSemanticsSliverWithZeroTransformGetsDropped()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        // Regression test for https://github.com/flutter/flutter/issues/110671.
        // Construct a widget tree that will end up with a fitted box that applies
        // a zero transform because it does not actually draw its children.
        // Assert that this subtree gets dropped (the root node has no children).
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverMainAxisGroup(
                    slivers:
                    [
                        new SliverToBoxAdapter(child: new SizedBox(
                            height: 0.0,
                            width: 500.0,
                            child: new FittedBox(child: new SizedBox(
                                height: 55.0,
                                width: 266.0,
                                child: new SingleChildScrollView(child: new Column()))))),
                    ]),
            ]));

        var expectedSemantics = TestSemantics.Root(
            children: [new TestSemantics(flags: SemanticsFlags.HasImplicitScrolling)]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);

        SemanticsNode node = tester.RenderView.DebugSemantics!;

        Assert.Null(node.Transform);
        // Make sure the zero transform didn't end up on the root somehow.
        Assert.Equal(1, node.Children.Count);
        semantics.Dispose();
    }

    [Fact(DisplayName = "SliverSemantics slivers that are transformed are sorted properly")]
    public void SliverSemanticsSliversThatAreTransformedAreSortedProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        var semantics = new SemanticsTester(tester);
        int semanticsUpdateCount = 0;
        tester.Binding.PipelineOwner.SemanticsOwner!.AddListener(() => semanticsUpdateCount += 1);
        tester.PumpWidget(BoilerPlate(
            slivers:
            [
                new SliverMainAxisGroup(
                    slivers:
                    [
                        new SliverToBoxAdapter(child: new Text("Label 1")),
                        new SliverToBoxAdapter(child: new Text("Label 2")),
                        new SliverToBoxAdapter(child: Transform.Rotate(
                            angle: Math.PI / 2.0,
                            child: new Row(children: [new Text("Label 3"), new Text("Label 4"), new Text("Label 5")]))),
                    ]),
            ]));
        Assert.Equal(1, semanticsUpdateCount);
        // Label 3 is off-screen so it gets dropped.
        var expectedSemantics = TestSemantics.Root(
            children:
            [
                new TestSemantics(
                    children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.HasImplicitScrolling,
                            children:
                            [
                                new TestSemantics(label: "Label 1", textDirection: TextDirection.Ltr),
                                new TestSemantics(label: "Label 2", textDirection: TextDirection.Ltr),
                                new TestSemantics(
                                    flags: SemanticsFlags.IsHidden,
                                    label: "Label 4",
                                    textDirection: TextDirection.Ltr),
                                new TestSemantics(
                                    flags: SemanticsFlags.IsHidden,
                                    label: "Label 5",
                                    textDirection: TextDirection.Ltr),
                            ]),
                    ]),
            ]);
        semantics.ExpectHasSemantics(expectedSemantics, ignoreId: true, ignoreRect: true, ignoreTransform: true);

        semantics.Dispose();
    }

    private sealed record CustomSortKey : OrdinalSortKey
    {
        public CustomSortKey(double order, string? name = null) : base(order: order, name: name)
        {
        }
    }

    private static Widget BoilerPlate(List<Widget> slivers, bool wrapWithDirectionality = true)
    {
        Widget child = new MediaQuery(data: new MediaQueryData(), child: new CustomScrollView(slivers: slivers));
        if (wrapWithDirectionality)
        {
            child = new Directionality(textDirection: TextDirection.Ltr, child: child);
        }
        return child;
    }
}
