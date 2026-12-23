using System.Text.RegularExpressions;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/services/text_formatter_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TextFormatterDartParityTests
{
    private TextEditingValue _testOldValue = TextEditingValue.Empty;

    private TextEditingValue _testNewValue = TextEditingValue.Empty;

    [Fact(DisplayName = "withFunction wraps formatting function")]
    public void WithFunctionWrapsFormattingFunction()
    {
        _testOldValue = TextEditingValue.Empty;
        _testNewValue = TextEditingValue.Empty;

        TextEditingValue calledOldValue = default;
        TextEditingValue calledNewValue = default;

        var formatterUnderTest = TextInputFormatter.WithFunction((oldValue, newValue) =>
        {
            calledOldValue = oldValue;
            calledNewValue = newValue;
            return TextEditingValue.Empty;
        });

        formatterUnderTest.FormatEditUpdate(_testOldValue, _testNewValue);

        Assert.Equal(_testOldValue, calledOldValue);
        Assert.Equal(_testNewValue, calledNewValue);
    }

    private void TestProvidedFormattersSetUp()
    {
        // a1b(2c3
        // d4)e5f6
        // where the parentheses are the selection range.
        _testNewValue = new TextEditingValue(
            text: "a1b2c3\n" + "d4e5f6",
            selection: new TextSelection(BaseOffset: 3, ExtentOffset: 9));
    }

    [Fact(DisplayName = "test provided formatters test filtering formatter example")]
    public void TestFilteringFormatterExample()
    {
        TestProvidedFormattersSetUp();
        var intoTheWoods = new TextEditingValue(text: "Into the Woods");
        Assert.Equal(
            new TextEditingValue(text: "*o*oo*"),
            new FilteringTextInputFormatter(new Regex("o"), allow: true, replacementString: "*").FormatEditUpdate(
                _testOldValue,
                intoTheWoods));
        Assert.Equal(
            new TextEditingValue(text: "Int* the W**ds"),
            new FilteringTextInputFormatter(new Regex("o"), allow: false, replacementString: "*").FormatEditUpdate(
                _testOldValue,
                intoTheWoods));
        Assert.Equal(
            new TextEditingValue(text: "*o*oo*"),
            new FilteringTextInputFormatter(new Regex("o+"), allow: true, replacementString: "*").FormatEditUpdate(
                _testOldValue,
                intoTheWoods));
        Assert.Equal(
            new TextEditingValue(text: "Int* the W*ds"),
            new FilteringTextInputFormatter(new Regex("o+"), allow: false, replacementString: "*").FormatEditUpdate(
                _testOldValue,
                intoTheWoods));

        // "Into the Wo|ods|"
        var selectedIntoTheWoods = new TextEditingValue(
            text: "Into the Woods",
            selection: new TextSelection(BaseOffset: 11, ExtentOffset: 14));
        Assert.Equal(
            new TextEditingValue(text: "*o*oo*", selection: new TextSelection(BaseOffset: 4, ExtentOffset: 6)),
            new FilteringTextInputFormatter(new Regex("o"), allow: true, replacementString: "*").FormatEditUpdate(
                _testOldValue,
                selectedIntoTheWoods));
        Assert.Equal(
            new TextEditingValue(
                text: "Int* the W**ds",
                selection: new TextSelection(BaseOffset: 11, ExtentOffset: 14)),
            new FilteringTextInputFormatter(new Regex("o"), allow: false, replacementString: "*").FormatEditUpdate(
                _testOldValue,
                selectedIntoTheWoods));
        Assert.Equal(
            new TextEditingValue(text: "*o*oo*", selection: new TextSelection(BaseOffset: 4, ExtentOffset: 6)),
            new FilteringTextInputFormatter(new Regex("o+"), allow: true, replacementString: "*").FormatEditUpdate(
                _testOldValue,
                selectedIntoTheWoods));
        Assert.Equal(
            new TextEditingValue(text: "Int* the W*ds", selection: new TextSelection(BaseOffset: 11, ExtentOffset: 13)),
            new FilteringTextInputFormatter(new Regex("o+"), allow: false, replacementString: "*").FormatEditUpdate(
                _testOldValue,
                selectedIntoTheWoods));
    }

    [Fact(DisplayName = "test provided formatters test filtering formatter, deny mode")]
    public void TestFilteringFormatterDenyMode()
    {
        TestProvidedFormattersSetUp();
        TextEditingValue actualValue = FilteringTextInputFormatter.Deny(new Regex("[a-z]")).FormatEditUpdate(
            _testOldValue,
            _testNewValue);

        // Expecting
        // 1(23
        // 4)56
        Assert.Equal(
            new TextEditingValue(text: "123\n" + "456", selection: new TextSelection(BaseOffset: 1, ExtentOffset: 5)),
            actualValue);
    }

    [Fact(DisplayName = "test provided formatters test filtering formatter, deny mode (deprecated names)")]
    public void TestFilteringFormatterDenyModeDeprecatedNames()
    {
        TestProvidedFormattersSetUp();
        TextEditingValue actualValue = FilteringTextInputFormatter.Deny(new Regex("[a-z]")).FormatEditUpdate(
            _testOldValue,
            _testNewValue);

        // Expecting
        // 1(23
        // 4)56
        Assert.Equal(
            new TextEditingValue(text: "123\n" + "456", selection: new TextSelection(BaseOffset: 1, ExtentOffset: 5)),
            actualValue);
    }

    [Fact(DisplayName = "test provided formatters test single line formatter")]
    public void TestSingleLineFormatter()
    {
        TestProvidedFormattersSetUp();
        TextEditingValue actualValue = FilteringTextInputFormatter.SingleLineFormatter.FormatEditUpdate(
            _testOldValue,
            _testNewValue);

        // Expecting
        // a1b(2c3d4)e5f6
        Assert.Equal(
            new TextEditingValue(text: "a1b2c3d4e5f6", selection: new TextSelection(BaseOffset: 3, ExtentOffset: 8)),
            actualValue);
    }

    [Fact(DisplayName = "test provided formatters test single line formatter (deprecated names)")]
    public void TestSingleLineFormatterDeprecatedNames()
    {
        TestProvidedFormattersSetUp();
        TextEditingValue actualValue = FilteringTextInputFormatter.SingleLineFormatter.FormatEditUpdate(
            _testOldValue,
            _testNewValue);

        // Expecting
        // a1b(2c3d4)e5f6
        Assert.Equal(
            new TextEditingValue(text: "a1b2c3d4e5f6", selection: new TextSelection(BaseOffset: 3, ExtentOffset: 8)),
            actualValue);
    }

    [Fact(DisplayName = "test provided formatters test filtering formatter, allow mode")]
    public void TestFilteringFormatterAllowMode()
    {
        TestProvidedFormattersSetUp();
        TextEditingValue actualValue = FilteringTextInputFormatter.AllowPattern(new Regex("[a-c]")).FormatEditUpdate(
            _testOldValue,
            _testNewValue);

        // Expecting
        // ab(c)
        Assert.Equal(
            new TextEditingValue(text: "abc", selection: new TextSelection(BaseOffset: 2, ExtentOffset: 3)),
            actualValue);
    }

    [Fact(DisplayName = "test provided formatters test filtering formatter, allow mode (deprecated names)")]
    public void TestFilteringFormatterAllowModeDeprecatedNames()
    {
        TestProvidedFormattersSetUp();
        TextEditingValue actualValue = FilteringTextInputFormatter.AllowPattern(new Regex("[a-c]")).FormatEditUpdate(
            _testOldValue,
            _testNewValue);

        // Expecting
        // ab(c)
        Assert.Equal(
            new TextEditingValue(text: "abc", selection: new TextSelection(BaseOffset: 2, ExtentOffset: 3)),
            actualValue);
    }

    [Fact(DisplayName = "test provided formatters test digits only formatter")]
    public void TestDigitsOnlyFormatter()
    {
        TestProvidedFormattersSetUp();
        TextEditingValue actualValue = FilteringTextInputFormatter.DigitsOnly.FormatEditUpdate(
            _testOldValue,
            _testNewValue);

        // Expecting
        // 1(234)56
        Assert.Equal(
            new TextEditingValue(text: "123456", selection: new TextSelection(BaseOffset: 1, ExtentOffset: 4)),
            actualValue);
    }

    [Fact(DisplayName = "test provided formatters test digits only formatter (deprecated names)")]
    public void TestDigitsOnlyFormatterDeprecatedNames()
    {
        TestProvidedFormattersSetUp();
        TextEditingValue actualValue = FilteringTextInputFormatter.DigitsOnly.FormatEditUpdate(
            _testOldValue,
            _testNewValue);

        // Expecting
        // 1(234)56
        Assert.Equal(
            new TextEditingValue(text: "123456", selection: new TextSelection(BaseOffset: 1, ExtentOffset: 4)),
            actualValue);
    }

    [Fact(DisplayName = "test provided formatters test length limiting formatter")]
    public void TestLengthLimitingFormatter()
    {
        TestProvidedFormattersSetUp();
        TextEditingValue actualValue = new LengthLimitingTextInputFormatter(6).FormatEditUpdate(
            _testOldValue,
            _testNewValue);

        // Expecting
        // a1b(2c3)
        Assert.Equal(
            new TextEditingValue(text: "a1b2c3", selection: new TextSelection(BaseOffset: 3, ExtentOffset: 6)),
            actualValue);
    }

    [Fact(DisplayName = "test provided formatters test length limiting formatter with zero-length string")]
    public void TestLengthLimitingFormatterWithZeroLengthString()
    {
        TestProvidedFormattersSetUp();
        _testNewValue = new TextEditingValue(selection: new TextSelection(BaseOffset: 0, ExtentOffset: 0));

        TextEditingValue actualValue = new LengthLimitingTextInputFormatter(1).FormatEditUpdate(
            _testOldValue,
            _testNewValue);

        // Expecting the empty string.
        Assert.Equal(new TextEditingValue(selection: new TextSelection(BaseOffset: 0, ExtentOffset: 0)), actualValue);
    }

    [Fact(DisplayName = "test provided formatters test length limiting formatter with non-BMP Unicode scalar values")]
    public void TestLengthLimitingFormatterWithNonBMPUnicodeScalarValues()
    {
        TestProvidedFormattersSetUp();
        _testNewValue = new TextEditingValue(
            text: "🦄🦄🦄🦄",
            selection: new TextSelection(BaseOffset: 8, ExtentOffset: 8));

        TextEditingValue actualValue = new LengthLimitingTextInputFormatter(2).FormatEditUpdate(
            _testOldValue,
            _testNewValue);

        // Expecting two characters, with the caret moved to the new end of the
        // string.
        Assert.Equal(
            new TextEditingValue(text: "🦄🦄", selection: new TextSelection(BaseOffset: 4, ExtentOffset: 4)),
            actualValue);
    }

    [Fact(DisplayName = "test provided formatters test length limiting formatter with complex Unicode characters")]
    public void TestLengthLimitingFormatterWithComplexUnicodeCharacters()
    {
        TestProvidedFormattersSetUp();
        // TODO(gspencer): Test additional strings. We can do this once the
        // formatter supports Unicode grapheme clusters.
        //
        // A formatter with max length 1 should accept:
        //  - The '\u{1F3F3}\u{FE0F}\u{200D}\u{1F308}' sequence (flag followed by
        //    a variation selector, a zero-width joiner, and a rainbow to make a rainbow
        //    flag).
        //  - The sequence '\u{0058}\u{0346}\u{0361}\u{035E}\u{032A}\u{031C}\u{0333}\u{0326}\u{031D}\u{0332}'
        //    (Latin X with many composed characters).
        //
        // A formatter should not count as a character:
        //   * The '\u{0000}\u{FEFF}' sequence. (NULL followed by zero-width no-break space).
        //
        // A formatter with max length 1 should truncate this to one character:
        //   * The '\u{1F3F3}\u{FE0F}\u{1F308}' sequence (flag with ignored variation
        //     selector followed by rainbow, should truncate to just flag).
        // The U+1F984 U+0020 sequence: Unicorn face followed by a space should
        // yield only the unicorn face.
        _testNewValue = new TextEditingValue(
            text: "🦄 ",
            selection: new TextSelection(BaseOffset: 1, ExtentOffset: 1));
        TextEditingValue actualValue = new LengthLimitingTextInputFormatter(1).FormatEditUpdate(
            _testOldValue,
            _testNewValue);
        Assert.Equal(
            new TextEditingValue(text: "🦄", selection: new TextSelection(BaseOffset: 1, ExtentOffset: 1)),
            actualValue);

        // The U+0058 U+0059 sequence: Latin X followed by Latin Y, should yield
        // Latin X.
        _testNewValue = new TextEditingValue(text: "XY", selection: new TextSelection(BaseOffset: 1, ExtentOffset: 1));
        actualValue = new LengthLimitingTextInputFormatter(1).FormatEditUpdate(_testOldValue, _testNewValue);
        Assert.Equal(
            new TextEditingValue(text: "X", selection: new TextSelection(BaseOffset: 1, ExtentOffset: 1)),
            actualValue);
    }

    [Fact(DisplayName = "test provided formatters test length limiting formatter when selection is off the end")]
    public void TestLengthLimitingFormatterWhenSelectionIsOffTheEnd()
    {
        TestProvidedFormattersSetUp();
        TextEditingValue actualValue = new LengthLimitingTextInputFormatter(2).FormatEditUpdate(
            _testOldValue,
            _testNewValue);

        // Expecting
        // a1()
        Assert.Equal(
            new TextEditingValue(text: "a1", selection: new TextSelection(BaseOffset: 2, ExtentOffset: 2)),
            actualValue);
    }

    [Fact(DisplayName = "LengthLimitingTextInputFormatter truncate Removes characters from the end")]
    public void RemovesCharactersFromTheEnd()
    {
        var value = new TextEditingValue(text: "01234567890");
        TextEditingValue truncated = LengthLimitingTextInputFormatter.Truncate(value, 10);
        Assert.Equal("0123456789", truncated.Text);
    }

    [Fact(DisplayName = "LengthLimitingTextInputFormatter truncate Counts surrogate pairs as single characters")]
    public void CountsSurrogatePairsAsSingleCharacters()
    {
        const string stringOverflowing = "😆01234567890";
        var value = new TextEditingValue(
            text: stringOverflowing,
            selection: TextSelection.Collapsed(offset: stringOverflowing.Length));
        TextEditingValue truncated = LengthLimitingTextInputFormatter.Truncate(value, 10);
        const string stringTruncated = "😆012345678";
        Assert.Equal(stringTruncated, truncated.Text);
        Assert.Equal(stringTruncated.Length, truncated.Selection.BaseOffset);
        Assert.Equal(stringTruncated.Length, truncated.Selection.ExtentOffset);
    }

    [Fact(DisplayName = "LengthLimitingTextInputFormatter truncate Counts grapheme clusters as single characters")]
    public void CountsGraphemeClustersAsSingleCharacters()
    {
        const string stringOverflowing = "👨\u200d👩\u200d👦01234567890";
        var value = new TextEditingValue(
            text: stringOverflowing,
            selection: TextSelection.Collapsed(offset: stringOverflowing.Length));
        TextEditingValue truncated = LengthLimitingTextInputFormatter.Truncate(value, 10);
        const string stringTruncated = "👨\u200d👩\u200d👦012345678";
        Assert.Equal(stringTruncated, truncated.Text);
        Assert.Equal(stringTruncated.Length, truncated.Selection.BaseOffset);
        Assert.Equal(stringTruncated.Length, truncated.Selection.ExtentOffset);
    }

    private const int MaxLength = 10;

    [Fact(DisplayName = "LengthLimitingTextInputFormatter formatEditUpdate Passes through when under limit")]
    public void PassesThroughWhenUnderLimit()
    {
        var oldValue = new TextEditingValue(text: "aaa");
        var newValue = new TextEditingValue(text: "aaab");
        var formatter = new LengthLimitingTextInputFormatter(MaxLength);
        TextEditingValue formatted = formatter.FormatEditUpdate(oldValue, newValue);
        Assert.Equal(newValue.Text, formatted.Text);
    }

    [Fact(DisplayName = "LengthLimitingTextInputFormatter formatEditUpdate Uses old value when at the limit")]
    public void UsesOldValueWhenAtTheLimit()
    {
        var oldValue = new TextEditingValue(text: "aaaaaaaaaa");
        var newValue = new TextEditingValue(text: "aaaaabbbbbaaaaa");
        var formatter = new LengthLimitingTextInputFormatter(MaxLength);
        TextEditingValue formatted = formatter.FormatEditUpdate(oldValue, newValue);
        Assert.Equal(oldValue.Text, formatted.Text);
    }

    [Fact(DisplayName =
        "LengthLimitingTextInputFormatter formatEditUpdate Truncates newValue when oldValue already over limit")]
    public void TruncatesNewValueWhenOldValueAlreadyOverLimit()
    {
        var oldValue = new TextEditingValue(text: "aaaaaaaaaaaaaaaaaaaa");
        var newValue = new TextEditingValue(text: "bbbbbbbbbbbbbbbbbbbb");
        var formatter = new LengthLimitingTextInputFormatter(MaxLength);
        TextEditingValue formatted = formatter.FormatEditUpdate(oldValue, newValue);
        Assert.Equal("bbbbbbbbbb", formatted.Text);
    }

    [Fact(DisplayName =
        "LengthLimitingTextInputFormatter get enforcement from target platform with TargetPlatform.windows")]
    public void WithTargetPlatformWindows()
    {
        MaxLengthEnforcement enforcement = LengthLimitingTextInputFormatter.GetDefaultMaxLengthEnforcement(
            TargetPlatform.Windows);
        if (false)
        {
            Assert.Equal(MaxLengthEnforcement.TruncateAfterCompositionEnds, enforcement);
        }
        else
        {
            Assert.Equal(MaxLengthEnforcement.Enforced, enforcement);
        }
    }

    [Fact(DisplayName =
        "LengthLimitingTextInputFormatter get enforcement from target platform with TargetPlatform.macOS")]
    public void WithTargetPlatformMacOS()
    {
        MaxLengthEnforcement enforcement = LengthLimitingTextInputFormatter.GetDefaultMaxLengthEnforcement(
            TargetPlatform.MacOS);
        Assert.Equal(MaxLengthEnforcement.TruncateAfterCompositionEnds, enforcement);
    }

    [Fact(DisplayName =
        "FilteringTextInputFormatter should return the old value if new value contains non-white-listed character")]
    public void FilteringTextInputFormatterShouldReturnTheOldValueIfNewValueContainsNonWhiteList()
    {
        var oldValue = new TextEditingValue(text: "12345");
        var newValue = new TextEditingValue(text: "12345@");

        TextInputFormatter formatter = FilteringTextInputFormatter.DigitsOnly;
        TextEditingValue formatted = formatter.FormatEditUpdate(oldValue, newValue);

        // assert that we are passing digits only at the first time
        Assert.Equal("12345", oldValue.Text);
        // The new value is always the oldValue plus a non-digit character (user press @)
        Assert.Equal("12345@", newValue.Text);
        // we expect that the formatted value returns the oldValue only since the newValue does not
        // satisfy the formatter condition (which is, in this case, digitsOnly)
        Assert.Equal("12345", formatted.Text);
    }

    [Fact(DisplayName = "FilteringTextInputFormatter should move the cursor to the right position")]
    public void FilteringTextInputFormatterShouldMoveTheCursorToTheRightPosition()
    {
        TextEditingValue CollapsedValue(string text, int offset) => new TextEditingValue(
            text: text,
            selection: TextSelection.Collapsed(offset: offset));

        TextEditingValue oldValue = CollapsedValue("123", 0);
        TextEditingValue newValue = CollapsedValue("123456", 6);

        TextInputFormatter formatter = FilteringTextInputFormatter.DigitsOnly;
        TextEditingValue formatted = formatter.FormatEditUpdate(oldValue, newValue);

        // assert that we are passing digits only at the first time
        Assert.Equal("123", oldValue.Text);
        // assert that we are passing digits only at the second time
        Assert.Equal("123456", newValue.Text);
        // assert that cursor is at the end of the text
        Assert.Equal(6, formatted.Selection.BaseOffset);

        // move cursor at the middle of the text and then add the number 9.
        oldValue = newValue.CopyWith(selection: TextSelection.Collapsed(offset: 4));
        newValue = oldValue.CopyWith(text: "1239456");

        formatted = formatter.FormatEditUpdate(oldValue, newValue);

        // cursor must be now at fourth position (right after the number 9)
        Assert.Equal(4, formatted.Selection.BaseOffset);
    }

    [Fact(DisplayName = "FilteringTextInputFormatter should remove non-allowed characters")]
    public void FilteringTextInputFormatterShouldRemoveNonAllowedCharacters()
    {
        var oldValue = new TextEditingValue(text: "12345");
        var newValue = new TextEditingValue(text: "12345@");

        TextInputFormatter formatter = FilteringTextInputFormatter.DigitsOnly;
        TextEditingValue formatted = formatter.FormatEditUpdate(oldValue, newValue);

        // assert that we are passing digits only at the first time
        Assert.Equal("12345", oldValue.Text);
        // The new value is always the oldValue plus a non-digit character (user press @)
        Assert.Equal("12345@", newValue.Text);
        // we expect that the formatted value returns the oldValue only since the difference
        // between the oldValue and the newValue is only material that isn't allowed
        Assert.Equal("12345", formatted.Text);
    }

    [Fact(DisplayName =
        "WhitelistingTextInputFormatter should return the old value if new value contains non-allowed character")]
    public void WhitelistingTextInputFormatterShouldReturnTheOldValueIfNewValueContainsNonAllowe()
    {
        var oldValue = new TextEditingValue(text: "12345");
        var newValue = new TextEditingValue(text: "12345@");

        TextInputFormatter formatter = FilteringTextInputFormatter.DigitsOnly;
        TextEditingValue formatted = formatter.FormatEditUpdate(oldValue, newValue);

        // assert that we are passing digits only at the first time
        Assert.Equal("12345", oldValue.Text);
        // The new value is always the oldValue plus a non-digit character (user press @)
        Assert.Equal("12345@", newValue.Text);
        // we expect that the formatted value returns the oldValue only since the newValue does not
        // satisfy the formatter condition (which is, in this case, digitsOnly)
        Assert.Equal("12345", formatted.Text);
    }

    [Fact(DisplayName = "FilteringTextInputFormatter should move the cursor to the right position")]
    public void FilteringTextInputFormatterShouldMoveTheCursorToTheRightPosition2()
    {
        TextEditingValue CollapsedValue(string text, int offset) => new TextEditingValue(
            text: text,
            selection: TextSelection.Collapsed(offset: offset));

        TextEditingValue oldValue = CollapsedValue("123", 0);
        TextEditingValue newValue = CollapsedValue("123456", 6);

        TextInputFormatter formatter = FilteringTextInputFormatter.DigitsOnly;
        TextEditingValue formatted = formatter.FormatEditUpdate(oldValue, newValue);

        // assert that we are passing digits only at the first time
        Assert.Equal("123", oldValue.Text);
        // assert that we are passing digits only at the second time
        Assert.Equal("123456", newValue.Text);
        // assert that cursor is at the end of the text
        Assert.Equal(6, formatted.Selection.BaseOffset);

        // move cursor at the middle of the text and then add the number 9.
        oldValue = newValue.CopyWith(selection: TextSelection.Collapsed(offset: 4));
        newValue = oldValue.CopyWith(text: "1239456");

        formatted = formatter.FormatEditUpdate(oldValue, newValue);

        // cursor must be now at fourth position (right after the number 9)
        Assert.Equal(4, formatted.Selection.BaseOffset);
    }

    [Fact(DisplayName = "WhitelistingTextInputFormatter should move the cursor to the right position")]
    public void WhitelistingTextInputFormatterShouldMoveTheCursorToTheRightPosition()
    {
        TextEditingValue CollapsedValue(string text, int offset) => new TextEditingValue(
            text: text,
            selection: TextSelection.Collapsed(offset: offset));

        TextEditingValue oldValue = CollapsedValue("123", 0);
        TextEditingValue newValue = CollapsedValue("123456", 6);

        TextInputFormatter formatter = FilteringTextInputFormatter.DigitsOnly;
        TextEditingValue formatted = formatter.FormatEditUpdate(oldValue, newValue);

        // assert that we are passing digits only at the first time
        Assert.Equal("123", oldValue.Text);
        // assert that we are passing digits only at the second time
        Assert.Equal("123456", newValue.Text);
        // assert that cursor is at the end of the text
        Assert.Equal(6, formatted.Selection.BaseOffset);

        // move cursor at the middle of the text and then add the number 9.
        oldValue = newValue.CopyWith(selection: TextSelection.Collapsed(offset: 4));
        newValue = oldValue.CopyWith(text: "1239456");

        formatted = formatter.FormatEditUpdate(oldValue, newValue);

        // cursor must be now at fourth position (right after the number 9)
        Assert.Equal(4, formatted.Selection.BaseOffset);
    }

    [Fact(DisplayName = "FilteringTextInputFormatter should filter independent of selection")]
    public void FilteringTextInputFormatterShouldFilterIndependentOfSelection()
    {
        // Regression test for https://github.com/flutter/flutter/issues/80842.
        TextInputFormatter formatter = FilteringTextInputFormatter.Deny(new Regex("abc"), replacementString: "*");

        TextEditingValue oldValue = TextEditingValue.Empty;
        var newValue = new TextEditingValue(text: "abcabcabc");

        string filteredText = formatter.FormatEditUpdate(oldValue, newValue).Text;

        for (int i = 0; i < newValue.Text.Length; i += 1)
        {
            string text = formatter.FormatEditUpdate(
                oldValue,
                newValue.CopyWith(selection: TextSelection.Collapsed(offset: i))).Text;
            Assert.Equal(text, filteredText);
        }
    }

    [Fact(DisplayName = "FilteringTextInputFormatter should filter independent of composingRegion")]
    public void FilteringTextInputFormatterShouldFilterIndependentOfComposingRegion()
    {
        TextInputFormatter formatter = FilteringTextInputFormatter.Deny(new Regex("abc"), replacementString: "*");

        TextEditingValue oldValue = TextEditingValue.Empty;
        var newValue = new TextEditingValue(text: "abcabcabc");

        string filteredText = formatter.FormatEditUpdate(oldValue, newValue).Text;

        for (int i = 0; i < newValue.Text.Length; i += 1)
        {
            string text =
                formatter.FormatEditUpdate(oldValue, newValue.CopyWith(composing: TextRange.Collapsed(i))).Text;
            Assert.Equal(text, filteredText);
        }
    }

    [Fact(DisplayName = "FilteringTextInputFormatter basic filtering test")]
    public void FilteringTextInputFormatterBasicFilteringTest()
    {
        var filter = new Regex("[A-Za-z0-9.@-]*");
        TextInputFormatter formatter = FilteringTextInputFormatter.AllowPattern(filter);

        TextEditingValue oldValue = TextEditingValue.Empty;
        var newValue = new TextEditingValue(text: "ab&&ca@bcabc");

        Assert.Equal("abca@bcabc", formatter.FormatEditUpdate(oldValue, newValue).Text);
    }

    private TextEditingValue _oldValue = TextEditingValue.Empty;

    [Fact(DisplayName = "FilteringTextInputFormatter region Preserves selection region")]
    public void PreservesSelectionRegion()
    {
        var newValue = new TextEditingValue(text: "AAABBBCCC");

        // AAA | BBB | CCC => AAA | **** | CCC
        Assert.Equal(
            new TextSelection(BaseOffset: 7, ExtentOffset: 3),
            FilteringTextInputFormatter.Deny(new Regex("BBB"), replacementString: "****").FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(selection: new TextSelection(BaseOffset: 6, ExtentOffset: 3))).Selection);

        // AAA | BBB CCC | => AAA | **** CCC |
        Assert.Equal(
            new TextSelection(BaseOffset: 10, ExtentOffset: 3),
            FilteringTextInputFormatter.Deny(new Regex("BBB"), replacementString: "****").FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(selection: new TextSelection(BaseOffset: 9, ExtentOffset: 3))).Selection);

        // AAA BBB | CCC | => AAA **** | CCC |
        Assert.Equal(
            new TextSelection(BaseOffset: 10, ExtentOffset: 7),
            FilteringTextInputFormatter.Deny(new Regex("BBB"), replacementString: "****").FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(selection: new TextSelection(BaseOffset: 9, ExtentOffset: 6))).Selection);

        // AAAB | B | BCCC => AAA***|CCC
        // Same length replacement, keep the selection at where it is.
        Assert.Equal(
            new TextSelection(BaseOffset: 5, ExtentOffset: 4),
            FilteringTextInputFormatter.Deny(new Regex("BBB"), replacementString: "***").FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(selection: new TextSelection(BaseOffset: 5, ExtentOffset: 4))).Selection);

        // AAA | BBB | CCC => AAA | CCC
        Assert.Equal(
            new TextSelection(BaseOffset: 3, ExtentOffset: 3),
            FilteringTextInputFormatter.Deny(new Regex("BBB")).FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(selection: new TextSelection(BaseOffset: 6, ExtentOffset: 3))).Selection);

        Assert.Equal(
            new TextSelection(BaseOffset: 3, ExtentOffset: 3),
            FilteringTextInputFormatter.Deny(new Regex("BBB")).FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(selection: new TextSelection(BaseOffset: 6, ExtentOffset: 3))).Selection);

        // The unfortunate case, we don't know for sure where to put the selection
        // so put it after the replacement string.
        // AAAB|B|BCCC => AAA****|CCC
        Assert.Equal(
            new TextSelection(BaseOffset: 7, ExtentOffset: 7),
            FilteringTextInputFormatter.Deny(new Regex("BBB"), replacementString: "****").FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(selection: new TextSelection(BaseOffset: 5, ExtentOffset: 4))).Selection);
    }

    [Fact(DisplayName = "FilteringTextInputFormatter region Preserves selection region, allow")]
    public void PreservesSelectionRegionAllow()
    {
        var newValue = new TextEditingValue(text: "AAABBBCCC");

        // AAA | BBB | CCC => **** | BBB | ****
        Assert.Equal(
            new TextSelection(BaseOffset: 7, ExtentOffset: 4),
            FilteringTextInputFormatter.AllowPattern(new Regex("BBB"), replacementString: "****").FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(selection: new TextSelection(BaseOffset: 6, ExtentOffset: 3))).Selection);

        // | AAABBBCCC | => | ****BBB**** |
        Assert.Equal(
            new TextSelection(BaseOffset: 11, ExtentOffset: 0),
            FilteringTextInputFormatter.AllowPattern(new Regex("BBB"), replacementString: "****").FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(selection: new TextSelection(BaseOffset: 9, ExtentOffset: 0))).Selection);

        // AAABBB | CCC | => ****BBB | **** |
        Assert.Equal(
            new TextSelection(BaseOffset: 11, ExtentOffset: 7),
            FilteringTextInputFormatter.AllowPattern(new Regex("BBB"), replacementString: "****").FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(selection: new TextSelection(BaseOffset: 9, ExtentOffset: 6))).Selection);

        // Overlapping matches: AAA | BBBBB | CCC => | BBB |
        Assert.Equal(
            new TextSelection(BaseOffset: 3, ExtentOffset: 0),
            FilteringTextInputFormatter.AllowPattern(new Regex("BBB")).FormatEditUpdate(
                _oldValue,
                new TextEditingValue(
                    text: "AAABBBBBCCC",
                    selection: new TextSelection(BaseOffset: 8, ExtentOffset: 3))).Selection);
    }

    [Fact(DisplayName = "FilteringTextInputFormatter region Preserves composing region")]
    public void PreservesComposingRegion()
    {
        var newValue = new TextEditingValue(text: "AAABBBCCC");

        // AAA | BBB | CCC => AAA | **** | CCC
        Assert.Equal(
            new TextRange(Start: 3, End: 7),
            FilteringTextInputFormatter.Deny(new Regex("BBB"), replacementString: "****").FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(composing: new TextRange(Start: 3, End: 6))).Composing);

        // AAA | BBB CCC | => AAA | **** CCC |
        Assert.Equal(
            new TextRange(Start: 3, End: 10),
            FilteringTextInputFormatter.Deny(new Regex("BBB"), replacementString: "****").FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(composing: new TextRange(Start: 3, End: 9))).Composing);

        // AAA BBB | CCC | => AAA **** | CCC |
        Assert.Equal(
            new TextRange(Start: 7, End: 10),
            FilteringTextInputFormatter.Deny(new Regex("BBB"), replacementString: "****").FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(composing: new TextRange(Start: 6, End: 9))).Composing);

        // AAAB | B | BCCC => AAA*** | CCC
        // Same length replacement, don't move the composing region.
        Assert.Equal(
            new TextRange(Start: 4, End: 5),
            FilteringTextInputFormatter.Deny(new Regex("BBB"), replacementString: "***").FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(composing: new TextRange(Start: 4, End: 5))).Composing);

        // AAA | BBB | CCC => | AAA CCC
        Assert.Equal(
            TextRange.Empty,
            FilteringTextInputFormatter.Deny(new Regex("BBB")).FormatEditUpdate(
                _oldValue,
                newValue.CopyWith(composing: new TextRange(Start: 3, End: 6))).Composing);
    }
}
