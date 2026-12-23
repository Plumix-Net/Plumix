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

// Dart parity source: material_ui/test/adaptive_text_selection_toolbar_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class AdaptiveTextSelectionToolbarUpstreamDartParityTests : UpstreamDartTestBase
{
    private MockClipboard _clipboard = null!;

    private void SetUp1()
    {
        _clipboard = new MockClipboard();
        AddTearDown(_clipboard.Dispose);
        // Fill the clipboard so that the Paste option is available in the text
        // selection menu.
        Clipboard.SetData(new ClipboardData("Clipboard data"));
    }

    // skip: isBrowser
    [Theory(DisplayName = "Builds empty toolbar when children and buttonItems are null")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void BuildsEmptyToolbarWhenChildrenAndButtonItemsAreNull(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: new AdaptiveTextSelectionToolbar(
            anchors: new TextSelectionToolbarAnchors(PrimaryAnchor: Offset.Zero),
            children: null))));

        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<AdaptiveTextSelectionToolbar>()));
        Assert.Null(tester.TakeException());
    }

    // skip: kIsWeb
    [Theory(DisplayName = "getEditableTextButtonItems builds the correct button items per-platform")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void GetEditableTextButtonItemsBuildsTheCorrectButtonItemsPerPlatform(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Fill the clipboard so that the Paste option is available in the text
        // selection menu.
        Clipboard.SetData(new ClipboardData("Clipboard data"));

        var buttonTypes = new HashSet<ContextMenuButtonType>();
        var controller = new TextEditingController();
        var focusNode = new FocusNode();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new EditableText(
            controller: controller,
            backgroundCursorColor: MaterialColors.Grey,
            focusNode: focusNode,
            style: new TextStyle(),
            cursorColor: MaterialColors.Red,
            selectionControls: MaterialTextSelectionHandleControls.Instance,
            contextMenuBuilder: (_, editableTextState) =>
            {
                buttonTypes =
                    editableTextState.ContextMenuButtonItems.Select<ContextMenuButtonItem, ContextMenuButtonType>(
                        buttonItem => buttonItem.Type).ToHashSet();
                return SizedBox.Shrink();
            })))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // With no text in the field.
        tester.TapAt(TextFieldDartTestBase.TextOffsetToPosition(tester, 0));
        tester.Pump();
        Assert.True(state.ShowToolbar());
        tester.Pump();

        Assert.DoesNotContain(ContextMenuButtonType.Cut, buttonTypes);
        Assert.DoesNotContain(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.Paste, buttonTypes);
        Assert.DoesNotContain(ContextMenuButtonType.SelectAll, buttonTypes);

        // With text but no selection.
        string text = "lorem ipsum";
        controller.Value = new TextEditingValue(text: text, selection: TextSelection.Collapsed(offset: text.Length));
        tester.Pump();

        Assert.DoesNotContain(ContextMenuButtonType.Cut, buttonTypes);
        Assert.DoesNotContain(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.Paste, buttonTypes);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.IOS:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
                break;
            case TargetPlatform.MacOS:
                Assert.DoesNotContain(ContextMenuButtonType.SelectAll, buttonTypes);
                break;
        }

        // With text and selection.
        controller.Value = controller.Value.CopyWith(selection: new TextSelection(
            BaseOffset: 0,
            ExtentOffset: "lorem".Length));
        tester.Pump();

        Assert.Contains(ContextMenuButtonType.Cut, buttonTypes);
        Assert.Contains(ContextMenuButtonType.Copy, buttonTypes);
        Assert.Contains(ContextMenuButtonType.Paste, buttonTypes);

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                Assert.Contains(ContextMenuButtonType.SelectAll, buttonTypes);
                break;
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                Assert.DoesNotContain(ContextMenuButtonType.SelectAll, buttonTypes);
                break;
        }

        focusNode.Dispose();
        controller.Dispose();
    }

    [Theory(DisplayName = "getAdaptiveButtons builds the correct button widgets per-platform")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void GetAdaptiveButtonsBuildsTheCorrectButtonWidgetsPerPlatform(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        string buttonText = "Click me";

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new Builder(builder: context =>
        {
            List<ContextMenuButtonItem> buttonItems = [
                new ContextMenuButtonItem(label: buttonText, onPressed: () => { })
            ];
            return new ListView(children: AdaptiveTextSelectionToolbar.GetAdaptiveButtons(
                context,
                buttonItems).ToList());
        })))));

        Finds.OneWidget(Find.Text(buttonText));

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Android:
                Finds.OneWidget(Find.ByType<TextSelectionToolbarTextButton>());
                Finds.Nothing(Find.ByType<CupertinoTextSelectionToolbarButton>());
                Finds.Nothing(Find.ByType<DesktopTextSelectionToolbarButton>());
                Finds.Nothing(Find.ByType<CupertinoDesktopTextSelectionToolbarButton>());
                break;
            case TargetPlatform.IOS:
                Finds.Nothing(Find.ByType<TextSelectionToolbarTextButton>());
                Finds.OneWidget(Find.ByType<CupertinoTextSelectionToolbarButton>());
                Finds.Nothing(Find.ByType<DesktopTextSelectionToolbarButton>());
                Finds.Nothing(Find.ByType<CupertinoDesktopTextSelectionToolbarButton>());
                break;
            case TargetPlatform.MacOS:
                Finds.Nothing(Find.ByType<TextSelectionToolbarTextButton>());
                Finds.Nothing(Find.ByType<CupertinoTextSelectionToolbarButton>());
                Finds.Nothing(Find.ByType<DesktopTextSelectionToolbarButton>());
                Finds.OneWidget(Find.ByType<CupertinoDesktopTextSelectionToolbarButton>());
                break;
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                Finds.Nothing(Find.ByType<TextSelectionToolbarTextButton>());
                Finds.Nothing(Find.ByType<CupertinoTextSelectionToolbarButton>());
                Finds.OneWidget(Find.ByType<DesktopTextSelectionToolbarButton>());
                Finds.Nothing(Find.ByType<CupertinoDesktopTextSelectionToolbarButton>());
                break;
        }
    }
}
