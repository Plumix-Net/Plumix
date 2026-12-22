using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/text_selection_toolbar_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class TextSelectionToolbarDartParityTests
{
    private const double ToolbarContentDistance = 8.0;

    // Finding TextSelectionToolbar won't give you the position as the user sees it because it's a full-sized Stack at
    // the top level. This finds the visible part of the toolbar for use in measurements.
    private static readonly Finder TheToolbar = Find.ByType<TextSelectionToolbarOverflowable>();
    private static readonly Finder TheOverflowButton = Find.ByType<TextSelectionToolbarOverflowButton>();
    private static readonly Finder TheContainer = Find.ByType<TextSelectionToolbarContainer>();
    private static readonly Finder TestBoxes = Find.ByType<TestBox>();

    public static TheoryData<bool> Brightnesses => [false, true];

    private static ColorScheme DefaultScheme(bool dark) => (dark ? ThemeData.Dark : ThemeData.Light).ColorScheme;

    private static Widget App(IReadOnlyList<Widget> children, TextDirection? textDirection = null)
    {
        Widget toolbar = new TextSelectionToolbar(
            anchorAbove: new Offset(50.0, 100.0),
            anchorBelow: new Offset(50.0, 200.0),
            children: children);
        return new MaterialApp(home: new Scaffold(body: textDirection is { } direction
            ? new Directionality(direction, toolbar)
            : toolbar));
    }

    private static TextSelectionToolbar CustomButtonToolbar(Offset anchorAbove, Offset anchorBelow) => new(
        anchorAbove: anchorAbove,
        anchorBelow: anchorBelow,
        children:
        [
            new TextSelectionToolbarTextButton(
                padding: TextSelectionToolbarTextButton.GetPadding(0, 1),
                onPressed: () => { },
                child: new Text("Custom button")),
        ]);

    [Theory]
    [InlineData(null)]
    [InlineData(TextDirection.Rtl)]
    public void PutsChildrenInAnOverflowMenuIfTheyOverflow(TextDirection? textDirection)
    {
        using var tester = new FrameworkDartTester();
        List<Widget> children = [.. Enumerable.Range(0, 7).Select(_ => new TestBox())];
        tester.PumpWidget(App(children, textDirection));

        // All children fit on the screen, so they are all rendered.
        Finds.NWidgets(TestBoxes, 7);
        Finds.Nothing(TheOverflowButton);

        // Adding one more child makes the children overflow.
        tester.PumpWidget(App([.. children, new TestBox()], textDirection));
        tester.PumpAndSettle();
        Finds.NWidgets(TestBoxes, 7);
        Finds.OneWidget(TheOverflowButton);
        Finds.OneWidget(Find.ByKey(StandardComponentType.MoreButton.Key()));

        // Tap the overflow button to show the overflow menu.
        tester.Tap(TheOverflowButton);
        tester.PumpAndSettle();
        Finds.OneWidget(TestBoxes);
        Finds.OneWidget(TheOverflowButton);
        Finds.OneWidget(Find.ByKey(StandardComponentType.BackButton.Key()));

        // Tap the overflow button again to hide the overflow menu.
        tester.Tap(TheOverflowButton);
        tester.PumpAndSettle();
        Finds.NWidgets(TestBoxes, 7);
        Finds.OneWidget(TheOverflowButton);
    }

    [Fact]
    public void PositionsItselfAtAnchorAboveIfItFits()
    {
        const double height = 44.0;
        const double anchorBelowY = 500.0;
        using var tester = new FrameworkDartTester();
        double PumpToolbar(double anchorAboveY)
        {
            tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new TextSelectionToolbar(
                anchorAbove: new Offset(50.0, anchorAboveY),
                anchorBelow: new Offset(50.0, anchorBelowY),
                children:
                [
                    new Container(color: MaterialColors.Red, width: 50.0, height: height),
                    new Container(color: MaterialColors.Green, width: 50.0, height: height),
                    new Container(color: MaterialColors.Blue, width: 50.0, height: height),
                ]))));
            return tester.GetTopLeft(TheToolbar).Dy;
        }

        // When the toolbar doesn't fit above aboveAnchor, it positions itself below belowAnchor.
        Assert.Equal(anchorBelowY + TextSelectionToolbar.ToolbarContentDistanceBelow, PumpToolbar(0.0));

        // Even when it barely doesn't fit.
        Assert.Equal(anchorBelowY + TextSelectionToolbar.ToolbarContentDistanceBelow, PumpToolbar(60.0));

        // When it does fit above aboveAnchor, it positions itself there.
        Assert.Equal(70.0 - height - ToolbarContentDistance, PumpToolbar(70.0));
    }

    [Fact]
    public void CanCreateAndUseACustomToolbar()
    {
        using var tester = new FrameworkDartTester(fakeGestureTimers: true);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new SelectableText(
            "Select me custom menu",
            selectionControls: new CustomMaterialTextSelectionControls())))));

        // The selection menu is not initially shown.
        Finds.Nothing(Find.Text("Custom button"));

        // Long press on "custom" to select it.
        RenderEditable editable = tester.State<EditableText.EditableTextState>().RenderEditableObject;
        Offset endpoint = Assert.Single(editable.GetEndpointsForSelection(TextSelection.Collapsed(11))).Point;
        TestGesture gesture = tester.StartGesture(
            editable.LocalToGlobal(endpoint) + new Offset(0.0, -2.0),
            PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromSeconds(2));
        gesture.Up();
        tester.Pump();

        // The custom selection menu is shown.
        Finds.OneWidget(Find.Text("Custom button"));
        foreach (string label in new[] { "Cut", "Copy", "Paste", "Select all" })
        {
            Finds.Nothing(Find.Text(label));
        }
    }

    [Theory]
    [MemberData(nameof(Brightnesses))]
    public void BackgroundColor(bool dark)
    {
        using var tester = new FrameworkDartTester();
        Color? PumpToolbar(ColorScheme colorScheme)
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(colorScheme: colorScheme),
                themeAnimationDuration: TimeSpan.Zero,
                home: new Scaffold(body: new Center(child: CustomButtonToolbar(Offset.Zero, Offset.Zero)))));
            tester.Pump();
            Finder material = Find.Descendant(of: TheContainer, matching: Find.ByType<Material.Material>());
            return tester.FirstWidget<Material.Material>(material).Color;
        }

        // The default colors are hardcoded and don't take the default value of the theme's surface color.
        Assert.Equal(dark ? new Color(0xFF424242) : new Color(0xFFFFFFFF), PumpToolbar(DefaultScheme(dark)));
        Assert.Equal(
            MaterialColors.Red.Value,
            PumpToolbar(DefaultScheme(dark).CopyWith(surface: MaterialColors.Red))!.Value);
    }

    [Fact]
    public void OverflowedMenuExpandsChildrenHorizontally()
    {
        // Regression test for https://github.com/flutter/flutter/issues/144089.
        using var tester = new FrameworkDartTester();
        List<Widget> children = [.. Enumerable.Range(0, 7).Select(_ => new TestBox())];
        tester.PumpWidget(App(children));
        Finds.NWidgets(TestBoxes, 7);
        Finds.Nothing(TheOverflowButton);

        string[] labels = ["Short", "Medium length", "Long label in the overflow menu"];

        // Adding several children makes the menu overflow.
        tester.PumpWidget(App([.. children, .. labels.Select(label => new Text(label))]));
        tester.PumpAndSettle();
        Finds.OneWidget(TheOverflowButton);

        // Tap the overflow button to show the overflow menu.
        tester.Tap(TheOverflowButton);
        tester.PumpAndSettle();
        Finds.Nothing(TestBoxes);
        Finds.NWidgets(Find.ByType<Text>(), 3);
        Finds.OneWidget(TheOverflowButton);

        // Buttons have their width set to the container width.
        double overflowMenuWidth = tester.GetRect(TheContainer).Width;
        foreach (string label in labels)
        {
            Assert.Equal(overflowMenuWidth, tester.GetRect(Find.Text(label)).Width);
        }
    }

    [Fact]
    public void ItemsAreOrderedRightToLeftInRtl()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(
            [.. Enumerable.Range(0, 3).Select(i => new TestBox(new ValueKey<string>($"item_{i}"), new Text($"{i}")))],
            TextDirection.Rtl));
        Finds.NWidgets(TestBoxes, 3);

        // In RTL, items should be in reverse order: item 2 should be leftmost, then 1, then 0.
        Rect[] rects = [.. Enumerable.Range(0, 3).Select(i => tester.GetRect(Find.Text($"{i}")))];
        Assert.True(rects[1].Right <= rects[0].Left);
        Assert.True(rects[2].Right <= rects[1].Left);
    }

    private sealed class TestBox(Key? key = null, Widget? child = null) : StatelessWidget(key)
    {
        public override Widget Build(BuildContext context) => new SizedBox(width: 100.0, height: 44.0, child: child);
    }

    // A custom text selection menu that just displays a single custom button.
    private sealed class CustomMaterialTextSelectionControls : MaterialTextSelectionControls
    {
        [Obsolete("Use a contextMenuBuilder instead.")]
        public override Widget BuildToolbar(
            BuildContext context,
            Rect globalEditableRegion,
            double textLineHeight,
            Offset selectionMidpoint,
            IReadOnlyList<TextSelectionPoint> endpoints,
            ITextSelectionDelegate @delegate,
            IValueListenable<ClipboardStatus>? clipboardStatus,
            Offset? lastSecondaryTapDownPosition)
        {
            double x = globalEditableRegion.Left + selectionMidpoint.Dx;
            return CustomButtonToolbar(
                anchorAbove: new Offset(
                    x,
                    globalEditableRegion.Top + endpoints[0].Point.Dy - textLineHeight - ToolbarContentDistance),
                anchorBelow: new Offset(
                    x,
                    globalEditableRegion.Top
                    + endpoints[^1].Point.Dy
                    + TextSelectionToolbar.ToolbarContentDistanceBelow));
        }
    }
}
