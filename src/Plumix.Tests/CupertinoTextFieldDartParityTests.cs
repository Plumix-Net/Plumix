// Dart parity source: cupertino_ui/lib/src/text_field.dart; ports cupertino-ui-src/test/text_field_test.dart.
// The system context menu cases live in SystemContextMenuFieldsDartParityTests.

using System.Collections;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTextFieldDartParityTests : IDisposable
{
    private readonly MockClipboardPlatform _clipboard = new();
    private readonly FrameworkDartTester _tester;

    public CupertinoTextFieldDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester();
        // Dart's setUp puts it on the mock clipboard, so that "Paste" is offered.
        Clipboard.SetData(new ClipboardData("Clipboard data"));
    }

    public void Dispose()
    {
        _tester.Dispose();
        _clipboard.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    public static TheoryData<TargetPlatform> AllPlatforms => new(Enum.GetValues<TargetPlatform>());

    private static bool IsDesktop => PlatformDefaults.TargetPlatform
        is TargetPlatform.Linux or TargetPlatform.Windows or TargetPlatform.MacOS;

    private static bool IsApple => PlatformDefaults.TargetPlatform is TargetPlatform.IOS or TargetPlatform.MacOS;

    private static Finder Field => Find.ByType<CupertinoTextField>();

    private static Finder Editable => Find.ByType<EditableText>();

    private RenderEditable RenderEditable =>
        _tester.FirstState<EditableText.EditableTextState>(Editable).RenderEditableObject;

    private Offset TextOffsetToPosition(int offset)
    {
        RenderEditable editable = RenderEditable;
        TextSelectionPoint endpoint =
            Assert.Single(editable.GetEndpointsForSelection(TextSelection.Collapsed(offset)));
        Offset global = editable.LocalToGlobal(endpoint.Point);
        return new Offset(global.Dx, global.Dy - 2.0);
    }

    private static TimeSpan Ms(double value) => TimeSpan.FromMilliseconds(value);

    private static Widget App(Widget child, Brightness? brightness = null) => new CupertinoApp(
        theme: brightness is null ? null : new CupertinoThemeData(brightness: brightness),
        home: new Center(child: child));

    private static Widget Loose200(Widget child) =>
        App(new ConstrainedBox(BoxConstraints.Loose(new Size(200, 200)), child: child));

    private BoxDecoration FieldDecoration => (BoxDecoration)_tester.Widget<DecoratedBox>(
        Find.Descendant(of: Field, matching: Find.ByType<DecoratedBox>())).Decoration;

    // SIZES

    // Flutter: 'takes available space horizontally and takes intrinsic space vertically', the 'multi-lined text
    // fields are intrinsically taller' and strut cases.
    [Theory]
    [InlineData("disabled", 1, null, 31)]
    [InlineData("none", 1, null, 31)]
    [InlineData("disabled", 3, null, 65)]
    [InlineData("none", 3, null, 65)]
    [InlineData("8", 3, null, 38)]
    [InlineData("18", 3, 10.0, 68)]
    public void TakesIntrinsicSpaceVertically(string strut, int maxLines, double? fontSize, double height)
    {
        StrutStyle? strutStyle = strut switch
        {
            "disabled" => StrutStyle.Disabled,
            "none" => null,
            _ => new StrutStyle(FontSize: double.Parse(strut), ForceStrutHeight: true),
        };
        _tester.PumpWidget(Loose200(new CupertinoTextField(
            maxLines: maxLines,
            style: fontSize is null ? null : new TextStyle(FontSize: fontSize),
            strutStyle: strutStyle)));

        Assert.Equal(new Size(200, height), _tester.GetSize(Field));
    }

    // Flutter: 'font style controls intrinsic height' (both strut variants)
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FontStyleControlsIntrinsicHeight(bool noStrut)
    {
        StrutStyle? strutStyle = noStrut ? StrutStyle.Disabled : null;
        _tester.PumpWidget(App(new CupertinoTextField(strutStyle: strutStyle)));
        Assert.Equal(31.0, _tester.GetSize(Field).Height);

        _tester.PumpWidget(App(new CupertinoTextField(
            style: new TextStyle(FontSize: 50.0),
            strutStyle: strutStyle)));
        Assert.Equal(64.0, _tester.GetSize(Field).Height);
    }

    // Flutter: 'text fields with no max lines can grow' (both strut variants)
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TextFieldsWithNoMaxLinesCanGrow(bool noStrut)
    {
        _tester.PumpWidget(App(new CupertinoTextField(
            maxLines: null,
            strutStyle: noStrut ? StrutStyle.Disabled : null)));
        Assert.Equal(31.0, _tester.GetSize(Field).Height);

        _tester.EnterText(Field, "\n");
        _tester.Pump();
        Assert.Equal(48.0, _tester.GetSize(Field).Height);
    }

    // Flutter: 'CupertinoTextField does not crash at zero area'
    [Fact]
    public void DoesNotCrashAtZeroArea()
    {
        var controller = new TextEditingController("X");
        _tester.PumpWidget(new Center(child: new SizedBox(
            width: 0,
            height: 0,
            child: App(new CupertinoTextField(controller: controller)))));
        Assert.Equal(default, _tester.GetSize(Field));
        controller.Selection = TextSelection.Collapsed(0);
        _tester.Pump();
        Assert.Null(_tester.TakeException());
    }

    // DECORATION

    // Flutter: 'default text field has a border'
    [Fact]
    public void DefaultTextFieldHasABorder()
    {
        _tester.PumpWidget(App(new CupertinoTextField()));
        Assert.Equal(BorderRadius.All(Radius.Circular(5)), FieldDecoration.BorderRadius);
        ColorMatchers.AssertSameColorAs(new Color(0x33000000), FieldDecoration.Border!.Bottom.Color);

        _tester.PumpWidget(App(new CupertinoTextField(), Brightness.Dark));
        Assert.Equal(BorderRadius.All(Radius.Circular(5)), FieldDecoration.BorderRadius);
        ColorMatchers.AssertSameColorAs(new Color(0x33FFFFFF), FieldDecoration.Border!.Bottom.Color);
    }

    // Dart resolves the sides of any border, and the fill of any decoration (no upstream test covers it).
    [Fact]
    public void ACustomDecorationResolvesItsDynamicColors()
    {
        CupertinoDynamicColor dynamic = CupertinoDynamicColor.WithBrightness(
            color: new Color(0xFF112233),
            darkColor: new Color(0xFF445566));
        _tester.PumpWidget(App(
            new CupertinoTextField(decoration: new BoxDecoration(
                Color: dynamic,
                Border: new Border(top: new BorderSide(dynamic)))),
            Brightness.Dark));

        ColorMatchers.AssertSameColorAs(new Color(0xFF445566), FieldDecoration.Color);
        var border = (Border)FieldDecoration.Border!;
        ColorMatchers.AssertSameColorAs(new Color(0xFF445566), border.Top.Color);
        Assert.Equal(BorderSide.None, border.Left);
    }

    // Flutter: 'decoration can be overridden'
    [Fact]
    public void DecorationCanBeOverridden()
    {
        _tester.PumpWidget(App(CupertinoTextField.Borderless()));
        Finds.Nothing(Find.Descendant(of: Field, matching: Find.ByType<DecoratedBox>()));
    }

    // Flutter: 'disabled widget changes background color', 'Disabled widget does not override background color',
    // 'still gets disabled background color when decoration is null'
    [Fact]
    public void DisabledWidgetChangesTheDefaultBackgroundColorOnly()
    {
        _tester.PumpWidget(App(new CupertinoTextField(enabled: false)));
        ColorMatchers.AssertSameColorAs(new Color(0xFFFAFAFA), FieldDecoration.Color);

        _tester.PumpWidget(App(new CupertinoTextField()));
        ColorMatchers.AssertSameColorAs(CupertinoColors.White, FieldDecoration.Color);

        _tester.PumpWidget(App(new CupertinoTextField(enabled: false), Brightness.Dark));
        ColorMatchers.AssertSameColorAs(new Color(0xFF050505), FieldDecoration.Color);

        var backgroundColor = new Color(0x0000000A);
        _tester.PumpWidget(App(new CupertinoTextField(
            enabled: false,
            decoration: new BoxDecoration(Color: backgroundColor))));
        ColorMatchers.AssertSameColorAs(backgroundColor, FieldDecoration.Color);

        _tester.PumpWidget(App(CupertinoTextField.Borderless(enabled: false)));
        Color disabledColor = _tester.Widget<ColoredBox>(
            Find.Descendant(of: Field, matching: Find.ByType<ColoredBox>())).Color;
        ColorMatchers.AssertSameColorAs(new Color(0xFFFAFAFA), disabledColor);
    }

    // PADDING AND ATTACHMENTS

    // Flutter: 'text entries are padded by default', 'can customize padding'
    [Fact]
    public void TextEntriesArePadded()
    {
        _tester.PumpWidget(App(new CupertinoTextField(controller: new TextEditingController("initial"))));
        Assert.Equal(
            new Offset(7.0, 7.0),
            _tester.GetTopLeft(Find.Text("initial")) - _tester.GetTopLeft(Field));

        _tester.PumpWidget(App(new CupertinoTextField(padding: EdgeInsets.Zero)));
        Assert.Equal(_tester.GetSize(Editable), _tester.GetSize(Field));
    }

    // Flutter: 'padding is in between prefix and suffix' (both strut variants)
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PaddingIsInBetweenPrefixAndSuffix(bool noStrut)
    {
        foreach (double padding in new[] { 20.0, 30.0 })
        {
            _tester.PumpWidget(App(new CupertinoTextField(
                padding: EdgeInsets.All(padding),
                prefix: new SizedBox(height: 100.0, width: 100.0),
                suffix: new SizedBox(height: 50.0, width: 50.0),
                strutStyle: noStrut ? StrutStyle.Disabled : null)));

            Assert.Equal(new Offset(100.0 + padding, 291.5), _tester.GetTopLeft(Editable));
            Assert.Equal(800.0 - 50.0 - padding, _tester.GetTopRight(Editable).Dx);
        }
    }

    // Flutter: 'prefix widget is in front of the text'
    [Fact]
    public void PrefixWidgetIsInFrontOfTheText()
    {
        _tester.PumpWidget(App(new CupertinoTextField(
            prefix: new Icon(CupertinoIcons.Add),
            controller: new TextEditingController("input"))));

        Finder icon = Find.ByIcon(CupertinoIcons.Add);
        Assert.Equal(_tester.GetTopRight(icon).Dx + 7.0, _tester.GetTopLeft(Editable).Dx);
        Assert.Equal(
            _tester.GetTopLeft(Field).Dx + _tester.GetSize(icon).Width + 7.0,
            _tester.GetTopLeft(Editable).Dx);
    }

    // Flutter: 'prefix widget respects visibility mode'
    [Fact]
    public void PrefixWidgetRespectsVisibilityMode()
    {
        _tester.PumpWidget(App(new CupertinoTextField(
            prefix: new Icon(CupertinoIcons.Add),
            prefixMode: OverlayVisibilityMode.Editing)));
        Finder icon = Find.ByIcon(CupertinoIcons.Add);
        Finds.Nothing(icon);
        Assert.Equal(_tester.GetTopLeft(Field).Dx + 7.0, _tester.GetTopLeft(Editable).Dx);

        _tester.EnterText(Field, "text input");
        _tester.Pump();

        Finds.OneWidget(Find.Text("text input"));
        Finds.OneWidget(icon);
        Assert.Equal(
            _tester.GetTopLeft(Field).Dx + _tester.GetSize(icon).Width + 7.0,
            _tester.GetTopLeft(Editable).Dx);
    }

    // Flutter: 'suffix widget is after the text', 'suffix widget respects visibility mode'
    [Fact]
    public void SuffixWidgetIsAfterTheTextAndRespectsVisibilityMode()
    {
        Finder icon = Find.ByIcon(CupertinoIcons.Add);
        _tester.PumpWidget(App(new CupertinoTextField(suffix: new Icon(CupertinoIcons.Add))));
        Assert.Equal(_tester.GetTopLeft(icon).Dx, _tester.GetTopRight(Editable).Dx + 7.0);
        Assert.Equal(
            _tester.GetTopRight(Field).Dx - _tester.GetSize(icon).Width - 7.0,
            _tester.GetTopRight(Editable).Dx);

        _tester.PumpWidget(App(new CupertinoTextField(
            suffix: new Icon(CupertinoIcons.Add),
            suffixMode: OverlayVisibilityMode.NotEditing)));
        Finds.OneWidget(icon);

        _tester.EnterText(Field, "text input");
        _tester.Pump();
        Finds.OneWidget(Find.Text("text input"));
        Finds.Nothing(icon);
    }

    // Flutter: 'RTL puts attachments to the right places'
    [Fact]
    public void RtlPutsAttachmentsToTheRightPlaces()
    {
        _tester.PumpWidget(new CupertinoApp(home: new Directionality(
            TextDirection.Rtl,
            new Center(child: new CupertinoTextField(
                padding: EdgeInsets.All(20.0),
                prefix: new Icon(CupertinoIcons.Book),
                clearButtonMode: OverlayVisibilityMode.Always)))));

        Assert.Equal(800.0 - 24.0, _tester.GetTopLeft(Find.ByIcon(CupertinoIcons.Book)).Dx);
        Assert.Equal(24.0, _tester.GetTopRight(Find.ByIcon(CupertinoIcons.ClearThickCircled)).Dx);
    }

    // Flutter: 'CrossAxisAlignment start/end positions the prefix and suffix at the top/bottom of the field'
    [Theory]
    [InlineData(CrossAxisAlignment.Start)]
    [InlineData(CrossAxisAlignment.End)]
    public void CrossAxisAlignmentPositionsThePrefixAndSuffix(CrossAxisAlignment alignment)
    {
        bool start = alignment == CrossAxisAlignment.Start;
        Widget Attachment(IconData icon) =>
            start ? new Icon(icon) : new SizedBox(width: 48, height: 48, child: new Icon(icon));
        _tester.PumpWidget(App(new CupertinoTextField(
            padding: EdgeInsets.Zero, // Preventing delta position.dy
            prefix: Attachment(CupertinoIcons.Add),
            suffix: Attachment(CupertinoIcons.Clear),
            crossAxisAlignment: alignment)));

        double editableDy = _tester.GetTopLeft(Editable).Dy;
        double prefixDy = _tester.GetTopLeft(Find.ByIcon(CupertinoIcons.Add)).Dy;
        double suffixDy = _tester.GetTopLeft(Find.ByIcon(CupertinoIcons.Clear)).Dy;
        if (start)
        {
            Assert.Equal(editableDy, prefixDy);
            Assert.Equal(editableDy, suffixDy);
        }
        else
        {
            Assert.True(prefixDy < editableDy);
            Assert.True(suffixDy < editableDy);
        }
    }

    // CLEAR BUTTON

    // Flutter: 'clear button shows with right visibility mode'
    [Fact]
    public void ClearButtonShowsWithRightVisibilityMode()
    {
        var controller = new TextEditingController();
        Finder clear = Find.ByIcon(CupertinoIcons.ClearThickCircled);
        void PumpField(OverlayVisibilityMode mode) => _tester.PumpWidget(App(new CupertinoTextField(
            controller: controller,
            placeholder: "placeholder does not affect clear button",
            clearButtonMode: mode)));

        PumpField(OverlayVisibilityMode.Always);
        Finds.OneWidget(clear);
        Assert.Equal(800.0 - 30.0 - 7.0, _tester.GetTopRight(Editable).Dx);

        PumpField(OverlayVisibilityMode.Editing);
        Finds.Nothing(clear);
        Assert.Equal(800.0 - 7.0, _tester.GetTopRight(Editable).Dx);

        _tester.EnterText(Field, "text input");
        _tester.Pump();
        Finds.OneWidget(clear);
        Finds.OneWidget(Find.Text("text input"));
        Assert.Equal(800.0 - 30.0 - 7.0, _tester.GetTopRight(Editable).Dx);

        PumpField(OverlayVisibilityMode.NotEditing);
        Finds.Nothing(clear);
        controller.Text = "";
        _tester.Pump();
        Finds.OneWidget(clear);
    }

    // Flutter: 'clear button removes text', 'tapping clear button also calls onChanged when text not empty'
    [Fact]
    public void ClearButtonRemovesTextAndCallsOnChanged()
    {
        var controller = new TextEditingController();
        var changes = new List<string>();
        int taps = 0;
        _tester.PumpWidget(App(new CupertinoTextField(
            controller: controller,
            placeholder: "placeholder",
            onChanged: changes.Add,
            onTap: () => taps++,
            clearButtonMode: OverlayVisibilityMode.Editing)));

        controller.Text = "text entry";
        _tester.Pump();
        _tester.Tap(Find.ByIcon(CupertinoIcons.ClearThickCircled));
        _tester.Pump();

        Assert.Equal("", controller.Text);
        Finds.OneWidget(Find.Text("placeholder"));
        Finds.Nothing(Find.Text("text entry"));
        Finds.Nothing(Find.ByIcon(CupertinoIcons.ClearThickCircled));
        Assert.Equal([""], changes);
        // The gesture builder leaves a tap on the clear button to the button.
        Assert.Equal(0, taps);
    }

    // Flutter: 'clear button yields precedence to suffix'
    [Fact]
    public void ClearButtonYieldsPrecedenceToSuffix()
    {
        var controller = new TextEditingController();
        _tester.PumpWidget(App(new CupertinoTextField(
            controller: controller,
            clearButtonMode: OverlayVisibilityMode.Always,
            suffix: new Icon(CupertinoIcons.AddCircledSolid),
            suffixMode: OverlayVisibilityMode.Editing)));

        Finds.OneWidget(Find.ByIcon(CupertinoIcons.ClearThickCircled));
        Finds.Nothing(Find.ByIcon(CupertinoIcons.AddCircledSolid));
        Assert.Equal(800.0 - 30.0 - 7.0, _tester.GetTopRight(Editable).Dx);

        controller.Text = "non empty text";
        _tester.Pump();
        Finds.Nothing(Find.ByIcon(CupertinoIcons.ClearThickCircled));
        Finds.OneWidget(Find.ByIcon(CupertinoIcons.AddCircledSolid));
        Assert.Equal(800.0 - 24.0 - 7.0, _tester.GetTopRight(Editable).Dx);
    }

    // PLACEHOLDER

    // Flutter: 'placeholder respects textAlign'
    [Fact]
    public void PlaceholderRespectsTextAlign()
    {
        _tester.PumpWidget(App(new CupertinoTextField(placeholder: "placeholder", textAlign: TextAlign.Right)));
        Assert.Equal(TextAlign.Right, _tester.Widget<Text>(Find.Text("placeholder")).TextAlign);
        Assert.Equal(TextAlign.Right, _tester.Widget<EditableText>(Editable).TextAlign);
    }

    // Flutter: 'placeholder dark mode', 'placeholders are lightly colored and disappears once typing starts'
    [Theory]
    [InlineData(Brightness.Light)]
    [InlineData(Brightness.Dark)]
    public void PlaceholdersAreLightlyColoredAndDisappearOnceTypingStarts(Brightness brightness)
    {
        _tester.PumpWidget(App(new CupertinoTextField(placeholder: "placeholder"), brightness));
        Text placeholder = _tester.Widget<Text>(Find.Text("placeholder"));
        ColorMatchers.AssertSameColorAs(
            brightness == Brightness.Light
                ? CupertinoColors.PlaceholderText.Color
                : CupertinoColors.PlaceholderText.DarkColor,
            placeholder.Style!.Color);

        _tester.EnterText(Field, "input");
        _tester.Pump();
        Assert.False(Visibility.Of(_tester.Element(Find.Text("placeholder"))));
    }

    // Flutter: "placeholderStyle modifies placeholder's style and doesn't affect text's style"
    [Fact]
    public void PlaceholderStyleModifiesPlaceholderStyleOnly()
    {
        _tester.PumpWidget(App(new CupertinoTextField(
            placeholder: "placeholder",
            style: new TextStyle(Color: new Color(0x00FFFFFF), FontWeight: FontWeight.W300),
            placeholderStyle: new TextStyle(Color: new Color(0xAAFFFFFF), FontWeight: FontWeight.W600))));

        Text placeholder = _tester.Widget<Text>(Find.Text("placeholder"));
        Assert.Equal(new Color(0xAAFFFFFF), placeholder.Style!.Color);
        Assert.Equal(FontWeight.W600, placeholder.Style.FontWeight);

        _tester.EnterText(Field, "input");
        _tester.Pump();
        EditableText inputText = _tester.Widget<EditableText>(Editable);
        Assert.Equal(new Color(0x00FFFFFF), inputText.Style.Color);
        Assert.Equal(FontWeight.W300, inputText.Style.FontWeight);
    }

    // Flutter: 'placeholder style overflow works'
    [Fact]
    public void PlaceholderStyleOverflowWorks()
    {
        string placeholder = string.Concat(Enumerable.Repeat("hint text", 20));
        _tester.PumpWidget(App(new CupertinoTextField(
            placeholder: placeholder,
            placeholderStyle: new TextStyle(FontSize: 14.0, Overflow: TextOverflow.Fade))));
        _tester.PumpAndSettle();
        Text widget = _tester.Widget<Text>(Find.Text(placeholder));
        Assert.Equal(TextOverflow.Fade, widget.Overflow);
        Assert.Equal(TextOverflow.Fade, widget.Style!.Overflow);
    }

    // Flutter: 'Does not shrink in height when enters text when there is large single-line placeholder'
    [Fact]
    public void DoesNotShrinkInHeightWithALargeSingleLinePlaceholder()
    {
        var controller = new TextEditingController();
        _tester.PumpWidget(new CupertinoApp(home: new Align(
            alignment: Alignment.TopCenter,
            child: new CupertinoTextField(
                placeholderStyle: new TextStyle(FontSize: 100),
                placeholder: "p",
                controller: controller))));

        Rect withPlaceholder = _tester.GetRect(Field);
        controller.Value = new TextEditingValue("input");
        _tester.Pump();
        Assert.Equal(withPlaceholder, _tester.GetRect(Field));
    }

    // Flutter: 'Does not match the height of a multiline placeholder'
    [Fact]
    public void DoesNotMatchTheHeightOfAMultilinePlaceholder()
    {
        var controller = new TextEditingController();
        _tester.PumpWidget(new CupertinoApp(home: new Align(
            alignment: Alignment.TopCenter,
            child: new CupertinoTextField(
                placeholderStyle: new TextStyle(FontSize: 100),
                placeholder: new string('p', 50),
                maxLines: null,
                controller: controller))));

        Rect withPlaceholder = _tester.GetRect(Field);
        controller.Value = new TextEditingValue("input");
        _tester.Pump();
        Rect withText = _tester.GetRect(Field);
        Assert.Equal(withPlaceholder.Top, withText.Top);
        Assert.True(withPlaceholder.Height > withText.Height);
        Assert.True(withText.Height > 100);
    }

    // Flutter: 'Placeholder is baseline aligned with text'
    [Fact]
    public void PlaceholderIsBaselineAlignedWithText()
    {
        void Check(double placeholderSize, double textSize)
        {
            _tester.PumpWidget(App(new CupertinoTextField(
                minLines: 4,
                maxLines: 6,
                placeholder: "hint text",
                placeholderStyle: new TextStyle(FontSize: placeholderSize),
                style: new TextStyle(FontSize: textSize))));
            _tester.EnterText(Field, "text");
            _tester.Pump();

            const double baselineRatio = 0.8;
            double expected = _tester.GetTopLeft(Find.Text("hint text")).Dy
                              + (placeholderSize * baselineRatio) - (textSize * baselineRatio);
            Assert.Equal(expected, _tester.GetTopLeft(Find.Text("text")).Dy, 1.0);
        }

        Check(40.0, 20.0);
        _tester.EnterText(Field, "");
        _tester.Pump();
        Check(20.0, 40.0);
    }

    // Flutter: 'Text field with placeholder has correct intrinsic height/width',
    // 'Editable text in text field with placeholder is hit-testable'
    [Fact]
    public void FieldWithPlaceholderHasIntrinsicsAndIsHitTestable()
    {
        _tester.PumpWidget(App(new IntrinsicHeight(child: new CupertinoTextField(placeholder: "placeholder"))));
        Assert.True(_tester.GetSize(Field).Height > 0.0);

        _tester.PumpWidget(App(new IntrinsicWidth(child: new CupertinoTextField(placeholder: "placeholder"))));
        Assert.True(_tester.GetSize(Field).Width > 0.0);

        _tester.PumpWidget(App(new CupertinoTextField(placeholder: "placeholder")));
        // The placeholder is painted below the editable text and never hit.
        var result = new BoxHitTestResult();
        RenderBaselineAlignedStack stack = _tester.RenderObject<RenderBaselineAlignedStack>(
            Find.ByType<BaselineAlignedStack>());
        Assert.True(stack.HitTest(result, stack.GlobalToLocal(_tester.GetCenter(Editable))));
        Assert.Contains(result.Path, entry => entry.Target is RenderEditable);
    }

    // TEXT ALIGN VERTICAL

    // Flutter: the 'textAlignVertical position' groups ('simple case' and 'tall prefix')
    [Theory]
    [InlineData(null, false, 207.0)]
    [InlineData(0.0, false, 291.5)]
    [InlineData(1.0, false, 376.0)]
    [InlineData(0.75, false, 354.875)]
    [InlineData(null, true, 291.5)]
    [InlineData(-1.0, true, 241.5)]
    [InlineData(1.0, true, 341.5)]
    [InlineData(0.75, true, 329.0)]
    public void TextAlignVerticalPosition(double? y, bool tallPrefix, double top)
    {
        var focusNode = new FocusNode();
        var size = new Size(200.0, 200.0);
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new Align(
            child: new SizedBox(
                width: size.Width,
                height: size.Height,
                child: new CupertinoTextField(
                    textAlignVertical: y is { } value ? new TextAlignVertical(value) : null,
                    focusNode: focusNode,
                    expands: true,
                    maxLines: null,
                    prefix: tallPrefix ? new SizedBox(height: 100, width: 10) : null))))));

        Assert.Equal(size, _tester.GetSize(Field));
        // Tapping anywhere inside focuses the field.
        Assert.False(focusNode.HasFocus);
        _tester.TapAt(_tester.GetTopLeft(Field));
        _tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        focusNode.Unfocus();
        _tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        _tester.TapAt(_tester.GetBottomLeft(Field) + new Offset(0.0, -1.0));
        _tester.PumpAndSettle();
        _tester.Pump(Ms(300));
        Assert.True(focusNode.HasFocus);

        Assert.Equal(size.Height, _tester.GetTopLeft(Field).Dy, 4);
        Assert.Equal(top, _tester.GetTopLeft(Editable).Dy, 4);
    }

    // Flutter: 'Placeholder and editable text with differing font sizes'
    [Fact]
    public void PlaceholderAndEditableTextWithDifferingFontSizes()
    {
        void PumpField(TextAlignVertical alignment) => _tester.PumpWidget(App(new CupertinoPageScaffold(
            child: new Align(child: new SizedBox(
                width: 200,
                height: 200,
                child: new CupertinoTextField(
                    placeholder: "hint text",
                    placeholderStyle: new TextStyle(FontSize: 30.0),
                    style: new TextStyle(FontSize: 20.0),
                    textAlignVertical: alignment))))));

        PumpField(TextAlignVertical.Top);
        _tester.EnterText(Field, "text");
        _tester.Pump();
        Assert.Equal(207.0, _tester.GetTopLeft(Editable).Dy, 4);
        PumpField(TextAlignVertical.Center);
        Assert.Equal(290.0, _tester.GetTopLeft(Editable).Dy, 4);
        PumpField(TextAlignVertical.Bottom);
        Assert.Equal(373.0, _tester.GetTopLeft(Editable).Dy, 4);
    }

    // EDITING AND FORWARDED PROPERTIES

    // Flutter: 'can control text content via controller', 'cannot enter new lines onto single line TextField'
    [Fact]
    public void CanControlTextContentViaController()
    {
        var controller = new TextEditingController();
        _tester.PumpWidget(App(new CupertinoTextField(controller: controller)));
        controller.Text = "controller text";
        _tester.Pump();
        Finds.OneWidget(Find.Text("controller text"));
        controller.Text = "";
        _tester.Pump();
        Finds.Nothing(Find.Text("controller text"));

        _tester.EnterText(Field, "abc\ndef");
        Assert.Equal("abcdef", controller.Text);
    }

    // Dart's `didUpdateWidget`: a local controller starts from the value of the controller it replaces.
    [Fact]
    public void RemovingTheControllerKeepsItsValue()
    {
        var controller = new TextEditingController("kept");
        _tester.PumpWidget(App(new CupertinoTextField(controller: controller)));
        _tester.PumpWidget(App(new CupertinoTextField()));
        Finds.OneWidget(Find.Text("kept"));
        Assert.NotSame(controller, _tester.Widget<EditableText>(Editable).Controller);
        _tester.PumpWidget(App(new CupertinoTextField(controller: controller)));
        Assert.Same(controller, _tester.Widget<EditableText>(Editable).Controller);
    }

    // Flutter: 'sets cursorOpacityAnimates on EditableText correctly', 'iOS cursor has offset', 'Cursor radius is
    // 2.0', 'textDirection is passed to EditableText', 'clipBehavior has expected defaults', 'textSelectionControls
    // is passed to EditableText', the 'enableInlinePrediction' cases
    [Fact]
    public void ForwardsPropertiesToEditableText()
    {
        _tester.PumpWidget(App(new CupertinoTextField(autofocus: true)));
        EditableText editable = _tester.Widget<EditableText>(Editable);
        Assert.True(editable.CursorOpacityAnimates);
        Assert.Equal(new Offset(-2.0, 0.0), editable.CursorOffset);
        Assert.Equal(Radius.Circular(2.0), RenderEditable.CursorRadius);
        Assert.Equal(Clip.HardEdge, _tester.Widget<CupertinoTextField>(Field).ClipBehavior);
        Assert.Null(editable.EnableInlinePrediction);

        TextSelectionControls controls = CupertinoTextSelectionControls.Instance;
        _tester.PumpWidget(App(new CupertinoTextField(
            cursorOpacityAnimates: false,
            textDirection: TextDirection.Rtl,
            selectionControls: controls,
            enableInlinePrediction: true)));
        editable = _tester.Widget<EditableText>(Editable);
        Assert.False(editable.CursorOpacityAnimates);
        Assert.Equal(TextDirection.Rtl, editable.TextDirection);
        Assert.Same(controls, editable.SelectionControls);
        Assert.True(editable.EnableInlinePrediction);

        _tester.PumpWidget(App(CupertinoTextField.Borderless(enableInlinePrediction: true)));
        Assert.True(_tester.Widget<EditableText>(Editable).EnableInlinePrediction);
    }

    // Flutter: the 'MaxLengthEnforcement' group
    [Theory]
    [InlineData(MaxLengthEnforcement.None)]
    [InlineData(MaxLengthEnforcement.Enforced)]
    [InlineData(MaxLengthEnforcement.TruncateAfterCompositionEnds)]
    [InlineData(null)]
    public void MaxLengthEnforcementCases(MaxLengthEnforcement? enforcement)
    {
        var formatters = new List<TextInputFormatter>();
        _tester.PumpWidget(App(new CupertinoTextField(
            maxLength: 5,
            maxLengthEnforcement: enforcement,
            inputFormatters: formatters)));
        // Flutter: 'Do not add LengthLimiting formatter to the user supplied list'
        Assert.Empty(formatters);

        EditableText.EditableTextState state = _tester.State<EditableText.EditableTextState>(Editable);
        state.UpdateEditingValue(new TextEditingValue("abc", TextSelection.Collapsed(3)));
        Assert.Equal("abc", state.CurrentTextEditingValue.Text);

        state.UpdateEditingValue(new TextEditingValue("abcde", TextSelection.Collapsed(5), new TextRange(3, 5)));
        Assert.Equal("abcde", state.CurrentTextEditingValue.Text);

        state.UpdateEditingValue(new TextEditingValue("abcdef", TextSelection.Collapsed(6), new TextRange(3, 6)));
        // Android's default is `enforced`.
        bool enforced = enforcement is MaxLengthEnforcement.Enforced or null;
        Assert.Equal(enforced ? "abcde" : "abcdef", state.CurrentTextEditingValue.Text);

        state.UpdateEditingValue(new TextEditingValue("abcdef", TextSelection.Collapsed(6)));
        Assert.Equal(
            enforcement == MaxLengthEnforcement.None ? "abcdef" : "abcde",
            state.CurrentTextEditingValue.Text);
    }

    // Flutter: 'text field respects keyboardAppearance from theme', 'text field can override keyboardAppearance
    // from theme'
    [Theory]
    [InlineData(null, "Brightness.dark")]
    [InlineData(Brightness.Light, "Brightness.light")]
    public void RespectsKeyboardAppearance(Brightness? keyboardAppearance, string expected)
    {
        _tester.PumpWidget(App(new CupertinoTextField(keyboardAppearance: keyboardAppearance), Brightness.Dark));
        _tester.ShowKeyboard(Editable);
        Assert.Equal(expected, _tester.TestTextInput.SetClientArgs!["keyboardAppearance"]);
    }

    // THEME

    // Flutter: 'text field respects theme'
    [Fact]
    public void TextFieldRespectsTheme()
    {
        _tester.PumpWidget(App(new CupertinoTextField(), Brightness.Dark));
        ColorMatchers.AssertSameColorAs(new Color(0x33FFFFFF), FieldDecoration.Border!.Bottom.Color);
        _tester.EnterText(Field, "smoked meat");
        _tester.Pump();
        ColorMatchers.AssertSameColorAs(CupertinoColors.White, _tester.Widget<EditableText>(Editable).Style.Color);
    }

    // Flutter: 'cursorColor respects theme'
    [Fact]
    public void CursorColorRespectsTheme()
    {
        _tester.PumpWidget(App(new CupertinoTextField()));
        _tester.Tap(Field);
        _tester.Pump();
        RenderEditable renderEditable = RenderEditable;
        ColorMatchers.AssertSameColorAs(CupertinoColors.ActiveBlue.Color, renderEditable.CursorColor);

        _tester.PumpWidget(App(new CupertinoTextField(), Brightness.Dark));
        _tester.Pump();
        ColorMatchers.AssertSameColorAs(CupertinoColors.ActiveBlue.DarkColor, renderEditable.CursorColor);

        _tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(primaryColor: new Color(0xFFF44336)),
            home: new Center(child: new CupertinoTextField())));
        _tester.Pump();
        ColorMatchers.AssertSameColorAs(new Color(0xFFF44336), renderEditable.CursorColor);
    }

    // Flutter: 'cursor can override color from theme'
    [Theory]
    [InlineData(Brightness.Light, 0x12345678u)]
    [InlineData(Brightness.Dark, 0x87654321u)]
    public void CursorCanOverrideColorFromTheme(Brightness brightness, uint expected)
    {
        CupertinoDynamicColor cursorColor = CupertinoDynamicColor.WithBrightness(
            color: new Color(0x12345678),
            darkColor: new Color(0x87654321));
        _tester.PumpWidget(App(new CupertinoTextField(cursorColor: cursorColor), brightness));
        ColorMatchers.AssertSameColorAs(new Color(expected), _tester.Widget<EditableText>(Editable).CursorColor);
    }

    // Flutter: 'uses DefaultSelectionStyle for selection and cursor colors if provided'
    [Fact]
    public void UsesDefaultSelectionStyleForSelectionAndCursorColors()
    {
        var selectionColor = new Color(0xFF000000);
        var cursorColor = new Color(0xFFFFFFFF);
        _tester.PumpWidget(App(new DefaultSelectionStyle(
            selectionColor: selectionColor,
            cursorColor: cursorColor,
            child: new CupertinoTextField(autofocus: true))));
        _tester.Pump();
        EditableText editable = _tester.Widget<EditableText>(Editable);
        Assert.Equal(selectionColor, editable.SelectionColor);
        Assert.Equal(cursorColor, editable.CursorColor);
    }

    // Flutter: 'Text field drops selection color when losing focus'
    [Fact]
    public void TextFieldDropsSelectionColorWhenLosingFocus()
    {
        Key key1 = new UniqueKey();
        Key key2 = new UniqueKey();
        var controller1 = new TextEditingController();
        _tester.PumpWidget(App(new DefaultSelectionStyle(
            selectionColor: CupertinoColors.ActiveOrange,
            cursorColor: CupertinoColors.DestructiveRed,
            child: new Column(children:
            [
                new CupertinoTextField(key: key1, controller: controller1),
                new CupertinoTextField(key: key2),
            ]))));
        Color? SelectionColorOf(Finder field) => _tester.Widget<EditableText>(
            Find.Descendant(of: field, matching: Editable)).SelectionColor;

        _tester.Tap(Find.ByKey(key1));
        _tester.EnterText(Find.ByKey(key1), "abcd");
        _tester.Pump();
        _tester.Tap(Find.ByKey(key2));
        _tester.EnterText(Find.ByKey(key2), "dcba");
        _tester.PumpAndSettle();

        _tester.Tap(Find.ByKey(key1));
        controller1.Selection = new TextSelection(0, 4);
        _tester.Pump();
        Assert.Equal(new TextSelection(0, 4), controller1.Selection);
        ColorMatchers.AssertSameColorAs(CupertinoColors.ActiveOrange, SelectionColorOf(Find.ByKey(key1)));
        Assert.Null(SelectionColorOf(Find.ByKey(key2)));

        _tester.Tap(Find.ByKey(key2));
        _tester.Pump();
        Assert.Null(SelectionColorOf(Find.ByKey(key1)));
        ColorMatchers.AssertSameColorAs(CupertinoColors.ActiveOrange, SelectionColorOf(Find.ByKey(key2)));
    }

    // Flutter: 'selection handles color respects CupertinoTheme'
    [Fact]
    public void SelectionHandlesColorRespectsCupertinoTheme()
    {
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.IOS;
        var expected = new Color(0xFF0AC8FF);
        _tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(selectionHandleColor: CupertinoColors.DestructiveRed),
            home: new Center(child: new CupertinoTheme(
                new CupertinoThemeData(selectionHandleColor: expected),
                new CupertinoTextField(controller: new TextEditingController("Some text."))))));

        _tester.TapAt(TextOffsetToPosition(0));
        _tester.Pump();
        _tester.TapAt(TextOffsetToPosition(0));
        _tester.PumpAndSettle();
        Finder paints = Find.Descendant(Find.ByType<SelectionHandleOverlay>(), Find.ByType<CustomPaint>());
        Finds.NWidgets(paints, 2);
        for (int i = 0; i < 2; i++)
        {
            PaintAssert.Paints(_tester.RecordPaint(paints.At(i)), new PaintPattern().Path(color: expected));
        }
    }

    // FOCUS AND TAPS

    // Flutter: 'onTap is called upon tap', 'onTap does not work when the text field is disabled'
    [Fact]
    public void OnTapIsCalledUponTapWhenEnabled()
    {
        int tapCount = 0;
        void PumpField(bool enabled) =>
            _tester.PumpWidget(App(new CupertinoTextField(enabled: enabled, onTap: () => tapCount++)));

        PumpField(true);
        _tester.Tap(Field);
        _tester.Pump();
        Assert.Equal(1, tapCount);

        // Wait out the double tap interval so the next tap doesn't end up being recognized as a double tap.
        _tester.Pump(TimeSpan.FromSeconds(1));
        // Double tap count as one single tap.
        _tester.Tap(Field);
        _tester.Pump(Ms(100));
        _tester.Tap(Field);
        _tester.Pump();
        Assert.Equal(2, tapCount);

        _tester.Pump(TimeSpan.FromSeconds(1));
        PumpField(false);
        _tester.Tap(Field);
        _tester.Pump();
        Assert.Equal(2, tapCount);

        _tester.Pump(TimeSpan.FromSeconds(1));
        PumpField(true);
        _tester.Tap(Field);
        Assert.Equal(3, tapCount);
    }

    // Flutter: 'Focus test when the text field is disabled'
    [Fact]
    public void ADisabledFieldCannotBeFocused()
    {
        var focusNode = new FocusNode();
        _tester.PumpWidget(App(new CupertinoTextField(focusNode: focusNode)));
        Assert.False(focusNode.HasFocus);
        focusNode.RequestFocus();
        _tester.Pump();
        Assert.True(focusNode.HasFocus);

        _tester.PumpWidget(App(new CupertinoTextField(enabled: false, focusNode: focusNode)));
        focusNode.RequestFocus();
        _tester.Pump();
        Assert.False(focusNode.HasFocus);
    }

    // Flutter: 'The second CupertinoTextField is clicked, triggers the onTapOutside callback of the previous
    // CupertinoTextField'
    [Fact]
    public void TappingAnotherFieldTriggersOnTapOutsideOfThePreviousOne()
    {
        Key[] keys = [new UniqueKey(), new UniqueKey(), new UniqueKey()];
        bool[] outside = new bool[3];
        var children = new List<Widget> { new Text("Outside") };
        for (int i = 0; i < 3; i++)
        {
            int index = i;
            children.Add(new CupertinoTextField(
                key: keys[i],
                groupId: $"Group {i}",
                onTapOutside: _ => outside[index] = true));
        }

        _tester.PumpWidget(new CupertinoApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new Column(children: children))));
        _tester.Pump();

        void Click(Key key)
        {
            _tester.Tap(Find.ByKey(key));
            _tester.EnterText(Find.ByKey(key), "Hello");
            _tester.Pump();
        }

        Click(keys[0]);
        Assert.Equal([false, false, false], outside);
        Click(keys[1]);
        Assert.Equal([true, false, false], outside);
        Click(keys[2]);
        Assert.Equal([true, true, false], outside);
        _tester.Tap(Find.Text("Outside"));
        Assert.Equal([true, true, true], outside);
    }

    // Flutter: 'Tapping outside loses focus on desktop', "Tapping outside doesn't lose focus on mobile",
    // "Tapping on border doesn't lose focus"
    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void TapRegionIntegration(TargetPlatform platform)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        var focusNode = new FocusNode(debugLabel: "Test Node");
        _tester.PumpWidget(App(new SizedBox(
            width: 100,
            height: 100,
            child: new CupertinoTextField(autofocus: true, focusNode: focusNode))));
        _tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        _tester.TapAt(_tester.GetTopLeft(Field) + new Offset(1, 1));
        _tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        _tester.TapAt(new Offset(10, 10));
        _tester.Pump();
        Assert.Equal(!IsDesktop, focusNode.HasPrimaryFocus);
    }

    // Flutter: "Arrow keys don't move input focus"
    [Fact]
    public void ArrowKeysDoNotMoveInputFocus()
    {
        FocusNode[] nodes = [new(), new(), new(), new(), new()];
        Widget Box(int index) => new SizedBox(
            width: 100.0,
            child: new CupertinoTextField(controller: new TextEditingController(), focusNode: nodes[index]));
        _tester.PumpWidget(App(new Column(
            mainAxisAlignment: MainAxisAlignment.Center,
            mainAxisSize: MainAxisSize.Min,
            children:
            [
                Box(0),
                new Row(
                    mainAxisAlignment: MainAxisAlignment.Center,
                    mainAxisSize: MainAxisSize.Min,
                    children: [Box(1), Box(2), Box(3)]),
                Box(4),
            ])));

        nodes[2].RequestFocus();
        _tester.Pump();
        Assert.True(nodes[2].HasPrimaryFocus);
        foreach (LogicalKeyboardKey key in new[]
                 {
                     LogicalKeyboardKey.ArrowUp, LogicalKeyboardKey.ArrowDown,
                     LogicalKeyboardKey.ArrowLeft, LogicalKeyboardKey.ArrowRight,
                 })
        {
            _tester.SendKeyEvent(key);
            _tester.Pump();
            Assert.True(nodes[2].HasPrimaryFocus);
        }
    }

    // Flutter: 'Scrolling shortcuts are disabled in text fields'
    [Fact]
    public void ScrollingShortcutsAreDisabledInTextFields()
    {
        bool scrollInvoked = false;
        _tester.PumpWidget(new CupertinoApp(home: new Actions(
            actions: new Dictionary<Type, FlutterAction>
            {
                [typeof(ScrollIntent)] = new CallbackAction<ScrollIntent>(_ =>
                {
                    scrollInvoked = true;
                    return null;
                }),
            },
            child: new ListView(children:
            [
                new Padding(EdgeInsets.Symmetric(vertical: 200)),
                new CupertinoTextField(),
                new Padding(EdgeInsets.Symmetric(vertical: 800)),
            ]))));
        _tester.Pump();
        _tester.TapAt(_tester.GetTopLeft(Field));

        _tester.SendKeyEvent(LogicalKeyboardKey.Space);
        Assert.False(scrollInvoked);
        _tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown);
        Assert.False(scrollInvoked);
    }

    // Flutter: 'when CupertinoTextField would be blocked by keyboard, it is shown with enough space for the
    // selection handle'
    [Fact]
    public void ScrollsIntoViewWithEnoughSpaceForTheSelectionHandle()
    {
        var scrollController = new ScrollController();
        _tester.PumpWidget(App(new ListView(
            controller: scrollController,
            children:
            [
                new Container(height: 583), // Push field almost off screen.
                new CupertinoTextField(controller: new TextEditingController()),
                new Container(height: 1000),
            ])));
        Assert.Equal(0.0, scrollController.Offset);
        _tester.Tap(Field);
        _tester.PumpAndSettle();
        Assert.Equal(27.0, scrollController.Offset);
    }

    // SEMANTICS

    // Flutter: 'when enabled listens to onFocus events and gains focus', 'Activates the text field when receives
    // semantics focus on desktops', 'Cupertino text field semantics'
    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void WhenEnabledListensToFocusActions(TargetPlatform platform)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        var focusNode = new FocusNode();
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoTextField(focusNode: focusNode)));

        SemanticsNode node = _tester.GetSemantics(Field);
        SemanticsMatchers.ExpectSemantics(node, SemanticsMatchers.ContainsSemantics(
            inputType: SemanticsInputType.Text,
            isTextField: true,
            isFocusable: true,
            hasEnabledState: true,
            isEnabled: true,
            hasTapAction: true,
            hasFocusAction: true,
            hasDidGainAccessibilityFocusAction: IsDesktop,
            hasDidLoseAccessibilityFocusAction: IsDesktop));

        SemanticsOwner owner = _tester.RenderView.Owner!.SemanticsOwner!;
        Assert.False(focusNode.HasFocus);
        owner.PerformAction(node.Id, SemanticsActions.Focus);
        _tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);

        if (!IsDesktop)
        {
            return;
        }

        focusNode.Unfocus();
        _tester.PumpAndSettle();
        owner.PerformAction(node.Id, SemanticsActions.DidGainAccessibilityFocus);
        _tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        owner.PerformAction(node.Id, SemanticsActions.DidLoseAccessibilityFocus);
        _tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
    }

    // Flutter: 'when disabled does not listen to onFocus events or gain focus', 'Disabled Cupertino text field
    // semantics'
    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void WhenDisabledDoesNotListenToFocusActions(TargetPlatform platform)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        var focusNode = new FocusNode();
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoTextField(focusNode: focusNode, enabled: false)));

        SemanticsNode node = _tester.GetSemantics(Field);
        SemanticsMatchers.ExpectSemantics(node, SemanticsMatchers.ContainsSemantics(
            inputType: SemanticsInputType.Text,
            isTextField: true,
            isFocusable: true,
            hasEnabledState: true,
            isEnabled: false,
            isReadOnly: true,
            hasTapAction: false,
            hasFocusAction: false,
            hasDidGainAccessibilityFocusAction: IsDesktop,
            hasDidLoseAccessibilityFocusAction: IsDesktop));

        _tester.RenderView.Owner!.SemanticsOwner!.PerformAction(node.Id, SemanticsActions.Focus);
        _tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
    }

    // Flutter: 'when receives SemanticsAction.focus while already focused, shows keyboard',
    // '... while focused but read-only, does not show keyboard'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FocusActionWhileFocusedShowsTheKeyboardUnlessReadOnly(bool readOnly)
    {
        var focusNode = new FocusNode();
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoTextField(focusNode: focusNode, readOnly: readOnly)));
        focusNode.RequestFocus();
        _tester.PumpAndSettle();
        SemanticsNode node = _tester.GetSemantics(Field);

        _tester.TestTextInput.Log.Clear();
        _tester.RenderView.Owner!.SemanticsOwner!.PerformAction(node.Id, SemanticsActions.Focus);
        _tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        if (readOnly)
        {
            Assert.Empty(_tester.TestTextInput.Log);
        }
        else
        {
            Assert.Equal("TextInput.show", Assert.Single(_tester.TestTextInput.Log).Method);
        }
    }

    // Flutter: 'Readonly text field does not have tap action'
    [Fact]
    public void ReadonlyTextFieldDoesNotHaveTapAction()
    {
        _tester.PumpWidget(App(new CupertinoTextField(maxLength: 10, readOnly: true)));
        SemanticsMatchers.ExpectSemantics(
            _tester.GetSemantics(Field),
            SemanticsMatchers.ContainsSemantics(hasTapAction: false, isReadOnly: true));
    }

    // Flutter: 'Cupertino text field clear button semantics', 'Cupertino text field clear semantic label'
    [Theory]
    [InlineData(null, "Clear")]
    [InlineData("Delete Text", "Delete Text")]
    public void ClearButtonSemantics(string? label, string expected)
    {
        _tester.PumpWidget(Loose200(new CupertinoTextField(
            clearButtonMode: OverlayVisibilityMode.Always,
            clearButtonSemanticLabel: label)));
        Finds.OneWidget(Find.BySemanticsLabel(expected));
        SemanticsMatchers.ExpectSemantics(
            _tester.GetSemantics(Find.BySemanticsLabel(expected)),
            SemanticsMatchers.MatchesSemantics(isButton: true, hasTapAction: true, label: expected));
    }

    // SELECTION GESTURES AND TOOLBAR

    private void ExpectCupertinoToolbar(string kind)
    {
        // The upstream `_expectCupertinoToolbarFor...` helpers.
        string[] labels = (PlatformDefaults.TargetPlatform, kind) switch
        {
            (_, "none") => [],
            (TargetPlatform.Android, "partial") => ["Cut", "Copy", "Paste", "Share...", "Select All"],
            (TargetPlatform.IOS, "partial") => ["Cut", "Copy", "Paste", "Share...", "Look Up", "Search Web"],
            (TargetPlatform.MacOS, "partial") => ["Cut", "Copy", "Paste"],
            (_, "partial") => ["Cut", "Copy", "Paste", "Select All"],
            (TargetPlatform.IOS, _) => ["Paste", "Select All"],
            _ => ["Paste"],
        };
        Finds.NWidgets(Find.ByType<CupertinoButton>(), labels.Length);
        foreach (string label in labels)
        {
            Finds.OneWidget(Find.Text(label));
        }
    }

    // Flutter: 'tap moves cursor to the edge of the word it tapped on'
    [Fact]
    public void TapMovesCursorToTheEdgeOfTheWordOnIOS()
    {
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.IOS;
        var controller = new TextEditingController("Atwater Peel Sherbrooke Bonaventure");
        _tester.PumpWidget(App(new CupertinoTextField(controller: controller)));

        _tester.TapAt(_tester.GetTopLeft(Field) + new Offset(50.0, 5.0));
        _tester.Pump();
        // We moved the cursor.
        Assert.Equal(TextSelection.Collapsed(7, TextAffinity.Upstream), controller.Selection);
        // But don't trigger the toolbar.
        ExpectCupertinoToolbar("none");
    }

    // Flutter: 'slow double tap does not trigger double tap'
    [Theory]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void SlowDoubleTapDoesNotTriggerDoubleTap(TargetPlatform platform)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        var controller = new TextEditingController("Atwater Peel Sherbrooke Bonaventure");
        _tester.PumpWidget(App(new CupertinoTextField(controller: controller)));

        Offset position = TextOffsetToPosition(6); // Index of 'Atwate|r'.
        _tester.TapAt(position);
        _tester.Pump(Ms(500));
        _tester.TapAt(position);
        _tester.Pump();
        bool ios = platform == TargetPlatform.IOS;
        Assert.True(controller.Selection.IsCollapsed);
        Assert.Equal(ios ? 7 : 6, controller.Selection.BaseOffset);
        ExpectCupertinoToolbar(ios ? "collapsed" : "none");
    }

    // Flutter: 'double tap selects word for non-Apple platforms', 'double tap selects word for Apple platforms',
    // 'Tapping on a non-collapsed selection toggles the toolbar and retains the selection'
    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void DoubleTapSelectsWord(TargetPlatform platform)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        var controller = new TextEditingController("Atwater Peel Sherbrooke Bonaventure");
        _tester.PumpWidget(App(new CupertinoTextField(autofocus: true, controller: controller)));
        _tester.Pump();

        Offset position = TextOffsetToPosition(29); // Index of 'Bonav|enture'.
        _tester.TapAt(position);
        _tester.Pump(Ms(50));
        Assert.True(controller.Selection.IsCollapsed);
        _tester.TapAt(position);
        _tester.PumpAndSettle(Ms(500));
        Assert.Equal(new TextSelection(24, 35), controller.Selection);
        ExpectCupertinoToolbar("partial");

        if (platform != TargetPlatform.IOS)
        {
            return;
        }

        _tester.TapAt(position);
        _tester.PumpAndSettle();
        Assert.Equal(new TextSelection(24, 35), controller.Selection);
        ExpectCupertinoToolbar("none");
    }

    // Flutter: 'long press selects the word at the long press position and shows toolbar on non-Apple platforms',
    // 'long press moves cursor to the exact long press position and shows toolbar on Apple platforms'
    [Theory]
    [MemberData(nameof(AllPlatforms))]
    public void LongPressSelectsOrMovesTheCursor(TargetPlatform platform)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        var controller = new TextEditingController("Atwater Peel Sherbrooke Bonaventure");
        _tester.PumpWidget(App(new CupertinoTextField(autofocus: IsApple, controller: controller)));
        _tester.Pump();

        _tester.LongPressAt(TextOffsetToPosition(3));
        _tester.PumpAndSettle();
        Assert.Equal(IsApple ? TextSelection.Collapsed(3) : new TextSelection(0, 7), controller.Selection);
        ExpectCupertinoToolbar(IsApple ? "collapsed" : "partial");
    }

    // Flutter: 'Can select text by dragging with a mouse'
    [Fact]
    public void CanSelectTextByDraggingWithAMouse()
    {
        var controller = new TextEditingController();
        _tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(
            child: new CupertinoTextField(controller: controller, style: new TextStyle(FontSize: 10.0)))));
        _tester.EnterText(Field, "abc def ghi");
        _tester.PumpAndSettle();

        TestGesture gesture = _tester.StartGesture(TextOffsetToPosition(5), PointerDeviceKind.Mouse);
        _tester.Pump();
        gesture.MoveTo(TextOffsetToPosition(8));
        _tester.Pump();
        gesture.Up();
        _tester.PumpAndSettle();
        Assert.Equal(new TextSelection(5, 8), controller.Selection);
    }

    // Flutter: 'An obscured CupertinoTextField is not selectable when disabled', 'A read-only obscured
    // CupertinoTextField is not selectable', 'An obscured CupertinoTextField is selectable by default'
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(null, true, false)]
    [InlineData(null, false, true)]
    public void ObscuredFieldSelection(bool? enableInteractiveSelection, bool readOnly, bool selectable)
    {
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.IOS;
        var controller = new TextEditingController("Atwater Peel Sherbrooke Bonaventure");
        _tester.PumpWidget(App(new CupertinoTextField(
            controller: controller,
            obscureText: true,
            enableInteractiveSelection: enableInteractiveSelection,
            readOnly: readOnly)));

        Offset start = _tester.GetTopLeft(Field);
        _tester.TapAt(start + new Offset(150.0, 5.0));
        _tester.Pump(Ms(50));
        _tester.TapAt(start + new Offset(150.0, 5.0));
        _tester.PumpAndSettle();
        // Obscured text selects as one word.
        Assert.Equal(selectable ? new TextSelection(0, 35) : TextSelection.Collapsed(35), controller.Selection);
    }

    // Flutter: 'Check the toolbar appears below the TextField when there is not enough space above the TextField
    // to show it'
    [Theory]
    [InlineData(30.0, true)]
    [InlineData(150.0, false)]
    public void ToolbarAppearsBelowWhenThereIsNotEnoughSpaceAbove(double padding, bool below)
    {
        var controller = new TextEditingController();
        _tester.PumpWidget(new CupertinoApp(home: new Container(
            padding: EdgeInsets.All(padding),
            child: new CupertinoTextField(controller: controller))));
        _tester.EnterText(Field, "abc def ghi");
        // Plumix pushes the value into the render object at once; upstream taps before this frame.
        _tester.Pump();
        _tester.TapAt(TextOffsetToPosition(5));
        _tester.Pump();
        _tester.Pump(Ms(200));
        _tester.TapAt(TextOffsetToPosition(controller.Selection.BaseOffset) + new Offset(1.0, 3.0));
        _tester.Pump();
        _tester.Pump(Ms(300));

        double toolbarTop = _tester.GetTopLeft(Find.Text("Paste")).Dy;
        Assert.Equal(below, _tester.GetTopLeft(Field).Dy < toolbarTop);
    }

    // Flutter: 'builds CupertinoAdaptiveTextSelectionToolbar by default', 'contextMenuBuilder is used in place of
    // the default text selection toolbar'
    [Fact]
    public void ContextMenuBuilder()
    {
        void ShowToolbar()
        {
            _tester.LongPress(Editable);
            _tester.State<EditableText.EditableTextState>(Editable).ShowToolbar();
            _tester.PumpAndSettle();
        }

        _tester.PumpWidget(App(new CupertinoTextField(controller: new TextEditingController(""))));
        Finds.Nothing(Find.ByType<CupertinoAdaptiveTextSelectionToolbar>());
        ShowToolbar();
        Finds.OneWidget(Find.ByType<CupertinoAdaptiveTextSelectionToolbar>());

        Key key = new UniqueKey();
        _tester.PumpWidget(App(new CupertinoTextField(
            key: new UniqueKey(),
            controller: new TextEditingController(""),
            contextMenuBuilder: (_, _) => new Placeholder(key: key))));
        Finds.Nothing(Find.ByKey(key));
        ShowToolbar();
        Finds.OneWidget(Find.ByKey(key));
    }

    // Flutter: 'toolbar colors change with theme brightness, but nothing else'
    [Theory]
    [InlineData(Brightness.Light)]
    [InlineData(Brightness.Dark)]
    public void ToolbarColorsChangeWithThemeBrightnessButNothingElse(Brightness brightness)
    {
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester.PumpWidget(new CupertinoApp(
            theme: brightness == Brightness.Light
                ? null
                : new CupertinoThemeData(
                    brightness: Brightness.Dark,
                    textTheme: new CupertinoTextThemeData(
                        textStyle: new TextStyle(FontSize: 100, FontWeight: FontWeight.W800))),
            home: new Column(children:
            [
                new CupertinoTextField(controller: new TextEditingController("j'aime la poutine")),
            ])));
        _tester.LongPressAt(_tester.GetTopRight(Find.Text("j'aime la poutine")));
        _tester.PumpAndSettle();
        _tester.Pump(Ms(200));

        Text text = _tester.Widget<Text>(Find.Text("Paste"));
        ColorMatchers.AssertSameColorAs(
            brightness == Brightness.Light ? CupertinoColors.Black : CupertinoColors.White,
            text.Style!.Color);
        Assert.Equal(15, text.Style.FontSize);
        Assert.Equal(-0.15, text.Style.LetterSpacing);
        Assert.Equal(FontWeight.W400, text.Style.FontWeight);
    }

    // Flutter: 'shows selection handles'
    [Theory]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void ShowsSelectionHandles(TargetPlatform platform)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        _tester.PumpWidget(App(new CupertinoTextField(controller: new TextEditingController("lorem ipsum"))));
        _tester.TapAt(TextOffsetToPosition(5));
        RenderEditable.SelectWord(SelectionChangedCause.LongPress);
        _tester.PumpAndSettle();

        IReadOnlyList<FadeTransition> transitions =
            _tester.WidgetList<FadeTransition>(Find.ByType<FadeTransition>());
        Assert.Equal(2, transitions.Count);
        Assert.All(transitions, transition => Assert.Equal(1.0, transition.Opacity.Value));
    }

    // Flutter: 'toolbar should not reappear when editing value changes during a scroll', 'Does not crash when
    // editing value changes between consecutive scrolls'
    [Fact]
    public void ToolbarDoesNotReappearWhenTheValueChangesDuringAScroll()
    {
        var controller = new TextEditingController(string.Concat(Enumerable.Repeat("text ", 1000)));
        _tester.PumpWidget(App(new CupertinoTextField(controller: controller, maxLines: null)));
        EditableText.EditableTextState state = _tester.State<EditableText.EditableTextState>(Editable);

        // Long press to select the first word and show the toolbar.
        _tester.LongPressAt(TextOffsetToPosition(0));
        _tester.PumpAndSettle();
        Assert.True(state.SelectionOverlay!.ToolbarIsVisible);
        Assert.Equal(new TextSelection(0, 4), controller.Selection);

        // Scroll down so the selection is out of view, and change the text when the toolbar has been hidden.
        TestGesture gesture = _tester.StartGesture(_tester.GetCenter(Field), PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -200.0));
        _tester.Pump();
        gesture.Up();
        controller.Value = new TextEditingValue("a different value");
        _tester.PumpAndSettle();
        Assert.False(state.SelectionOverlay?.ToolbarIsVisible ?? false);

        gesture.Down(_tester.GetCenter(Field));
        gesture.MoveBy(new Offset(0.0, -100.0));
        _tester.Pump();
        gesture.Up();
        _tester.Pump();
        Assert.Null(_tester.TakeException());
    }

    // Flutter: 'debugFillProperties' has no upstream test for this widget; Dart's list with its defaults hidden.
    [DebugOnlyFact]
    public void DebugFillPropertiesHidesDefaults()
    {
        var builder = new DiagnosticPropertiesBuilder();
        new CupertinoTextField(maxLength: 3, enableInteractiveSelection: false).DebugFillProperties(builder);
        string[] names =
        [
            .. builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(node => node.Name!),
        ];
        Assert.Contains("maxLength", names);
        Assert.Contains("selectionEnabled", names);
        Assert.DoesNotContain("controller", names);
        Assert.DoesNotContain("maxLines", names);
        Assert.DoesNotContain("textAlign", names);
        Assert.DoesNotContain("contentCommitMimeTypes", names);
    }
}
