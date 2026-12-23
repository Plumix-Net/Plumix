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

// Dart parity source: material_ui/test/text_selection_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class TextSelectionUpstreamDartParityTests : UpstreamDartTestBase
{
    private static void SetUp1()
    {
        // Fill the clipboard so that the Paste option is available in the text selection menu.
        var mockClipboard = new MockClipboard { Text = "Clipboard data" };
        AddTearDown(mockClipboard.Dispose);
    }

    private static Widget CreateEditableText(Key key, string? text = null, TextSelection? selection = null)
    {
        var controller = new TextEditingController(text: text);
        controller.Selection = selection ?? TextSelection.Collapsed(offset: -1);
        AddTearDown(() => controller.Dispose());
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        return new MaterialApp(home: new EditableText(
            key: key,
            controller: controller,
            focusNode: focusNode,
            style: new TextStyle(),
            cursorColor: MaterialColors.Black,
            backgroundCursorColor: MaterialColors.Black));
    }

    [Fact(DisplayName = "should return false when there is no text")]
    public void ShouldReturnFalseWhenThereIsNoText()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        tester.PumpWidget(CreateEditableText(key: key));
        Assert.False(MaterialTextSelectionControls.Instance.CanSelectAll(key.CurrentState!));
    }

    [Fact(DisplayName = "should return true when there is text and collapsed selection")]
    public void ShouldReturnTrueWhenThereIsTextAndCollapsedSelection()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        tester.PumpWidget(CreateEditableText(key: key, text: "123"));
        Assert.True(MaterialTextSelectionControls.Instance.CanSelectAll(key.CurrentState!));
    }

    [Fact(DisplayName = "should return true when there is text and partial uncollapsed selection")]
    public void ShouldReturnTrueWhenThereIsTextAndPartialUncollapsedSelection()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        tester.PumpWidget(CreateEditableText(
            key: key,
            text: "123",
            selection: new TextSelection(BaseOffset: 1, ExtentOffset: 2)));
        Assert.True(MaterialTextSelectionControls.Instance.CanSelectAll(key.CurrentState!));
    }

    [Fact(DisplayName = "should return false when there is text and full selection")]
    public void ShouldReturnFalseWhenThereIsTextAndFullSelection()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<EditableText.EditableTextState>(null);
        tester.PumpWidget(CreateEditableText(
            key: key,
            text: "123",
            selection: new TextSelection(BaseOffset: 0, ExtentOffset: 3)));
        Assert.False(MaterialTextSelectionControls.Instance.CanSelectAll(key.CurrentState!));
    }

    // skip: isBrowser
    [Fact(DisplayName = "All menu items show when they fit.")]
    public void AllMenuItemsShowWhenTheyFit()
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "abc def ghi");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                    child: new Center(child: new Material.Material(child: new TextField(controller: controller)))))));

        // Initially, the menu isn't shown at all.
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());

        // Tap to place the cursor in the field, then tap the handle to show the
        // selection menu.
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        RenderEditable renderEditable = TextFieldDartTestBase.FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = TextFieldDartTestBase.Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.Equal(1, endpoints.Count);
        Offset handlePos = endpoints[0].Point + new Offset(0.0, 1.0);
        tester.TapAt(handlePos);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());

        // Long press to select a word and show the full selection menu.
        Offset textOffset = TextFieldDartTestBase.TextOffsetToPosition(tester, 1);
        tester.LongPressAt(textOffset);
        tester.Pump();
        tester.Pump();

        // The full menu is shown without the more button.
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());
    }

    // skip: isBrowser
    [Fact(DisplayName = "When menu items don't fit, an overflow menu is used.")]
    public void WhenMenuItemsDonTFitAnOverflowMenuIsUsed()
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        // Set the screen size to more narrow, so that Select all can't fit.
        tester.View.PhysicalSize = new Size(1000, 800);

        var controller = new TextEditingController(text: "abc def ghi");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                    child: new Center(child: new Material.Material(child: new TextField(controller: controller)))))));

        // Initially, the menu isn't shown at all.
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());

        // Long press to show the menu.
        Offset textOffset = TextFieldDartTestBase.TextOffsetToPosition(tester, 1);
        tester.LongPressAt(textOffset);
        tester.PumpAndSettle();

        // The last button is missing, and a more button is shown.
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>());
        Offset cutOffset = tester.GetTopLeft(Find.Text("Cut"));

        // Tapping the button shows the overflow menu.
        tester.Tap(Find.ByType<IconButton>());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>());

        // The back button is at the bottom of the overflow menu.
        Offset selectAllOffset = tester.GetTopLeft(Find.Text("Select all"));
        Offset moreOffset = tester.GetTopLeft(Find.ByType<IconButton>());
        Assert.True(moreOffset.Dy > selectAllOffset.Dy);

        // The overflow menu grows upward.
        Assert.True(selectAllOffset.Dy < cutOffset.Dy);

        // Tapping the back button shows the selection menu again.
        Finds.OneWidget(Find.ByType<IconButton>());
        tester.Tap(Find.ByType<IconButton>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>());
    }

    // skip: isBrowser
    [Fact(DisplayName = "A smaller menu bumps more items to the overflow menu.")]
    public void ASmallerMenuBumpsMoreItemsToTheOverflowMenu()
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        // Set the screen size so narrow that only Cut and Copy can fit.
        tester.View.PhysicalSize = new Size(800, 800);

        var controller = new TextEditingController(text: "abc def ghi");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                    child: new Center(child: new Material.Material(child: new TextField(controller: controller)))))));

        // Initially, the menu isn't shown at all.
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());

        // Long press to show the menu.
        Offset textOffset = TextFieldDartTestBase.TextOffsetToPosition(tester, 1);
        tester.LongPressAt(textOffset);
        tester.PumpAndSettle();

        // The last two buttons are missing, and a more button is shown.
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>());

        // Tapping the button shows the overflow menu, which contains both buttons
        // missing from the main menu, and a back button.
        tester.Tap(Find.ByType<IconButton>());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>());

        // Tapping the back button shows the selection menu again.
        tester.Tap(Find.ByType<IconButton>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>());
    }

    // skip: isBrowser
    [Fact(DisplayName = "When the menu renders below the text, the overflow menu back button is at the top.")]
    public void WhenTheMenuRendersBelowTheTextTheOverflowMenuBackButtonIsAtTheTop()
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        // Set the screen size to more narrow, so that Select all can't fit.
        tester.View.PhysicalSize = new Size(1000, 800);

        var controller = new TextEditingController(text: "abc def ghi");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                    child: new Align(
                        alignment: Alignment.TopLeft,
                        child: new Material.Material(child: new TextField(controller: controller)))))));

        // Initially, the menu isn't shown at all.
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());

        // Long press to show the menu.
        Offset textOffset = TextFieldDartTestBase.TextOffsetToPosition(tester, 1);
        tester.LongPressAt(textOffset);
        tester.PumpAndSettle();

        // The last button is missing, and a more button is shown.
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>());
        Offset cutOffset = tester.GetTopLeft(Find.Text("Cut"));

        // Tapping the button shows the overflow menu.
        tester.Tap(Find.ByType<IconButton>());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>());

        // The back button is at the top of the overflow menu.
        Offset selectAllOffset = tester.GetTopLeft(Find.Text("Select all"));
        Offset moreOffset = tester.GetTopLeft(Find.ByType<IconButton>());
        Assert.True(moreOffset.Dy < selectAllOffset.Dy);

        // The overflow menu grows downward.
        Assert.True(selectAllOffset.Dy > cutOffset.Dy);

        // Tapping the back button shows the selection menu again.
        tester.Tap(Find.ByType<IconButton>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>());
    }

    // skip: isBrowser
    [Fact(DisplayName = "When the menu items change, the menu is closed and _closedWidth reset.")]
    public void WhenTheMenuItemsChangeTheMenuIsClosedAndClosedWidthReset()
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        // Set the screen size to more narrow, so that Select all can't fit.
        tester.View.PhysicalSize = new Size(1000, 800);

        var controller = new TextEditingController(text: "abc def ghi");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android, useMaterial3: false),
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                    child: new Align(
                        alignment: Alignment.TopLeft,
                        child: new Material.Material(child: new TextField(controller: controller)))))));

        // Initially, the menu isn't shown at all.
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Share"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>()); // 'More' button.

        // Tap to place the cursor and tap again to show the menu without a
        // selection.
        tester.TapAt(TextFieldDartTestBase.TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        RenderEditable renderEditable = TextFieldDartTestBase.FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = TextFieldDartTestBase.Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.Equal(1, endpoints.Count);
        Offset handlePos = endpoints[0].Point + new Offset(0.0, 1.0);
        tester.TapAt(handlePos);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Share"));
        Finds.OneWidget(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());

        // Tap Select all and measure the usual position of Cut, without
        // _closedWidth having been used yet.
        tester.Tap(Find.Text("Select all"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Share"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>()); // 'More' button.
        Offset cutOffset = tester.GetTopLeft(Find.Text("Cut"));

        // Tap to clear the selection.
        tester.TapAt(TextFieldDartTestBase.TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>()); // 'More' button.

        // Long press to show the menu.
        tester.LongPressAt(TextFieldDartTestBase.TextOffsetToPosition(tester, 1));
        tester.PumpAndSettle();

        // The last buttons (share and select all) are missing, and a more button is shown.
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Share"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>()); // 'More' button.

        // Tapping the more button shows the overflow menu.
        tester.Tap(Find.ByType<IconButton>());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Share"));
        Finds.OneWidget(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>()); // Back button.

        // Tapping 'Select all' closes the overflow menu.
        tester.Tap(Find.Text("Select all"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Share"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.OneWidget(Find.ByType<IconButton>()); // 'More' button.
        Offset newCutOffset = tester.GetTopLeft(Find.Text("Cut"));
        Assert.Equal(cutOffset, newCutOffset);
    }

    // skip: isBrowser
    [Fact(DisplayName = "When renders below a block of text, menu appears below bottom endpoint")]
    public void WhenRendersBelowABlockOfTextMenuAppearsBelowBottomEndpoint()
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "abc\ndef\nghi\njkl\nmno\npqr");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                    child: new Align(
                        alignment: Alignment.TopLeft,
                        child: new Material.Material(child: new TextField(controller: controller)))))));

        // Initially, the menu isn't shown at all.
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());

        // Tap to place the cursor in the field, then tap the handle to show the
        // selection menu.
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        RenderEditable renderEditable = TextFieldDartTestBase.FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = TextFieldDartTestBase.Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.Equal(1, endpoints.Count);
        Offset handlePos = endpoints[0].Point + new Offset(0.0, 1.0);
        tester.TapAt(handlePos);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());

        // Tap to select all.
        tester.Tap(Find.Text("Select all"));
        tester.PumpAndSettle();

        // Only Cut, Copy, and Paste are shown.
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());

        // The menu appears below the bottom handle.
        renderEditable = TextFieldDartTestBase.FindRenderEditable(tester);
        endpoints = TextFieldDartTestBase.Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.Equal(2, endpoints.Count);
        Offset bottomHandlePos = endpoints[1].Point;
        Offset cutOffset = tester.GetTopLeft(Find.Text("Cut"));
        Assert.True(cutOffset.Dy > bottomHandlePos.Dy);
    }

    // skip: isBrowser
    [Fact(DisplayName = "When selecting multiple lines over max lines")]
    public void WhenSelectingMultipleLinesOverMaxLines()
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "abc\ndef\nghi\njkl\nmno\npqr");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.Android),
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(Size: new Size(800.0, 600.0)),
                    child: new Align(
                        alignment: Alignment.BottomCenter,
                        child: new Material.Material(child: new TextField(
                            decoration: new InputDecoration(contentPadding: EdgeInsets.All(8.0)),
                            style: new TextStyle(FontSize: 32, Height: 1),
                            maxLines: 2,
                            controller: controller)))))));

        // Initially, the menu isn't shown at all.
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());

        // Tap to place the cursor in the field, then tap the handle to show the
        // selection menu.
        tester.Tap(Find.ByType<TextField>());
        tester.PumpAndSettle();
        RenderEditable renderEditable = TextFieldDartTestBase.FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = TextFieldDartTestBase.Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.Equal(1, endpoints.Count);
        Offset handlePos = endpoints[0].Point + new Offset(0.0, 1.0);
        tester.TapAt(handlePos);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());

        // Tap to select all.
        tester.Tap(Find.Text("Select all"));
        tester.PumpAndSettle();

        // Only Cut, Copy, and Paste are shown.
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.Nothing(Find.ByType<IconButton>());

        // The menu appears at the top of the visible selection.
        Offset selectionOffset = tester.GetTopLeft(Find.ByType<TextSelectionToolbarTextButton>().First);
        Offset textFieldOffset = tester.GetTopLeft(Find.ByType<TextField>());

        // 44.0 + 8.0 - 8.0 = _kToolbarHeight + _kToolbarContentDistance - contentPadding
        Assert.Equal(textFieldOffset.Dy, selectionOffset.Dy + 44.0 + 8.0 - 8.0);
    }

    [Fact(DisplayName = "draws transparent handle correctly")]
    public void DrawsTransparentHandleCorrectly()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new RepaintBoundary(child: new Theme(
            data: new ThemeData(
                textSelectionTheme: new TextSelectionThemeData(SelectionHandleColor: new Color(0x550000AA))),
            child: new Builder(builder: context =>
            {
                return new Container(
                    color: MaterialColors.White,
                    height: 800,
                    width: 800,
                    child: new Padding(
                        EdgeInsets.Symmetric(horizontal: 250),
                        child: new FittedBox(child: MaterialTextSelectionControls.Instance.BuildHandle(
                            context,
                            TextSelectionHandleType.Right,
                            10.0))));
            }))));

        // golden: matchesGoldenFile('transparent_handle.png')
    }

    [Fact(DisplayName = "works with 3 positional parameters")]
    public void WorksWith3PositionalParameters()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Theme(
            data: new ThemeData(
                textSelectionTheme: new TextSelectionThemeData(SelectionHandleColor: new Color(0x550000AA))),
            child: new Builder(builder: context =>
            {
                return new Container(
                    color: MaterialColors.White,
                    height: 800,
                    width: 800,
                    child: new Padding(
                        EdgeInsets.Symmetric(horizontal: 250),
                        child: new FittedBox(child: MaterialTextSelectionControls.Instance.BuildHandle(
                            context,
                            TextSelectionHandleType.Right,
                            10.0))));
            })));
    }

    // skip: isBrowser
    [Fact(DisplayName = "Paste only appears when clipboard has contents")]
    public void PasteOnlyAppearsWhenClipboardHasContents()
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Column(children: [
            new TextField(controller: controller)
        ]))));

        // Make sure the clipboard is empty to start.
        Clipboard.SetData(new ClipboardData(text: ""));

        // Double tap to select the first word.
        int index = 4;
        tester.TapAt(TextFieldDartTestBase.TextOffsetToPosition(tester, index));
        tester.Pump(Ms(50));
        tester.TapAt(TextFieldDartTestBase.TextOffsetToPosition(tester, index));
        tester.PumpAndSettle();

        // No Paste yet, because nothing has been copied.
        Finds.Nothing(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Select all"));

        // Tap copy to add something to the clipboard and close the menu.
        tester.TapAt(tester.GetCenter(Find.Text("Copy")));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Select all"));

        // Double tap to show the menu again.
        tester.TapAt(TextFieldDartTestBase.TextOffsetToPosition(tester, index));
        tester.Pump(Ms(50));
        tester.TapAt(TextFieldDartTestBase.TextOffsetToPosition(tester, index));
        tester.PumpAndSettle();

        // Paste now shows.
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Cut"));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Select all"));
    }

    [Fact(DisplayName = "does not crash when long press is cancelled after unmounting")]
    public void DoesNotCrashWhenLongPressIsCancelledAfterUnmounting()
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for b/425840577.
        var scrollController = new ScrollController();
        AddTearDown(() => scrollController.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new CustomScrollView(
            controller: scrollController,
            slivers: [
                new SliverList(@delegate: new SliverChildBuilderDelegate(
                    (_, index) => index == 0 ? new TextField() : new SizedBox(height: 50),
                    childCount: 200,
                    addAutomaticKeepAlives: false))
            ]))));

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        // Start a long press, don't release it, and don't completely reach kLongPressTimeout so the
        // gesture is not accepted and is cancelled when the recognizer is disposed.
        tester.StartGesture(tester.GetCenter(Find.ByType<TextField>()), PointerDeviceKind.Touch);
        tester.Pump(Ms(200));
        tester.PumpAndSettle();

        // While attempting to long press, scroll the TextField out of view
        // to dispose of it and its gesture recognizers.
        scrollController.JumpTo(8000.0);
        tester.Pump();
        Assert.False(state.Mounted);
    }

    // Regression test for https://github.com/flutter/flutter/issues/37032.
    [Fact(DisplayName = "selection handle's GestureDetector should not cover the entire screen")]
    public void SelectionHandleSGestureDetectorShouldNotCoverTheEntireScreen()
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController(text: "a");
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new TextField(
            autofocus: true,
            controller: controller))));

        tester.PumpAndSettle();

        Finder gestureDetector = Find.Descendant(
            of: Find.ByType<CompositedTransformFollower>(),
            matching: Find.Descendant(
                of: Find.ByType<FadeTransition>(),
                matching: Find.ByType<RawGestureDetector>()));

        Finds.OneWidget(gestureDetector);
        // The GestureDetector's size should not exceed that of the TextField.
        Rect hitRect = tester.GetRect(gestureDetector);
        Rect textFieldRect = tester.GetRect(Find.ByType<TextField>());

        Assert.True(hitRect.Size.Width <= textFieldRect.Size.Width);
        Assert.True(hitRect.Size.Height <= textFieldRect.Size.Height);
    }
}
