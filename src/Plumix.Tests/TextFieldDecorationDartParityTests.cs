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
// Dart parity source: material_ui/test/text_field_helper_text_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class TextFieldDecorationDartParityTests : TextFieldDartTestBase
{
    [Fact(DisplayName = "mobile obscureText control test")]
    public void MobileObscureTextControlTest()
    {
        SetPlatform(TargetPlatform.Android);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new TextField(obscureText: true, decoration: new InputDecoration(hintText: "Placeholder"))));
        tester.ShowKeyboard(Find.ByType<TextField>());

        const string testValue = "ABC";
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(text: testValue, selection: TextSelection.Collapsed(offset: testValue.Length)));

        tester.Pump();

        // Enter a character into the obscured field and verify that the character
        // is temporarily shown to the user and then changed to a bullet.
        const string newChar = "X";
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(
                text: testValue + newChar,
                selection: TextSelection.Collapsed(offset: testValue.Length + 1)));

        tester.Pump();

        string editText = ((TextSpan)FindRenderEditable(tester).Text!).Text!;
        Assert.Equal(newChar, editText[^1..]);

        tester.Pump(TimeSpan.FromSeconds(2));

        editText = ((TextSpan)FindRenderEditable(tester).Text!).Text!;
        Assert.Equal("\u2022", editText[^1..]);
    }

    [Theory(DisplayName = "desktop obscureText control test")]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void DesktopObscureTextControlTest(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new TextField(obscureText: true, decoration: new InputDecoration(hintText: "Placeholder"))));
        tester.ShowKeyboard(Find.ByType<TextField>());

        const string testValue = "ABC";
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(text: testValue, selection: TextSelection.Collapsed(offset: testValue.Length)));

        tester.Pump();

        // Enter a character into the obscured field and verify that the character
        // isn't shown to the user.
        const string newChar = "X";
        tester.TestTextInput.UpdateEditingValue(
            new TextEditingValue(
                text: testValue + newChar,
                selection: TextSelection.Collapsed(offset: testValue.Length + 1)));

        tester.Pump();

        string editText = ((TextSpan)FindRenderEditable(tester).Text!).Text!;
        Assert.Equal("\u2022", editText[^1..]);
    }

    [Fact(DisplayName = "infinite multi-line text hint text is not ellipsized by default")]
    public void InfiniteMultiLineTextHintTextIsNotEllipsizedByDefault()
    {
        FrameworkDartTester tester = Tester;
        const string kLongString = "Enter your email Enter your email Enter your "
            + "email Enter your email Enter your email Enter "
            + "your email Enter your email";
        const double defaultLineHeight = 24;
        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    maxLines: null,
                    decoration: new InputDecoration(labelText: "Email", hintText: kLongString))));
        Text hintText = tester.Widget<Text>(Find.Text(kLongString));
        Assert.Null(hintText.Overflow);
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text(kLongString));
        Assert.True(paragraph.Size.Height > defaultLineHeight * 2);
    }

    [Fact(DisplayName = "non-infinite multi-line hint text is  ellipsized by default")]
    public void NonInfiniteMultiLineHintTextIsEllipsizedByDefault()
    {
        FrameworkDartTester tester = Tester;
        const string kLongString = "Enter your email Enter your email Enter your "
            + "email Enter your email Enter your email Enter "
            + "your email Enter your email";
        const double defaultLineHeight = 24;
        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    maxLines: 2,
                    decoration: new InputDecoration(labelText: "Email", hintText: kLongString))));
        Text hintText = tester.Widget<Text>(Find.Text(kLongString));
        Assert.Equal(TextOverflow.Ellipsis, hintText.Overflow);
        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text(kLongString));
        Assert.True(paragraph.Size.Height < defaultLineHeight * 2 + 1e-10);
    }

    // Regression test for https://github.com/flutter/flutter/pull/29093
    [Fact(DisplayName = "errorText empty string")]
    public void ErrorTextEmptyString()
    {
        FrameworkDartTester tester = Tester;
        Key textFieldKey = new UniqueKey();
        Widget TextFormFieldBuilder(string? errorText)
        {
            return Boilerplate(
                child: new Column(
                    mainAxisAlignment: MainAxisAlignment.Center,
                    children: [
                        new TextFormField(
                            key: textFieldKey,
                            maxLength: 3,
                            maxLengthEnforcement: MaxLengthEnforcement.None,
                            decoration: new InputDecoration(counterText: "", errorText: errorText))]));
        }

        tester.PumpWidget(TextFormFieldBuilder(null));

        RenderBox FindInputBox() => tester.RenderObject<RenderBox>(Find.ByKey(textFieldKey));

        RenderBox inputBox = FindInputBox();
        Size errorNullInputSize = inputBox.Size;

        // Setting errorText causes the input's height to increase to accommodate it
        tester.PumpWidget(TextFormFieldBuilder("im errorText"));
        Assert.Equal(FindInputBox(), inputBox);
        Assert.True(inputBox.Size.Height > errorNullInputSize.Height);
        Assert.Equal(errorNullInputSize.Width, inputBox.Size.Width);
        Size errorInputSize = inputBox.Size;

        // Setting errorText to an empty string causes the input's height to
        // increase to accommodate it, even though it's not displayed.
        // This may or may not be ideal behavior, but it is legacy behavior and
        // there are visual tests that rely on it (see Github issue referenced at
        // the top of this test). A counterText of empty string does not affect
        // input height, however.
        tester.PumpWidget(TextFormFieldBuilder(""));
        Assert.Equal(FindInputBox(), inputBox);
        Assert.Equal(errorInputSize.Height, inputBox.Size.Height);
        Assert.Equal(errorNullInputSize.Width, inputBox.Size.Width);
    }

    [Fact(DisplayName = "Multiline hint text will wrap up to maxLines")]
    public void MultilineHintTextWillWrapUpToMaxLines()
    {
        FrameworkDartTester tester = Tester;
        Key textFieldKey = new UniqueKey();

        Widget Builder(int? maxLines, string hintMsg)
        {
            return Boilerplate(
                child: new TextField(
                    key: textFieldKey,
                    style: new TextStyle(Color: MaterialColors.Black, FontSize: 34.0),
                    maxLines: maxLines,
                    decoration: new InputDecoration(hintText: hintMsg)));
        }

        const string hintPlaceholder = "Placeholder";
        const string multipleLineText =
            "Here's a text, which is more than one line, to demonstrate the multiple line hint text";
        tester.PumpWidget(Builder(null, hintPlaceholder));

        RenderBox FindHintText(string hint) => tester.RenderObject<RenderBox>(Find.Text(hint));

        RenderBox hintTextBox = FindHintText(hintPlaceholder);
        Size oneLineHintSize = hintTextBox.Size;

        tester.PumpWidget(Builder(null, hintPlaceholder));
        Assert.Equal(hintTextBox, FindHintText(hintPlaceholder));
        Assert.Equal(oneLineHintSize, hintTextBox.Size);

        const int maxLines = 3;
        tester.PumpWidget(Builder(maxLines, multipleLineText));
        Text hintTextWidget = tester.Widget<Text>(Find.Text(multipleLineText));
        Assert.Equal(maxLines, hintTextWidget.MaxLines);
        Assert.True(FindHintText(multipleLineText).Size.Width >= oneLineHintSize.Width);
        Assert.True(FindHintText(multipleLineText).Size.Height >= oneLineHintSize.Height);
    }

    [Fact(DisplayName = "TextField errorText trumps helperText")]
    public void TextFieldErrorTextTrumpsHelperText()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new Theme(
                data: new ThemeData(useMaterial3: false),
                child: OverlayWith(
                    child: new TextField(
                        decoration: new InputDecoration(errorText: "error text", helperText: "helper text")))));
        Finds.Nothing(Find.Text("helper text"));
        Finds.OneWidget(Find.Text("error text"));
    }

    [Fact(DisplayName = "TextField with default helperStyle")]
    public void TextFieldWithDefaultHelperStyle()
    {
        FrameworkDartTester tester = Tester;
        var themeData = new ThemeData(hintColor: MaterialColors.Blue[500], useMaterial3: false);
        tester.PumpWidget(
            OverlayWith(
                child: new Theme(
                    data: themeData,
                    child: new TextField(decoration: new InputDecoration(helperText: "helper text")))));
        Text helperText = tester.Widget<Text>(Find.Text("helper text"));
        Assert.Equal(themeData.HintColor, helperText.Style!.Color);
        Assert.Equal(Typography.EnglishLike2014.BodySmall!.FontSize, helperText.Style!.FontSize);
    }

    [Fact(DisplayName = "TextField with specified helperStyle")]
    public void TextFieldWithSpecifiedHelperStyle()
    {
        FrameworkDartTester tester = Tester;
        var style = new TextStyle(Inherit: false, Color: MaterialColors.Pink[500], FontSize: 10.0);

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    decoration: new InputDecoration(helperText: "helper text", helperStyle: style))));
        Text helperText = tester.Widget<Text>(Find.Text("helper text"));
        Assert.Equal(style, helperText.Style);
    }

    [Fact(DisplayName = "TextField with default hintStyle")]
    public void TextFieldWithDefaultHintStyle()
    {
        FrameworkDartTester tester = Tester;
        var style = new TextStyle(Color: MaterialColors.Pink[500], FontSize: 10.0);
        var themeData = new ThemeData();

        tester.PumpWidget(
            OverlayWith(
                child: new Theme(
                    data: themeData,
                    child: new TextField(decoration: new InputDecoration(hintText: "Placeholder"), style: style))));

        Text hintText = tester.Widget<Text>(Find.Text("Placeholder"));
        Assert.Equal(themeData.ColorScheme.OnSurfaceVariant, hintText.Style!.Color);
        Assert.Equal(style.FontSize, hintText.Style!.FontSize);
    }

    [Fact(DisplayName = "Material2 - TextField with default hintStyle")]
    public void Material2TextFieldWithDefaultHintStyle()
    {
        FrameworkDartTester tester = Tester;
        var style = new TextStyle(Color: MaterialColors.Pink[500], FontSize: 10.0);
        var themeData = new ThemeData(useMaterial3: false, hintColor: MaterialColors.Blue[500]);

        tester.PumpWidget(
            OverlayWith(
                child: new Theme(
                    data: themeData,
                    child: new TextField(decoration: new InputDecoration(hintText: "Placeholder"), style: style))));

        Text hintText = tester.Widget<Text>(Find.Text("Placeholder"));
        Assert.Equal(themeData.HintColor, hintText.Style!.Color);
        Assert.Equal(style.FontSize, hintText.Style!.FontSize);
    }

    [Fact(DisplayName = "TextField with specified hintStyle")]
    public void TextFieldWithSpecifiedHintStyle()
    {
        FrameworkDartTester tester = Tester;
        var hintStyle = new TextStyle(Inherit: false, Color: MaterialColors.Pink[500], FontSize: 10.0);

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    decoration: new InputDecoration(hintText: "Placeholder", hintStyle: hintStyle))));

        Text hintText = tester.Widget<Text>(Find.Text("Placeholder"));
        Assert.Equal(hintStyle, hintText.Style);
    }

    [Fact(DisplayName = "TextField with specified prefixStyle")]
    public void TextFieldWithSpecifiedPrefixStyle()
    {
        FrameworkDartTester tester = Tester;
        var prefixStyle = new TextStyle(Inherit: false, Color: MaterialColors.Pink[500], FontSize: 10.0);

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    decoration: new InputDecoration(prefixText: "Prefix:", prefixStyle: prefixStyle))));

        Text prefixText = tester.Widget<Text>(Find.Text("Prefix:"));
        Assert.Equal(prefixStyle, prefixText.Style);
    }

    [Fact(DisplayName = "TextField prefix and suffix create a sibling node")]
    public void TextFieldPrefixAndSuffixCreateASiblingNode()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    controller: NewTextEditingController(text: "some text"),
                    decoration: new InputDecoration(prefixText: "Prefix", suffixText: "Suffix"))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(children: [
                    new TestSemantics(id: 2, textDirection: TextDirection.Ltr, label: "Prefix"),
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        value: "some text",
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 9,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled),
                    new TestSemantics(id: 3, textDirection: TextDirection.Ltr, label: "Suffix")
                ])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "TextField prefix icon and suffix icon create a sibling node")]
    public void TextFieldPrefixIconAndSuffixIconCreateASiblingNode()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    controller: NewTextEditingController(text: "some text"),
                    decoration: new InputDecoration(prefixIcon: new Text("Prefix"), suffixIcon: new Text("Suffix")))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(children: [
                    new TestSemantics(
                        textDirection: TextDirection.Ltr,
                        value: "some text",
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 9,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled),
                    new TestSemantics(textDirection: TextDirection.Ltr, label: "Prefix"),
                    new TestSemantics(textDirection: TextDirection.Ltr, label: "Suffix")
                ])]),
            ignoreId: true,
            ignoreTransform: true,
            ignoreRect: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "TextField with specified suffixStyle")]
    public void TextFieldWithSpecifiedSuffixStyle()
    {
        FrameworkDartTester tester = Tester;
        var suffixStyle = new TextStyle(Color: MaterialColors.Pink[500], FontSize: 10.0);

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(decoration: new InputDecoration(suffixText: ".com", suffixStyle: suffixStyle))));

        Text suffixText = tester.Widget<Text>(Find.Text(".com"));
        Assert.Equal(suffixStyle, suffixText.Style);
    }

    [Fact(DisplayName = "TextField prefix and suffix appear correctly with no hint or label")]
    public void TextFieldPrefixAndSuffixAppearCorrectlyWithNoHintOrLabel()
    {
        FrameworkDartTester tester = Tester;
        Key secondKey = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(
                child: new Column(children: [
                    new TextField(decoration: new InputDecoration(labelText: "First")),
                    new TextField(
                        key: secondKey,
                        decoration: new InputDecoration(prefixText: "Prefix", suffixText: "Suffix"))
                ])));

        Finds.OneWidget(Find.Text("Prefix"));
        Finds.OneWidget(Find.Text("Suffix"));

        // Focus the Input. The prefix should still display.
        tester.Tap(Find.ByKey(secondKey));
        tester.Pump();

        Finds.OneWidget(Find.Text("Prefix"));
        Finds.OneWidget(Find.Text("Suffix"));

        // Enter some text, and the prefix should still display.
        tester.EnterText(Find.ByKey(secondKey), "Hi");
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.OneWidget(Find.Text("Prefix"));
        Finds.OneWidget(Find.Text("Suffix"));
    }

    [Fact(DisplayName = "TextField prefix and suffix appear correctly with hint text")]
    public void TextFieldPrefixAndSuffixAppearCorrectlyWithHintText()
    {
        FrameworkDartTester tester = Tester;
        var hintStyle = new TextStyle(Inherit: false, Color: MaterialColors.Pink[500], FontSize: 10.0);
        Key secondKey = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(
                child: new Column(children: [
                    new TextField(decoration: new InputDecoration(labelText: "First")),
                    new TextField(
                        key: secondKey,
                        decoration: new InputDecoration(
                            hintText: "Hint",
                            hintStyle: hintStyle,
                            prefixText: "Prefix",
                            suffixText: "Suffix"))
                ])));

        // Neither the prefix or the suffix should initially be visible, only the hint.
        Assert.Equal(0.0, GetOpacity(tester, Find.Text("Prefix")));
        Assert.Equal(0.0, GetOpacity(tester, Find.Text("Suffix")));
        Assert.Equal(1.0, GetOpacity(tester, Find.Text("Hint")));

        tester.Tap(Find.ByKey(secondKey));
        tester.PumpAndSettle();

        // Focus the Input. The hint, prefix, and suffix should appear
        Assert.Equal(1.0, GetOpacity(tester, Find.Text("Prefix")));
        Assert.Equal(1.0, GetOpacity(tester, Find.Text("Suffix")));
        Assert.Equal(1.0, GetOpacity(tester, Find.Text("Hint")));

        // Enter some text, and the hint should disappear and the prefix and suffix
        // should continue to be visible
        tester.EnterText(Find.ByKey(secondKey), "Hi");
        tester.PumpAndSettle();

        Assert.Equal(1.0, GetOpacity(tester, Find.Text("Prefix")));
        Assert.Equal(1.0, GetOpacity(tester, Find.Text("Suffix")));
        Assert.Equal(0.0, GetOpacity(tester, Find.Text("Hint")));

        // Check and make sure that the right styles were applied.
        Text prefixText = tester.Widget<Text>(Find.Text("Prefix"));
        Assert.Equal(hintStyle, prefixText.Style);
        Text suffixText = tester.Widget<Text>(Find.Text("Suffix"));
        Assert.Equal(hintStyle, suffixText.Style);
    }

    [Fact(DisplayName = "TextField prefix and suffix appear correctly with label text")]
    public void TextFieldPrefixAndSuffixAppearCorrectlyWithLabelText()
    {
        FrameworkDartTester tester = Tester;
        var prefixStyle = new TextStyle(Color: MaterialColors.Pink[500], FontSize: 10.0);
        var suffixStyle = new TextStyle(Color: MaterialColors.Green[500], FontSize: 12.0);
        Key secondKey = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(
                child: new Column(children: [
                    new TextField(decoration: new InputDecoration(labelText: "First")),
                    new TextField(
                        key: secondKey,
                        decoration: new InputDecoration(
                            labelText: "Label",
                            prefixText: "Prefix",
                            prefixStyle: prefixStyle,
                            suffixText: "Suffix",
                            suffixStyle: suffixStyle))
                ])));

        // Not focused. The prefix and suffix should not appear, but the label should.
        Assert.Equal(0.0, GetOpacity(tester, Find.Text("Prefix")));
        Assert.Equal(0.0, GetOpacity(tester, Find.Text("Suffix")));
        Finds.OneWidget(Find.Text("Label"));

        // Focus the input. The label, prefix, and suffix should appear.
        tester.Tap(Find.ByKey(secondKey));
        tester.PumpAndSettle();

        Assert.Equal(1.0, GetOpacity(tester, Find.Text("Prefix")));
        Assert.Equal(1.0, GetOpacity(tester, Find.Text("Suffix")));
        Finds.OneWidget(Find.Text("Label"));

        // Enter some text. The label, prefix, and suffix should remain visible.
        tester.EnterText(Find.ByKey(secondKey), "Hi");
        tester.PumpAndSettle();

        Assert.Equal(1.0, GetOpacity(tester, Find.Text("Prefix")));
        Assert.Equal(1.0, GetOpacity(tester, Find.Text("Suffix")));
        Finds.OneWidget(Find.Text("Label"));

        // Check and make sure that the right styles were applied.
        Text prefixText = tester.Widget<Text>(Find.Text("Prefix"));
        Assert.Equal(prefixStyle, prefixText.Style);
        Text suffixText = tester.Widget<Text>(Find.Text("Suffix"));
        Assert.Equal(suffixStyle, suffixText.Style);
    }

    [Fact(DisplayName = "TextField label text animates")]
    public void TextFieldLabelTextAnimates()
    {
        FrameworkDartTester tester = Tester;
        Key secondKey = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(
                child: new Column(children: [
                    new TextField(decoration: new InputDecoration(labelText: "First")),
                    new TextField(key: secondKey, decoration: new InputDecoration(labelText: "Second"))
                ])));

        Offset pos = tester.GetTopLeft(Find.Text("Second"));

        // Focus the Input. The label should start animating upwards.
        tester.Tap(Find.ByKey(secondKey));
        tester.Idle();
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));

        Offset newPos = tester.GetTopLeft(Find.Text("Second"));
        Assert.True(newPos.Dy < pos.Dy);

        // Label should still be sliding upward.
        tester.Pump(TimeSpan.FromMilliseconds(50));
        pos = newPos;
        newPos = tester.GetTopLeft(Find.Text("Second"));
        Assert.True(newPos.Dy < pos.Dy);
    }

    [Fact(DisplayName = "Icon is separated from input/label by 16+12")]
    public void IconIsSeparatedFromInputLabelBy1612()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    decoration: new InputDecoration(icon: new Icon(Icons.Phone), labelText: "label", filled: true))));
        double iconRight = tester.GetTopRight(Find.ByType<Icon>()).Dx;
        // There's a 16 pixels gap between the right edge of the icon and the text field's
        // container, and, per https://material.io/go/design-text-fields#text-fields-layout,
        // 16 pixels more padding between the left edge of the container and the left edge
        // of the input and label.
        Assert.Equal(tester.GetTopLeft(Find.Text("label")).Dx, iconRight + 16.0 + 16.0);
        Assert.Equal(tester.GetTopLeft(Find.ByType<EditableText>()).Dx, iconRight + 16.0 + 16.0);
    }

    [Fact(DisplayName = "Collapsed hint text placement")]
    public void CollapsedHintTextPlacement()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new Theme(
                data: new ThemeData(useMaterial3: false),
                child: OverlayWith(
                    child: new TextField(
                        decoration: InputDecoration.Collapsed(hintText: "hint"),
                        strutStyle: StrutStyle.Disabled))));

        Assert.Equal(tester.GetTopLeft(Find.ByType<EditableText>()), tester.GetTopLeft(Find.Text("hint")));
    }

    [Fact(DisplayName = "setting maxLength shows counter")]
    public void SettingMaxLengthShowsCounter()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextField(maxLength: 10)))));

        Finds.OneWidget(Find.Text("0/10"));

        tester.EnterText(Find.ByType<TextField>(), "01234");
        tester.Pump();

        Finds.OneWidget(Find.Text("5/10"));
    }

    [Fact(DisplayName = "maxLength counter measures surrogate pairs as one character")]
    public void MaxLengthCounterMeasuresSurrogatePairsAsOneCharacter()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextField(maxLength: 10)))));

        Finds.OneWidget(Find.Text("0/10"));

        const string surrogatePair = "😆";
        tester.EnterText(Find.ByType<TextField>(), surrogatePair);
        tester.Pump();

        Finds.OneWidget(Find.Text("1/10"));
    }

    [Fact(DisplayName = "maxLength counter measures grapheme clusters as one character")]
    public void MaxLengthCounterMeasuresGraphemeClustersAsOneCharacter()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new Center(child: new TextField(maxLength: 10)))));

        Finds.OneWidget(Find.Text("0/10"));

        const string familyEmoji = "👨‍👩‍👦";
        tester.EnterText(Find.ByType<TextField>(), familyEmoji);
        tester.Pump();

        Finds.OneWidget(Find.Text("1/10"));
    }

    [Fact(DisplayName = "setting maxLength to TextField.noMaxLength shows only entered length")]
    public void SettingMaxLengthToTextFieldNoMaxLengthShowsOnlyEnteredLength()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new Center(child: new TextField(maxLength: TextField.NoMaxLength)))));

        Finds.OneWidget(Find.Text("0"));

        tester.EnterText(Find.ByType<TextField>(), "01234");
        tester.Pump();

        Finds.OneWidget(Find.Text("5"));
    }

    [Fact(DisplayName = "passing a buildCounter shows returned widget")]
    public void PassingABuildCounterShowsReturnedWidget()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            buildCounter: (context, currentLength, maxLength, isFocused) =>
                            {
                                return new Text($"{currentLength} of {maxLength}");
                            },
                            maxLength: 10)))));

        Finds.OneWidget(Find.Text("0 of 10"));

        tester.EnterText(Find.ByType<TextField>(), "01234");
        tester.Pump();

        Finds.OneWidget(Find.Text("5 of 10"));
    }

    [Fact(DisplayName = "Disabled text field hides helper and counter")]
    public void DisabledTextFieldHidesHelperAndCounter()
    {
        FrameworkDartTester tester = Tester;
        const string helperText = "helper text";
        const string counterText = "counter text";
        const string errorText = "error text";
        Widget BuildFrame(bool enabled, bool hasError)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            decoration: new InputDecoration(
                                labelText: "label text",
                                helperText: helperText,
                                counterText: counterText,
                                errorText: hasError ? errorText : null,
                                enabled: enabled)))));
        }

        tester.PumpWidget(BuildFrame(true, false));
        Text helperWidget = tester.Widget<Text>(Find.Text(helperText));
        Text counterWidget = tester.Widget<Text>(Find.Text(counterText));
        Assert.NotEqual(MaterialColors.Transparent, helperWidget.Style!.Color);
        Assert.NotEqual(MaterialColors.Transparent, counterWidget.Style!.Color);
        tester.PumpWidget(BuildFrame(true, true));
        counterWidget = tester.Widget<Text>(Find.Text(counterText));
        Text errorWidget = tester.Widget<Text>(Find.Text(errorText));
        Assert.NotEqual(MaterialColors.Transparent, helperWidget.Style!.Color);
        Assert.NotEqual(MaterialColors.Transparent, errorWidget.Style!.Color);

        // When enabled is false, the helper/error and counter are not visible.
        tester.PumpWidget(BuildFrame(false, false));
        helperWidget = tester.Widget<Text>(Find.Text(helperText));
        counterWidget = tester.Widget<Text>(Find.Text(counterText));
        Assert.Equal(MaterialColors.Transparent, helperWidget.Style!.Color);
        Assert.Equal(MaterialColors.Transparent, counterWidget.Style!.Color);
        tester.PumpWidget(BuildFrame(false, true));
        errorWidget = tester.Widget<Text>(Find.Text(errorText));
        counterWidget = tester.Widget<Text>(Find.Text(counterText));
        Assert.Equal(MaterialColors.Transparent, counterWidget.Style!.Color);
        Assert.Equal(MaterialColors.Transparent, errorWidget.Style!.Color);
    }

    [Fact(DisplayName = "Disabled text field has default M2 disabled text style for the input text")]
    public void DisabledTextFieldHasDefaultM2DisabledTextStyleForTheInputText()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(child: new TextField(controller: controller, enabled: false)))));
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(
            MaterialColors.Black38,
            editableText.Style.Color); // Colors.black38 is the default disabled color for ThemeData.light().
    }

    [Fact(DisplayName = "Disabled text field has default M3 disabled text style for the input text")]
    public void DisabledTextFieldHasDefaultM3DisabledTextStyleForTheInputText()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");

        var theme = new ThemeData();

        tester.PumpWidget(
            new MaterialApp(
                theme: theme,
                home: new MaterialWidget(
                    child: new Center(child: new TextField(controller: controller, enabled: false)))));
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(theme.TextTheme.BodyLarge!.Color!.WithOpacity(0.38), editableText.Style.Color);
    }

    [Fact(DisplayName = "Enabled TextField statesController")]
    public void EnabledTextFieldStatesController()
    {
        FrameworkDartTester tester = Tester;
        var textEditingController = new TextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        AddTearDown(textEditingController.Dispose);

        int count = 0;
        void ValueChanged()
        {
            count += 1;
        }

        var statesController = new WidgetStatesController();
        AddTearDown(statesController.Dispose);

        statesController.AddListener(ValueChanged);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(statesController: statesController, controller: textEditingController)))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        Offset center = tester.GetCenter(Find.ByType<EditableText>().First);
        gesture.MoveTo(center);
        tester.Pump();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, statesController.Value);
        Assert.Equal(1, count);

        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        Assert.Equal(new HashSet<WidgetState>(), statesController.Value);
        Assert.Equal(2, count);

        gesture.Down(center);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Focused }, statesController.Value);
        Assert.Equal(4, count); // adds hovered and pressed - two changes.

        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Focused }, statesController.Value);
        Assert.Equal(5, count);

        gesture.Down(Offset.Zero);
        tester.Pump();
        Assert.Equal(new HashSet<WidgetState>(), statesController.Value);
        Assert.Equal(6, count);
        gesture.Up();
        tester.Pump();

        gesture.Down(center);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Focused }, statesController.Value);
        Assert.Equal(8, count); // adds hovered and pressed - two changes.

        // If the text field is rebuilt disabled, then the focused state is
        // removed.
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            statesController: statesController,
                            controller: textEditingController,
                            enabled: false)))));
        tester.PumpAndSettle();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Disabled }, statesController.Value);
        Assert.Equal(10, count); // removes focused and adds disabled - two changes.

        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Disabled }, statesController.Value);
        Assert.Equal(11, count);

        // If the text field is rebuilt enabled and in an error state, then the error
        // state is added.
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            statesController: statesController,
                            controller: textEditingController,
                            decoration: new InputDecoration(errorText: "error"))))));
        tester.PumpAndSettle();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Error }, statesController.Value);
        Assert.Equal(13, count); // removes disabled and adds error - two changes.

        // If the text field is rebuilt without an error, then the error
        // state is removed.
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(statesController: statesController, controller: textEditingController)))));
        tester.PumpAndSettle();
        Assert.Equal(new HashSet<WidgetState>(), statesController.Value);
        Assert.Equal(14, count);
    }

    [Fact(DisplayName = "Disabled TextField statesController")]
    public void DisabledTextFieldStatesController()
    {
        FrameworkDartTester tester = Tester;
        int count = 0;
        void ValueChanged()
        {
            count += 1;
        }

        var controller = new WidgetStatesController();
        AddTearDown(controller.Dispose);
        controller.AddListener(ValueChanged);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new TextField(statesController: controller, enabled: false)))));
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Disabled }, controller.Value);
        Assert.Equal(1, count);
    }

    [Fact(DisplayName = "Provided style correctly resolves for material states")]
    public void ProvidedStyleCorrectlyResolvesForMaterialStates()
    {
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");

        var theme = new ThemeData();

        Widget BuildFrame(bool enabled)
        {
            return new MaterialApp(
                theme: theme,
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(
                            controller: controller,
                            enabled: enabled,
                            style: WidgetStateTextStyle.ResolveWith(states =>
                            {
                                if (states.Contains(WidgetState.Disabled))
                                {
                                    return new TextStyle(Color: MaterialColors.Red);
                                }

                                return new TextStyle(Color: MaterialColors.Blue);
                            })))));
        }

        tester.PumpWidget(BuildFrame(false));
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(MaterialColors.Red, editableText.Style.Color);
        tester.PumpWidget(BuildFrame(true));
        editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(MaterialColors.Blue, editableText.Style.Color);
    }

    [DebugOnlyFact(DisplayName = "TextField throws when not descended from a Material widget")]
    public void TextFieldThrowsWhenNotDescendedFromAMaterialWidget()
    {
        FrameworkDartTester tester = Tester;
        Widget textField = new TextField();
        tester.PumpWidget(textField);
        object? exception = tester.TakeException();
        Assert.IsType<FlutterError>(exception);
        Assert.StartsWith("No Material widget found.", exception.ToString());
    }

    [Fact(DisplayName = "InputDecoration counterText can have a semanticCounterText")]
    public void InputDecorationCounterTextCanHaveASemanticCounterText()
    {
        FrameworkDartTester tester = Tester;
        var semantics = new SemanticsTester(tester);
        TextEditingController controller = NewTextEditingController();
        Key key = new UniqueKey();

        tester.PumpWidget(
            OverlayWith(
                child: new TextField(
                    key: key,
                    controller: controller,
                    decoration: new InputDecoration(
                        labelText: "label",
                        hintText: "hint",
                        helperText: "helper",
                        counterText: "0/10",
                        semanticCounterText: "0 out of 10"))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(
                        label: "label",
                        textDirection: TextDirection.Ltr,
                        inputType: SemanticsInputType.Text,
                        currentValueLength: 0,
                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                        flags: SemanticsFlags.IsTextField
                            | SemanticsFlags.IsFocusable
                            | SemanticsFlags.HasEnabledState
                            | SemanticsFlags.IsEnabled,
                        children: [
                            new TestSemantics(label: "helper", textDirection: TextDirection.Ltr),
                            new TestSemantics(label: "0 out of 10", textDirection: TextDirection.Ltr)
                        ])])]),
            ignoreTransform: true,
            ignoreRect: true,
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Includes cursor for TextField")]
    public void IncludesCursorForTextField()
    {
        FrameworkDartTester tester = Tester;
        // This is a regression test for https://github.com/flutter/flutter/issues/24612
        Widget BuildFrame(double cursorWidth, TextAlign textAlign, double? stepWidth = null)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(
                    body: new Center(
                        child: new Column(
                            mainAxisAlignment: MainAxisAlignment.Center,
                            children: [
                                new IntrinsicWidth(
                                    stepWidth: stepWidth,
                                    child: new TextField(textAlign: textAlign, cursorWidth: cursorWidth))]))));
        }

        // A cursor of default size doesn't cause the TextField to increase its
        // width.
        const string text = "1234";
        double? stepWidth = 80.0;
        tester.PumpWidget(BuildFrame(stepWidth: 80.0, cursorWidth: 2.0, textAlign: TextAlign.Left));
        tester.EnterText(Find.ByType<TextField>(), text);
        tester.PumpAndSettle();
        Assert.Equal(stepWidth, tester.GetSize(Find.ByType<TextField>()).Width);

        // A wide cursor is counted in the width of the text and causes the
        // TextField to increase to twice the stepWidth.
        tester.PumpWidget(BuildFrame(stepWidth: stepWidth, cursorWidth: 18.0, textAlign: TextAlign.Left));
        tester.EnterText(Find.ByType<TextField>(), text);
        tester.PumpAndSettle();
        Assert.Equal(2 * stepWidth, tester.GetSize(Find.ByType<TextField>()).Width);

        // A null stepWidth causes the TextField to perfectly wrap the text plus
        // the cursor regardless of alignment.
        stepWidth = null;
        const double WIDTH_OF_CHAR = 16.0;
        const double CARET_GAP = 1.0;
        tester.PumpWidget(BuildFrame(stepWidth: stepWidth, cursorWidth: 18.0, textAlign: TextAlign.Left));
        tester.EnterText(Find.ByType<TextField>(), text);
        tester.PumpAndSettle();
        Assert.Equal(WIDTH_OF_CHAR * text.Length + 18.0 + CARET_GAP, tester.GetSize(Find.ByType<TextField>()).Width);
        tester.PumpWidget(BuildFrame(stepWidth: stepWidth, cursorWidth: 18.0, textAlign: TextAlign.Right));
        tester.EnterText(Find.ByType<TextField>(), text);
        tester.PumpAndSettle();
        Assert.Equal(WIDTH_OF_CHAR * text.Length + 18.0 + CARET_GAP, tester.GetSize(Find.ByType<TextField>()).Width);
    }

    [Fact(DisplayName = "TextField style is merged with theme")]
    public void TextFieldStyleIsMergedWithTheme()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/23994
        var themeData = new ThemeData(
            useMaterial3: false,
            textTheme: new TextTheme(titleMedium: new TextStyle(Color: MaterialColors.Blue[500])));

        Widget BuildFrame(TextStyle style)
        {
            return new MaterialApp(
                theme: themeData,
                home: new MaterialWidget(child: new Center(child: new TextField(style: style))));
        }

        // Empty TextStyle is overridden by theme
        tester.PumpWidget(BuildFrame(new TextStyle()));
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(themeData.TextTheme.TitleMedium!.Color, editableText.Style.Color);
        Assert.Equal(themeData.TextTheme.TitleMedium!.Background, editableText.Style.Background);
        Assert.Equal(themeData.TextTheme.TitleMedium!.Shadows, editableText.Style.Shadows);
        Assert.Equal(themeData.TextTheme.TitleMedium!.Decoration, editableText.Style.Decoration);
        Assert.Equal(themeData.TextTheme.TitleMedium!.Locale, editableText.Style.Locale);
        Assert.Equal(themeData.TextTheme.TitleMedium!.WordSpacing, editableText.Style.WordSpacing);

        // Properties set on TextStyle override theme
        Color setColor = MaterialColors.Red;
        tester.PumpWidget(BuildFrame(new TextStyle(Color: setColor)));
        editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(setColor, editableText.Style.Color);

        // inherit: false causes nothing to be merged in from theme
        tester.PumpWidget(
            BuildFrame(new TextStyle(FontSize: 24.0, TextBaseline: TextBaseline.Alphabetic, Inherit: false)));
        editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Null(editableText.Style.Color);
    }

    [Fact(DisplayName = "TextField style is merged with theme in Material 3")]
    public void TextFieldStyleIsMergedWithThemeInMaterial3()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/23994
        var themeData = new ThemeData(
            textTheme: new TextTheme(bodyLarge: new TextStyle(Color: MaterialColors.Blue[500])));

        Widget BuildFrame(TextStyle style)
        {
            return new MaterialApp(
                theme: themeData,
                home: new MaterialWidget(child: new Center(child: new TextField(style: style))));
        }

        // Empty TextStyle is overridden by theme
        tester.PumpWidget(BuildFrame(new TextStyle()));
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());

        // According to material 3 spec, the input text should be the color of onSurface.
        // https://github.com/flutter/flutter/issues/107686 is tracking this issue.
        Assert.Equal(themeData.TextTheme.BodyLarge!.Color, editableText.Style.Color);

        Assert.Equal(themeData.TextTheme.BodyLarge!.Background, editableText.Style.Background);
        Assert.Equal(themeData.TextTheme.BodyLarge!.Shadows, editableText.Style.Shadows);
        Assert.Equal(themeData.TextTheme.BodyLarge!.Decoration, editableText.Style.Decoration);
        Assert.Equal(themeData.TextTheme.BodyLarge!.Locale, editableText.Style.Locale);
        Assert.Equal(themeData.TextTheme.BodyLarge!.WordSpacing, editableText.Style.WordSpacing);

        // Properties set on TextStyle override theme
        Color setColor = MaterialColors.Red;
        tester.PumpWidget(BuildFrame(new TextStyle(Color: setColor)));
        editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(setColor, editableText.Style.Color);

        // inherit: false causes nothing to be merged in from theme
        tester.PumpWidget(
            BuildFrame(new TextStyle(FontSize: 24.0, TextBaseline: TextBaseline.Alphabetic, Inherit: false)));
        editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Null(editableText.Style.Color);
    }

    [DebugOnlyFact(DisplayName = "style enforces required fields")]
    public void StyleEnforcesRequiredFields()
    {
        FrameworkDartTester tester = Tester;
        Widget BuildFrame(TextStyle style)
        {
            return new MaterialApp(home: new MaterialWidget(child: new TextField(style: style)));
        }

        tester.PumpWidget(
            BuildFrame(new TextStyle(Inherit: false, FontSize: 12.0, TextBaseline: TextBaseline.Alphabetic)));
        Assert.Null(tester.TakeException());

        // With inherit not set to false, will pickup required fields from theme
        tester.PumpWidget(BuildFrame(new TextStyle(FontSize: 12.0)));
        Assert.Null(tester.TakeException());

        tester.PumpWidget(BuildFrame(new TextStyle(Inherit: false, FontSize: 12.0)));
        Assert.NotNull(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "default TextField debugFillProperties")]
    public void DefaultTextFieldDebugFillProperties()
    {
        FrameworkDartTester tester = Tester;
        var builder = new DiagnosticPropertiesBuilder();

        new TextField().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();

        Assert.Equal([], description);
    }

    [DebugOnlyFact(DisplayName = "TextField implements debugFillProperties")]
    public void TextFieldImplementsDebugFillProperties()
    {
        FrameworkDartTester tester = Tester;
        var builder = new DiagnosticPropertiesBuilder();

        // Not checking controller, inputFormatters, focusNode
        new TextField(
            decoration: new InputDecoration(labelText: "foo"),
            keyboardType: TextInputType.Text,
            textInputAction: TextInputActionType.Done,
            style: new TextStyle(Color: new Color(0xFF00FF00)),
            textAlign: TextAlign.End,
            textDirection: TextDirection.Ltr,
            autofocus: true,
            autocorrect: false,
            maxLines: 10,
            maxLength: 100,
            maxLengthEnforcement: MaxLengthEnforcement.None,
            smartDashesType: SmartDashesType.Disabled,
            smartQuotesType: SmartQuotesType.Disabled,
            enabled: false,
            cursorWidth: 1.0,
            cursorHeight: 1.0,
            cursorRadius: Radius.Zero,
            cursorColor: new Color(0xFF00FF00),
            keyboardAppearance: Brightness.Dark,
            scrollPadding: EdgeInsets.Zero,
            scrollPhysics: new ClampingScrollPhysics(),
            enableInteractiveSelection: false,
            hintLocales: [new Locale("en"), new Locale("fr")]).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info))
            .Select(node => node.ToString())
            .ToList();

        Assert.Equal(
            [
                "enabled: false",
                "decoration: InputDecoration(labelText: \"foo\")",
                $"style: TextStyle(inherit: true, color: {new Color(0xFF00FF00)})",
                "autofocus: true",
                "autocorrect: false",
                "smartDashesType: disabled",
                "smartQuotesType: disabled",
                "maxLines: 10",
                "maxLength: 100",
                "maxLengthEnforcement: none",
                "textInputAction: done",
                "textAlign: end",
                "textDirection: ltr",
                "cursorWidth: 1.0",
                "cursorHeight: 1.0",
                "cursorRadius: Radius.circular(0.0)",
                $"cursorColor: {new Color(0xFF00FF00)}",
                "keyboardAppearance: Brightness.dark",
                "scrollPadding: EdgeInsets.zero",
                "selection disabled",
                "scrollPhysics: ClampingScrollPhysics",
                "hintLocales: [en, fr]"
            ],
            description);
    }

    // Regressing test for https://github.com/flutter/flutter/issues/70625
    [Fact(DisplayName = "TextFields can inherit [FloatingLabelBehaviour] from input decoration theme")]
    public void TextFieldsCanInheritFloatingLabelBehaviourFromInputDecorationTheme()
    {
        FrameworkDartTester tester = Tester;
        FocusNode focusNode = NewFocusNode();
        Widget TextFieldBuilder(FloatingLabelBehavior behavior = FloatingLabelBehavior.Auto)
        {
            return new MaterialApp(
                theme: new ThemeData(
                    useMaterial3: false,
                    inputDecorationTheme: new InputDecorationThemeData(floatingLabelBehavior: behavior)),
                home: new Scaffold(
                    body: new TextField(focusNode: focusNode, decoration: new InputDecoration(labelText: "Label"))));
        }

        tester.PumpWidget(TextFieldBuilder());
        // The label will be positioned within the content when unfocused.
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("Label")).Dy);

        focusNode.RequestFocus();
        tester.PumpAndSettle(); // label animation.
        // The label will float above the content when focused.
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("Label")).Dy);

        focusNode.Unfocus();
        tester.PumpAndSettle(); // label animation.

        tester.PumpWidget(TextFieldBuilder(behavior: FloatingLabelBehavior.Never));
        tester.PumpAndSettle(); // theme animation.
        // The label will be positioned within the content.
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("Label")).Dy);

        focusNode.RequestFocus();
        tester.PumpAndSettle(); // label animation.
        // The label will always be positioned within the content.
        Assert.Equal(20.0, tester.GetTopLeft(Find.Text("Label")).Dy);

        tester.PumpWidget(TextFieldBuilder(behavior: FloatingLabelBehavior.Always));
        tester.PumpAndSettle(); // theme animation.
        // The label will always float above the content.
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("Label")).Dy);

        focusNode.Unfocus();
        tester.PumpAndSettle(); // label animation.
        // The label will always float above the content.
        Assert.Equal(12.0, tester.GetTopLeft(Find.Text("Label")).Dy);
    }

    // Regression test for https://github.com/flutter/flutter/issues/140607.
    [Fact(DisplayName = "TextFields can inherit errorStyle color from InputDecorationThemeData")]
    public void TextFieldsCanInheritErrorStyleColorFromInputDecorationThemeData()
    {
        FrameworkDartTester tester = Tester;
        var decorationTheme = new InputDecorationThemeData(errorStyle: new TextStyle(Color: MaterialColors.Green));

        EditableText.EditableTextState GetEditableTextState()
        {
            return tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>());
        }

        // Global theme.
        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(inputDecorationTheme: decorationTheme),
                home: new Scaffold(body: new TextField(decoration: new InputDecoration(errorText: "error")))));
        Assert.Equal(MaterialColors.Green, GetEditableTextState().Widget.CursorColor);

        // Local theme.
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new InputDecorationTheme(
                        data: decorationTheme,
                        child: new TextField(decoration: new InputDecoration(errorText: "error"))))));
        Assert.Equal(MaterialColors.Green, GetEditableTextState().Widget.CursorColor);
    }

    [Fact(DisplayName = "TextField can inherit decoration from local InputDecorationThemeData")]
    public void TextFieldCanInheritDecorationFromLocalInputDecorationThemeData()
    {
        FrameworkDartTester tester = Tester;
        var decoration = new InputDecoration(labelText: "Label");
        var decorationTheme = new InputDecorationThemeData(errorStyle: new TextStyle(Color: MaterialColors.Green));

        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new InputDecorationTheme(
                        data: decorationTheme,
                        child: new TextField(decoration: decoration)))));

        InputDecorator decorator = tester.Widget<InputDecorator>(Find.ByType<InputDecorator>());
        InputDecoration expectedDecoration = decoration.ApplyDefaults(decorationTheme).CopyWith(
            enabled: true,
            hintMaxLines: 1);
        Assert.Equal(expectedDecoration, decorator.Decoration);
    }

    [Fact(DisplayName = "autofill info has hint text")]
    public void AutofillInfoHasHintText()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new TextField(decoration: new InputDecoration(hintText: "placeholder text"))))));

        tester.Tap(Find.ByType<TextField>());

        Assert.Equal("placeholder text", ((IDictionary)tester.TestTextInput.SetClientArgs!["autofill"]!)["hintText"]);
    }

    [Fact(DisplayName = "hintLocales is passed to EditableText")]
    public void HintLocalesIsPassedToEditableText()
    {
        FrameworkDartTester tester = Tester;
        List<Locale> hintLocales = [new Locale("en"), new Locale("fr")];
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new TextField(hintLocales: hintLocales))));

        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(hintLocales, editableText.HintLocales);
    }

    [Fact(DisplayName = "TextField works correctly when changing helperText")]
    public void TextFieldWorksCorrectlyWhenChangingHelperText()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(decoration: new InputDecoration(helperText: "Awesome")))));
        Finds.NWidgets(Find.Text("Awesome"), 1);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Finds.NWidgets(Find.Text("Awesome"), 1);
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new TextField(decoration: new InputDecoration(errorText: "Awesome")))));
        Finds.NWidgets(Find.Text("Awesome"), 2);
    }
}
