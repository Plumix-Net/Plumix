using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/editable_text_shortcuts_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class EditableTextShortcutsUpstreamDartParityTests
{
    private readonly MockClipboard _mockClipboard = new MockClipboard();

    private void SetUp()
    {
        SystemChannels.Platform.SetMockMethodCallHandler(_mockClipboard.HandleMethodCall);
        Clipboard.SetData(new ClipboardData(text: "empty")).Await();
    }

    private void TearDown()
    {
        SystemChannels.Platform.SetMockMethodCallHandler(null);
    }

    private const string TestText = "Now is the time for\n"
        + "all good people\n"
        + "to come to the aid\n"
        + "of their country.";

    private const string TestCluster = "👨\u200d👩\u200d👦👨\u200d👩\u200d👦👨\u200d👩\u200d👦";

    private const string TestSoftwrapText = "0123456789ABCDEFGHIJ"
        + "0123456789ABCDEFGHIJ"
        + "0123456789ABCDEFGHIJ"
        + "0123456789ABCDEFGHIJ";

    private const string TestVerticalText = "1\n" + "2\n" + "3\n" + "4\n" + "5\n" + "6\n" + "7\n" + "8\n" + "9";

    private const string LongText = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, "
        + "sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. "
        + "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris "
        + "nisi ut aliquip ex ea commodo consequat. "
        + "Lorem ipsum dolor sit amet, consectetur adipiscing elit, "
        + "sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. "
        + "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris "
        + "nisi ut aliquip ex ea commodo consequat. ";

    private readonly TextEditingController _controller = new TextEditingController(text: TestText);

    private readonly ScrollController _scrollController = new ScrollController();

    private readonly FocusNode _focusNode = new FocusNode();

    private Widget BuildEditableText(
        TextAlign textAlign = TextAlign.Left,
        bool readOnly = false,
        bool obscured = false,
        TextStyle? style = null,
        bool enableInteractiveSelection = true)
    {
        style ??= new TextStyle(FontSize: 10.0);
        return new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 201.0,
                height: 200.0,
                child: new EditableText(
                    controller: _controller,
                    showSelectionHandles: true,
                    autofocus: true,
                    focusNode: _focusNode,
                    style: style,
                    textScaleFactor: 1.0,
                    cursorWidth: 0.0,
                    cursorColor: new Color(0xFF2196F3),
                    backgroundCursorColor: new Color(0xFF9E9E9E),
                    selectionControls: EmptyTextSelectionControls.Instance,
                    keyboardType: TextInputType.Text,
                    maxLines: obscured ? 1 : null,
                    readOnly: readOnly,
                    textAlign: textAlign,
                    obscureText: obscured,
                    enableInteractiveSelection: enableInteractiveSelection,
                    scrollController: _scrollController))));
    }

    private readonly TargetPlatformVariant _allExceptApple = TargetPlatformVariant.All(
        excluding: [TargetPlatform.MacOS, TargetPlatform.IOS]);

    private LogicalKeyboardKey _trigger = LogicalKeyboardKey.Backspace;

    [Theory(DisplayName = "Common text editing shortcuts:  backspace backspace")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void Backspace(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        // Move the selection to the beginning of the 2nd line (after the newline
        // character).
        _controller.Selection = TextSelection.Collapsed(offset: 20, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_trigger));

        Assert.Equal(
            "Now is the time forall good people\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 19), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  backspace backspace readonly")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void BackspaceReadonly(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 20, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText(readOnly: true));
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_trigger));

        Assert.Equal(TestText, _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 20, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  backspace backspace at start")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void BackspaceAtStart(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 0);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_trigger));

        Assert.Equal(
            "Now is the time for\n" + "all good people\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  backspace backspace at end")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void BackspaceAtEnd(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 72, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_trigger));

        Assert.Equal(
            "Now is the time for\n" + "all good people\n" + "to come to the aid\n" + "of their country",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 71), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  backspace backspace inside of a cluster")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void BackspaceInsideOfACluster(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = TextSelection.Collapsed(offset: 1, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_trigger));

        Assert.Equal("👨\u200d👩\u200d👦👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  backspace backspace at cluster boundary")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void BackspaceAtClusterBoundary(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = TextSelection.Collapsed(offset: 8, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_trigger));

        Assert.Equal("👨\u200d👩\u200d👦👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    private LogicalKeyboardKey _deleteTrigger = LogicalKeyboardKey.Delete;

    [Theory(DisplayName = "Common text editing shortcuts:  delete:  delete")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void Delete(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        // Move the selection to the beginning of the 2nd line (after the newline
        // character).
        _controller.Selection = TextSelection.Collapsed(offset: 20, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_deleteTrigger));

        Assert.Equal(
            "Now is the time for\n" + "ll good people\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 20), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  delete:  delete readonly")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void DeleteReadonly(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 20, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText(readOnly: true));
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_deleteTrigger));

        Assert.Equal(TestText, _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 20, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  delete:  delete at start")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void DeleteAtStart(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 0);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_deleteTrigger));

        Assert.Equal(
            "ow is the time for\n" + "all good people\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  delete:  delete at end")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DeleteAtEnd(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 72, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_deleteTrigger));

        Assert.Equal(
            "Now is the time for\n" + "all good people\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 72, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  delete:  delete inside of a cluster")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void DeleteInsideOfACluster(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = TextSelection.Collapsed(offset: 1, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_deleteTrigger));

        Assert.Equal("👨\u200d👩\u200d👦👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  delete:  delete at cluster boundary")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void DeleteAtClusterBoundary(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = TextSelection.Collapsed(offset: 8, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_deleteTrigger));

        Assert.Equal("👨\u200d👩\u200d👦👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 8), _controller.Selection);
    }

    private LogicalKeyboardKey _nonCollapsedDeleteTrigger = LogicalKeyboardKey.Delete;

    [Theory(DisplayName = "Common text editing shortcuts:  Non-collapsed delete inside of a cluster")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void InsideOfACluster(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = new TextSelection(BaseOffset: 9, ExtentOffset: 12);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_nonCollapsedDeleteTrigger));

        Assert.Equal("👨\u200d👩\u200d👦👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 8), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  Non-collapsed delete at the boundaries of a cluster")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void AtTheBoundariesOfACluster(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = new TextSelection(BaseOffset: 8, ExtentOffset: 16);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_nonCollapsedDeleteTrigger));

        Assert.Equal("👨\u200d👩\u200d👦👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 8), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  Non-collapsed delete cross-cluster")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void CrossCluster(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = new TextSelection(BaseOffset: 1, ExtentOffset: 9);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_nonCollapsedDeleteTrigger));

        Assert.Equal("👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    private LogicalKeyboardKey _wordModifierBackspaceTrigger = LogicalKeyboardKey.Backspace;

    private SingleActivator WordModifierBackspace()
    {
        bool isApple = PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        return new SingleActivator(_wordModifierBackspaceTrigger, control: !isApple, alt: isApple);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  word modifier + backspace WordModifier-backspace")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void CommonTextEditingShortcutsWordModifierBackspaceWordModifierBackspace(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        // Place the caret before "people".
        _controller.Selection = TextSelection.Collapsed(offset: 29, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, WordModifierBackspace());

        Assert.Equal(
            "Now is the time for\n" + "all people\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 24), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  word modifier + backspace readonly")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void Readonly(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 29, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText(readOnly: true));
        WidgetsTestUtils.SendKeyCombination(tester, WordModifierBackspace());

        Assert.Equal(TestText, _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 29, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  word modifier + backspace at start")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void AtStart(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 0);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, WordModifierBackspace());

        Assert.Equal(
            "Now is the time for\n" + "all good people\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  word modifier + backspace at end")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void CommonTextEditingShortcutsWordModifierBackspaceAtEnd(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 72, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, WordModifierBackspace());

        Assert.Equal(
            "Now is the time for\n" + "all good people\n" + "to come to the aid\n" + "of their ",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 64), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  word modifier + backspace inside of a cluster")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void CommonTextEditingShortcutsWordModifierBackspaceInsideOfACluster(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = TextSelection.Collapsed(offset: 1, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, WordModifierBackspace());

        Assert.Equal("👨\u200d👩\u200d👦👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  word modifier + backspace at cluster boundary")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void AtClusterBoundary(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = TextSelection.Collapsed(offset: 8, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, WordModifierBackspace());

        Assert.Equal("👨\u200d👩\u200d👦👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    private LogicalKeyboardKey _wordModifierDeleteTrigger = LogicalKeyboardKey.Delete;

    private SingleActivator WordModifierDelete()
    {
        bool isApple = PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        return new SingleActivator(_wordModifierDeleteTrigger, control: !isApple, alt: isApple);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  word modifier + delete WordModifier-delete")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void CommonTextEditingShortcutsWordModifierDeleteWordModifierDelete(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        // Place the caret after "all".
        _controller.Selection = TextSelection.Collapsed(offset: 23, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, WordModifierDelete());

        Assert.Equal(
            "Now is the time for\n" + "all people\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 23), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  word modifier + delete readonly")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsWordModifierDeleteReadonly(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 23, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText(readOnly: true));
        WidgetsTestUtils.SendKeyCombination(tester, WordModifierDelete());

        Assert.Equal(TestText, _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 23, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  word modifier + delete at start")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void CommonTextEditingShortcutsWordModifierDeleteAtStart(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 0);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, WordModifierDelete());

        Assert.Equal(
            " is the time for\n" + "all good people\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  word modifier + delete at end")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsWordModifierDeleteAtEnd(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 72, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, WordModifierDelete());

        Assert.Equal(TestText, _controller.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 72, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  word modifier + delete inside of a cluster")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void CommonTextEditingShortcutsWordModifierDeleteInsideOfACluster(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = TextSelection.Collapsed(offset: 1, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, WordModifierDelete());

        Assert.Equal("👨\u200d👩\u200d👦👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  word modifier + delete at cluster boundary")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void CommonTextEditingShortcutsWordModifierDeleteAtClusterBoundary(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = TextSelection.Collapsed(offset: 8, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, WordModifierDelete());

        Assert.Equal("👨\u200d👩\u200d👦👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 8), _controller.Selection);
    }

    private LogicalKeyboardKey _lineModifierBackspaceTrigger = LogicalKeyboardKey.Backspace;

    private SingleActivator LineModifierBackspace()
    {
        bool isApple = PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        return new SingleActivator(_lineModifierBackspaceTrigger, meta: isApple, alt: !isApple);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + backspace alt-backspace")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void AltBackspace(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        // Place the caret before "people".
        _controller.Selection = TextSelection.Collapsed(offset: 29, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierBackspace());

        Assert.Equal(
            "Now is the time for\n" + "people\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 20), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + backspace softwrap line boundary, upstream")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void SoftwrapLineBoundaryUpstream(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestSoftwrapText;
        // Place the caret at the end of the 2nd line.
        _controller.Selection = TextSelection.Collapsed(offset: 40, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierBackspace());

        Assert.Equal("0123456789ABCDEFGHIJ" + "0123456789ABCDEFGHIJ" + "0123456789ABCDEFGHIJ", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 20), _controller.Selection);
    }

    [Theory(DisplayName =
        "Common text editing shortcuts:  line modifier + backspace softwrap line boundary, downstream")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void SoftwrapLineBoundaryDownstream(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestSoftwrapText;
        // Place the caret at the beginning of the 3rd line.
        _controller.Selection = TextSelection.Collapsed(offset: 40);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierBackspace());

        Assert.Equal(TextSelection.Collapsed(offset: 40), _controller.Selection);
        Assert.Equal(TestSoftwrapText, _controller.Text);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + backspace readonly")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsLineModifierBackspaceReadonly(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 29, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText(readOnly: true));
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierBackspace());

        Assert.Equal(TestText, _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 29, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + backspace at start")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsLineModifierBackspaceAtStart(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 0);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierBackspace());

        Assert.Equal(
            "Now is the time for\n" + "all good people\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + backspace at end")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsLineModifierBackspaceAtEnd(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 72, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierBackspace());

        Assert.Equal("Now is the time for\n" + "all good people\n" + "to come to the aid\n", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 55), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + backspace inside of a cluster")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsLineModifierBackspaceInsideOfACluster(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = TextSelection.Collapsed(offset: 1, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierBackspace());

        Assert.Equal("👨\u200d👩\u200d👦👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + backspace at cluster boundary")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsLineModifierBackspaceAtClusterBoundary(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = TextSelection.Collapsed(offset: 8, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierBackspace());

        Assert.Equal("👨\u200d👩\u200d👦👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    private LogicalKeyboardKey _lineModifierDeleteTrigger = LogicalKeyboardKey.Delete;

    private SingleActivator LineModifierDelete()
    {
        bool isApple = PlatformDefaults.TargetPlatform == TargetPlatform.MacOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.IOS;
        return new SingleActivator(_lineModifierDeleteTrigger, meta: isApple, alt: !isApple);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + delete alt-delete")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void AltDelete(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        // Place the caret after "all".
        _controller.Selection = TextSelection.Collapsed(offset: 23, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierDelete());

        Assert.Equal(
            "Now is the time for\n" + "all\n" + "to come to the aid\n" + "of their country.",
            _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 23), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + delete softwrap line boundary, upstream")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsLineModifierDeleteSoftwrapLineBoundaryUpstream(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestSoftwrapText;
        // Place the caret at the end of the 2nd line.
        _controller.Selection = TextSelection.Collapsed(offset: 40, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierDelete());

        Assert.Equal(TestSoftwrapText, _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 40, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + delete softwrap line boundary, downstream")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsLineModifierDeleteSoftwrapLineBoundaryDownstream(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestSoftwrapText;
        // Place the caret at the beginning of the 3rd line.
        _controller.Selection = TextSelection.Collapsed(offset: 40);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierDelete());

        Assert.Equal("0123456789ABCDEFGHIJ" + "0123456789ABCDEFGHIJ" + "0123456789ABCDEFGHIJ", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 40), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + delete readonly")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsLineModifierDeleteReadonly(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 23, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText(readOnly: true));
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierDelete());

        Assert.Equal(TestText, _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 23, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + delete at start")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsLineModifierDeleteAtStart(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 0);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierDelete());

        Assert.Equal("\n" + "all good people\n" + "to come to the aid\n" + "of their country.", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + delete at end")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsLineModifierDeleteAtEnd(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 72, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierDelete());

        Assert.Equal(TestText, _controller.Text);
        Assert.Equal(TextSelection.Collapsed(offset: 72, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + delete inside of a cluster")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsLineModifierDeleteInsideOfACluster(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = TextSelection.Collapsed(offset: 1, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierDelete());

        Assert.Empty(_controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  line modifier + delete at cluster boundary")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsLineModifierDeleteAtClusterBoundary(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestCluster;
        _controller.Selection = TextSelection.Collapsed(offset: 8, affinity: TextAffinity.Upstream);

        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, LineModifierDelete());

        Assert.Equal("👨\u200d👩\u200d👦", _controller.Text);

        Assert.Equal(TextSelection.Collapsed(offset: 8), _controller.Selection);
    }

    private LogicalKeyboardKey _leftTrigger = LogicalKeyboardKey.ArrowLeft;

    [Theory(DisplayName = "Common text editing shortcuts:  Arrow Movement left at start")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsArrowMovementLeftAtStart(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 0);

        tester.PumpWidget(BuildEditableText());

        foreach (SingleActivator activator in AllModifierVariants(_leftTrigger))
        {
            WidgetsTestUtils.SendKeyCombination(tester, activator);
            tester.Pump();

            Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
        }
    }

    [Theory(DisplayName = "Common text editing shortcuts:  Arrow Movement left base arrow key movement")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void BaseArrowKeyMovement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 20);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_leftTrigger));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 19), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  Arrow Movement left word modifier + arrow key movement")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void WordModifierArrowKeyMovement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 7);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_leftTrigger, control: true));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 4), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  Arrow Movement left line modifier + arrow key movement")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void LineModifierArrowKeyMovement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 24);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_leftTrigger, alt: true));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 20), _controller.Selection);
    }

    private LogicalKeyboardKey _rightTrigger = LogicalKeyboardKey.ArrowRight;

    [Theory(DisplayName = "Common text editing shortcuts:  Arrow Movement right at end")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsArrowMovementRightAtEnd(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 72);

        tester.PumpWidget(BuildEditableText());

        foreach (SingleActivator activator in AllModifierVariants(_rightTrigger))
        {
            WidgetsTestUtils.SendKeyCombination(tester, activator);
            tester.Pump();

            Assert.True(_controller.Selection.IsCollapsed, activator.ToString()!);
            Assert.Equal(72, _controller.Selection.BaseOffset);
        }
    }

    [Theory(DisplayName = "Common text editing shortcuts:  Arrow Movement right base arrow key movement")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsArrowMovementRightBaseArrowKeyMovement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 20);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_rightTrigger));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 21), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  Arrow Movement right word modifier + arrow key movement")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void CommonTextEditingShortcutsArrowMovementRightWordModifierArrowKeyMovement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 7);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_rightTrigger, control: true));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 10), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  Arrow Movement right line modifier + arrow key movement")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void CommonTextEditingShortcutsArrowMovementRightLineModifierArrowKeyMovement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 24);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(_rightTrigger, alt: true));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 35, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName =
        "Common text editing shortcuts:  Arrow Movement With initial non-collapsed selection base arrow key movement")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsArrowMovementWithInitialNonCollapsedSelectionBaseArrow(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        // The word "all" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 20, ExtentOffset: 23);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 20), _controller.Selection);

        // The word "all" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 23, ExtentOffset: 20);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 20), _controller.Selection);

        // The word "all" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 20, ExtentOffset: 23);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 23), _controller.Selection);

        // The word "all" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 23, ExtentOffset: 20);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 23), _controller.Selection);
    }

    [Theory(DisplayName =
        "Common text editing shortcuts:  Arrow Movement With initial non-collapsed selection word modifier "
        + "+ arrow key movement")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void CommonTextEditingShortcutsArrowMovementWithInitialNonCollapsedSelectionWordModif(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 24, ExtentOffset: 43);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, control: true));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 39), _controller.Selection);

        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 43, ExtentOffset: 24);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, control: true));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 20), _controller.Selection);

        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 24, ExtentOffset: 43);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, control: true));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 46), _controller.Selection);

        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 43, ExtentOffset: 24);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, control: true));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 28), _controller.Selection);
    }

    [Theory(DisplayName =
        "Common text editing shortcuts:  Arrow Movement With initial non-collapsed selection line modifier "
        + "+ arrow key movement")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void CommonTextEditingShortcutsArrowMovementWithInitialNonCollapsedSelectionLineModif(
        TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 24, ExtentOffset: 43);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, alt: true));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 36), _controller.Selection);

        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 43, ExtentOffset: 24);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, alt: true));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 20), _controller.Selection);

        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 24, ExtentOffset: 43);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, alt: true));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 54, affinity: TextAffinity.Upstream), _controller.Selection);

        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 43, ExtentOffset: 24);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, alt: true));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 35, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  Arrow Movement vertical movement at start")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsArrowMovementVerticalMovementAtStart(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 0);

        tester.PumpWidget(BuildEditableText());

        foreach (SingleActivator activator in AllModifierVariants(LogicalKeyboardKey.ArrowUp))
        {
            WidgetsTestUtils.SendKeyCombination(tester, activator);
            tester.Pump();

            Assert.Equal(TestText, _controller.Text);
            Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
        }

        foreach (SingleActivator activator in AllModifierVariants(LogicalKeyboardKey.PageUp))
        {
            WidgetsTestUtils.SendKeyCombination(tester, activator);
            tester.Pump();

            Assert.Equal(TestText, _controller.Text);
            Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);
        }
    }

    [Theory(DisplayName = "Common text editing shortcuts:  Arrow Movement vertical movement at end")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsArrowMovementVerticalMovementAtEnd(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 72);

        tester.PumpWidget(BuildEditableText());

        foreach (SingleActivator activator in AllModifierVariants(LogicalKeyboardKey.ArrowDown))
        {
            WidgetsTestUtils.SendKeyCombination(tester, activator);
            tester.Pump();

            Assert.Equal(TestText, _controller.Text);
            Assert.Equal(72, _controller.Selection.BaseOffset);
            Assert.Equal(72, _controller.Selection.ExtentOffset);
        }

        foreach (SingleActivator activator in AllModifierVariants(LogicalKeyboardKey.PageDown))
        {
            WidgetsTestUtils.SendKeyCombination(tester, activator);
            tester.Pump();

            Assert.Equal(TestText, _controller.Text);
            Assert.Equal(72, _controller.Selection.BaseOffset);
            Assert.Equal(72, _controller.Selection.ExtentOffset);
        }
    }

    [Theory(DisplayName = "Common text editing shortcuts:  Arrow Movement vertical movement run")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CommonTextEditingShortcutsArrowMovementVerticalMovementRun(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "aa\n" + "a\n" + "aa\n" + "aaa\n" + "aaaa";
        // 12 + 4 = 16
        _controller.Selection = TextSelection.Collapsed(offset: 2);
        tester.PumpWidget(BuildEditableText());
        tester.Pump();
        // Wait for autofocus to take effect.
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 4, affinity: TextAffinity.Upstream), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 7, affinity: TextAffinity.Upstream), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 10), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 14), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 16), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 10), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 7, affinity: TextAffinity.Upstream), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 4, affinity: TextAffinity.Upstream), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 2, affinity: TextAffinity.Upstream), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 4, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "Common text editing shortcuts:  Arrow Movement vertical movement run with page down/up")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void RunWithPageDownUp(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "aa\n"
            + "a\n"
            + "aa\n"
            + "aaa\n"
            + $"{string.Concat(Enumerable.Repeat("aaa\n", 50))}"
            + "aaaa";

        _controller.Selection = TextSelection.Collapsed(offset: 2);
        tester.PumpWidget(BuildEditableText());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 4, affinity: TextAffinity.Upstream), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.PageDown));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 82), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 78), _controller.Selection);

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.PageUp));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 2, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName =
        "Common text editing shortcuts:  Arrow Movement vertical movement run can be interrupted by layout changes")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void RunCanBeInterruptedByLayoutChanges(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "aa\n" + "a\n" + "aa\n" + "aaa\n" + "aaaa";
        // 12 + 4 = 16
        _controller.Selection = TextSelection.Collapsed(offset: 2);
        tester.PumpWidget(BuildEditableText());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);

        // Layout changes.
        tester.PumpWidget(BuildEditableText(textAlign: TextAlign.Right));
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 3), _controller.Selection);
    }

    [Theory(DisplayName =
        "Common text editing shortcuts:  Arrow Movement vertical movement run can be interrupted by selection changes")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void RunCanBeInterruptedBySelectionChanges(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = "aa\n" + "a\n" + "aa\n" + "aaa\n" + "aaaa";
        // 12 + 4 = 16
        _controller.Selection = TextSelection.Collapsed(offset: 2);
        tester.PumpWidget(BuildEditableText());

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 0), _controller.Selection);

        _controller.Selection = TextSelection.Collapsed(offset: 1);
        tester.Pump();
        _controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();

        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 3), _controller.Selection);
    }

    [Theory(DisplayName =
        "Common text editing shortcuts:  Arrow Movement vertical movement long run with fractional text height")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void LongRunWithFractionalTextHeight(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = $"{string.Concat(Enumerable.Repeat("źdźbło\n", 49))}źdźbło";
        _controller.Selection = TextSelection.Collapsed(offset: 2);
        tester.PumpWidget(BuildEditableText(style: new TextStyle(FontSize: 13.0, Height: 1.17)));

        for (int i = 1; i <= 49; i++)
        {
            WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown));
            tester.Pump();
            Assert.Equal(TextSelection.Collapsed(offset: 2 + i * 7), _controller.Selection);
        }

        for (int i = 49; i >= 1; i--)
        {
            WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowUp));
            tester.Pump();
            Assert.Equal(TextSelection.Collapsed(offset: 2 + (i - 1) * 7), _controller.Selection);
        }
    }

    [Theory(DisplayName =
        "Common text editing shortcuts:  Arrow Movement vertical movement does not create invalid selection")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void DoesNotCreateInvalidSelection(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Value = new TextEditingValue(text: "A", selection: TextSelection.Collapsed(offset: 1));
        tester.PumpWidget(BuildEditableText());
        _controller.Value = new TextEditingValue(text: "AA", selection: TextSelection.Collapsed(offset: 2));
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowDown));
    }

    private readonly TargetPlatformVariant _macOSOnly = TargetPlatformVariant.Only(TargetPlatform.MacOS);

    [Theory(DisplayName = "macOS shortcuts word modifier + arrowLeft")]
    [InlineData(TargetPlatform.MacOS)]
    public void WordModifierArrowLeft(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 7);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, alt: true));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 4), _controller.Selection);
    }

    [Theory(DisplayName = "macOS shortcuts word modifier + arrowRight")]
    [InlineData(TargetPlatform.MacOS)]
    public void WordModifierArrowRight(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 7);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, alt: true));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 10), _controller.Selection);
    }

    [Theory(DisplayName = "macOS shortcuts line modifier + arrowLeft")]
    [InlineData(TargetPlatform.MacOS)]
    public void LineModifierArrowLeft(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 24);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, meta: true));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 20), _controller.Selection);
    }

    [Theory(DisplayName = "macOS shortcuts line modifier + arrowRight")]
    [InlineData(TargetPlatform.MacOS)]
    public void LineModifierArrowRight(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        _controller.Selection = TextSelection.Collapsed(offset: 24);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, meta: true));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 35, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    [Theory(DisplayName = "macOS shortcuts word modifier + arrow key movement")]
    [InlineData(TargetPlatform.MacOS)]
    public void MacOSShortcutsWordModifierArrowKeyMovement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 24, ExtentOffset: 43);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, alt: true));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 39), _controller.Selection);

        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 43, ExtentOffset: 24);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, alt: true));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 20), _controller.Selection);

        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 24, ExtentOffset: 43);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, alt: true));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 46), _controller.Selection);

        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 43, ExtentOffset: 24);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, alt: true));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 28), _controller.Selection);
    }

    [Theory(DisplayName = "macOS shortcuts line modifier + arrow key movement")]
    [InlineData(TargetPlatform.MacOS)]
    public void MacOSShortcutsLineModifierArrowKeyMovement(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        _controller.Text = TestText;
        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 24, ExtentOffset: 43);
        tester.PumpWidget(BuildEditableText());
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, meta: true));
        tester.Pump();

        Assert.Equal(TextSelection.Collapsed(offset: 36), _controller.Selection);

        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 43, ExtentOffset: 24);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowLeft, meta: true));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 20), _controller.Selection);

        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 24, ExtentOffset: 43);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, meta: true));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 54, affinity: TextAffinity.Upstream), _controller.Selection);

        // "good" to "come" is selected.
        _controller.Selection = new TextSelection(BaseOffset: 43, ExtentOffset: 24);
        tester.Pump();
        WidgetsTestUtils.SendKeyCombination(tester, new SingleActivator(LogicalKeyboardKey.ArrowRight, meta: true));
        tester.Pump();
        Assert.Equal(TextSelection.Collapsed(offset: 35, affinity: TextAffinity.Upstream), _controller.Selection);
    }

    private readonly TargetPlatformVariant _webDoesNotAcceptAllExceptApple = TargetPlatformVariant.All(
        excluding: [TargetPlatform.IOS, TargetPlatform.MacOS]);

    private TargetPlatformVariant _appleOnly = new TargetPlatformVariant([TargetPlatform.MacOS, TargetPlatform.IOS]);

    private readonly TargetPlatformVariant _webDoesAcceptMacOSOnly = TargetPlatformVariant.Only(TargetPlatform.MacOS);

    private TargetPlatformVariant _desktopExceptMacOS = new TargetPlatformVariant(
        [TargetPlatform.Linux, TargetPlatform.Windows]);

    private static IEnumerable<SingleActivator> AllModifierVariants(LogicalKeyboardKey trigger)
    {
        IEnumerable<bool> trueFalse = [false, true];
        return trueFalse.SelectMany(
            shift => trueFalse.SelectMany(
                control => trueFalse.SelectMany(alt => trueFalse.Select(meta => new SingleActivator(
            trigger,
            shift: shift,
            control: control,
            alt: alt,
            meta: meta)))));
    }
}
