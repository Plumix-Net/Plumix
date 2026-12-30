using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/segmented_button_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class SegmentedButtonUpstreamDartParityTests : UpstreamDartTestBase
{
    private static RenderObject GetOverlayColor(FrameworkDartTester tester)
    {
        return tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
    }

    private static Widget Boilerplate(Widget child)
    {
        return new Directionality(textDirection: TextDirection.Ltr, child: new Center(child: child));
    }

    [Fact(DisplayName = "SegmentedButton supports exclusive choice by default")]
    public void SegmentedButtonSupportsExclusiveChoiceByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        int callbackCount = 0;
        int selectedSegment = 2;

        Widget FrameWithSelection(int selected)
        {
            return new Material.Material(child: Boilerplate(child: new SegmentedButton<int>(
                segments: [
                    new ButtonSegment<int>(value: 1, label: new Text("1")),
                    new ButtonSegment<int>(value: 2, label: new Text("2")),
                    new ButtonSegment<int>(value: 3, label: new Text("3"))
                ],
                selected: new HashSet<int> { selected },
                onSelectionChanged: selected =>
                {
                    Assert.True(selected.Count == 1);
                    selectedSegment = selected.First();
                    callbackCount += 1;
                })));
        }

        tester.PumpWidget(FrameWithSelection(selectedSegment));
        Assert.Equal(2, selectedSegment);
        Assert.Equal(0, callbackCount);

        // Tap on segment 1.
        tester.Tap(Find.Text("1"));
        tester.PumpAndSettle();
        Assert.Equal(1, callbackCount);
        Assert.Equal(1, selectedSegment);

        // Update the selection in the widget
        tester.PumpWidget(FrameWithSelection(1));

        // Tap on segment 1 again should do nothing.
        tester.Tap(Find.Text("1"));
        tester.PumpAndSettle();
        Assert.Equal(1, callbackCount);
        Assert.Equal(1, selectedSegment);

        // Tap on segment 3.
        tester.Tap(Find.Text("3"));
        tester.PumpAndSettle();
        Assert.Equal(2, callbackCount);
        Assert.Equal(3, selectedSegment);
    }

    [Fact(DisplayName = "SegmentedButton supports multiple selected segments")]
    public void SegmentedButtonSupportsMultipleSelectedSegments()
    {
        using FrameworkDartTester tester = CreateTester();
        int callbackCount = 0;
        var selection = new HashSet<int> { 1 };

        Widget FrameWithSelection(HashSet<int> selected)
        {
            return new Material.Material(child: Boilerplate(child: new SegmentedButton<int>(
                multiSelectionEnabled: true,
                segments: [
                    new ButtonSegment<int>(value: 1, label: new Text("1")),
                    new ButtonSegment<int>(value: 2, label: new Text("2")),
                    new ButtonSegment<int>(value: 3, label: new Text("3"))
                ],
                selected: selected,
                onSelectionChanged: selected =>
                {
                    selection = [.. selected];
                    callbackCount += 1;
                })));
        }

        tester.PumpWidget(FrameWithSelection(selection));
        Assert.Equal(new HashSet<int> { 1 }, selection);
        Assert.Equal(0, callbackCount);

        // Tap on segment 2.
        tester.Tap(Find.Text("2"));
        tester.PumpAndSettle();
        Assert.Equal(1, callbackCount);
        Assert.Equal(new HashSet<int> { 1, 2 }, selection);

        // Update the selection in the widget
        tester.PumpWidget(FrameWithSelection(new HashSet<int> { 1, 2 }));
        tester.PumpAndSettle();

        // Tap on segment 1 again should remove it from selection.
        tester.Tap(Find.Text("1"));
        tester.PumpAndSettle();
        Assert.Equal(2, callbackCount);
        Assert.Equal(new HashSet<int> { 2 }, selection);

        // Update the selection in the widget
        tester.PumpWidget(FrameWithSelection(new HashSet<int> { 2 }));
        tester.PumpAndSettle();

        // Tap on segment 3.
        tester.Tap(Find.Text("3"));
        tester.PumpAndSettle();
        Assert.Equal(3, callbackCount);
        Assert.Equal(new HashSet<int> { 2, 3 }, selection);
    }

    [Fact(DisplayName = "SegmentedButton allows for empty selection")]
    public void SegmentedButtonAllowsForEmptySelection()
    {
        using FrameworkDartTester tester = CreateTester();
        int callbackCount = 0;
        int? selectedSegment = 1;

        Widget FrameWithSelection(int? selected)
        {
            return new Material.Material(child: Boilerplate(child: new SegmentedButton<int>(
                emptySelectionAllowed: true,
                segments: [
                    new ButtonSegment<int>(value: 1, label: new Text("1")),
                    new ButtonSegment<int>(value: 2, label: new Text("2")),
                    new ButtonSegment<int>(value: 3, label: new Text("3"))
                ],
                selected: selected is { } value ? new HashSet<int> { value } : [],
                onSelectionChanged: selected =>
                {
                    selectedSegment = selected.Count == 0 ? null : selected.First();
                    callbackCount += 1;
                })));
        }

        tester.PumpWidget(FrameWithSelection(selectedSegment));
        Assert.Equal(1, selectedSegment);
        Assert.Equal(0, callbackCount);

        // Tap on segment 1 should deselect it and make the selection empty.
        tester.Tap(Find.Text("1"));
        tester.PumpAndSettle();
        Assert.Equal(1, callbackCount);
        Assert.Null(selectedSegment);

        // Update the selection in the widget
        tester.PumpWidget(FrameWithSelection(null));

        // Tap on segment 2 should select it.
        tester.Tap(Find.Text("2"));
        tester.PumpAndSettle();
        Assert.Equal(2, callbackCount);
        Assert.Equal(2, selectedSegment);

        // Update the selection in the widget
        tester.PumpWidget(FrameWithSelection(2));

        // Tap on segment 3.
        tester.Tap(Find.Text("3"));
        tester.PumpAndSettle();
        Assert.Equal(3, callbackCount);
        Assert.Equal(3, selectedSegment);
    }

    [Fact(DisplayName = "SegmentedButton shows selected checkboxes in place of icon if it has a label as well")]
    public void SegmentedButtonShowsSelectedCheckboxesInPlaceOfIconIfItHasALabelAsWell()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget FrameWithSelection(int selected)
        {
            return new Material.Material(child: Boilerplate(child: new SegmentedButton<int>(
                segments: [
                    new ButtonSegment<int>(value: 1, icon: new Icon(Icons.Add), label: new Text("1")),
                    new ButtonSegment<int>(value: 2, icon: new Icon(Icons.AddAPhoto), label: new Text("2")),
                    new ButtonSegment<int>(value: 3, icon: new Icon(Icons.AddAlarm), label: new Text("3"))
                ],
                selected: new HashSet<int> { selected },
                onSelectionChanged: _ => { })));
        }

        Finder TextHasIcon(string text, IconData icon)
        {
            return Find.Descendant(of: Find.WidgetWithText<Row>(text), matching: Find.ByIcon(icon));
        }

        tester.PumpWidget(FrameWithSelection(1));
        Finds.OneWidget(TextHasIcon("1", Icons.Check));
        Finds.Nothing(Find.ByIcon(Icons.Add));
        Finds.OneWidget(TextHasIcon("2", Icons.AddAPhoto));
        Finds.OneWidget(TextHasIcon("3", Icons.AddAlarm));

        tester.PumpWidget(FrameWithSelection(2));
        Finds.OneWidget(TextHasIcon("1", Icons.Add));
        Finds.OneWidget(TextHasIcon("2", Icons.Check));
        Finds.Nothing(Find.ByIcon(Icons.AddAPhoto));
        Finds.OneWidget(TextHasIcon("3", Icons.AddAlarm));

        tester.PumpWidget(FrameWithSelection(3));
        Finds.OneWidget(TextHasIcon("1", Icons.Add));
        Finds.OneWidget(TextHasIcon("2", Icons.AddAPhoto));
        Finds.OneWidget(TextHasIcon("3", Icons.Check));
        Finds.Nothing(Find.ByIcon(Icons.AddAlarm));
    }

    [Fact(DisplayName = "SegmentedButton shows selected checkboxes next to icon if there is no label")]
    public void SegmentedButtonShowsSelectedCheckboxesNextToIconIfThereIsNoLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget FrameWithSelection(int selected)
        {
            return new Material.Material(child: Boilerplate(child: new SegmentedButton<int>(
                segments: [
                    new ButtonSegment<int>(value: 1, icon: new Icon(Icons.Add)),
                    new ButtonSegment<int>(value: 2, icon: new Icon(Icons.AddAPhoto)),
                    new ButtonSegment<int>(value: 3, icon: new Icon(Icons.AddAlarm))
                ],
                selected: new HashSet<int> { selected },
                onSelectionChanged: _ => { })));
        }

        Finder RowWithIcons(IconData icon1, IconData icon2)
        {
            return Find.Descendant(of: Find.WidgetWithIcon<Row>(icon1), matching: Find.ByIcon(icon2));
        }

        tester.PumpWidget(FrameWithSelection(1));
        Finds.OneWidget(RowWithIcons(Icons.Add, Icons.Check));
        Finds.Nothing(RowWithIcons(Icons.AddAPhoto, Icons.Check));
        Finds.Nothing(RowWithIcons(Icons.AddAlarm, Icons.Check));

        tester.PumpWidget(FrameWithSelection(2));
        Finds.Nothing(RowWithIcons(Icons.Add, Icons.Check));
        Finds.OneWidget(RowWithIcons(Icons.AddAPhoto, Icons.Check));
        Finds.Nothing(RowWithIcons(Icons.AddAlarm, Icons.Check));

        tester.PumpWidget(FrameWithSelection(3));
        Finds.Nothing(RowWithIcons(Icons.Add, Icons.Check));
        Finds.Nothing(RowWithIcons(Icons.AddAPhoto, Icons.Check));
        Finds.OneWidget(RowWithIcons(Icons.AddAlarm, Icons.Check));
    }

    [Fact(DisplayName = "Multi-select SegmentedButtons have correct semantics")]
    public void MultiSelectSegmentedButtonsHaveCorrectSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new SegmentedButton<int>(
            segments: [
                new ButtonSegment<int>(value: 1, label: new Text("1")),
                new ButtonSegment<int>(value: 2, label: new Text("2")),
                new ButtonSegment<int>(value: 3, label: new Text("3"), enabled: false)
            ],
            selected: new HashSet<int> { 1, 3 },
            onSelectionChanged: _ => { },
            multiSelectionEnabled: true))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    flags: SemanticsFlags.IsButton
                    | SemanticsFlags.IsEnabled
                    | SemanticsFlags.HasEnabledState
                    | SemanticsFlags.HasSelectedState
                    | SemanticsFlags.IsSelected
                    | SemanticsFlags.IsFocusable,
                    label: "1",
                    actions: SemanticsActions.Tap | SemanticsActions.Focus),
                new TestSemantics(
                    flags: SemanticsFlags.IsButton
                    | SemanticsFlags.IsEnabled
                    | SemanticsFlags.HasEnabledState
                    | SemanticsFlags.HasSelectedState
                    | SemanticsFlags.IsFocusable,
                    label: "2",
                    actions: SemanticsActions.Tap | SemanticsActions.Focus),
                new TestSemantics(
                    flags: SemanticsFlags.IsButton
                    | SemanticsFlags.HasEnabledState
                    | SemanticsFlags.IsSelected
                    | SemanticsFlags.HasSelectedState,
                    label: "3")
            ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    // Regression test for https://github.com/flutter/flutter/issues/146987
    [Fact(DisplayName = "SegmentedButton announce state on all platforms")]
    public void SegmentedButtonAnnounceStateOnAllPlatforms()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Material.Material(child: Boilerplate(child: new SegmentedButton<int>(
            segments: [
                new ButtonSegment<int>(value: 1, label: new Text("1")),
                new ButtonSegment<int>(value: 2, label: new Text("2"))
            ],
            selected: new HashSet<int> { 2 },
            onSelectionChanged: _ => { }))));

        // Verify that the selected segments/buttons use 'selected' semantic property.
        // This ensures iOS VoiceOver announces 'selected' state.
        IEnumerable<SemanticsNode> allNodes = semantics.NodesWith();

        // Verify that the selected state flags are existing.
        IEnumerable<SemanticsNode> selectedNodes = allNodes.Where(node => node.GetSemanticsData().Flags.HasFlag(
            SemanticsFlags.HasSelectedState)
            && node.GetSemanticsData().Flags.HasFlag(SemanticsFlags.IsSelected));

        Assert.True(selectedNodes.Any());

        IEnumerable<SemanticsNode> unselectedNodes = allNodes.Where(node => node.GetSemanticsData().Flags.HasFlag(
            SemanticsFlags.HasSelectedState)
            && !node.GetSemanticsData().Flags.HasFlag(SemanticsFlags.IsSelected));

        Assert.True(unselectedNodes.Any());

        // Verify that there is one selected segment and one unselected segment.
        Assert.Equal(1, selectedNodes.Count());
        Assert.Equal(1, unselectedNodes.Count());

        // Ensure that the 'checked' flags are NOT used to prevent duplication issue
        // on Android.
        // On Android, TalkBack reader announces both 'checked' and 'selected' states.
        // This verifies `checked` state is not read with Android TalkBack.
        foreach (var node in allNodes)
        {
            Assert.False(node.GetSemanticsData().Flags.HasFlag(SemanticsFlags.HasCheckedState));
            Assert.False(node.GetSemanticsData().Flags.HasFlag(SemanticsFlags.IsChecked));
        }

        semantics.Dispose();
    }

    [Fact(DisplayName = "SegmentedButton has no tooltips by default")]
    public void SegmentedButtonHasNoTooltipsByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new SegmentedButton<int>(
                segments: [
                    new ButtonSegment<int>(value: 1, label: new Text("1")),
                    new ButtonSegment<int>(value: 2, label: new Text("2")),
                    new ButtonSegment<int>(value: 3, label: new Text("3"), enabled: false)
                ],
                selected: new HashSet<int> { 2 },
                onSelectionChanged: _ => { })))));

        Finds.Nothing(Find.ByType<Tooltip>());
    }

    [Fact(DisplayName = "SegmentedButton has correct tooltips")]
    public void SegmentedButtonHasCorrectTooltips()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new SegmentedButton<int>(
                segments: [
                    new ButtonSegment<int>(value: 1, label: new Text("1")),
                    new ButtonSegment<int>(value: 2, label: new Text("2"), tooltip: "t2"),
                    new ButtonSegment<int>(value: 3, label: new Text("3"), tooltip: "t3", enabled: false)
                ],
                selected: new HashSet<int> { 2 },
                onSelectionChanged: _ => { })))));

        Finds.NWidgets(Find.ByType<Tooltip>(), 2);
        Finds.OneWidget(Find.ByTooltip("t2"));
        Finds.OneWidget(Find.ByTooltip("t3"));
    }

    [Fact(DisplayName = "Disabled SegmentedButton has correct states when rebuilding")]
    public void DisabledSegmentedButtonHasCorrectStatesWhenRebuilding()
    {
        using FrameworkDartTester tester = CreateTester();
        tester
            .PumpWidget(
                new MaterialApp(home: new Scaffold(body: new Center(child: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Column(children: [
                new SegmentedButton<int>(
                    segments: [new ButtonSegment<int>(value: 0, label: new Text("foo"))],
                    selected: new HashSet<int> { 0 }),
                new ElevatedButton(onPressed: () => setState(() => { }), child: new Text("Trigger rebuild"))
            ]);
        })))));
        var states = new HashSet<WidgetState> { WidgetState.Selected, WidgetState.Disabled };
        // Check the initial states.
        SegmentedButtonState<int> state = tester.State<SegmentedButtonState<int>>(Find.ByType<SegmentedButton<int>>());
        Assert.Equal(states, state.StatesControllers.Values.First().Value);
        // Trigger a rebuild.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        // Check the states after the rebuild.
        state = tester.State<SegmentedButtonState<int>>(Find.ByType<SegmentedButton<int>>());
        Assert.Equal(states, state.StatesControllers.Values.First().Value);
    }

    [Fact(DisplayName =
        "Min button hit target height is 48.0 and min (painted) button height is 40 by default with standard "
        + "density and MaterialTapTargetSize.padded")]
    public void MinButtonHitTargetHeightIs480AndMinPaintedButtonHeightIs40ByDefaultWithStandardDensityAndM()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new Column(children: [
                new SegmentedButton<int>(
                    segments: [
                        new ButtonSegment<int>(
                            value: 0,
                            label: new Text("Day"),
                            icon: new Icon(Icons.CalendarViewDay)),
                        new ButtonSegment<int>(
                            value: 1,
                            label: new Text("Week"),
                            icon: new Icon(Icons.CalendarViewWeek)),
                        new ButtonSegment<int>(
                            value: 2,
                            label: new Text("Month"),
                            icon: new Icon(Icons.CalendarViewMonth)),
                        new ButtonSegment<int>(value: 3, label: new Text("Year"), icon: new Icon(Icons.CalendarToday))
                    ],
                    selected: new HashSet<int> { 0 },
                    onSelectionChanged: _ => { })
            ])))));

        Assert.Equal(VisualDensity.Standard, theme.VisualDensity);
        Assert.Equal(MaterialTapTargetSize.Padded, theme.MaterialTapTargetSize);

        Finder button = Find.ByType<SegmentedButton<int>>();
        Assert.Equal(48.0, tester.GetSize(button).Height);
        PaintAssert.Paints(
            Find.ByType<SegmentedButton<int>>(),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Stroke,
                    strokeWidth: 1.0,
                    rrect: RRect.FromLTRBR(0.5, 4.5, 497.5, 43.5, Radius.Circular(19.5))));
    }

    [Fact(DisplayName = "SegmentedButton expands to fill the available width when expandedInsets is not null")]
    public void SegmentedButtonExpandsToFillTheAvailableWidthWhenExpandedInsetsIsNotNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new SegmentedButton<int>(
            segments: [
                new ButtonSegment<int>(value: 1, label: new Text("Segment 1")),
                new ButtonSegment<int>(value: 2, label: new Text("Segment 2"))
            ],
            selected: new HashSet<int> { 1 },
            expandedInsets: EdgeInsets.Zero)))));

        // Get the width of the SegmentedButton.
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<SegmentedButton<int>>());
        double segmentedButtonWidth = box.Size.Width;

        // Get the width of the parent widget.
        double screenWidth = tester.GetSize(Find.ByType<Scaffold>()).Width;

        // The width of the SegmentedButton must be equal to the width of the parent widget.
        Assert.Equal(screenWidth, segmentedButtonWidth);
    }

    [Fact(DisplayName = "SegmentedButton does not expand when expandedInsets is null")]
    public void SegmentedButtonDoesNotExpandWhenExpandedInsetsIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new SegmentedButton<int>(
            segments: [
                new ButtonSegment<int>(value: 1, label: new Text("Segment 1")),
                new ButtonSegment<int>(value: 2, label: new Text("Segment 2"))
            ],
            selected: new HashSet<int> { 1 })))));

        // Get the width of the SegmentedButton.
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<SegmentedButton<int>>());
        double segmentedButtonWidth = box.Size.Width;

        // Get the width of the parent widget.
        double screenWidth = tester.GetSize(Find.ByType<Scaffold>()).Width;

        // The width of the SegmentedButton must be less than the width of the parent widget.
        Assert.True(segmentedButtonWidth < screenWidth);
    }

    [Fact(DisplayName = "SegmentedButton.styleFrom with transparent overlayColor")]
    public void SegmentedButtonStyleFromWithTransparentOverlayColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color overlayColor = MaterialColors.Transparent;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new SegmentedButton<int>(
            style: IconButton.StyleFrom(overlayColor: overlayColor),
            segments: [new ButtonSegment<int>(value: 0, label: new Text("Option"))],
            onSelectionChanged: _ => { },
            selected: new HashSet<int> { 0 })))));

        // Hovered,
        Offset center = tester.GetCenter(Find.Text("Option"));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: overlayColor)
                .Rect(color: overlayColor));
        // Remove pressed and hovered states,
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor));
    }

    [Fact(DisplayName = "SegmentedButton vertical aligned children")]
    public void SegmentedButtonVerticalAlignedChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new SegmentedButton<int>(
            segments: [
                new ButtonSegment<int>(value: 0, label: new Text("Option 0")),
                new ButtonSegment<int>(value: 1, label: new Text("Option 1")),
                new ButtonSegment<int>(value: 2, label: new Text("Option 2")),
                new ButtonSegment<int>(value: 3, label: new Text("Option 3"))
            ],
            onSelectionChanged: _ => { },
            selected: new HashSet<int> { -1 },
            direction: Axis.Vertical)))));

        Rect? previewsChildRect = null;
        for (int i = 0; i <= 3; i++)
        {
            Rect currentChildRect = tester.GetRect(Find.WidgetWithText<TextButton>($"Option {i}"));
            if (previewsChildRect is { } previous)
            {
                Assert.Equal(previous.Left, currentChildRect.Left);
                Assert.Equal(previous.Right, currentChildRect.Right);
                Assert.Equal(previous.Top + previous.Height, currentChildRect.Top);
            }
            previewsChildRect = currentChildRect;
        }
    }

    [DebugOnlyFact(DisplayName = "SegmentedButton has expected default mouse cursor on hover")]
    public void SegmentedButtonHasExpectedDefaultMouseCursorOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SegmentedButton<int>(
            segments: [
                new ButtonSegment<int>(value: 0, label: new Text("0")),
                new ButtonSegment<int>(value: 1, label: new Text("1"))
            ],
            selected: new HashSet<int> { 0 },
            onSelectionChanged: _ => { })))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(10, 10));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Offset chip = tester.GetCenter(Find.Text("0"));
        gesture.MoveTo(chip);
        tester.Pump();

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "SegmentedButton has expected mouse cursor when explicitly configured")]
    public void SegmentedButtonHasExpectedMouseCursorWhenExplicitlyConfigured()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SegmentedButton<int>(
            style: new ButtonStyle(MouseCursor: WidgetStateProperty<MouseCursor?>.All(SystemMouseCursors.Grab)),
            segments: [
                new ButtonSegment<int>(value: 0, label: new Text("0")),
                new ButtonSegment<int>(value: 1, label: new Text("1"))
            ],
            selected: new HashSet<int> { 0 },
            onSelectionChanged: _ => { })))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<SegmentedButton<int>>()));

        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor(gesture));
    }

    [Fact(DisplayName = "SegmentedButton should expand to fill the full width")]
    public void SegmentedButtonShouldExpandToFillTheFullWidth()
    {
        using FrameworkDartTester tester = CreateTester();
        With(tester.View, it =>
        {
            it.PhysicalSize = new Size(800, 1200);
            it.DevicePixelRatio = 1.0;
        });

        double screenWidth = 800;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new SizedBox(
            width: double.PositiveInfinity,
            child: new SegmentedButton<string>(
                direction: Axis.Vertical,
                segments: [
                    new ButtonSegment<string>(value: "All", label: new Text("All")),
                    new ButtonSegment<string>(value: "Top free", label: new Text("Top free")),
                    new ButtonSegment<string>(value: "Top paid", label: new Text("Top paid"))
                ],
                selected: new HashSet<string> { "All" }))))));
        tester.PumpAndSettle();

        RenderBox segmentedBox = tester.RenderObject<RenderBox>(Find.ByType<SegmentedButton<string>>());

        Assert.Equal(screenWidth, segmentedBox.Size.Width);

        Finder segmentMaterials = Find.Descendant(
            of: Find.ByType<SegmentedButton<string>>(),
            matching: Find.ByType<Material.Material>());

        foreach (Element element in segmentMaterials.Evaluate())
        {
            var segmentBox = ((RenderBox)element.RenderObject!);

            Assert.Equal(screenWidth, segmentBox.Size.Width);
        }
    }

    [Fact(DisplayName =
        "Segments keep the Material 3 TextButton defaults when text buttons use Material 3 Expressive")]
    public void SegmentsKeepTheMaterial3TextButtonDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        List<EdgeInsetsGeometry> SegmentPaddings(bool expressive)
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(textButtonTheme: new TextButtonThemeData(
                    variant: expressive ? StyleVariant.Material3Expressive : null)),
                home: new Scaffold(body: new Center(child: new SegmentedButton<int>(
                    segments: [
                        new ButtonSegment<int>(value: 0, label: new Text("A")),
                        new ButtonSegment<int>(value: 1, label: new Text("B"))
                    ],
                    selected: new HashSet<int> { 0 },
                    onSelectionChanged: _ => { })))));
            // Let the theme change animation finish.
            tester.PumpAndSettle();
            return
            [
                .. Find.ByType<TextButton>().Evaluate().Select(button => tester.Widget<Padding>(Find.Descendant(
                    of: Find.ByElementPredicate(element => ReferenceEquals(element, button)),
                    matching: Find.ByType<Padding>()).First).Insets),
            ];
        }

        List<EdgeInsetsGeometry> material3 = SegmentPaddings(expressive: false);
        Assert.Equal(2, material3.Count);
        Assert.Equal(material3, SegmentPaddings(expressive: true));
    }

    private static IReadOnlySet<WidgetState> Disabled = new HashSet<WidgetState> { WidgetState.Disabled };

    private static IReadOnlySet<WidgetState> Selected = new HashSet<WidgetState> { WidgetState.Selected };
}
