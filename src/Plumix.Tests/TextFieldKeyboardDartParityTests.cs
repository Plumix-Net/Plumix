using System.Collections;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/text_field_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class TextFieldKeyboardDartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "Disabled TextField can't be traversed to.")]
    public void DisabledTextFieldCantBeTraversedTo()
    {
        FrameworkDartTester tester = Tester;
        var focusNode1 = new FocusNode(debugLabel: "TextField 1");
        AddTearDown(focusNode1.Dispose);
        var focusNode2 = new FocusNode(debugLabel: "TextField 2");
        AddTearDown(focusNode2.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new FocusScope(
                        child: new Center(
                            child: new Column(children: [
                                new TextField(focusNode: focusNode1, autofocus: true, maxLength: 10, enabled: true),
                                new TextField(focusNode: focusNode2, maxLength: 10, enabled: false)
                            ]))))));

        tester.Pump();
        Assert.True(focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasPrimaryFocus);

        Assert.False(focusNode1.NextFocus());
        tester.Pump();

        Assert.True(focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasPrimaryFocus);
    }

    [Fact(DisplayName = "Keyboard Tests Shift test 1")]
    public void KeyboardTestsShiftTest1()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = null!;

        void SetupWidget(FrameworkDartTester tester)
        {
            FocusNode focusNode = NewFocusNode();
            controller = NewTextEditingController();

            tester.PumpWidget(
                new MaterialApp(
                    home: new MaterialWidget(
                        child: new KeyboardListener(
                            focusNode: focusNode,
                            child: new TextField(controller: controller, maxLines: 3)))));
            tester.Pump();
        }
        SetupWidget(tester);
        const string testValue = "a big house";
        tester.EnterText(Find.ByType<TextField>(), testValue);

        tester.Idle();
        // Need to wait for selection to catch up.
        tester.Pump();
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        Assert.Equal(-1, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Keyboard Tests Shift test 2")]
    public void KeyboardTestsShiftTest2()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = null!;

        void SetupWidget(FrameworkDartTester tester)
        {
            FocusNode focusNode = NewFocusNode();
            controller = NewTextEditingController();

            tester.PumpWidget(
                new MaterialApp(
                    home: new MaterialWidget(
                        child: new KeyboardListener(
                            focusNode: focusNode,
                            child: new TextField(controller: controller, maxLines: 3)))));
            tester.Pump();
        }
        SetupWidget(tester);

        const string testValue = "abcdefghi";
        tester.ShowKeyboard(Find.ByType<TextField>());
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(
                text: testValue,
                selection: TextSelection.Collapsed(offset: 3),
                composing: new TextRange(Start: 0, End: testValue.Length)));
        tester.Pump();

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();
        Assert.Equal(1, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Keyboard Tests Control Shift test")]
    public void KeyboardTestsControlShiftTest()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = null!;

        void SetupWidget(FrameworkDartTester tester)
        {
            FocusNode focusNode = NewFocusNode();
            controller = NewTextEditingController();

            tester.PumpWidget(
                new MaterialApp(
                    home: new MaterialWidget(
                        child: new KeyboardListener(
                            focusNode: focusNode,
                            child: new TextField(controller: controller, maxLines: 3)))));
            tester.Pump();
        }
        SetupWidget(tester);
        const string testValue = "their big house";
        tester.EnterText(Find.ByType<TextField>(), testValue);

        tester.Idle();
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        tester.PumpAndSettle();
        tester.SendKeyDownEvent(LogicalKeyboardKey.Control);
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();

        Assert.Equal(5, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Keyboard Tests Down and up test")]
    public void KeyboardTestsDownAndUpTest()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = null!;

        void SetupWidget(FrameworkDartTester tester)
        {
            FocusNode focusNode = NewFocusNode();
            controller = NewTextEditingController();

            tester.PumpWidget(
                new MaterialApp(
                    home: new MaterialWidget(
                        child: new KeyboardListener(
                            focusNode: focusNode,
                            child: new TextField(controller: controller, maxLines: 3)))));
            tester.Pump();
        }
        SetupWidget(tester);
        const string testValue = "a big house";
        tester.EnterText(Find.ByType<TextField>(), testValue);

        tester.Idle();
        // Need to wait for selection to catch up.
        tester.Pump();
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();

        Assert.Equal(-11, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);

        tester.SendKeyUpEvent(LogicalKeyboardKey.ArrowUp);
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Keyboard Tests Down and up test 2")]
    public void KeyboardTestsDownAndUpTest2()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = null!;

        void SetupWidget(FrameworkDartTester tester)
        {
            FocusNode focusNode = NewFocusNode();
            controller = NewTextEditingController();

            tester.PumpWidget(
                new MaterialApp(
                    home: new MaterialWidget(
                        child: new KeyboardListener(
                            focusNode: focusNode,
                            child: new TextField(controller: controller, maxLines: 3)))));
            tester.Pump();
        }
        SetupWidget(tester);
        const string testValue = "a big house\njumped over a mouse\nOne more line yay"; // 11 \n 19
        tester.EnterText(Find.ByType<TextField>(), testValue);

        tester.Idle();
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyDownEvent(LogicalKeyboardKey.ArrowRight);
            tester.PumpAndSettle();
            tester.SendKeyUpEvent(LogicalKeyboardKey.ArrowRight);
            tester.PumpAndSettle();
        }

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(12, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(32, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(12, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(0, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        tester.PumpAndSettle();

        Assert.Equal(-5, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Keyboard Tests Read only keyboard selection test")]
    public void KeyboardTestsReadOnlyKeyboardSelectionTest()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "readonly");
        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller, readOnly: true)));

        tester.Idle();
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        tester.SendKeyDownEvent(LogicalKeyboardKey.ArrowLeft);
        Assert.Equal(-1, controller.Selection.ExtentOffset - controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Copy paste test")]
    public void CopyPasteTest()
    {
        FrameworkDartTester tester = Tester;
        FocusNode focusNode = NewFocusNode();
        TextEditingController controller = NewTextEditingController();
        var textField = new TextField(controller: controller, maxLines: 3);

        string clipboardContent = "";
        SetMockPlatformHandler(
            methodCall =>
            {
                if (methodCall.Method == "Clipboard.setData")
                {
                    // ignore: avoid_dynamic_calls
                    clipboardContent = (string)((IDictionary)methodCall.Arguments!)["text"]!;
                }
                else if (methodCall.Method == "Clipboard.getData")
                {
                    return new Dictionary<string, object?> { ["text"] = clipboardContent };
                }

                return null;
            });

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new KeyboardListener(focusNode: focusNode, child: textField))));
        focusNode.RequestFocus();
        tester.Pump();

        const string testValue = "a big house\njumped over a mouse"; // 11 \n 19
        tester.EnterText(Find.ByType<TextField>(), testValue);

        tester.Idle();
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        // Select the first 5 characters
        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
            tester.PumpAndSettle();
        }

        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);

        // Copy them
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlRight);
        tester.SendKeyEvent(LogicalKeyboardKey.KeyC);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlRight);
        tester.PumpAndSettle();

        Assert.Equal("a big", clipboardContent);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();

        // Paste them
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlRight);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyV);
        tester.PumpAndSettle();
        tester.Pump(TimeSpan.FromMilliseconds(200));
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyV);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlRight);
        tester.PumpAndSettle();

        const string expected = "a biga big house\njumped over a mouse";
        Finds.OneWidget(Find.Text(expected));
    }

    [Fact(DisplayName = "Cut test")]
    public void CutTest()
    {
        FrameworkDartTester tester = Tester;
        FocusNode focusNode = NewFocusNode();
        TextEditingController controller = NewTextEditingController();
        var textField = new TextField(controller: controller, maxLines: 3);
        string clipboardContent = "";
        SetMockPlatformHandler(
            methodCall =>
            {
                if (methodCall.Method == "Clipboard.setData")
                {
                    // ignore: avoid_dynamic_calls
                    clipboardContent = (string)((IDictionary)methodCall.Arguments!)["text"]!;
                }
                else if (methodCall.Method == "Clipboard.getData")
                {
                    return new Dictionary<string, object?> { ["text"] = clipboardContent };
                }

                return null;
            });

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new KeyboardListener(focusNode: focusNode, child: textField))));
        focusNode.RequestFocus();
        tester.Pump();

        const string testValue = "a big house\njumped over a mouse"; // 11 \n 19
        tester.EnterText(Find.ByType<TextField>(), testValue);

        tester.Idle();
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        // Select the first 5 characters
        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
            tester.PumpAndSettle();
            tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
            tester.PumpAndSettle();
        }

        // Cut them
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlRight);
        tester.SendKeyEvent(LogicalKeyboardKey.KeyX);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlRight);
        tester.PumpAndSettle();

        Assert.Equal("a big", clipboardContent);

        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
            tester.PumpAndSettle();
        }

        // Paste them
        tester.SendKeyDownEvent(LogicalKeyboardKey.ControlRight);
        tester.SendKeyDownEvent(LogicalKeyboardKey.KeyV);
        tester.PumpAndSettle();
        tester.Pump(TimeSpan.FromMilliseconds(200));
        tester.SendKeyUpEvent(LogicalKeyboardKey.KeyV);
        tester.SendKeyUpEvent(LogicalKeyboardKey.ControlRight);
        tester.PumpAndSettle();

        const string expected = " housa bige\njumped over a mouse";
        Finds.OneWidget(Find.Text(expected));
    }

    [Fact(DisplayName = "Select all test")]
    public void SelectAllTest()
    {
        FrameworkDartTester tester = Tester;
        FocusNode focusNode = NewFocusNode();
        TextEditingController controller = NewTextEditingController();
        var textField = new TextField(controller: controller, maxLines: 3);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new KeyboardListener(focusNode: focusNode, child: textField))));
        focusNode.RequestFocus();
        tester.Pump();

        const string testValue = "a big house\njumped over a mouse"; // 11 \n 19
        tester.EnterText(Find.ByType<TextField>(), testValue);

        tester.Idle();
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        // Select All
        tester.SendKeyDownEvent(LogicalKeyboardKey.Control);
        tester.SendKeyEvent(LogicalKeyboardKey.KeyA);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.Control);
        tester.PumpAndSettle();

        // Delete them
        tester.SendKeyDownEvent(LogicalKeyboardKey.Delete);
        tester.PumpAndSettle();
        tester.Pump(TimeSpan.FromMilliseconds(200));

        tester.SendKeyUpEvent(LogicalKeyboardKey.Delete);
        tester.PumpAndSettle();

        const string expected = "";
        Finds.OneWidget(Find.Text(expected));
    }

    [Fact(DisplayName = "Delete test")]
    public void DeleteTest()
    {
        FrameworkDartTester tester = Tester;
        FocusNode focusNode = NewFocusNode();
        TextEditingController controller = NewTextEditingController();
        var textField = new TextField(controller: controller, maxLines: 3);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new KeyboardListener(focusNode: focusNode, child: textField))));
        focusNode.RequestFocus();
        tester.Pump();

        const string testValue = "a big house\njumped over a mouse"; // 11 \n 19
        tester.EnterText(Find.ByType<TextField>(), testValue);

        tester.Idle();
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();

        // Delete
        for (int i = 0; i < 6; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.Delete);
            tester.PumpAndSettle();
        }

        const string expected = "house\njumped over a mouse";
        Finds.OneWidget(Find.Text(expected));

        tester.SendKeyDownEvent(LogicalKeyboardKey.Control);
        tester.SendKeyEvent(LogicalKeyboardKey.KeyA);
        tester.PumpAndSettle();
        tester.SendKeyUpEvent(LogicalKeyboardKey.Control);
        tester.PumpAndSettle();

        tester.SendKeyEvent(LogicalKeyboardKey.Delete);
        tester.PumpAndSettle();

        const string expected2 = "";
        Finds.OneWidget(Find.Text(expected2));
    }

    [Fact(DisplayName = "Changing positions of text fields")]
    public void ChangingPositionsOfTextFields()
    {
        FrameworkDartTester tester = Tester;
        FocusNode focusNode = NewFocusNode();
        List<KeyEvent> events = [];

        TextEditingController c1 = NewTextEditingController();
        TextEditingController c2 = NewTextEditingController();
        Key key1 = new UniqueKey();
        Key key2 = new UniqueKey();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new KeyboardListener(
                        focusNode: focusNode,
                        onKeyEvent: events.Add,
                        child: new Column(
                            crossAxisAlignment: CrossAxisAlignment.Stretch,
                            children: [
                                new TextField(key: key1, controller: c1, maxLines: 3),
                                new TextField(key: key2, controller: c2, maxLines: 3)
                            ])))));

        const string testValue = "a big house";
        tester.EnterText(Find.ByType<TextField>().First, testValue);

        tester.Idle();
        // Need to wait for selection to catch up.
        tester.Pump();
        tester.Tap(Find.ByType<TextField>().First);
        tester.PumpAndSettle();

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
            tester.PumpAndSettle();
        }

        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);

        Assert.Equal(-5, c1.Selection.ExtentOffset - c1.Selection.BaseOffset);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new KeyboardListener(
                        focusNode: focusNode,
                        onKeyEvent: events.Add,
                        child: new Column(
                            crossAxisAlignment: CrossAxisAlignment.Stretch,
                            children: [
                                new TextField(key: key2, controller: c2, maxLines: 3),
                                new TextField(key: key1, controller: c1, maxLines: 3)
                            ])))));

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
            tester.PumpAndSettle();
        }

        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);

        Assert.Equal(-10, c1.Selection.ExtentOffset - c1.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Changing focus test")]
    public void ChangingFocusTest()
    {
        FrameworkDartTester tester = Tester;
        FocusNode focusNode = NewFocusNode();
        List<KeyEvent> events = [];

        TextEditingController c1 = NewTextEditingController();
        TextEditingController c2 = NewTextEditingController();
        Key key1 = new UniqueKey();
        Key key2 = new UniqueKey();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new KeyboardListener(
                        focusNode: focusNode,
                        onKeyEvent: events.Add,
                        child: new Column(
                            crossAxisAlignment: CrossAxisAlignment.Stretch,
                            children: [
                                new TextField(key: key1, controller: c1, maxLines: 3),
                                new TextField(key: key2, controller: c2, maxLines: 3)
                            ])))));

        const string testValue = "a big house";
        tester.EnterText(Find.ByType<TextField>().First, testValue);
        tester.Idle();
        tester.Pump();

        tester.Idle();
        tester.Tap(Find.ByType<TextField>().First);
        tester.PumpAndSettle();

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
            tester.PumpAndSettle();
        }

        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);

        Assert.Equal(-5, c1.Selection.ExtentOffset - c1.Selection.BaseOffset);
        Assert.Equal(0, c2.Selection.ExtentOffset - c2.Selection.BaseOffset);

        tester.EnterText(Find.ByType<TextField>().Last, testValue);
        tester.Idle();
        tester.Pump();

        tester.Idle();
        tester.Tap(Find.ByType<TextField>().Last);
        tester.PumpAndSettle();

        tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        for (int i = 0; i < 5; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
            tester.PumpAndSettle();
        }

        tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);

        Assert.Equal(-5, c1.Selection.ExtentOffset - c1.Selection.BaseOffset);
        Assert.Equal(-5, c2.Selection.ExtentOffset - c2.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Caret works when maxLines is null")]
    public void CaretWorksWhenMaxLinesIsNull()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController();

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller, maxLines: null)));

        const string testValue = "x";
        tester.EnterText(Find.ByType<TextField>(), testValue);
        SkipPastScrollingAnimation(tester);
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(testValue.Length, controller.Selection.BaseOffset);

        // Tap the selection handle to bring up the "paste / select all" menu.
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is

        // Confirm that the selection was updated.
        Assert.Equal(0, controller.Selection.BaseOffset);
    }

    [Fact(DisplayName = "Arrow keys don't move input focus")]
    public void ArrowKeysDontMoveInputFocus()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller1 = NewTextEditingController();
        TextEditingController controller2 = NewTextEditingController();
        TextEditingController controller3 = NewTextEditingController();
        TextEditingController controller4 = NewTextEditingController();
        TextEditingController controller5 = NewTextEditingController();
        var focusNode1 = new FocusNode(debugLabel: "Field 1");
        var focusNode2 = new FocusNode(debugLabel: "Field 2");
        var focusNode3 = new FocusNode(debugLabel: "Field 3");
        var focusNode4 = new FocusNode(debugLabel: "Field 4");
        var focusNode5 = new FocusNode(debugLabel: "Field 5");

        AddTearDown(() =>
        {
            focusNode1.Dispose();
            focusNode2.Dispose();
            focusNode3.Dispose();
            focusNode4.Dispose();
            focusNode5.Dispose();
        });

        // Lay out text fields in a "+" formation, and focus the center one.
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(),
                home: new Scaffold(
                    body: new Center(
                        child: new Column(
                            mainAxisAlignment: MainAxisAlignment.Center,
                            mainAxisSize: MainAxisSize.Min,
                            children: [
                                new SizedBox(
                                    width: 100.0,
                                    child: new TextField(controller: controller1, focusNode: focusNode1)),
                                new Row(
                                    mainAxisAlignment: MainAxisAlignment.Center,
                                    mainAxisSize: MainAxisSize.Min,
                                    children: [
                                        new SizedBox(
                                            width: 100.0,
                                            child: new TextField(controller: controller2, focusNode: focusNode2)),
                                        new SizedBox(
                                            width: 100.0,
                                            child: new TextField(controller: controller3, focusNode: focusNode3)),
                                        new SizedBox(
                                            width: 100.0,
                                            child: new TextField(controller: controller4, focusNode: focusNode4))
                                    ]),
                                new SizedBox(
                                    width: 100.0,
                                    child: new TextField(controller: controller5, focusNode: focusNode5))
                            ])))));

        focusNode3.RequestFocus();
        tester.Pump();
        Assert.True(focusNode3.HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.Pump();
        Assert.True(focusNode3.HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.Pump();
        Assert.True(focusNode3.HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.Pump();
        Assert.True(focusNode3.HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.Pump();
        Assert.True(focusNode3.HasPrimaryFocus);
    }

    [Fact(DisplayName = "Scrolling shortcuts are disabled in text fields")]
    public void ScrollingShortcutsAreDisabledInTextFields()
    {
        FrameworkDartTester tester = Tester;
        bool scrollInvoked = false;
        tester.PumpWidget(
            new MaterialApp(
                home: new Actions(
                    actions: new Dictionary<Type, FlutterAction>
                    {
                        [typeof(ScrollIntent)] = new CallbackAction<ScrollIntent>(
                            onInvoke: intent =>
                            {
                                scrollInvoked = true;
                                return null;
                            })
                    },
                    child: new MaterialWidget(
                        child: new ListView(children: [
                            new Padding(insets: EdgeInsets.Symmetric(vertical: 200)),
                            new TextField(),
                            new Padding(insets: EdgeInsets.Symmetric(vertical: 800))
                        ])))));
        tester.Pump();
        Assert.False(scrollInvoked);

        // Set focus on the text field.
        tester.TapAt(tester.GetTopLeft(Find.ByType<TextField>()));

        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        Assert.False(scrollInvoked);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.False(scrollInvoked);
    }

    [Theory(DisplayName = "when enabled listens to onFocus events and gains focus")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void WhenEnabledListensToOnFocusEventsAndGainsFocus(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        SemanticsActions accessibilityFocusActions =
            platform is TargetPlatform.Windows or TargetPlatform.MacOS or TargetPlatform.Linux
                ? SemanticsActions.DidGainAccessibilityFocus | SemanticsActions.DidLoseAccessibilityFocus
                : SemanticsActions.None;
        var focusNode = new FocusNode();
        AddTearDown(focusNode.Dispose);
        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextField(focusNode: focusNode)))));
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    id: 1,
                    children: [
                        new TestSemantics(
                            id: 2,
                            children: [
                                new TestSemantics(
                                    id: 3,
                                    flags: SemanticsFlags.ScopesRoute,
                                    children: [
                                        new TestSemantics(
                                            id: 4,
                                            inputType: SemanticsInputType.Text,
                                            currentValueLength: 0,
                                            flags: SemanticsFlags.IsTextField
                                                | SemanticsFlags.IsFocusable
                                                | SemanticsFlags.HasEnabledState
                                                | SemanticsFlags.IsEnabled,
                                            actions: SemanticsActions.Tap
                                                     | SemanticsActions.Focus
                                                     | accessibilityFocusActions)])])])]),
            ignoreRect: true,
            ignoreTransform: true);

        Assert.False(focusNode.HasFocus);
        semanticsOwner.PerformAction(4, SemanticsActions.Focus);
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        semantics.Dispose();
    }

    [Theory(DisplayName = "when disabled does not listen to onFocus events or gain focus")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void WhenDisabledDoesNotListenToOnFocusEventsOrGainFocus(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        SemanticsOwner semanticsOwner = tester.Binding.PipelineOwner.SemanticsOwner!;
        SemanticsActions accessibilityFocusActions =
            platform is TargetPlatform.Windows or TargetPlatform.MacOS or TargetPlatform.Linux
                ? SemanticsActions.DidGainAccessibilityFocus | SemanticsActions.DidLoseAccessibilityFocus
                : SemanticsActions.None;
        var focusNode = new FocusNode();
        AddTearDown(focusNode.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(focusNode: focusNode, enabled: false)))));
        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    id: 1,
                    textDirection: TextDirection.Ltr,
                    children: [
                        new TestSemantics(
                            id: 2,
                            children: [
                                new TestSemantics(
                                    id: 3,
                                    flags: SemanticsFlags.ScopesRoute,
                                    children: [
                                        new TestSemantics(
                                            id: 4,
                                            inputType: SemanticsInputType.Text,
                                            currentValueLength: 0,
                                            flags: SemanticsFlags.IsTextField
                                                | SemanticsFlags.IsFocusable
                                                | SemanticsFlags.HasEnabledState
                                                | SemanticsFlags.IsReadOnly,
                                            actions: accessibilityFocusActions)])])])]),
            ignoreRect: true,
            ignoreTransform: true);

        Assert.False(focusNode.HasFocus);
        semanticsOwner.PerformAction(4, SemanticsActions.Focus);
        tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        semantics.Dispose();
    }

    // Regression test for https://github.com/flutter/flutter/issues/175511.
    [Fact(DisplayName = "Radio group does not intercept key events when no radio is focused")]
    public void RadioGroupDoesNotInterceptKeyEventsWhenNoRadioIsFocused()
    {
        FrameworkDartTester tester = Tester;
        List<string> log = [];
        var shortcuts = new Dictionary<ShortcutActivator, Intent>
        {
            [new SingleActivator(LogicalKeyboardKey.ArrowLeft)] = new VoidCallbackIntent(() => log.Add("←")),
            [new SingleActivator(LogicalKeyboardKey.ArrowRight)] = new VoidCallbackIntent(() => log.Add("→")),
            [new SingleActivator(LogicalKeyboardKey.ArrowDown)] = new VoidCallbackIntent(() => log.Add("↓")),
            [new SingleActivator(LogicalKeyboardKey.ArrowUp)] = new VoidCallbackIntent(() => log.Add("↑")),
            [new SingleActivator(LogicalKeyboardKey.Space)] = new VoidCallbackIntent(() => log.Add("_"))
        };

        var firstRadioFocusNode = new FocusNode();
        AddTearDown(firstRadioFocusNode.Dispose);
        var textFieldFocusNode = new FocusNode();
        AddTearDown(textFieldFocusNode.Dispose);
        StateSetter setState = null!;
        int? groupValue = null;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Shortcuts(
                        shortcuts: shortcuts,
                        child: new StatefulBuilder(builder: (context, stateSetter) =>
                        {
                            setState = stateSetter;
                            return new RadioGroup<int?>(
                                groupValue: groupValue,
                                onChanged: newValue =>
                                {
                                    setState(() =>
                                    {
                                        groupValue = newValue;
                                    });
                                },
                                child: new Column(children: [
                                    new Radio<int?>(focusNode: firstRadioFocusNode, value: 0),
                                    new RadioListTile<int?>(value: 1),
                                    new Radio<int?>(value: 2),
                                    new TextField(focusNode: textFieldFocusNode)
                                ]));
                        })))));

        // Focus on the first radio and toggle it.
        firstRadioFocusNode.RequestFocus();
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();
        Assert.Equal(0, groupValue);
        Assert.True(firstRadioFocusNode.HasFocus);

        // Toggle the second radio with shortcut.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();
        Assert.Equal(1, groupValue);
        // Log is empty because radio group handles shortcuts.
        Assert.Empty(log);

        // Toggle the first radio with shortcut.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.PumpAndSettle();
        Assert.Equal(0, groupValue);
        Assert.Empty(log);

        // Move focus to the text field.
        // Now radio group will ignore shortcuts as there are no focused radios.
        textFieldFocusNode.RequestFocus();
        tester.PumpAndSettle();

        // Verify that shortcuts are not intercepted by the radio group.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowLeft);
        tester.PumpAndSettle();
        Assert.Equal(0, groupValue);
        Assert.Equal(["←"], log);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowRight);
        tester.PumpAndSettle();
        Assert.Equal(0, groupValue);
        Assert.Equal(["←", "→"], log);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        Assert.Equal(0, groupValue);
        Assert.Equal(["←", "→", "↓"], log);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        Assert.Equal(0, groupValue);
        Assert.Equal(["←", "→", "↓", "↑"], log);

        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();
        Assert.Equal(0, groupValue);
        Assert.Equal(["←", "→", "↓", "↑", "_"], log);

        log.Clear();
        Assert.Empty(log);

        // Focus on the first radio.
        firstRadioFocusNode.RequestFocus();
        tester.Pump();
        Assert.Equal(0, groupValue);
        Assert.True(firstRadioFocusNode.HasFocus);

        // Verify that radio group handles shortcuts again.
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        tester.PumpAndSettle();
        Assert.Equal(1, groupValue);
        Assert.Empty(log);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp);
        tester.PumpAndSettle();
        Assert.Equal(0, groupValue);
        Assert.Empty(log);
    }
}
