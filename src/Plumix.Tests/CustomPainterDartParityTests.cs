using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/custom_painter_test.dart
// (and custom_paint_test.dart for the layout, hint and save-count cases).

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CustomPainterDartParityTests
{
    private static readonly Rect SmallRect = Rect.FromLTRB(1.0, 1.0, 2.0, 2.0);

    public CustomPainterDartParityTests()
    {
        SemanticsNode.DebugResetSemanticsIdCounter();
    }

    [Fact]
    public void BuildsNoSemanticsByDefault()
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new CustomPaint(painter: new PainterWithoutSemantics()));
        semantics.ExpectHasSemantics(Root([]), ignoreRect: true);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ProvidesSemantics(bool foreground)
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        var painter = new PainterWithSemantics(Labelled("label"));
        tester.PumpWidget(new CustomPaint(foreground ? null : painter, foreground ? painter : null));
        semantics.ExpectHasSemantics(
            Root(
            [
                new TestSemantics(
                    id: 1,
                    rect: TestSemantics.FullScreen,
                    children: [new TestSemantics(id: 2, label: "label", rect: SmallRect)]),
            ]),
            ignoreTransform: true,
            ignoreRect: false);
    }

    [Fact]
    public void CombinesBackgroundChildAndForegroundSemantics()
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new CustomPaint(
            painter: new PainterWithSemantics(Labelled("background")),
            foregroundPainter: new PainterWithSemantics(Labelled("foreground")),
            child: new Semantics(
                container: true,
                child: new Text("Hello", textDirection: TextDirection.Ltr))));
        semantics.ExpectHasSemantics(
            Root(
            [
                new TestSemantics(
                    id: 1,
                    rect: TestSemantics.FullScreen,
                    children:
                    [
                        new TestSemantics(id: 3, label: "background", rect: SmallRect),
                        new TestSemantics(id: 2, label: "Hello", rect: TestSemantics.FullScreen),
                        new TestSemantics(id: 4, label: "foreground", rect: SmallRect),
                    ]),
            ]),
            ignoreTransform: true);
    }

    [Fact]
    public void AppliesSemanticsProperties()
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        SemanticsProperties Properties(bool on, string suffix, Action? action) => new(
            @checked: on,
            selected: on,
            button: on,
            label: $"label-{suffix}",
            value: $"value-{suffix}",
            increasedValue: $"increase-{suffix}",
            decreasedValue: $"decrease-{suffix}",
            hint: $"hint-{suffix}",
            textDirection: on ? TextDirection.Ltr : TextDirection.Rtl,
            onScrollDown: action,
            onLongPress: action,
            onDecrease: action,
            onIncrease: action,
            onScrollLeft: action,
            onScrollRight: action,
            onScrollUp: action,
            onTap: action);
        void Expect(bool on, string suffix, Rect rect, SemanticsFlags flags, SemanticsActions actions) =>
            semantics.ExpectHasSemantics(
                Root(
                [
                    new TestSemantics(
                        id: 1,
                        rect: TestSemantics.FullScreen,
                        children:
                        [
                            new TestSemantics(
                                id: 2,
                                flags: flags,
                                actions: actions,
                                label: $"label-{suffix}",
                                value: $"value-{suffix}",
                                increasedValue: $"increase-{suffix}",
                                decreasedValue: $"decrease-{suffix}",
                                hint: $"hint-{suffix}",
                                textDirection: on ? TextDirection.Ltr : TextDirection.Rtl,
                                rect: rect),
                        ]),
                ]),
                ignoreTransform: true);

        Rect before = Rect.FromLTRB(1.0, 2.0, 3.0, 4.0);
        tester.PumpWidget(new CustomPaint(painter: new PainterWithSemantics(
            new CustomPainterSemantics(before, Properties(false, "before", null), new ValueKey<int>(1)))));
        SemanticsFlags states = SemanticsFlags.HasCheckedState | SemanticsFlags.HasSelectedState;
        Expect(false, "before", before, states, SemanticsActions.None);

        Rect after = Rect.FromLTRB(5.0, 6.0, 7.0, 8.0);
        tester.PumpWidget(new CustomPaint(painter: new PainterWithSemantics(
            new CustomPainterSemantics(after, Properties(true, "after", () => { }), new ValueKey<int>(1)))));
        Expect(
            true,
            "after",
            after,
            states | SemanticsFlags.IsChecked | SemanticsFlags.IsSelected | SemanticsFlags.IsButton,
            (SemanticsActions)255);
    }

    [Fact]
    public void SupportsAllActions()
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        var performed = new List<SemanticsActions>();
        Action Add(SemanticsActions action) => () => performed.Add(action);
        MoveCursorHandler Move(SemanticsActions action) => _ => performed.Add(action);
        tester.PumpWidget(new CustomPaint(painter: new PainterWithSemantics(new CustomPainterSemantics(
            Rect.FromLTRB(1.0, 2.0, 3.0, 4.0),
            new SemanticsProperties(
                onDismiss: Add(SemanticsActions.Dismiss),
                onTap: Add(SemanticsActions.Tap),
                onLongPress: Add(SemanticsActions.LongPress),
                onScrollLeft: Add(SemanticsActions.ScrollLeft),
                onScrollRight: Add(SemanticsActions.ScrollRight),
                onScrollUp: Add(SemanticsActions.ScrollUp),
                onScrollDown: Add(SemanticsActions.ScrollDown),
                onIncrease: Add(SemanticsActions.Increase),
                onDecrease: Add(SemanticsActions.Decrease),
                onCopy: Add(SemanticsActions.Copy),
                onCut: Add(SemanticsActions.Cut),
                onPaste: Add(SemanticsActions.Paste),
                onMoveCursorForwardByCharacter: Move(SemanticsActions.MoveCursorForwardByCharacter),
                onMoveCursorBackwardByCharacter: Move(SemanticsActions.MoveCursorBackwardByCharacter),
                onMoveCursorForwardByWord: Move(SemanticsActions.MoveCursorForwardByWord),
                onMoveCursorBackwardByWord: Move(SemanticsActions.MoveCursorBackwardByWord),
                onSetSelection: _ => performed.Add(SemanticsActions.SetSelection),
                onSetText: _ => performed.Add(SemanticsActions.SetText),
                onDidGainAccessibilityFocus: Add(SemanticsActions.DidGainAccessibilityFocus),
                onDidLoseAccessibilityFocus: Add(SemanticsActions.DidLoseAccessibilityFocus),
                onFocus: Add(SemanticsActions.Focus),
                onExpand: Add(SemanticsActions.Expand),
                onCollapse: Add(SemanticsActions.Collapse)),
            new ValueKey<int>(1)))));

        // customAction, showOnScreen and scrollToOffset are not user-exposed.
        List<SemanticsActions> all = Enum.GetValues<SemanticsActions>()
            .Where(action => action is not (SemanticsActions.None or SemanticsActions.CustomAction
                or SemanticsActions.ShowOnScreen or SemanticsActions.ScrollToOffset))
            .ToList();
        semantics.ExpectHasSemantics(
            Root(
            [
                new TestSemantics(
                    id: 1,
                    children: [new TestSemantics(id: 2, actions: all.Aggregate((a, b) => a | b))]),
            ]),
            ignoreRect: true,
            ignoreTransform: true);

        foreach (SemanticsActions action in all)
        {
            object? argument = action switch
            {
                SemanticsActions.MoveCursorForwardByCharacter or SemanticsActions.MoveCursorBackwardByCharacter
                    or SemanticsActions.MoveCursorForwardByWord or SemanticsActions.MoveCursorBackwardByWord => true,
                SemanticsActions.SetSelection => new Dictionary<string, int> { ["base"] = 4, ["extent"] = 5 },
                SemanticsActions.SetText => "text",
                _ => null,
            };
            semantics.Owner.PerformAction(2, action, argument);
        }

        Assert.Equal(all, performed);
    }

    [Fact]
    public void SupportsRoleValidationAndTheOtherProperties()
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        var tag = new SemanticsTag("tag");
        tester.PumpWidget(new CustomPaint(painter: new PainterWithSemantics(new CustomPainterSemantics(
            SmallRect,
            new SemanticsProperties(
                label: "label",
                link: true,
                linkUrl: new Uri("http://google.com"),
                headingLevel: 1,
                maxValueLength: 3,
                currentValueLength: 1,
                identifier: "id",
                tooltip: "tooltip",
                textDirection: TextDirection.Rtl,
                role: SemanticsRole.AlertDialog,
                controlsNodes: new HashSet<string> { "abc" },
                inputType: SemanticsInputType.Phone,
                validationResult: SemanticsValidationResult.Invalid),
            tags: [tag]))));
        semantics.ExpectHasSemantics(
            Root(
            [
                new TestSemantics(
                    id: 1,
                    children:
                    [
                        new TestSemantics(
                            id: 2,
                            label: "label",
                            linkUrl: new Uri("http://google.com"),
                            headingLevel: 1,
                            maxValueLength: 3,
                            currentValueLength: 1,
                            tooltip: "tooltip",
                            textDirection: TextDirection.Rtl,
                            role: SemanticsRole.AlertDialog,
                            inputType: SemanticsInputType.Phone,
                            validationResult: SemanticsValidationResult.Invalid,
                            flags: SemanticsFlags.IsLink),
                    ]),
            ]),
            ignoreRect: true,
            ignoreTransform: true);
        SemanticsNode node = semantics.Owner.GetSemanticsNode(2)!;
        Assert.True(node.IsTagged(tag));
        Assert.Equal("id", node.GetSemanticsData().Identifier);
    }

    [Fact]
    public void CanToggleSemanticsOnOffOnWithoutCrash()
    {
        using var tester = new FrameworkDartTester(semanticsEnabled: false);
        tester.PumpWidget(new CustomPaint(painter: new PainterWithSemantics(Labelled("label"))));
        for (int i = 0; i < 2; i++)
        {
            using (new SemanticsTester(tester))
            {
                tester.PumpAndSettle();
                Assert.NotNull(tester.SemanticsRootNode);
            }

            tester.PumpAndSettle();
            Assert.Null(tester.SemanticsRootNode);
        }
    }

    [DebugOnlyFact]
    public void ComplainsAboutDuplicateKeys()
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new CustomPaint(painter: new SemanticsDiffPainter("a-k", "a-k")));
        Assert.IsType<FlutterError>(tester.TakeException());
    }

    [Theory]
    [InlineData("", "a")]
    [InlineData("a", "")]
    [InlineData("a", "a b")]
    [InlineData("b", "a b")]
    [InlineData("a-k c-k", "a-k b-k c-k")]
    [InlineData("a-k b-k c-k", "a-k c-k")]
    [InlineData("a-k b-k", "b-k a-k")]
    [InlineData("a-k b c", "b c a-k")]
    public void DiffsTheListAndKeepsTheIdsOfKeyedNodes(string from, string to)
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);

        Dictionary<Key, int> Update(string labels)
        {
            string[] data = labels.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            tester.PumpWidget(new CustomPaint(painter: new SemanticsDiffPainter(data)));
            tester.PumpAndSettle();
            semantics.ExpectHasSemantics(
                Root(
                [
                    new TestSemantics(
                        rect: TestSemantics.FullScreen,
                        children: [.. data.Select(label => new TestSemantics(label: label, rect: SmallRect))]),
                ]),
                ignoreId: true,
                ignoreTransform: true);
            return semantics.RootNode.Children[0].Children
                .Where(node => node.Key is not null)
                .ToDictionary(node => node.Key!, node => node.Id);
        }

        Dictionary<Key, int> before = Update(from);
        Dictionary<Key, int> after = Update(to);
        Assert.All(after.Where(pair => before.ContainsKey(pair.Key)), pair =>
            Assert.Equal(before[pair.Key], pair.Value));
    }

    [Fact]
    public void RebuildsSemanticsUponResize()
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        var painter = new PainterWithSemantics(Labelled("background"));
        var paint = new CustomPaint(painter: painter);
        tester.PumpWidget(new SizedBox(width: 20.0, height: 20.0, child: paint));
        Assert.Equal((0, 1), (painter.ShouldRebuildCalls, painter.BuildCalls));
        tester.PumpWidget(new SizedBox(width: 20.0, height: 20.0, child: paint));
        Assert.Equal((0, 1), (painter.ShouldRebuildCalls, painter.BuildCalls));
        tester.PumpWidget(new SizedBox(width: 40.0, height: 40.0, child: paint));
        Assert.Equal((0, 2), (painter.ShouldRebuildCalls, painter.BuildCalls));
    }

    [Fact]
    public void DoesNotRebuildWhenShouldRebuildSemanticsIsFalse()
    {
        using var tester = new FrameworkDartTester();
        using var semantics = new SemanticsTester(tester);
        CustomPainterSemantics shared = Labelled("background");
        var first = new PainterWithSemantics(shared);
        tester.PumpWidget(new CustomPaint(painter: first));
        Assert.Equal(1, first.BuildCalls);
        var second = new PainterWithSemantics(shared);
        tester.PumpWidget(new CustomPaint(painter: second));
        Assert.Equal((1, 0), (second.ShouldRebuildCalls, second.BuildCalls));
        Assert.Equal(1, first.BuildCalls);

        var third = new PainterWithSemantics(Labelled("other"));
        tester.PumpWidget(new CustomPaint(painter: third));
        Assert.Equal((1, 1), (third.ShouldRebuildCalls, third.BuildCalls));
    }

    [Fact]
    public void IntrinsicsUseThePreferredSizeAndTreatInfinityAsZero()
    {
        var finite = new RenderCustomPaint(preferredSize: new Size(30, 40));
        Assert.Equal(30.0, finite.GetMinIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(30.0, finite.GetMaxIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(40.0, finite.GetMinIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(40.0, finite.GetMaxIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(
            new Size(30, 40),
            finite.GetDryLayout(BoxConstraints.Loose(new Size(100, 100))));

        var infinite = new RenderCustomPaint(
            preferredSize: new Size(double.PositiveInfinity, double.PositiveInfinity));
        Assert.Equal(0.0, infinite.GetMinIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(0.0, infinite.GetMaxIntrinsicHeight(double.PositiveInfinity));
    }

    [DebugOnlyTheory]
    [InlineData(true, "canvas.save() or canvas.saveLayer() at least 1 more time than")]
    [InlineData(false, "canvas.restore() 1 more time than")]
    public void ReportsUnbalancedSaves(bool save, string message)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new CustomPaint(painter: new UnbalancedPainter(save)));
        Assert.Contains(message, Assert.IsType<FlutterError>(tester.TakeException()).ToString().ReplaceLineEndings(" "));
    }

    // The view of this tester has a device pixel ratio of 1, so the root keeps the logical size.
    private static TestSemantics Root(IReadOnlyList<TestSemantics> children) =>
        new(id: 0, rect: TestSemantics.FullScreen, children: children);

    private static CustomPainterSemantics Labelled(string label) =>
        new(SmallRect, new SemanticsProperties(label: label, textDirection: TextDirection.Rtl));

    private sealed class PainterWithSemantics(CustomPainterSemantics semantics) : CustomPainter
    {
        private CustomPainterSemantics Data => semantics;

        public int BuildCalls { get; private set; }

        public int ShouldRebuildCalls { get; private set; }

        public override SemanticsBuilderCallback SemanticsBuilder => _ =>
        {
            BuildCalls += 1;
            return [semantics];
        };

        public override void Paint(PaintingContext context, Size size)
        {
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;

        public override bool ShouldRebuildSemantics(CustomPainter oldDelegate)
        {
            ShouldRebuildCalls += 1;
            return !ReferenceEquals(((PainterWithSemantics)oldDelegate).Data, semantics);
        }
    }

    private sealed class PainterWithoutSemantics : CustomPainter
    {
        public override void Paint(PaintingContext context, Size size)
        {
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }

    private sealed class SemanticsDiffPainter(params string[] data) : CustomPainter
    {
        public override SemanticsBuilderCallback SemanticsBuilder => _ =>
        [
            .. data.Select(label => new CustomPainterSemantics(
                SmallRect,
                new SemanticsProperties(label: label, textDirection: TextDirection.Rtl),
                key: label.EndsWith("-k", StringComparison.Ordinal) ? new ValueKey<string>(label) : null)),
        ];

        public override void Paint(PaintingContext context, Size size)
        {
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }

    private sealed class UnbalancedPainter(bool save) : CustomPainter
    {
        public override void Paint(PaintingContext context, Size size)
        {
            if (save)
            {
                context.Canvas.Save();
            }
            else
            {
                context.Canvas.Restore();
            }
        }

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }
}
