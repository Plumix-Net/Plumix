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
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/selection_area_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SelectionAreaUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Does not crash when long pressing on padding after dragging")]
    public void DoesNotCrashWhenLongPressingOnPaddingAfterDragging()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/123378
        tester.PumpWidget(new MaterialApp(
            color: new Color(0xFF2196F3),
            title: "Demo",
            home: new Scaffold(body: new SelectionArea(child: new Padding(
                EdgeInsets.All(100.0),
                child: new Text("Hello World"))))));
        TestGesture dragging = tester.StartGesture(new Offset(10, 10), PointerDeviceKind.Touch);
        tester.Pump(Ms(500));
        dragging.MoveTo(new Offset(90, 90));
        dragging.Up();

        TestGesture longpress = tester.StartGesture(new Offset(20, 20), PointerDeviceKind.Touch);
        tester.Pump(Ms(500));
        longpress.Up();

        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/111370
    // skip: isBrowser
    [Fact(DisplayName = "Handle is correctly transformed when the text is inside of a FittedBox ")]
    public void HandleIsCorrectlyTransformedWhenTheTextIsInsideOfAFittedBox()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        Key textKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            color: new Color(0xFF2196F3),
            home: new Scaffold(body: new SelectionArea(child: new SizedBox(
                height: 100,
                child: new FittedBox(fit: BoxFit.Fill, child: new Text("test", key: textKey)))))));

        TestGesture longpress = tester.StartGesture(tester.GetCenter(Find.ByType<Text>()), PointerDeviceKind.Touch);
        tester.Pump(Ms(500));
        longpress.Up();

        // Text box is scaled by 5.
        RenderBox textBox = tester.FirstRenderObject<RenderBox>(Find.ByKey(textKey));
        Assert.Equal(20.0, textBox.Size.Height);
        Offset textPoint = textBox.LocalToGlobal(new Offset(0, 20));
        Assert.Equal(new Offset(0, 100), textPoint);

        // Find handles and verify their sizes.
        Finds.OneWidget(Find.ByType<Overlay>());
        Finds.NWidgets(Find.Descendant(of: Find.ByType<Overlay>(), matching: Find.ByType<CustomPaint>()), 2);
        IEnumerable<RenderBox> handles = tester.RenderObjectList<RenderBox>(Find.Descendant(
            of: Find.ByType<Overlay>(),
            matching: Find.ByType<CustomPaint>()));

        // The handle height is determined by the formula:
        // textLineHeight + _kSelectionHandleRadius * 2 - _kSelectionHandleOverlap .
        // The text line height will be the value of the fontSize.
        // The constant _kSelectionHandleRadius has the value of 6.
        // The constant _kSelectionHandleOverlap has the value of 1.5.
        // The handle height before scaling is 20.0 + 6 * 2 - 1.5 = 30.5.
        double handleHeightBeforeScaling = handles.First().Size.Height;
        Assert.Equal(30.5, handleHeightBeforeScaling);

        Offset handleHeightAfterScaling = handles.First().LocalToGlobal(new Offset(0, 30.5))
            - handles.First().LocalToGlobal(Offset.Zero);

        // The handle height after scaling is  30.5 * 5 = 152.5
        Assert.Equal(new Offset(0.0, 152.5), handleHeightAfterScaling);
    }

    // skip: kIsWeb
    [Fact(DisplayName = "builds the default context menu by default")]
    public void BuildsTheDefaultContextMenuByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new SelectionArea(
            focusNode: focusNode,
            child: new Text("How are you?"))));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<AdaptiveTextSelectionToolbar>());

        // Show the toolbar by longpressing.
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(paragraph1, 6),
            PointerDeviceKind.Touch); // at the 'r'
        tester.Pump(Ms(500));
        // `are` is selected.
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph1.Selections[0]);

        gesture.Up();
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<AdaptiveTextSelectionToolbar>());
    }

    // skip: kIsWeb
    [Fact(DisplayName = "builds a custom context menu if provided")]
    public void BuildsACustomContextMenuIfProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new SelectionArea(
            focusNode: focusNode,
            contextMenuBuilder: (_, _) =>
            {
                return new Placeholder(key: key);
            },
            child: new Text("How are you?"))));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<AdaptiveTextSelectionToolbar>());
        Finds.Nothing(Find.ByKey(key));

        // Show the toolbar by longpressing.
        RenderParagraph paragraph1 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(paragraph1, 6),
            PointerDeviceKind.Touch); // at the 'r'
        tester.Pump(Ms(500));
        // `are` is selected.
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph1.Selections[0]);

        gesture.Up();
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<AdaptiveTextSelectionToolbar>());
        Finds.OneWidget(Find.ByKey(key));
    }

    // skip: kIsWeb
    [Theory(DisplayName = "Text processing actions are added to the toolbar")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TextProcessingActionsAreAddedToTheToolbar(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var mockProcessTextHandler = new MockProcessTextHandler();
        AddTearDown(mockProcessTextHandler.Dispose);

        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new SelectionArea(
            focusNode: focusNode,
            child: new Text("How are you?"))));
        tester.PumpAndSettle();

        Finds.Nothing(Find.ByType<AdaptiveTextSelectionToolbar>());

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, 6),
            PointerDeviceKind.Touch); // at the 'r'
        tester.Pump(Ms(500));
        // `are` is selected.
        Assert.Equal(new TextSelection(BaseOffset: 4, ExtentOffset: 7), paragraph.Selections[0]);

        gesture.Up();
        tester.PumpAndSettle();

        // The toolbar is visible.
        Finds.OneWidget(Find.ByType<AdaptiveTextSelectionToolbar>());

        // The text processing actions are visible on Android only.
        bool areTextActionsSupported = PlatformDefaults.TargetPlatform == TargetPlatform.Android;
        if (areTextActionsSupported)
        {
            Finds.OneWidget(Find.Text(MockProcessTextHandler.FakeAction1Label));
        }
        else
        {
            Finds.Nothing(Find.Text(MockProcessTextHandler.FakeAction1Label));
        }
        if (areTextActionsSupported)
        {
            Finds.OneWidget(Find.Text(MockProcessTextHandler.FakeAction2Label));
        }
        else
        {
            Finds.Nothing(Find.Text(MockProcessTextHandler.FakeAction2Label));
        }
    }

    [Fact(DisplayName = "onSelectionChange is called when the selection changes")]
    public void OnSelectionChangeIsCalledWhenTheSelectionChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        SelectedContent? content = null;

        tester.PumpWidget(new MaterialApp(home: new SelectionArea(
            child: new Text("How are you"),
            onSelectionChanged: selectedContent => content = selectedContent)));
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("How are you"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(paragraph, 4), kind: PointerDeviceKind.Mouse);
        Assert.Null(content);
        tester.Pump();

        gesture.MoveTo(TextOffsetToPosition(paragraph, 7));
        gesture.Up();
        tester.Pump();
        Assert.NotNull(content);
        Assert.Equal("are", content!.PlainText);

        // Backwards selection.
        gesture.Down(TextOffsetToPosition(paragraph, 3));
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        Assert.NotNull(content);
        Assert.Equal("", content!.PlainText);

        gesture.Down(TextOffsetToPosition(paragraph, 3));
        tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(paragraph, 0));
        gesture.Up();
        tester.Pump();
        Assert.NotNull(content);
        Assert.Equal("How", content!.PlainText);
    }

    // skip: kIsWeb
    [Theory(DisplayName = "stopping drag of end handle will show the toolbar")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void StoppingDragOfEndHandleWillShowTheToolbar(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        // Regression test for https://github.com/flutter/flutter/issues/119314
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Padding(
                EdgeInsets.Only(top: 64),
                child: new Column(children: [
                    new Text("How are you?"),
                    new SelectionArea(focusNode: focusNode, child: new Text("Good, and you?")),
                    new Text("Fine, thank you.")
                ])))));
        tester.PumpAndSettle();
        RenderParagraph paragraph2 = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("Good, and you?"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(paragraph2, 7),
            PointerDeviceKind.Touch); // at the 'a'
        tester.Pump(Ms(500));
        gesture.Up();
        IReadOnlyList<TextBox> boxes = paragraph2.GetBoxesForSelection(paragraph2.Selections[0]);
        Assert.Equal(1, boxes.Count);
        tester.PumpAndSettle();
        // There is a selection now.
        // We check the presence of the copy button to make sure the selection toolbar
        // is showing.
        Finds.OneWidget(Find.Text("Copy"));

        // This is the position of the selection handle displayed at the end.
        Offset handlePos = paragraph2.LocalToGlobal(boxes[0].ToRect().BottomRight);
        gesture.Down(handlePos);
        gesture.MoveTo(TextOffsetToPosition(paragraph2, 11) + new Offset(0, paragraph2.Size.Height / 2));
        tester.Pump();

        gesture.Up();
        tester.Pump();

        // After lifting the finger up, the selection toolbar should be showing again.
        Finds.OneWidget(Find.Text("Copy"));
    }

    // skip: kIsWeb
    [Fact(DisplayName = "Can only drag one selection handle at a time on iOS")]
    public void CanOnlyDragOneSelectionHandleAtATimeOnIOS()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Padding(
                EdgeInsets.Only(top: 64),
                child: new Center(child: new SelectionArea(
                    focusNode: focusNode,
                    child: new Text("one two three four five")))))));
        tester.PumpAndSettle();
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("one two three four five"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, 11),
            PointerDeviceKind.Touch); // at the 'e'.
        tester.Pump(Ms(500));
        gesture.Up();
        tester.PumpAndSettle();
        IReadOnlyList<TextBox> boxes = paragraph.GetBoxesForSelection(paragraph.Selections[0]);
        Assert.Equal(1, boxes.Count);
        tester.PumpAndSettle();
        // There is a selection now.
        Assert.Equal(1, paragraph.Selections.Count);
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 13), paragraph.Selections[0]);

        // This is the position of the selection handle displayed at the end.
        Offset endHandlePos = paragraph.LocalToGlobal(boxes[0].ToRect().BottomRight);
        gesture.Down(endHandlePos);
        gesture.MoveTo(TextOffsetToPosition(paragraph, 22) + new Offset(0, paragraph.Size.Height / 2));
        tester.PumpAndSettle();

        Assert.Equal(1, paragraph.Selections.Count);
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 22), paragraph.Selections[0]);

        // Attempt to move the start handle while still touching the end handle.
        Offset startHandlePos = paragraph.LocalToGlobal(boxes[0].ToRect().BottomLeft);
        TestGesture startHandleGesture = tester.StartGesture(startHandlePos, PointerDeviceKind.Touch);
        tester.Pump();
        startHandleGesture.MoveTo(TextOffsetToPosition(paragraph, 0) + new Offset(0, paragraph.Size.Height / 2));
        tester.Pump();
        gesture.Up();
        startHandleGesture.Up();
        tester.PumpAndSettle();
        // Selection should not change when dragging start handle.
        Assert.Equal(1, paragraph.Selections.Count);
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 22), paragraph.Selections[0]);
    }

    // skip: kIsWeb
    [Fact(DisplayName = "Can drag both selection handles at a time on Android")]
    public void CanDragBothSelectionHandlesAtATimeOnAndroid()
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Padding(
                EdgeInsets.Only(top: 64),
                child: new Center(child: new SelectionArea(
                    focusNode: focusNode,
                    child: new Text("one two three four five")))))));
        tester.PumpAndSettle();
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Descendant(
            of: Find.Text("one two three four five"),
            matching: Find.ByType<RichText>()));
        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(paragraph, 11),
            PointerDeviceKind.Touch); // at the 'e'.
        tester.Pump(Ms(500));
        gesture.Up();
        tester.PumpAndSettle();
        IReadOnlyList<TextBox> boxes = paragraph.GetBoxesForSelection(paragraph.Selections[0]);
        Assert.Equal(1, boxes.Count);
        tester.PumpAndSettle();
        // There is a selection now.
        Assert.Equal(1, paragraph.Selections.Count);
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 13), paragraph.Selections[0]);

        // This is the position of the selection handle displayed at the end.
        Offset endHandlePos = paragraph.LocalToGlobal(boxes[0].ToRect().BottomRight);
        gesture.Down(endHandlePos);
        gesture.MoveTo(TextOffsetToPosition(paragraph, 22) + new Offset(0, paragraph.Size.Height / 2));
        tester.PumpAndSettle();

        Assert.Equal(1, paragraph.Selections.Count);
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 22), paragraph.Selections[0]);

        // Attempt to move the start handle while still touching the end handle.
        Offset startHandlePos = paragraph.LocalToGlobal(boxes[0].ToRect().BottomLeft);
        TestGesture startHandleGesture = tester.StartGesture(startHandlePos, PointerDeviceKind.Touch);
        tester.Pump();
        startHandleGesture.MoveTo(TextOffsetToPosition(paragraph, 0) + new Offset(0, paragraph.Size.Height / 2));
        tester.Pump();
        gesture.Up();
        startHandleGesture.Up();
        tester.PumpAndSettle();
        // Selection changes when dragging start handle.
        Assert.Equal(1, paragraph.Selections.Count);
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 22), paragraph.Selections[0]);
    }

    private static Offset TextOffsetToPosition(RenderParagraph paragraph, int offset)
    {
        var caret = Rect.FromLTWH(0.0, 0.0, 2.0, 20.0);
        Offset localOffset = paragraph.GetOffsetForCaret(new TextPosition(Offset: offset), caret);
        return paragraph.LocalToGlobal(localOffset);
    }
}
