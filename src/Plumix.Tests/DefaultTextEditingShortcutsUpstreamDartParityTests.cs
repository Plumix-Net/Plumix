using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/default_text_editing_shortcuts_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DefaultTextEditingShortcutsUpstreamDartParityTests
{
    private static readonly Color Blue = new Color(0xFF0000FF);

    private static readonly Color Grey = new Color(0xFF9E9E9E);

    private static Widget BuildSpyAboveEditableText(FocusNode editableFocusNode, FocusNode spyFocusNode)
    {
        var controller = new TextEditingController(text: "dummy text");

        return new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 201.0,
                height: 200.0,
                child: new ActionSpy(
                    focusNode: spyFocusNode,
                    child: new EditableText(
                        controller: controller,
                        showSelectionHandles: true,
                        autofocus: true,
                        focusNode: editableFocusNode,
                        style: new TextStyle(FontSize: 10.0),
                        textScaleFactor: 1.0,
                        cursorWidth: 0.0,
                        cursorColor: Blue,
                        backgroundCursorColor: Grey,
                        selectionControls: TestTextSelectionHandleControls.Instance,
                        keyboardType: TextInputType.Text,
                        maxLines: null,
                        textAlign: TextAlign.Left)))));
    }

    private readonly TargetPlatformVariant _iOS = TargetPlatformVariant.Only(TargetPlatform.IOS);

    private readonly FocusNode _editable = new FocusNode();

    private readonly FocusNode _spy = new FocusNode();

    [Theory(DisplayName = "iOS: do not handle delete/backspace events backspace with and without word modifier")]
    [InlineData(TargetPlatform.IOS)]
    public void BackspaceWithAndWithoutWordModifier(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());

        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: _editable, spyFocusNode: _spy));
        _editable.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        for (int altShiftState = 0; altShiftState < (1 << 2); altShiftState += 1)
        {
            bool alt = (altShiftState & 0x1) != 0;
            bool shift = (altShiftState & 0x2) != 0;
            WidgetsTestUtils.SendKeyCombination(
                tester,
                new SingleActivator(LogicalKeyboardKey.Backspace, alt: alt, shift: shift));
        }
        tester.Pump();

        Assert.Null(state.LastIntent);
    }

    [Theory(DisplayName = "iOS: do not handle delete/backspace events delete with and without word modifier")]
    [InlineData(TargetPlatform.IOS)]
    public void DeleteWithAndWithoutWordModifier(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());

        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: _editable, spyFocusNode: _spy));
        _editable.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        for (int altShiftState = 0; altShiftState < (1 << 2); altShiftState += 1)
        {
            bool alt = (altShiftState & 0x1) != 0;
            bool shift = (altShiftState & 0x2) != 0;
            WidgetsTestUtils.SendKeyCombination(
                tester,
                new SingleActivator(LogicalKeyboardKey.Delete, alt: alt, shift: shift));
        }
        tester.Pump();

        Assert.Null(state.LastIntent);
    }

    [Theory(DisplayName =
        "iOS: do not handle delete/backspace events Exception: deleting to line boundary is handled by the framework")]
    [InlineData(TargetPlatform.IOS)]
    public void ExceptionDeletingToLineBoundaryIsHandledByTheFramework(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());

        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: _editable, spyFocusNode: _spy));
        _editable.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        for (int keyState = 0; keyState < (1 << 2); keyState += 1)
        {
            bool shift = (keyState & 0x1) != 0;
            LogicalKeyboardKey key = (keyState & 0x2) != 0 ? LogicalKeyboardKey.Delete : LogicalKeyboardKey.Backspace;

            state.LastIntent = null;
            var activator = new SingleActivator(key, meta: true, shift: shift);
            WidgetsTestUtils.SendKeyCombination(tester, activator);
            tester.Pump();
            Assert.IsAssignableFrom<DeleteToLineBreakIntent>(state.LastIntent);
        }
    }

    private readonly TargetPlatformVariant _macOSOnly = TargetPlatformVariant.Only(TargetPlatform.MacOS);

    [Theory(DisplayName = "macOS does not accept shortcuts if focus under EditableText word modifier + arrowLeft")]
    [InlineData(TargetPlatform.MacOS)]
    public void WordModifierArrowLeft(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());
        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        editable.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, alt: true));
        tester.Pump();

        Assert.Null(state.LastIntent);
    }

    [Theory(DisplayName = "macOS does not accept shortcuts if focus under EditableText word modifier + arrowRight")]
    [InlineData(TargetPlatform.MacOS)]
    public void WordModifierArrowRight(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());
        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        editable.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, alt: true));
        tester.Pump();

        Assert.Null(state.LastIntent);
    }

    [Theory(DisplayName = "macOS does not accept shortcuts if focus under EditableText line modifier + arrowLeft")]
    [InlineData(TargetPlatform.MacOS)]
    public void LineModifierArrowLeft(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());
        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        editable.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, meta: true));
        tester.Pump();

        Assert.Null(state.LastIntent);
    }

    [Theory(DisplayName = "macOS does not accept shortcuts if focus under EditableText line modifier + arrowRight")]
    [InlineData(TargetPlatform.MacOS)]
    public void LineModifierArrowRight(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());
        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        editable.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, meta: true));
        tester.Pump();

        Assert.Null(state.LastIntent);
    }

    [Theory(DisplayName =
        "macOS does not accept shortcuts if focus under EditableText word modifier + arrow key movement")]
    [InlineData(TargetPlatform.MacOS)]
    public void WordModifierArrowKeyMovement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());
        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        editable.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, alt: true));
        tester.Pump();

        Assert.Null(state.LastIntent);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, alt: true));
        tester.Pump();
        Assert.Null(state.LastIntent);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, alt: true));
        tester.Pump();
        Assert.Null(state.LastIntent);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, alt: true));
        tester.Pump();
        Assert.Null(state.LastIntent);
    }

    [Theory(DisplayName =
        "macOS does not accept shortcuts if focus under EditableText line modifier + arrow key movement")]
    [InlineData(TargetPlatform.MacOS)]
    public void LineModifierArrowKeyMovement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());
        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        editable.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, meta: true));
        tester.Pump();
        Assert.Null(state.LastIntent);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, meta: true));
        tester.Pump();
        Assert.Null(state.LastIntent);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, meta: true));
        tester.Pump();
        Assert.Null(state.LastIntent);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, meta: true));
        tester.Pump();
        Assert.Null(state.LastIntent);
    }

    private readonly TargetPlatformVariant _macOSDoesAcceptShortcutsIfFocusAboveEditableTextMacOSOnly =
        TargetPlatformVariant.Only(
        TargetPlatform.MacOS);

    [Theory(DisplayName = "macOS does accept shortcuts if focus above EditableText word modifier + arrowLeft")]
    [InlineData(TargetPlatform.MacOS)]
    public void MacOSDoesAcceptShortcutsIfFocusAboveEditableTextWordModifierArrowLeft(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());
        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        spy.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, alt: true));
        tester.Pump();

        Assert.IsAssignableFrom<ExtendSelectionToNextWordBoundaryIntent>(state.LastIntent);
    }

    [Theory(DisplayName = "macOS does accept shortcuts if focus above EditableText word modifier + arrowRight")]
    [InlineData(TargetPlatform.MacOS)]
    public void MacOSDoesAcceptShortcutsIfFocusAboveEditableTextWordModifierArrowRight(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());
        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        spy.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, alt: true));
        tester.Pump();

        Assert.IsAssignableFrom<ExtendSelectionToNextWordBoundaryIntent>(state.LastIntent);
    }

    [Theory(DisplayName = "macOS does accept shortcuts if focus above EditableText line modifier + arrowLeft")]
    [InlineData(TargetPlatform.MacOS)]
    public void MacOSDoesAcceptShortcutsIfFocusAboveEditableTextLineModifierArrowLeft(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());
        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        spy.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, meta: true));
        tester.Pump();

        Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);
    }

    [Theory(DisplayName = "macOS does accept shortcuts if focus above EditableText line modifier + arrowRight")]
    [InlineData(TargetPlatform.MacOS)]
    public void MacOSDoesAcceptShortcutsIfFocusAboveEditableTextLineModifierArrowRight(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());
        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        spy.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, meta: true));
        tester.Pump();

        Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);
    }

    [Theory(DisplayName = "macOS does accept shortcuts if focus above EditableText word modifier + arrow key movement")]
    [InlineData(TargetPlatform.MacOS)]
    public void MacOSDoesAcceptShortcutsIfFocusAboveEditableTextWordModifierArrowKeyMovement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());
        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        spy.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, alt: true));
        tester.Pump();
        Assert.IsAssignableFrom<ExtendSelectionToNextWordBoundaryIntent>(state.LastIntent);

        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, alt: true));
        tester.Pump();
        Assert.IsAssignableFrom<ExtendSelectionToNextWordBoundaryIntent>(state.LastIntent);

        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, alt: true));
        tester.Pump();
        Assert.IsAssignableFrom<ExtendSelectionToNextWordBoundaryIntent>(state.LastIntent);

        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, alt: true));
        tester.Pump();
        Assert.IsAssignableFrom<ExtendSelectionToNextWordBoundaryIntent>(state.LastIntent);
    }

    [Theory(DisplayName = "macOS does accept shortcuts if focus above EditableText line modifier + arrow key movement")]
    [InlineData(TargetPlatform.MacOS)]
    public void MacOSDoesAcceptShortcutsIfFocusAboveEditableTextLineModifierArrowKeyMovement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        tester.TestTextInput.Unregister();
        tester.AddTearDown(() => tester.TestTextInput.Register());
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());
        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        spy.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, meta: true));
        tester.Pump();
        Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);

        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, meta: true));
        tester.Pump();
        Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);

        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, meta: true));
        tester.Pump();
        Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);

        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, meta: true));
        tester.Pump();
        Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);
    }

    [Theory(DisplayName = "Linux numpad shortcuts are triggered when numlock is locked")]
    [InlineData(TargetPlatform.Linux)]
    public void AreTriggeredWhenNumlockIsLocked(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());

        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        spy.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        // Lock NumLock.
        tester.SendKeyEvent(LogicalKeyboardKey.NumLock);
        Assert.True(HardwareKeyboard.Instance.LockModesEnabled.Contains(KeyboardLockMode.NumLock));

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad6, shift: true));
        Assert.IsAssignableFrom<ExtendSelectionByCharacterIntent>(state.LastIntent);
        Assert.True(((ExtendSelectionByCharacterIntent)state.LastIntent!).Forward);
        Assert.False(((ExtendSelectionByCharacterIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad4, shift: true));
        Assert.IsAssignableFrom<ExtendSelectionByCharacterIntent>(state.LastIntent);
        Assert.False(((ExtendSelectionByCharacterIntent)state.LastIntent!).Forward);
        Assert.False(((ExtendSelectionByCharacterIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad8, shift: true));
        Assert.IsAssignableFrom<ExtendSelectionVerticallyToAdjacentLineIntent>(state.LastIntent);
        Assert.False(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).Forward);
        Assert.False(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad2, shift: true));
        Assert.IsAssignableFrom<ExtendSelectionVerticallyToAdjacentLineIntent>(state.LastIntent);
        Assert.True(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).Forward);
        Assert.False(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad9, shift: true));
        Assert.IsAssignableFrom<ExtendSelectionVerticallyToAdjacentPageIntent>(state.LastIntent);
        Assert.False(((ExtendSelectionVerticallyToAdjacentPageIntent)state.LastIntent!).Forward);
        Assert.False(((ExtendSelectionVerticallyToAdjacentPageIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad3, shift: true));
        Assert.IsAssignableFrom<ExtendSelectionVerticallyToAdjacentPageIntent>(state.LastIntent);
        Assert.True(((ExtendSelectionVerticallyToAdjacentPageIntent)state.LastIntent!).Forward);
        Assert.False(((ExtendSelectionVerticallyToAdjacentPageIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad7, shift: true));
        Assert.IsAssignableFrom<ExtendSelectionVerticallyToAdjacentLineIntent>(state.LastIntent);
        Assert.False(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).Forward);
        Assert.False(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad1, shift: true));
        Assert.IsAssignableFrom<ExtendSelectionVerticallyToAdjacentLineIntent>(state.LastIntent);
        Assert.True(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).Forward);
        Assert.False(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.NumpadDecimal, shift: true));
        Assert.IsAssignableFrom<DeleteCharacterIntent>(state.LastIntent);
        Assert.True(((DeleteCharacterIntent)state.LastIntent!).Forward);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.Numpad6, shift: true, control: true));
        Assert.IsAssignableFrom<ExtendSelectionToNextWordBoundaryIntent>(state.LastIntent);
        Assert.True(((ExtendSelectionToNextWordBoundaryIntent)state.LastIntent!).Forward);
        Assert.False(((ExtendSelectionToNextWordBoundaryIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.Numpad4, shift: true, control: true));
        Assert.IsAssignableFrom<ExtendSelectionToNextWordBoundaryIntent>(state.LastIntent);
        Assert.False(((ExtendSelectionToNextWordBoundaryIntent)state.LastIntent!).Forward);
        Assert.False(((ExtendSelectionToNextWordBoundaryIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.Numpad8, shift: true, control: true));
        Assert.IsAssignableFrom<ExtendSelectionToNextParagraphBoundaryIntent>(state.LastIntent);
        Assert.False(((ExtendSelectionToNextParagraphBoundaryIntent)state.LastIntent!).Forward);
        Assert.False(((ExtendSelectionToNextParagraphBoundaryIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.Numpad2, shift: true, control: true));
        Assert.IsAssignableFrom<ExtendSelectionToNextParagraphBoundaryIntent>(state.LastIntent);
        Assert.True(((ExtendSelectionToNextParagraphBoundaryIntent)state.LastIntent!).Forward);
        Assert.False(((ExtendSelectionToNextParagraphBoundaryIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.NumpadDecimal, shift: true, control: true));
        Assert.IsAssignableFrom<DeleteToNextWordBoundaryIntent>(state.LastIntent);
        Assert.True(((DeleteToNextWordBoundaryIntent)state.LastIntent!).Forward);
    }

    [Theory(DisplayName = "Linux numpad shortcuts are triggered when numlock is unlocked")]
    [InlineData(TargetPlatform.Linux)]
    public void AreTriggeredWhenNumlockIsUnlocked(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());

        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        spy.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        // Verify that NumLock is unlocked.
        Assert.False(HardwareKeyboard.Instance.LockModesEnabled.Contains(KeyboardLockMode.NumLock));

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad6));
        Assert.IsAssignableFrom<ExtendSelectionByCharacterIntent>(state.LastIntent);
        Assert.True(((ExtendSelectionByCharacterIntent)state.LastIntent!).Forward);
        Assert.True(((ExtendSelectionByCharacterIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad4));
        Assert.IsAssignableFrom<ExtendSelectionByCharacterIntent>(state.LastIntent);
        Assert.False(((ExtendSelectionByCharacterIntent)state.LastIntent!).Forward);
        Assert.True(((ExtendSelectionByCharacterIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad8));
        Assert.IsAssignableFrom<ExtendSelectionVerticallyToAdjacentLineIntent>(state.LastIntent);
        Assert.False(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).Forward);
        Assert.True(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad2));
        Assert.IsAssignableFrom<ExtendSelectionVerticallyToAdjacentLineIntent>(state.LastIntent);
        Assert.True(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).Forward);
        Assert.True(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad9));
        Assert.IsAssignableFrom<ExtendSelectionVerticallyToAdjacentPageIntent>(state.LastIntent);
        Assert.False(((ExtendSelectionVerticallyToAdjacentPageIntent)state.LastIntent!).Forward);
        Assert.True(((ExtendSelectionVerticallyToAdjacentPageIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad3));
        Assert.IsAssignableFrom<ExtendSelectionVerticallyToAdjacentPageIntent>(state.LastIntent);
        Assert.True(((ExtendSelectionVerticallyToAdjacentPageIntent)state.LastIntent!).Forward);
        Assert.True(((ExtendSelectionVerticallyToAdjacentPageIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad7));
        Assert.IsAssignableFrom<ExtendSelectionVerticallyToAdjacentLineIntent>(state.LastIntent);
        Assert.False(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).Forward);
        Assert.True(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad1));
        Assert.IsAssignableFrom<ExtendSelectionVerticallyToAdjacentLineIntent>(state.LastIntent);
        Assert.True(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).Forward);
        Assert.True(((ExtendSelectionVerticallyToAdjacentLineIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.NumpadDecimal));
        Assert.IsAssignableFrom<DeleteCharacterIntent>(state.LastIntent);
        Assert.True(((DeleteCharacterIntent)state.LastIntent!).Forward);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad6, control: true));
        Assert.IsAssignableFrom<ExtendSelectionToNextWordBoundaryIntent>(state.LastIntent);
        Assert.True(((ExtendSelectionToNextWordBoundaryIntent)state.LastIntent!).Forward);
        Assert.True(((ExtendSelectionToNextWordBoundaryIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad4, control: true));
        Assert.IsAssignableFrom<ExtendSelectionToNextWordBoundaryIntent>(state.LastIntent);
        Assert.False(((ExtendSelectionToNextWordBoundaryIntent)state.LastIntent!).Forward);
        Assert.True(((ExtendSelectionToNextWordBoundaryIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad8, control: true));
        Assert.IsAssignableFrom<ExtendSelectionToNextParagraphBoundaryIntent>(state.LastIntent);
        Assert.False(((ExtendSelectionToNextParagraphBoundaryIntent)state.LastIntent!).Forward);
        Assert.True(((ExtendSelectionToNextParagraphBoundaryIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad2, control: true));
        Assert.IsAssignableFrom<ExtendSelectionToNextParagraphBoundaryIntent>(state.LastIntent);
        Assert.True(((ExtendSelectionToNextParagraphBoundaryIntent)state.LastIntent!).Forward);
        Assert.True(((ExtendSelectionToNextParagraphBoundaryIntent)state.LastIntent!).CollapseSelection);

        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.NumpadDecimal, control: true));
        Assert.IsAssignableFrom<DeleteToNextWordBoundaryIntent>(state.LastIntent);
        Assert.True(((DeleteToNextWordBoundaryIntent)state.LastIntent!).Forward);
    }

    [Theory(DisplayName = "Linux numpad shortcuts update the editable text content when triggered on non-web")]
    [InlineData(TargetPlatform.Linux)]
    public void UpdateTheEditableTextContentWhenTriggeredOnNonWeb(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var focusNode = new FocusNode();
        tester.AddTearDown(() => focusNode.Dispose());
        var controller = new TextEditingController(text: "Flutter");
        tester.AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new EditableText(
                controller: controller,
                autofocus: true,
                focusNode: focusNode,
                style: new TextStyle(FontSize: 10.0),
                cursorColor: Blue,
                backgroundCursorColor: Grey))));

        // Verify that NumLock is unlocked.
        Assert.False(HardwareKeyboard.Instance.LockModesEnabled.Contains(KeyboardLockMode.NumLock));

        tester.EnterText(Find.ByType<EditableText>(), "Flutter");
        Assert.Equal(7, controller.Selection.End);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Numpad4));
        // Verify the cursor moved to the left (numpad4).
        Assert.Equal(6, controller.Selection.End);
    }

    [Theory(DisplayName = "Home and end keys on Android and Windows")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void HomeAndEndKeysOnAndroidAndWindows(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());

        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        spy.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        // Press home.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Home));
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Null(state.LastIntent);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Windows:
            {
                Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);
                Assert.False(((ExtendSelectionToLineBreakIntent)state.LastIntent!).Forward);
                Assert.True(((ExtendSelectionToLineBreakIntent)state.LastIntent!).CollapseSelection);
                Assert.True(((ExtendSelectionToLineBreakIntent)state.LastIntent!).ContinuesAtWrap);
                break;
            }
            case TargetPlatform.Linux:
            {
                Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);
                Assert.False(((ExtendSelectionToLineBreakIntent)state.LastIntent!).Forward);
                Assert.True(((ExtendSelectionToLineBreakIntent)state.LastIntent!).CollapseSelection);
                Assert.False(((ExtendSelectionToLineBreakIntent)state.LastIntent!).ContinuesAtWrap);
                break;
            }
        }

        // Press end.
        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.End));
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Null(state.LastIntent);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Windows:
            {
                Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);
                Assert.True(((ExtendSelectionToLineBreakIntent)state.LastIntent!).Forward);
                Assert.True(((ExtendSelectionToLineBreakIntent)state.LastIntent!).CollapseSelection);
                Assert.True(((ExtendSelectionToLineBreakIntent)state.LastIntent!).ContinuesAtWrap);
                break;
            }
            case TargetPlatform.Linux:
            {
                Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);
                Assert.True(((ExtendSelectionToLineBreakIntent)state.LastIntent!).Forward);
                Assert.True(((ExtendSelectionToLineBreakIntent)state.LastIntent!).CollapseSelection);
                Assert.False(((ExtendSelectionToLineBreakIntent)state.LastIntent!).ContinuesAtWrap);
                break;
            }
        }

        // Press home + shift.
        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Home, shift: true));
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.IsAssignableFrom<ExpandSelectionToDocumentBoundaryIntent>(state.LastIntent);
                Assert.False(((ExpandSelectionToDocumentBoundaryIntent)state.LastIntent!).Forward);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Windows:
            {
                Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);
                Assert.False(((ExtendSelectionToLineBreakIntent)state.LastIntent!).Forward);
                Assert.False(((ExtendSelectionToLineBreakIntent)state.LastIntent!).CollapseSelection);
                Assert.True(((ExtendSelectionToLineBreakIntent)state.LastIntent!).ContinuesAtWrap);
                break;
            }
            case TargetPlatform.Linux:
            {
                Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);
                Assert.False(((ExtendSelectionToLineBreakIntent)state.LastIntent!).Forward);
                Assert.False(((ExtendSelectionToLineBreakIntent)state.LastIntent!).CollapseSelection);
                Assert.False(((ExtendSelectionToLineBreakIntent)state.LastIntent!).ContinuesAtWrap);
                break;
            }
        }

        // Press end + shift.
        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.End, shift: true));
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.IsAssignableFrom<ExpandSelectionToDocumentBoundaryIntent>(state.LastIntent);
                Assert.True(((ExpandSelectionToDocumentBoundaryIntent)state.LastIntent!).Forward);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Windows:
            {
                Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);
                Assert.True(((ExtendSelectionToLineBreakIntent)state.LastIntent!).Forward);
                Assert.False(((ExtendSelectionToLineBreakIntent)state.LastIntent!).CollapseSelection);
                Assert.True(((ExtendSelectionToLineBreakIntent)state.LastIntent!).ContinuesAtWrap);
                break;
            }
            case TargetPlatform.Linux:
            {
                Assert.IsAssignableFrom<ExtendSelectionToLineBreakIntent>(state.LastIntent);
                Assert.True(((ExtendSelectionToLineBreakIntent)state.LastIntent!).Forward);
                Assert.False(((ExtendSelectionToLineBreakIntent)state.LastIntent!).CollapseSelection);
                Assert.False(((ExtendSelectionToLineBreakIntent)state.LastIntent!).ContinuesAtWrap);
                break;
            }
        }

        // Press home + control.
        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Home, control: true));
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Null(state.LastIntent);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.IsAssignableFrom<ExtendSelectionToDocumentBoundaryIntent>(state.LastIntent);
                Assert.False(((ExtendSelectionToDocumentBoundaryIntent)state.LastIntent!).Forward);
                Assert.True(((ExtendSelectionToDocumentBoundaryIntent)state.LastIntent!).CollapseSelection);
                break;
            }
        }

        // Press end + control.
        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.End, control: true));
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Null(state.LastIntent);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.IsAssignableFrom<ExtendSelectionToDocumentBoundaryIntent>(state.LastIntent);
                Assert.True(((ExtendSelectionToDocumentBoundaryIntent)state.LastIntent!).Forward);
                Assert.True(((ExtendSelectionToDocumentBoundaryIntent)state.LastIntent!).CollapseSelection);
                break;
            }
        }

        // Press home + control + shift.
        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.Home, control: true, shift: true));
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Null(state.LastIntent);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.IsAssignableFrom<ExtendSelectionToDocumentBoundaryIntent>(state.LastIntent);
                Assert.False(((ExtendSelectionToDocumentBoundaryIntent)state.LastIntent!).Forward);
                Assert.False(((ExtendSelectionToDocumentBoundaryIntent)state.LastIntent!).CollapseSelection);
                break;
            }
        }

        // Press end + control + shift.
        state.LastIntent = null;
        WidgetsTestUtils.SendKeyCombination(
            tester,
            new SingleActivator(LogicalKeyboardKey.End, control: true, shift: true));
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
            {
                Assert.Null(state.LastIntent);
                break;
            }
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
            {
                Assert.IsAssignableFrom<ExtendSelectionToDocumentBoundaryIntent>(state.LastIntent);
                Assert.True(((ExtendSelectionToDocumentBoundaryIntent)state.LastIntent!).Forward);
                Assert.False(((ExtendSelectionToDocumentBoundaryIntent)state.LastIntent!).CollapseSelection);
                break;
            }
        }
    }

    [Theory(DisplayName = "Clipboard shortcuts (Xerox/Apple)")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Android)]
    public void ClipboardShortcutsXeroxApple(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());

        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        spy.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        // Press ^X.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyX, control: true));
        Assert.IsAssignableFrom<CopySelectionTextIntent>(state.LastIntent);
        Assert.True(((CopySelectionTextIntent)state.LastIntent!).CollapseSelection);

        // Press ^C.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyC, control: true));
        Assert.IsAssignableFrom<CopySelectionTextIntent>(state.LastIntent);
        Assert.False(((CopySelectionTextIntent)state.LastIntent!).CollapseSelection);

        // Press ^V.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.KeyV, control: true));
        Assert.IsAssignableFrom<PasteTextIntent>(state.LastIntent);
    }

    [Theory(DisplayName = "Clipboard shortcuts (IBM CUA)")]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Android)]
    public void ClipboardShortcutsIBMCUA(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var editable = new FocusNode();
        tester.AddTearDown(() => editable.Dispose());
        var spy = new FocusNode();
        tester.AddTearDown(() => spy.Dispose());

        tester.PumpWidget(BuildSpyAboveEditableText(editableFocusNode: editable, spyFocusNode: spy));
        spy.RequestFocus();
        tester.Pump();
        ActionSpyState state = tester.State<ActionSpyState>(Find.ByType<ActionSpy>());

        // Press Shift-Delete.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Delete, shift: true));
        Assert.IsAssignableFrom<CopySelectionTextIntent>(state.LastIntent);
        Assert.True(((CopySelectionTextIntent)state.LastIntent!).CollapseSelection);

        // Press Ctrl-Insert.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Insert, control: true));
        Assert.IsAssignableFrom<CopySelectionTextIntent>(state.LastIntent);
        Assert.False(((CopySelectionTextIntent)state.LastIntent!).CollapseSelection);

        // Press Shift-Insert.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.Insert, shift: true));
        Assert.IsAssignableFrom<PasteTextIntent>(state.LastIntent);
    }

    private sealed class ActionSpy : StatefulWidget
    {
        public FocusNode FocusNode { get; }

        public Widget Child { get; }

        public ActionSpy(FocusNode focusNode, Widget child, Key? key = null) : base(key: key)
        {
            FocusNode = focusNode;
            Child = child;
        }

        public override State CreateState() => new ActionSpyState();
    }

    private sealed class ActionSpyState : State<ActionSpy>
    {
        public Intent? LastIntent { get; set; }

        private Dictionary<Type, FlutterAction>? _lazyActions;

        private Dictionary<Type, FlutterAction> _actions => _lazyActions ??= new Dictionary<Type, FlutterAction>
        {
            [typeof(ExtendSelectionByCharacterIntent)] = new CallbackAction<ExtendSelectionByCharacterIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(ExtendSelectionToNextWordBoundaryIntent)] =
                new CallbackAction<ExtendSelectionToNextWordBoundaryIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(ExtendSelectionToLineBreakIntent)] = new CallbackAction<ExtendSelectionToLineBreakIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(ExpandSelectionToLineBreakIntent)] = new CallbackAction<ExpandSelectionToLineBreakIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(ExpandSelectionToDocumentBoundaryIntent)] =
                new CallbackAction<ExpandSelectionToDocumentBoundaryIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(ExtendSelectionVerticallyToAdjacentLineIntent)] =
                new CallbackAction<ExtendSelectionVerticallyToAdjacentLineIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(ExtendSelectionToDocumentBoundaryIntent)] =
                new CallbackAction<ExtendSelectionToDocumentBoundaryIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(ExtendSelectionToNextWordBoundaryOrCaretLocationIntent)] =
                new CallbackAction<ExtendSelectionToNextWordBoundaryOrCaretLocationIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(ExtendSelectionToNextParagraphBoundaryIntent)] =
                new CallbackAction<ExtendSelectionToNextParagraphBoundaryIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(ExtendSelectionVerticallyToAdjacentPageIntent)] =
                new CallbackAction<ExtendSelectionVerticallyToAdjacentPageIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(DeleteToLineBreakIntent)] = new CallbackAction<DeleteToLineBreakIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(DeleteToNextWordBoundaryIntent)] = new CallbackAction<DeleteToNextWordBoundaryIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(DeleteCharacterIntent)] = new CallbackAction<DeleteCharacterIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(CopySelectionTextIntent)] = new CallbackAction<CopySelectionTextIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
            [typeof(PasteTextIntent)] = new CallbackAction<PasteTextIntent>(
                onInvoke: p => { CaptureIntent(p); return null; }),
        };

        private void CaptureIntent(Intent intent)
        {
            LastIntent = intent;
        }

        public override Widget Build(BuildContext context)
        {
            return new Actions(actions: _actions, child: new Focus(focusNode: Widget.FocusNode, child: Widget.Child));
        }
    }
}
