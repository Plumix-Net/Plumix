using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/context_menu_controller_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ContextMenuControllerUpstreamDartParityTests
{
    private Color _kGreyColor = new Color(0xFFAAAAAA);

    private Color _kRedColor = new Color(0xFFFF0000);

    private readonly MockClipboard _mockClipboard = new MockClipboard();

    private void SetUp()
    {
        // Fill the clipboard so that the Paste option is available in the text
        // selection menu.
        Clipboard.SetData(new ClipboardData(text: "Clipboard data")).Await();
    }

    [Fact(DisplayName = "A menu can be hidden and then reshown")]
    public void AMenuCanBeHiddenAndThenReshown()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var key1 = new LabeledGlobalKey<State>(null);
        BuildContext context = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: localContext =>
        {
            context = localContext;
            return SizedBox.Shrink();
        })));

        Finds.Nothing(Find.ByKey(key1));

        var controller = new ContextMenuController();
        tester.AddTearDown(() => controller.Remove());

        // Instantiating the controller does not shown it.
        tester.Pump();
        Finds.Nothing(Find.ByKey(key1));

        controller.Show(context: context, contextMenuBuilder: context => new Placeholder(key: key1));
        tester.Pump();

        Finds.OneWidget(Find.ByKey(key1));

        controller.Remove();
        tester.Pump();

        Finds.Nothing(Find.ByKey(key1));

        controller.Show(context: context, contextMenuBuilder: context => new Placeholder(key: key1));
        tester.Pump();

        Finds.OneWidget(Find.ByKey(key1));
    }

    [Fact(DisplayName = "markNeedsBuild causes the builder to update")]
    public void MarkNeedsBuildCausesTheBuilderToUpdate()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        int buildCount = 0;
        BuildContext context = null!;

        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: localContext =>
        {
            context = localContext;
            return SizedBox.Shrink();
        })));

        var controller = new ContextMenuController();
        controller.Show(
            context: context,
            contextMenuBuilder: context =>
            {
                buildCount++;
                return new Placeholder();
            });
        Assert.Equal(0, buildCount);
        tester.Pump();
        Assert.Equal(1, buildCount);

        controller.MarkNeedsBuild();
        Assert.Equal(1, buildCount);
        tester.Pump();
        Assert.Equal(2, buildCount);

        controller.Remove();
    }

    [Fact(DisplayName =
        "Calling show when a built-in widget is already showing its context menu hides the built-in menu")]
    public void CallingShowWhenABuiltInWidgetIsAlreadyShowingItsContextMenuHidesTheBuiltInMenu()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var builtInKey = new LabeledGlobalKey<State>(null);
        var directKey = new LabeledGlobalKey<State>(null);
        BuildContext context = null!;

        var textEditingController = new TextEditingController();
        tester.AddTearDown(() => textEditingController.Dispose());

        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new Builder(builder: localContext =>
        {
            context = localContext;
            return new EditableText(
                controller: textEditingController,
                backgroundCursorColor: _kGreyColor,
                focusNode: focusNode,
                style: new TextStyle(),
                cursorColor: _kRedColor,
                selectionControls: TestTextSelectionHandleControls.Instance,
                contextMenuBuilder: (context, editableTextState) => new Placeholder(key: builtInKey));
        })));

        Finds.Nothing(Find.ByKey(builtInKey));
        Finds.Nothing(Find.ByKey(directKey));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        tester.TapAt(WidgetsTestUtils.TextOffsetToPosition(tester, 0));
        tester.Pump();
        Assert.True(state.ShowToolbar());
        tester.Pump();

        Finds.OneWidget(Find.ByKey(builtInKey));
        Finds.Nothing(Find.ByKey(directKey));

        var controller = new ContextMenuController();
        controller.Show(context: context, contextMenuBuilder: context => new Placeholder(key: directKey));
        tester.Pump();

        Finds.Nothing(Find.ByKey(builtInKey));
        Finds.OneWidget(Find.ByKey(directKey));
        Assert.True(controller.IsShown);

        // And showing the built-in menu hides the directly shown menu.
        Assert.True(state.ShowToolbar());
        tester.Pump();

        Finds.OneWidget(Find.ByKey(builtInKey));
        Finds.Nothing(Find.ByKey(directKey));
        Assert.False(controller.IsShown);

        // Calling remove on the hidden ContextMenuController does not hide the
        // built-in menu.
        controller.Remove();
        tester.Pump();

        Finds.OneWidget(Find.ByKey(builtInKey));
        Finds.Nothing(Find.ByKey(directKey));
        Assert.False(controller.IsShown);

        state.HideToolbar();
        tester.Pump();
        Finds.Nothing(Find.ByKey(builtInKey));
        Finds.Nothing(Find.ByKey(directKey));
        Assert.False(controller.IsShown);
    }

    [Fact(DisplayName = "ContextMenuController.show updates in-place")]
    public void ContextMenuControllerShowUpdatesInPlace()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new ContextMenuController();
        tester.AddTearDown(() => ContextMenuController.RemoveAny());

        tester.PumpWidget(new TestWidgetsApp(home: new Container()));

        BuildContext context = tester.Element(Find.ByType<Container>());

        // Show the menu with value 1.
        controller.Show(context: context, contextMenuBuilder: context => new StatefulMenu(value: 1));
        tester.Pump();

        Finds.OneWidget(Find.Text("Initial: 1, Current: 1"));

        // Show the menu again with value 2.
        controller.Show(context: context, contextMenuBuilder: context => new StatefulMenu(value: 2));
        tester.Pump();

        // If it updates in-place, the state is preserved, so initialValue is still 1.
        // If it recreates the entry, the state is lost, so initialValue becomes 2.
        Finds.OneWidget(Find.Text("Initial: 1, Current: 2"));

        controller.Remove();
        tester.Pump();
    }

    [Fact(DisplayName = "ContextMenuController.show after remove creates a new overlay entry")]
    public void ContextMenuControllerShowAfterRemoveCreatesANewOverlayEntry()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        var controller = new ContextMenuController();
        tester.AddTearDown(() => ContextMenuController.RemoveAny());

        tester.PumpWidget(new TestWidgetsApp(home: new Container()));

        BuildContext context = tester.Element(Find.ByType<Container>());

        controller.Show(context: context, contextMenuBuilder: context => new StatefulMenu(value: 1));
        tester.Pump();

        Finds.OneWidget(Find.Text("Initial: 1, Current: 1"));

        controller.Remove();
        tester.Pump();

        Finds.Nothing(Find.Text("Initial: 1, Current: 1"));

        // After remove, show should create a fresh overlay entry (not update in-place).
        controller.Show(context: context, contextMenuBuilder: context => new StatefulMenu(value: 2));
        tester.Pump();

        // State is fresh (not preserved from the first show), so initialValue is 2.
        Finds.OneWidget(Find.Text("Initial: 2, Current: 2"));

        controller.Remove();
        tester.Pump();
    }

    private sealed class StatefulMenu : StatefulWidget
    {
        public int Value { get; }

        public StatefulMenu(int value)
        {
            Value = value;
        }

        public override State CreateState() => new StatefulMenuState();
    }

    private sealed class StatefulMenuState : State<StatefulMenu>
    {
        public int InitialValue { get; set; }

        public override void InitState()
        {
            base.InitState();
            InitialValue = Widget.Value;
        }

        public override Widget Build(BuildContext context)
        {
            return new Text($"Initial: {InitialValue}, Current: {Widget.Value}", textDirection: TextDirection.Ltr);
        }
    }
}
