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
// Dart parity source: material_ui/test/text_field_focus_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class TextFieldFocusDartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "TextField passes onEditingComplete to EditableText")]
    public void TextFieldPassesOnEditingCompleteToEditableText()
    {
        FrameworkDartTester tester = Tester;
        void OnEditingComplete()
        {
        }

        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new TextField(onEditingComplete: OnEditingComplete))));

        Finder editableTextFinder = Find.ByType<EditableText>();
        Finds.OneWidget(editableTextFinder);

        EditableText editableTextWidget = tester.Widget<EditableText>(editableTextFinder);
        Assert.Equal(OnEditingComplete, editableTextWidget.OnEditingComplete);
    }

    // Regression test for https://github.com/flutter/flutter/issues/127597.
    [Fact(
        DisplayName = "The second TextField is clicked, triggers the onTapOutside callback of the previous TextField")]
    public void TheSecondTextFieldIsClickedTriggersTheOnTapOutsideCallbackOfThePreviousTextField()
    {
        FrameworkDartTester tester = Tester;
        GlobalKey keyA = new LabeledGlobalKey<State>(null);
        GlobalKey keyB = new LabeledGlobalKey<State>(null);
        GlobalKey keyC = new LabeledGlobalKey<State>(null);
        bool outsideClickA = false;
        bool outsideClickB = false;
        bool outsideClickC = false;
        tester.PumpWidget(
            new MaterialApp(
                home: new Align(
                    alignment: Alignment.TopLeft,
                    child: new Column(children: [
                        new Text("Outside"),
                        new MaterialWidget(
                            child: new TextField(
                                key: keyA,
                                groupId: "Group A",
                                onTapOutside: @event =>
                                {
                                    outsideClickA = true;
                                })),
                        new MaterialWidget(
                            child: new TextField(
                                key: keyB,
                                groupId: "Group B",
                                onTapOutside: @event =>
                                {
                                    outsideClickB = true;
                                })),
                        new MaterialWidget(
                            child: new TextField(
                                key: keyC,
                                groupId: "Group C",
                                onTapOutside: @event =>
                                {
                                    outsideClickC = true;
                                }))
                    ]))));

        tester.Pump();

        void Click(Finder finder)
        {
            tester.Tap(finder);
            tester.EnterText(finder, "Hello");
            tester.Pump();
        }

        Assert.False(outsideClickA);
        Assert.False(outsideClickB);
        Assert.False(outsideClickC);

        Click(Find.ByKey(keyA));
        tester.ShowKeyboard(Find.ByKey(keyA));
        tester.Idle();
        Assert.False(outsideClickA);
        Assert.False(outsideClickB);
        Assert.False(outsideClickC);

        Click(Find.ByKey(keyB));
        Assert.True(outsideClickA);
        Assert.False(outsideClickB);
        Assert.False(outsideClickC);

        Click(Find.ByKey(keyC));
        Assert.True(outsideClickA);
        Assert.True(outsideClickB);
        Assert.False(outsideClickC);

        tester.Tap(Find.Text("Outside"));
        Assert.True(outsideClickA);
        Assert.True(outsideClickB);
        Assert.True(outsideClickC);
    }

    [Fact(DisplayName = "Read only text field basic")]
    public void ReadOnlyTextFieldBasic()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "readonly");

        tester.PumpWidget(OverlayWith(child: new TextField(controller: controller, readOnly: true)));
        // Read only text field cannot open keyboard.
        tester.ShowKeyboard(Find.ByType<TextField>());
        // On web, we always create a client connection to the engine.
        Assert.False(tester.TestTextInput.HasAnyClients);
        SkipPastScrollingAnimation(tester);

        Assert.True(controller.Selection.IsCollapsed);

        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        // On web, we always create a client connection to the engine.
        Assert.False(tester.TestTextInput.HasAnyClients);
        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        // Collapse selection should not paint.
        Assert.False(editableText.SelectionOverlay!.HandlesAreVisible);
        // Long press on the 'd' character of text 'readOnly' to show context menu.
        const int dIndex = 3;
        Offset dPos = TextOffsetToPosition(tester, dIndex);
        tester.LongPressAt(dPos);
        tester.PumpAndSettle();

        // Context menu should not have paste and cut.
        Finds.OneWidget(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Cut"));
    }

    [Fact(
        DisplayName = "Dynamically switching between read only and not read only should hide or show collapse cursor")]
    public void DynamicallySwitchingBetweenReadOnlyAndNotReadOnlyShouldHideOrShowCollapseCursor()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "readonly");
        bool readOnly = true;
        var entry = new OverlayEntry(builder: context =>
        {
            return new Center(
                child: new MaterialWidget(child: new TextField(controller: controller, readOnly: readOnly)));
        });
        AddTearDown(() => RemoveEntry(entry));
        tester.PumpWidget(OverlayWithEntry(entry));
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();

        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        // Collapse selection should not paint.
        Assert.False(editableText.SelectionOverlay!.HandlesAreVisible);

        readOnly = false;
        // Mark entry to be dirty in order to trigger overlay update.
        entry.MarkNeedsBuild();
        tester.PumpAndSettle();
        Assert.True(editableText.SelectionOverlay!.HandlesAreVisible);

        readOnly = true;
        entry.MarkNeedsBuild();
        tester.PumpAndSettle();
        Assert.False(editableText.SelectionOverlay!.HandlesAreVisible);
    }

    [Fact(DisplayName = "Dynamically switching to read only should close input connection")]
    public void DynamicallySwitchingToReadOnlyShouldCloseInputConnection()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "readonly");
        bool readOnly = false;
        var entry = new OverlayEntry(builder: context =>
        {
            return new Center(
                child: new MaterialWidget(child: new TextField(controller: controller, readOnly: readOnly)));
        });
        AddTearDown(() => RemoveEntry(entry));
        tester.PumpWidget(OverlayWithEntry(entry));
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        Assert.True(tester.TestTextInput.HasAnyClients);

        readOnly = true;
        // Mark entry to be dirty in order to trigger overlay update.
        entry.MarkNeedsBuild();
        tester.Pump();
        // On web, we always have a client connection to the engine.
        Assert.False(tester.TestTextInput.HasAnyClients);
    }

    [Fact(DisplayName = "Dynamically switching to non read only should open input connection")]
    public void DynamicallySwitchingToNonReadOnlyShouldOpenInputConnection()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "readonly");
        bool readOnly = true;
        var entry = new OverlayEntry(builder: context =>
        {
            return new Center(
                child: new MaterialWidget(child: new TextField(controller: controller, readOnly: readOnly)));
        });
        AddTearDown(() => RemoveEntry(entry));
        tester.PumpWidget(OverlayWithEntry(entry));
        tester.Tap(Find.ByType<TextField>());
        tester.Pump();
        // On web, we always have a client connection to the engine.
        Assert.False(tester.TestTextInput.HasAnyClients);

        readOnly = false;
        // Mark entry to be dirty in order to trigger overlay update.
        entry.MarkNeedsBuild();
        tester.Pump();
        Assert.True(tester.TestTextInput.HasAnyClients);
    }

    [Fact(DisplayName = "TextField loses focus when disabled")]
    public void TextFieldLosesFocusWhenDisabled()
    {
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode(debugLabel: "TextField Focus Node");
        AddTearDown(focusNode.Dispose);

        tester.PumpWidget(Boilerplate(child: new TextField(focusNode: focusNode, autofocus: true, enabled: true)));
        Assert.True(focusNode.HasFocus);

        tester.PumpWidget(Boilerplate(child: new TextField(focusNode: focusNode, autofocus: true, enabled: false)));
        Assert.False(focusNode.HasFocus);

        tester.PumpWidget(
            Boilerplate(
                child: new Builder(builder: context =>
                {
                    return new MediaQuery(
                        data: MediaQuery.Of(context).CopyWith(navigationMode: NavigationMode.Directional),
                        child: new TextField(focusNode: focusNode, autofocus: true, enabled: true));
                })));
        focusNode.RequestFocus();
        tester.Pump();

        Assert.True(focusNode.HasFocus);

        tester.PumpWidget(
            Boilerplate(
                child: new Builder(builder: context =>
                {
                    return new MediaQuery(
                        data: MediaQuery.Of(context).CopyWith(navigationMode: NavigationMode.Directional),
                        child: new TextField(focusNode: focusNode, autofocus: true, enabled: false));
                })));
        tester.Pump();

        Assert.True(focusNode.HasFocus);
    }

    [Fact(DisplayName = "TextField displays text with text direction")]
    public void TextFieldDisplaysTextWithTextDirection()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(child: new TextField(textDirection: TextDirection.Rtl))));

        RenderEditable editable = FindRenderEditable(tester);

        tester.EnterText(Find.ByType<TextField>(), "0123456789101112");
        tester.PumpAndSettle();
        Offset topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 10)).TopLeft);

        Assert.Equal(701, topLeft.Dx);

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(child: new TextField(textDirection: TextDirection.Ltr))));

        editable = FindRenderEditable(tester);

        tester.EnterText(Find.ByType<TextField>(), "0123456789101112");
        tester.PumpAndSettle();
        topLeft = editable.LocalToGlobal(editable.GetLocalRectForCaret(new TextPosition(Offset: 10)).TopLeft);

        Assert.Equal(160.0, topLeft.Dx);
    }

    [Fact(DisplayName = "onTap is called upon tap")]
    public void OnTapIsCalledUponTap()
    {
        FrameworkDartTester tester = Tester;
        int tapCount = 0;
        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    onTap: () =>
                    {
                        tapCount += 1;
                    })));

        Assert.Equal(0, tapCount);
        tester.Tap(Find.ByType<TextField>());
        // Wait a bit so they're all single taps and not double taps.
        tester.Pump(TimeSpan.FromMilliseconds(300));
        tester.Tap(Find.ByType<TextField>());
        tester.Pump(TimeSpan.FromMilliseconds(300));
        tester.Tap(Find.ByType<TextField>());
        tester.Pump(TimeSpan.FromMilliseconds(300));
        Assert.Equal(3, tapCount);
    }

    [Fact(DisplayName = "onTap is not called, field is disabled")]
    public void OnTapIsNotCalledFieldIsDisabled()
    {
        FrameworkDartTester tester = Tester;
        int tapCount = 0;
        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    enabled: false,
                    onTap: () =>
                    {
                        tapCount += 1;
                    })));

        Assert.Equal(0, tapCount);
        tester.Tap(Find.ByType<TextField>());
        tester.Tap(Find.ByType<TextField>());
        tester.Tap(Find.ByType<TextField>());
        Assert.Equal(0, tapCount);
    }

    [Theory(DisplayName = "TapRegion integration Tapping outside loses focus on desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void TapRegionIntegrationTappingOutsideLosesFocusOnDesktop(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode(debugLabel: "Test Node");
        AddTearDown(focusNode.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: SizedBox.Square(
                            dimension: 100.0,
                            child: new Opacity(
                                opacity: 0.5,
                                child: new TextField(
                                    autofocus: true,
                                    focusNode: focusNode,
                                    decoration: new InputDecoration(
                                        hintText: "Placeholder",
                                        border: new OutlineInputBorder()))))))));
        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        tester.TapAt(new Offset(10, 10));
        tester.Pump();

        Assert.False(focusNode.HasPrimaryFocus);
    }

    [Theory(DisplayName = "TapRegion integration Tapping outside doesn't lose focus on mobile")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void TapRegionIntegrationTappingOutsideDoesntLoseFocusOnMobile(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode(debugLabel: "Test Node");
        AddTearDown(focusNode.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: SizedBox.Square(
                            dimension: 100.0,
                            child: new Opacity(
                                opacity: 0.5,
                                child: new TextField(
                                    autofocus: true,
                                    focusNode: focusNode,
                                    decoration: new InputDecoration(
                                        hintText: "Placeholder",
                                        border: new OutlineInputBorder()))))))));
        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        tester.TapAt(new Offset(10, 10));
        tester.Pump();

        // Focus is lost on mobile browsers, but not mobile apps.
        Assert.True(focusNode.HasPrimaryFocus);
    }

    [Theory(DisplayName = "TapRegion integration Tapping on toolbar doesn't lose focus")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TapRegionIntegrationTappingOnToolbarDoesntLoseFocus(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode(debugLabel: "Test Node");
        TextEditingController controller = NewTextEditingController(text: "A B C");
        AddTearDown(focusNode.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: SizedBox.Square(
                            dimension: 100.0,
                            child: new Opacity(
                                opacity: 0.5,
                                child: new TextField(
                                    controller: controller,
                                    focusNode: focusNode,
                                    decoration: new InputDecoration(hintText: "Placeholder"))))))));

        // The selectWordsInRange with SelectionChangedCause.tap seems to be needed to show the toolbar.
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.RenderEditableObject.SelectWordsInRange(from: Offset.Zero, cause: SelectionChangedCause.Tap);

        Offset aPosition = TextOffsetToPosition(tester, 1);

        // Right clicking shows the menu.
        TestGesture gesture = tester.StartGesture(
            aPosition,
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        // Sanity check that the toolbar widget exists.
        Finds.OneWidget(Find.Text("Copy"));
        Assert.True(focusNode.HasPrimaryFocus);

        // Now tap on it to see if we lose focus.
        tester.Tap(Find.Text("Copy"));
        tester.PumpAndSettle();

        Assert.True(focusNode.HasPrimaryFocus);
    }

    [Theory(DisplayName = "TapRegion integration Tapping on input decorator doesn't lose focus")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TapRegionIntegrationTappingOnInputDecoratorDoesntLoseFocus(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode(debugLabel: "Test Node");
        AddTearDown(focusNode.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: SizedBox.Square(
                            dimension: 100.0,
                            child: new Opacity(
                                opacity: 0.5,
                                child: new TextField(
                                    autofocus: true,
                                    focusNode: focusNode,
                                    decoration: new InputDecoration(
                                        hintText: "Placeholder",
                                        border: new OutlineInputBorder()))))))));

        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        Rect decorationBox = tester.GetRect(Find.ByType<TextField>());
        // Tap just inside the decoration, but not inside the EditableText.
        tester.TapAt(decorationBox.TopLeft + new Offset(1, 1));
        tester.Pump();

        Assert.True(focusNode.HasPrimaryFocus);
    }

    // PointerDownEvents can't be trackpad events, apparently, so we skip that one.
    public static TheoryData<TargetPlatform, PointerDeviceKind> OnTapOutsideData()
    {
        var data = new TheoryData<TargetPlatform, PointerDeviceKind>();
        foreach (TargetPlatform platform in Enum.GetValues<TargetPlatform>())
        {
            foreach (PointerDeviceKind kind in Enum.GetValues<PointerDeviceKind>())
            {
                if (kind != PointerDeviceKind.Trackpad)
                {
                    data.Add(platform, kind);
                }
            }
        }

        return data;
    }

    [Theory(
        DisplayName = "TapRegion integration Default TextField handling of onTapOutside follows platform conventions")]
    [MemberData(nameof(OnTapOutsideData))]
    public void TapRegionIntegrationDefaultTextFieldHandlingOfOnTapOutsideFollowsPlatformConventions(
        TargetPlatform platform,
        PointerDeviceKind pointerDeviceKind)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode(debugLabel: "Test");
        AddTearDown(focusNode.Dispose);
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Column(children: [
                        new Text("Outside"),
                        new TextField(autofocus: true, focusNode: focusNode)
                    ]))));
        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(tester.GetCenter(finder), kind: pointerDeviceKind);
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.True(focusNode.HasPrimaryFocus);

        Click(Find.Text("Outside"));

        switch (pointerDeviceKind)
        {
            case PointerDeviceKind.Touch:
                switch (PlatformDefaults.TargetPlatform)
                {
                    case TargetPlatform.IOS:
                    case TargetPlatform.Android:
                    case TargetPlatform.Fuchsia:
                        Assert.True(focusNode.HasPrimaryFocus);
                        break;
                    case TargetPlatform.Linux:
                    case TargetPlatform.MacOS:
                    case TargetPlatform.Windows:
                        Assert.False(focusNode.HasPrimaryFocus);
                        break;
                }
                break;
            case PointerDeviceKind.Mouse:
            case PointerDeviceKind.Stylus:
            case PointerDeviceKind.InvertedStylus:
            case PointerDeviceKind.Trackpad:
            case PointerDeviceKind.Unknown:
                Assert.False(focusNode.HasPrimaryFocus);
                break;
        }
    }

    // Regression test for https://github.com/flutter/flutter/issues/87099
    [Fact(DisplayName = "TextField.autofocus should skip the element that never layout")]
    public void TextFieldAutofocusShouldSkipTheElementThatNeverLayout()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Navigator(
                        pages: [new APage(), new BPage()],
                        onPopPage: (route, result) =>
                        {
                            return false;
                        }))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Dialog interaction")]
    public void DialogInteraction()
    {
        FrameworkDartTester tester = Tester;
        Assert.False(tester.TestTextInput.IsVisible);

        var focusNode = new FocusNode(debugLabel: "Editable Text Node");
        AddTearDown(focusNode.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(focusNode: focusNode, autofocus: true)))));

        Assert.True(tester.TestTextInput.IsVisible);
        Assert.True(focusNode.HasPrimaryFocus);

        BuildContext context = tester.Element(Find.ByType<TextField>());

        MaterialDialogs.ShowDialog<object?>(
            context: context,
            builder: context => new SimpleDialog(title: new Text("Dialog")));

        tester.Pump();

        Assert.False(tester.TestTextInput.IsVisible);

        Navigator.Of(tester.Element(Find.Text("Dialog"))).Pop();
        tester.Pump();

        Assert.True(focusNode.HasPrimaryFocus);
        Assert.True(tester.TestTextInput.IsVisible);

        tester.PumpWidget(new Container());

        Assert.False(tester.TestTextInput.IsVisible);
    }

    [Fact(DisplayName = "Request focus shows keyboard")]
    public void RequestFocusShowsKeyboard()
    {
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode();
        AddTearDown(focusNode.Dispose);

        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextField(focusNode: focusNode)))));

        Assert.False(tester.TestTextInput.IsVisible);

        FocusScope.Of(tester.Element(Find.ByType<TextField>())).RequestFocus(focusNode);
        tester.Idle();

        Assert.True(tester.TestTextInput.IsVisible);

        tester.PumpWidget(new Container());

        Assert.False(tester.TestTextInput.IsVisible);
    }

    [Fact(DisplayName = "Autofocus shows keyboard")]
    public void AutofocusShowsKeyboard()
    {
        FrameworkDartTester tester = Tester;
        Assert.False(tester.TestTextInput.IsVisible);

        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextField(autofocus: true)))));

        Assert.True(tester.TestTextInput.IsVisible);

        tester.PumpWidget(new Container());

        Assert.False(tester.TestTextInput.IsVisible);
    }

    [Fact(DisplayName = "Tap shows keyboard")]
    public void TapShowsKeyboard()
    {
        FrameworkDartTester tester = Tester;
        Assert.False(tester.TestTextInput.IsVisible);

        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextField()))));

        Assert.False(tester.TestTextInput.IsVisible);

        tester.Tap(Find.ByType<TextField>());
        tester.Idle();

        Assert.True(tester.TestTextInput.IsVisible);
        // Prevent the gesture recognizer from recognizing the next tap as a
        // double-tap.
        tester.Pump(TimeSpan.FromSeconds(1));

        tester.TestTextInput.Hide();
        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        state.ConnectionClosed();

        Assert.False(tester.TestTextInput.IsVisible);

        tester.Tap(Find.ByType<TextField>());
        tester.Idle();

        Assert.True(tester.TestTextInput.IsVisible);

        tester.PumpWidget(new Container());

        Assert.False(tester.TestTextInput.IsVisible);
    }

    [Fact(DisplayName = "Focus triggers keep-alive")]
    public void FocusTriggersKeepAlive()
    {
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode();
        AddTearDown(focusNode.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new ListView(children: [
                        new TextField(focusNode: focusNode),
                        new Container(height: 1000.0)
                    ]))));

        Finds.OneWidget(Find.ByType<TextField>());
        Assert.False(tester.TestTextInput.IsVisible);

        FocusScope.Of(tester.Element(Find.ByType<TextField>())).RequestFocus(focusNode);
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextField>());
        Assert.True(tester.TestTextInput.IsVisible);

        tester.Drag(Find.ByType<TextField>(), new Offset(0.0, -1000.0));
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextField>(skipOffstage: false));
        Assert.True(tester.TestTextInput.IsVisible);

        focusNode.Unfocus();
        tester.Pump();

        Finds.Nothing(Find.ByType<TextField>());
        Assert.False(tester.TestTextInput.IsVisible);
    }

    [Fact(DisplayName = "Focus keep-alive works with GlobalKey reparenting")]
    public void FocusKeepAliveWorksWithGlobalKeyReparenting()
    {
        FrameworkDartTester tester = Tester;
        var focusNode = new FocusNode();
        AddTearDown(focusNode.Dispose);

        Widget MakeTest(string? prefix)
        {
            return new MaterialApp(
                home: new MaterialWidget(
                    child: new ListView(children: [
                        new TextField(focusNode: focusNode, decoration: new InputDecoration(prefixText: prefix)),
                        new Container(height: 1000.0)
                    ])));
        }

        tester.PumpWidget(MakeTest(null));
        FocusScope.Of(tester.Element(Find.ByType<TextField>())).RequestFocus(focusNode);
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextField>());
        tester.Drag(Find.ByType<TextField>(), new Offset(0.0, -1000.0));
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextField>(skipOffstage: false));
        tester.PumpWidget(MakeTest("test"));
        tester.Pump(); // in case the AutomaticKeepAlive widget thinks it needs a cleanup frame
        Finds.OneWidget(Find.ByType<TextField>(skipOffstage: false));
    }

    [Fact(DisplayName = "TextField with decoration:null")]
    public void TextFieldWithDecorationNull()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/16880
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(decoration: null, useDecoration: false)))));

        Assert.False(tester.TestTextInput.IsVisible);
        tester.Tap(Find.ByType<TextField>());
        tester.Idle();
        Assert.True(tester.TestTextInput.IsVisible);
    }

    [Fact(DisplayName = "Sibling FocusScopes")]
    public void SiblingFocusScopes()
    {
        FrameworkDartTester tester = Tester;
        Assert.False(tester.TestTextInput.IsVisible);

        var focusScopeNode0 = new FocusScopeNode();
        AddTearDown(focusScopeNode0.Dispose);
        var focusScopeNode1 = new FocusScopeNode();
        AddTearDown(focusScopeNode1.Dispose);

        Key textField0 = new UniqueKey();
        Key textField1 = new UniqueKey();

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: new Column(
                            mainAxisSize: MainAxisSize.Min,
                            children: [
                                new FocusScope(
                                    focusScopeNode: focusScopeNode0,
                                    child: new Builder(builder: context => new TextField(key: textField0))),
                                new FocusScope(
                                    focusScopeNode: focusScopeNode1,
                                    child: new Builder(builder: context => new TextField(key: textField1)))
                            ])))));

        Assert.False(tester.TestTextInput.IsVisible);

        tester.Tap(Find.ByKey(textField0));
        tester.Idle();
        Assert.True(tester.TestTextInput.IsVisible);

        tester.TestTextInput.Hide();
        Assert.False(tester.TestTextInput.IsVisible);

        tester.Tap(Find.ByKey(textField1));
        tester.Idle();
        Assert.True(tester.TestTextInput.IsVisible);

        tester.Tap(Find.ByKey(textField0));
        tester.Idle();
        Assert.True(tester.TestTextInput.IsVisible);

        tester.Tap(Find.ByKey(textField1));
        tester.Idle();
        Assert.True(tester.TestTextInput.IsVisible);

        tester.TestTextInput.Hide();
        Assert.False(tester.TestTextInput.IsVisible);

        tester.Tap(Find.ByKey(textField0));
        tester.Idle();
        Assert.True(tester.TestTextInput.IsVisible);

        tester.PumpWidget(new Container());
        Assert.False(tester.TestTextInput.IsVisible);
    }

    [Fact(DisplayName = "Sibling Navigators")]
    public void SiblingNavigators()
    {
        FrameworkDartTester tester = Tester;
        Assert.False(tester.TestTextInput.IsVisible);

        Key textField0 = new UniqueKey();
        Key textField1 = new UniqueKey();

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: new Column(children: [
                            new Expanded(
                                child: new Navigator(
                                    onGenerateRoute: settings =>
                                    {
                                        return new MaterialPageRoute<object?>(
                                            builder: context =>
                                            {
                                                return new TextField(key: textField0);
                                            },
                                            settings: settings);
                                    })),
                            new Expanded(
                                child: new Navigator(
                                    onGenerateRoute: settings =>
                                    {
                                        return new MaterialPageRoute<object?>(
                                            builder: context =>
                                            {
                                                return new TextField(key: textField1);
                                            },
                                            settings: settings);
                                    }))
                        ])))));

        Assert.False(tester.TestTextInput.IsVisible);

        tester.Tap(Find.ByKey(textField0));
        tester.Idle();
        Assert.True(tester.TestTextInput.IsVisible);

        tester.TestTextInput.Hide();
        Assert.False(tester.TestTextInput.IsVisible);

        tester.Tap(Find.ByKey(textField1));
        tester.Idle();
        Assert.True(tester.TestTextInput.IsVisible);

        tester.Tap(Find.ByKey(textField0));
        tester.Idle();
        Assert.True(tester.TestTextInput.IsVisible);

        tester.Tap(Find.ByKey(textField1));
        tester.Idle();
        Assert.True(tester.TestTextInput.IsVisible);

        tester.TestTextInput.Hide();
        Assert.False(tester.TestTextInput.IsVisible);

        tester.Tap(Find.ByKey(textField0));
        tester.Idle();
        Assert.True(tester.TestTextInput.IsVisible);

        tester.PumpWidget(new Container());
        Assert.False(tester.TestTextInput.IsVisible);
    }

    [Theory(
        DisplayName = "A Focused text-field will lose focus when clicking outside of its hitbox with a "
            + "mouse on desktop")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void AFocusedTextFieldWillLoseFocusWhenClickingOutsideOfItsHitboxWithAMouseOnDesktop(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var focusNodeA = new FocusNode();
        AddTearDown(focusNodeA.Dispose);
        var focusNodeB = new FocusNode();
        AddTearDown(focusNodeB.Dispose);

        Key key = new UniqueKey();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new ListView(children: [
                        new TextField(focusNode: focusNodeA),
                        new Container(key: key, height: 200),
                        new TextField(focusNode: focusNodeB)
                    ]))));

        TestGesture down1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<TextField>().First),
            kind: PointerDeviceKind.Mouse);
        tester.Pump();
        tester.PumpAndSettle();
        down1.Up();
        down1.RemovePointer();

        Assert.True(focusNodeA.HasFocus);
        Assert.False(focusNodeB.HasFocus);

        // Click on the container to not hit either text field.
        TestGesture down2 = tester.StartGesture(tester.GetCenter(Find.ByKey(key)), kind: PointerDeviceKind.Mouse);
        tester.Pump();
        tester.PumpAndSettle();
        down2.Up();
        down2.RemovePointer();

        Assert.False(focusNodeA.HasFocus);
        Assert.False(focusNodeB.HasFocus);

        // Second text field can still gain focus.
        TestGesture down3 = tester.StartGesture(
            tester.GetCenter(Find.ByType<TextField>().Last),
            kind: PointerDeviceKind.Mouse);
        tester.Pump();
        tester.PumpAndSettle();
        down3.Up();
        down3.RemovePointer();

        Assert.False(focusNodeA.HasFocus);
        Assert.True(focusNodeB.HasFocus);
    }

    [Theory(DisplayName = "A Focused text-field will not lose focus when clicking on its decoration")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void AFocusedTextFieldWillNotLoseFocusWhenClickingOnItsDecoration(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var focusNodeA = new FocusNode();
        AddTearDown(focusNodeA.Dispose);
        Key iconKey = new UniqueKey();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new ListView(children: [
                        new TextField(
                            focusNode: focusNodeA,
                            decoration: new InputDecoration(icon: new Icon(Icons.CopyAll, key: iconKey)))]))));

        TestGesture down1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<TextField>().First),
            kind: PointerDeviceKind.Mouse);
        tester.Pump();
        down1.RemovePointer();

        Assert.True(focusNodeA.HasFocus);

        // Click on the icon which has a different RO than the text field's focus node context
        TestGesture down2 = tester.StartGesture(tester.GetCenter(Find.ByKey(iconKey)), kind: PointerDeviceKind.Mouse);
        tester.Pump();
        tester.PumpAndSettle();
        down2.Up();
        down2.RemovePointer();

        Assert.True(focusNodeA.HasFocus);
    }

    [Theory(
        DisplayName = "A Focused text-field will lose focus when clicking outside of its hitbox with a "
            + "mouse on desktop after tab navigation")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void AFocusedTextFieldWillLoseFocusWhenClickingOutsideOfItsHitboxWithAMouseOnDesktopAfterTabNavigation(
        TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        var focusNodeA = new FocusNode(debugLabel: "A");
        AddTearDown(focusNodeA.Dispose);
        var focusNodeB = new FocusNode(debugLabel: "B");
        AddTearDown(focusNodeB.Dispose);

        Key key = new UniqueKey();

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new ListView(children: [
                        new TextField(),
                        new TextField(),
                        new TextField(focusNode: focusNodeA),
                        new Container(key: key, height: 200),
                        new TextField(focusNode: focusNodeB)
                    ]))));
        // Tab over to the 3rd text field.
        for (int i = 0; i < 3; i += 1)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.Tab);
            tester.Pump();
        }

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(tester.GetCenter(finder), kind: PointerDeviceKind.Mouse);
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.True(focusNodeA.HasFocus);
        Assert.False(focusNodeB.HasFocus);

        // Click on the container to not hit either text field.
        Click(Find.ByKey(key));
        tester.Pump();

        Assert.False(focusNodeA.HasFocus);
        Assert.False(focusNodeB.HasFocus);

        // Second text field can still gain focus.
        Click(Find.ByType<TextField>().Last);
        tester.Pump();

        Assert.False(focusNodeA.HasFocus);
        Assert.True(focusNodeB.HasFocus);
    }

    private sealed record APage : Page
    {
        public override Route CreateRoute(BuildContext context) => new PageRouteBuilder(
            settings: this,
            pageBuilder: (_, _, _) => new TextField(autofocus: true));
    }

    private sealed record BPage : Page
    {
        public override Route CreateRoute(BuildContext context) =>
            new PageRouteBuilder(settings: this, pageBuilder: (_, _, _) => new Text("B"));
    }
}
