using System.Collections;
using System.Globalization;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/editable_text.dart;
// flutter/packages/flutter/lib/src/services/text_input.dart;
// flutter/packages/flutter/lib/src/services/text_editing.dart; dart:ui TextRange

namespace Plumix.Widgets;

public readonly record struct TextSelection(
    int BaseOffset,
    int ExtentOffset,
    TextAffinity Affinity = TextAffinity.Downstream,
    bool IsDirectional = false)
{
    public int BaseOffset { get; init; } = TextRange.ValidateOffset(BaseOffset);

    public int ExtentOffset { get; init; } = TextRange.ValidateOffset(ExtentOffset);

    public int Start => Math.Min(BaseOffset, ExtentOffset);

    public int End => Math.Max(BaseOffset, ExtentOffset);

    public bool IsCollapsed => BaseOffset == ExtentOffset;

    public bool IsNormalized => true;

    public string TextBefore(string text) => AsTextRange().TextBefore(text);

    public string TextAfter(string text) => AsTextRange().TextAfter(text);

    public TextSelection CopyWith(
        int? baseOffset = null,
        int? extentOffset = null,
        TextAffinity? affinity = null,
        bool? isDirectional = null) =>
        new(baseOffset ?? BaseOffset, extentOffset ?? ExtentOffset,
            affinity ?? Affinity, isDirectional ?? IsDirectional);

    /// <summary>Whether this selection represents a valid position in the text.</summary>
    public bool IsValid => Start >= 0 && End >= 0;

    public static TextSelection Collapsed(int offset, TextAffinity affinity = TextAffinity.Downstream)
    {
        return new TextSelection(offset, offset, affinity);
    }

    /// <summary>A selection that is not in the text.</summary>
    public static TextSelection Invalid => new(-1, -1);

    /// <summary>The text inside this selection. Dart's <c>TextRange.textInside</c>, which
    /// <c>TextSelection</c> inherits.</summary>
    public string TextInside(string text) => AsTextRange().TextInside(text);

    /// <summary>Creates a collapsed selection at the given text position.</summary>
    /// <remarks>Dart's <c>TextSelection.fromPosition</c>.</remarks>
    public static TextSelection FromPosition(TextPosition position) =>
        new(position.Offset, position.Offset, position.Affinity);

    /// <summary>The position at which the selection originates.</summary>
    /// <remarks>
    /// Dart's <c>TextSelection.base</c>: the affinity points into the selection, or is the
    /// selection's own affinity when it is collapsed or invalid.
    /// </remarks>
    public TextPosition Base
    {
        get
        {
            TextAffinity affinity;
            if (!IsValid || BaseOffset == ExtentOffset)
            {
                affinity = Affinity;
            }
            else if (BaseOffset < ExtentOffset)
            {
                affinity = TextAffinity.Downstream;
            }
            else
            {
                affinity = TextAffinity.Upstream;
            }

            return new TextPosition(BaseOffset, affinity);
        }
    }

    /// <summary>The position at which the selection terminates.</summary>
    /// <remarks>Dart's <c>TextSelection.extent</c>.</remarks>
    public TextPosition Extent
    {
        get
        {
            TextAffinity affinity;
            if (!IsValid || BaseOffset == ExtentOffset)
            {
                affinity = Affinity;
            }
            else if (BaseOffset < ExtentOffset)
            {
                affinity = TextAffinity.Upstream;
            }
            else
            {
                affinity = TextAffinity.Downstream;
            }

            return new TextPosition(ExtentOffset, affinity);
        }
    }

    /// <summary>This selection viewed as a text range.</summary>
    /// <remarks>Dart's <c>TextSelection extends TextRange</c>; a C# record struct cannot derive from
    /// another, so the conversion is explicit.</remarks>
    public TextRange AsTextRange() => new(Start, End);

    /// <summary>
    /// Expands the selection to include <paramref name="position"/>: Dart's
    /// <c>TextSelection.expandTo</c>. The selection's normalization is kept unless
    /// <paramref name="extentAtIndex"/> is set, which puts the extent at the position.
    /// </summary>
    public TextSelection ExpandTo(TextPosition position, bool extentAtIndex = false)
    {
        // If position is already within in the selection, there's nothing to do.
        if (position.Offset >= Start && position.Offset <= End)
        {
            return this;
        }

        bool normalized = BaseOffset <= ExtentOffset;
        if (position.Offset <= Start)
        {
            // Here the position is somewhere before the selection: ..|..[...]....
            if (extentAtIndex)
            {
                return this with { BaseOffset = End, ExtentOffset = position.Offset, Affinity = position.Affinity };
            }

            return this with
            {
                BaseOffset = normalized ? position.Offset : BaseOffset,
                ExtentOffset = normalized ? ExtentOffset : position.Offset,
            };
        }

        // Here the position is somewhere after the selection: ....[...]..|..
        if (extentAtIndex)
        {
            return this with { BaseOffset = Start, ExtentOffset = position.Offset, Affinity = position.Affinity };
        }

        return this with
        {
            BaseOffset = normalized ? BaseOffset : position.Offset,
            ExtentOffset = normalized ? position.Offset : ExtentOffset,
        };
    }

    /// <summary>
    /// Keeps the base and moves the extent to <paramref name="position"/>: Dart's
    /// <c>TextSelection.extendTo</c>.
    /// </summary>
    public TextSelection ExtendTo(TextPosition position)
    {
        // If the selection's extent is at the position already, then nothing happens.
        if (Extent.Equals(position))
        {
            return this;
        }

        return this with { ExtentOffset = position.Offset, Affinity = position.Affinity };
    }

    internal TextSelection Clamp(int textLength)
    {
        int clampedBaseOffset = Math.Clamp(BaseOffset, 0, textLength);
        int clampedExtentOffset = Math.Clamp(ExtentOffset, 0, textLength);
        return new TextSelection(clampedBaseOffset, clampedExtentOffset, Affinity, IsDirectional);
    }

    /// <inheritdoc/>
    /// <remarks>Dart's rules: every invalid selection is the same selection, and the affinity only
    /// participates while the selection is collapsed.</remarks>
    public bool Equals(TextSelection other)
    {
        if (!IsValid)
        {
            return !other.IsValid;
        }

        return other.BaseOffset == BaseOffset
               && other.ExtentOffset == ExtentOffset
               && (!IsCollapsed || other.Affinity == Affinity)
               && other.IsDirectional == IsDirectional;
    }

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        if (!IsValid)
        {
            return HashCode.Combine(-1, -1, TextAffinity.Downstream);
        }

        return HashCode.Combine(
            BaseOffset,
            ExtentOffset,
            IsCollapsed ? Affinity : TextAffinity.Downstream,
            IsDirectional);
    }

    /// <inheritdoc/>
    public override string ToString()
    {
        if (!IsValid)
        {
            return "TextSelection.invalid";
        }

        string affinity = $"TextAffinity.{char.ToLowerInvariant(Affinity.ToString()[0])}{Affinity.ToString()[1..]}";
        string directional = IsDirectional ? "true" : "false";
        return IsCollapsed
            ? $"TextSelection.collapsed(offset: {BaseOffset}, affinity: {affinity}, "
              + $"isDirectional: {directional})"
            : $"TextSelection(baseOffset: {BaseOffset}, extentOffset: {ExtentOffset}, "
              + $"isDirectional: {directional})";
    }
}

public readonly record struct TextRange(int Start, int End)
{
    public int Start { get; init; } = ValidateOffset(Start);

    public int End { get; init; } = ValidateOffset(End);

    internal static int ValidateOffset(int offset)
    {
        if (Constants.KDebugMode && offset < -1)
        {
            throw new AssertionError("Text range offsets must be at least -1.");
        }

        return offset;
    }

    private void AssertNormalized()
    {
        if (Constants.KDebugMode && !IsNormalized)
        {
            throw new AssertionError("Text range must be normalized.");
        }
    }

    /// A text range that starts and ends at `offset`.
    public static TextRange Collapsed(int offset) => new(offset, offset);

    /// A text range that contains nothing and is not in the text.
    public static TextRange Empty => new(-1, -1);

    public bool IsCollapsed => Start == End;

    /// Whether this range represents a valid position in the text.
    public bool IsValid => Start >= 0 && End >= 0;

    /// Whether the start of this range precedes the end.
    public bool IsNormalized => End >= Start;

    /// The text before this range.
    public string TextBefore(string text)
    {
        AssertNormalized();
        return text[..Start];
    }

    /// The text after this range.
    public string TextAfter(string text)
    {
        AssertNormalized();
        return text[End..];
    }

    /// The text inside this range.
    public string TextInside(string text)
    {
        AssertNormalized();
        return text[Start..End];
    }

    internal TextRange Clamp(int textLength)
    {
        return new TextRange(
            Start: Math.Clamp(Start, 0, textLength),
            End: Math.Clamp(End, 0, textLength));
    }

    /// <inheritdoc/>
    public override string ToString() => $"TextRange(start: {Start}, end: {End})";
}

public readonly record struct TextEditingValue
{
    /// <summary>Creates an empty editing value.</summary>
    /// <remarks>A struct's implicit parameterless constructor wins over one whose parameters are all
    /// optional, so without this <c>new TextEditingValue()</c> would zero-initialize instead of
    /// running the defaulting rules.</remarks>
    public TextEditingValue()
        : this(string.Empty, null, null)
    {
    }

    public TextEditingValue(
        string text = "",
        TextSelection? selection = null,
        TextRange? composing = null)
    {
        _text = text ?? throw new ArgumentNullException(nameof(text));
        _selection = selection;
        _composing = composing;
    }

    private readonly string? _text;
    private readonly TextSelection? _selection;
    private readonly TextRange? _composing;

    public string Text => _text ?? string.Empty;

    public TextSelection Selection => _selection ?? TextSelection.Invalid;

    public TextRange Composing => _composing ?? TextRange.Empty;

    public static TextEditingValue Empty => new();

    public bool Equals(TextEditingValue other) =>
        Text == other.Text && Selection == other.Selection && Composing == other.Composing;

    public override int GetHashCode() => HashCode.Combine(Text, Selection, Composing);

    /// <summary>Whether the composing region is a valid range within the text.</summary>
    public bool IsComposingRangeValid =>
        Composing is { IsValid: true, IsNormalized: true } composing && composing.End <= Text.Length;

    /// <summary>Creates a copy of this value with the given fields replaced.</summary>
    public TextEditingValue CopyWith(
        string? text = null,
        TextSelection? selection = null,
        TextRange? composing = null)
    {
        return new TextEditingValue(
            text: text ?? Text,
            selection: selection ?? Selection,
            composing: composing ?? Composing);
    }

    /// <summary>
    /// Returns a value with the text in <paramref name="replacementRange"/> replaced by
    /// <paramref name="replacementString"/>, with the selection and composing region adjusted.
    /// </summary>
    public TextEditingValue Replaced(TextRange replacementRange, string replacementString)
    {
        if (!replacementRange.IsValid)
        {
            return this;
        }

        string newText = Text.Remove(replacementRange.Start, replacementRange.End - replacementRange.Start)
            .Insert(replacementRange.Start, replacementString);
        if (replacementRange.End - replacementRange.Start == replacementString.Length)
        {
            return CopyWith(text: newText);
        }

        int AdjustIndex(int originalIndex)
        {
            int replacedLength =
                originalIndex <= replacementRange.Start && originalIndex < replacementRange.End
                    ? 0
                    : replacementString.Length;
            int removedLength =
                Math.Clamp(originalIndex, replacementRange.Start, replacementRange.End) - replacementRange.Start;
            return originalIndex + replacedLength - removedLength;
        }

        var adjustedSelection = new TextSelection(
            BaseOffset: AdjustIndex(Selection.BaseOffset),
            ExtentOffset: AdjustIndex(Selection.ExtentOffset));
        var adjustedComposing = new TextRange(AdjustIndex(Composing.Start), AdjustIndex(Composing.End));
        DebugAssertTextRangeIsValid(adjustedSelection.AsTextRange(), newText);
        DebugAssertTextRangeIsValid(adjustedComposing, newText);
        return new TextEditingValue(text: newText, selection: adjustedSelection, composing: adjustedComposing);
    }

    /// <summary>The JSON payload the host exchanges with the framework.</summary>
    public Dictionary<string, object?> ToJson()
    {
        DebugAssertTextRangeIsValid(Selection.AsTextRange(), Text);
        DebugAssertTextRangeIsValid(Composing, Text);
        string affinity = Selection.Affinity == TextAffinity.Upstream
            ? "TextAffinity.upstream"
            : "TextAffinity.downstream";
        return new Dictionary<string, object?>
        {
            ["text"] = Text,
            ["selectionBase"] = Selection.BaseOffset,
            ["selectionExtent"] = Selection.ExtentOffset,
            ["selectionAffinity"] = affinity,
            ["selectionIsDirectional"] = Selection.IsDirectional,
            ["composingBase"] = Composing.Start,
            ["composingExtent"] = Composing.End,
        };
    }

    /// <summary>Creates a value from the host's JSON payload.</summary>
    public static TextEditingValue FromJson(IDictionary json)
    {
        ArgumentNullException.ThrowIfNull(json);
        string text = json["text"] is string encodedText
            ? encodedText
            : throw new ArgumentException("Text editing JSON must contain a string text.", nameof(json));
        int selectionBase = ReadInt(json, "selectionBase", -1);
        int selectionExtent = ReadInt(json, "selectionExtent", -1);
        int composingBase = ReadInt(json, "composingBase", -1);
        int composingExtent = ReadInt(json, "composingExtent", -1);
        TextAffinity affinity = ReadAffinity(json) ?? TextAffinity.Downstream;
        bool isDirectional = json.Contains("selectionIsDirectional")
                             && json["selectionIsDirectional"] is true;
        var selection = new TextSelection(selectionBase, selectionExtent, affinity, isDirectional);
        var composing = new TextRange(composingBase, composingExtent);
        DebugAssertTextRangeIsValid(selection.AsTextRange(), text);
        DebugAssertTextRangeIsValid(composing, text);
        return new TextEditingValue(text, selection, composing);
    }

    /// <summary>Dart's <c>assert(_textRangeIsValid(range, text))</c>: a range other than the
    /// <c>-1</c>/<c>-1</c> "none" range must lie within the text, checked in debug builds only.
    /// </summary>
    private static void DebugAssertTextRangeIsValid(TextRange? range, string text)
    {
        if (!Constants.KDebugMode || range is not { } value || (value.Start == -1 && value.End == -1))
        {
            return;
        }

        if (value.Start < 0 || value.Start > text.Length)
        {
            throw new AssertionError($"Range start {value.Start} is out of text of length {text.Length}");
        }

        if (value.End < 0 || value.End > text.Length)
        {
            throw new AssertionError($"Range end {value.End} is out of text of length {text.Length}");
        }
    }

    /// <inheritdoc/>
    public override string ToString() =>
        $"TextEditingValue(text: ┤{Text}├, selection: {Selection}, "
        + $"composing: {Composing})";

    private static TextAffinity? ReadAffinity(IDictionary json)
    {
        object? value = json.Contains("selectionAffinity") ? json["selectionAffinity"] : null;
        return (value as string) switch
        {
            "TextAffinity.downstream" => TextAffinity.Downstream,
            "TextAffinity.upstream" => TextAffinity.Upstream,
            _ => null,
        };
    }

    private static int ReadInt(IDictionary json, string key, int fallback)
    {
        object? value = json.Contains(key) ? json[key] : null;
        return value is null ? fallback : Convert.ToInt32(value);
    }
}

public class TextEditingController : ValueNotifier<TextEditingValue>
{
    private string _text => Value.Text;
    private TextSelection _selection => Value.Selection;
    private TextRange _composing => Value.Composing;

    public TextEditingController(
        string? text = null,
        TextSelection? selection = null,
        TextRange? composing = null) : base(new TextEditingValue(text ?? string.Empty, selection, composing))
    {
        AssertComposingRange(Value);
    }

    public virtual string Text
    {
        get => Value.Text;
        set => Value = Value.CopyWith(
            text: value,
            selection: TextSelection.Invalid,
            composing: TextRange.Empty);
    }

    public override TextEditingValue Value
    {
        get => base.Value;
        set
        {
            AssertComposingRange(value);
            base.Value = value;
        }
    }

    private static void AssertComposingRange(TextEditingValue value)
    {
        if (Constants.KDebugMode && value.Composing.IsValid && !value.IsComposingRangeValid)
        {
            throw new AssertionError(
                $"New TextEditingValue {value} has an invalid non-empty composing range {value.Composing}. "
                + "It is recommended to use a valid composing range, even for readonly text fields.");
        }
    }

    public static TextEditingController FromValue(TextEditingValue? value = null)
    {
        TextEditingValue initialValue = value ?? TextEditingValue.Empty;
        return new TextEditingController(initialValue.Text, initialValue.Selection, initialValue.Composing);
    }

    public TextSelection Selection
    {
        get => Value.Selection;
        set
        {
            if (Text.Length < value.End || Text.Length < value.Start)
            {
                throw new FlutterError($"invalid text selection: {value}");
            }

            TextRange composing = value.Start >= Value.Composing.Start && value.End <= Value.Composing.End
                ? Value.Composing
                : TextRange.Empty;
            Value = Value.CopyWith(selection: value, composing: composing);
        }
    }

    // Published C# editing helpers remain extensions of the Dart controller contract.
    internal TextRange Composing
    {
        get => Value.Composing;
        set => Value = Value.CopyWith(composing: value);
    }

    internal void SetValue(
        string text,
        TextSelection? selection = null,
        TextRange? composing = null) =>
        Value = new TextEditingValue(text, selection ?? Selection, composing);

    /// <summary>Builds a <see cref="TextSpan"/> from the current editing value.</summary>
    /// <remarks>
    /// Dart's <c>TextEditingController.buildTextSpan</c>. By default makes text in the composing range
    /// appear as underlined. Descendants can override this method to customize the appearance of
    /// text.
    /// </remarks>
    public virtual TextSpan BuildTextSpan(BuildContext context, TextStyle? style, bool withComposing)
    {
        TextEditingValue value = Value;
        if (Constants.KDebugMode && value.Composing.IsValid && withComposing && !value.IsComposingRangeValid)
        {
            throw new AssertionError("The composing range must be valid when building composing text.");
        }
        // If the composing range is out of range for the current text, ignore it to preserve the
        // tree integrity, otherwise in release mode a RangeError will be thrown and this EditableText
        // will be built with a broken subtree.
        bool composingRegionOutOfRange = !value.IsComposingRangeValid || !withComposing;

        if (composingRegionOutOfRange)
        {
            return new TextSpan(style: style, text: Text);
        }

        var underline = new TextStyle(Decoration: Plumix.UI.TextDecoration.Underline);
        TextStyle composingStyle = style?.Merge(underline) ?? underline;
        TextRange composing = value.Composing;
        return new TextSpan(
            style: style,
            children:
            [
                new TextSpan(text: composing.TextBefore(value.Text)),
                new TextSpan(style: composingStyle, text: composing.TextInside(value.Text)),
                new TextSpan(text: composing.TextAfter(value.Text)),
            ]);
    }

    private TextSelection _editingSelection => _selection.IsValid
        ? _selection.Clamp(_text.Length)
        : TextSelection.Collapsed(_text.Length);

    internal bool SelectAll()
    {
        return UpdateSelection(new TextSelection(0, _text.Length));
    }

    internal bool MoveCaretLeft(bool extendSelection = false)
    {
        if (!extendSelection && !_editingSelection.IsCollapsed)
        {
            return UpdateSelection(TextSelection.Collapsed(_editingSelection.Start));
        }

        int nextExtentOffset = FindPreviousTextElementBoundary(_editingSelection.ExtentOffset);
        var nextSelection = extendSelection
            ? new TextSelection(_editingSelection.BaseOffset, nextExtentOffset)
            : TextSelection.Collapsed(nextExtentOffset);
        return UpdateSelection(nextSelection);
    }

    internal bool MoveCaretRight(bool extendSelection = false)
    {
        if (!extendSelection && !_editingSelection.IsCollapsed)
        {
            return UpdateSelection(TextSelection.Collapsed(_editingSelection.End));
        }

        int nextExtentOffset = FindNextTextElementBoundary(_editingSelection.ExtentOffset);
        var nextSelection = extendSelection
            ? new TextSelection(_editingSelection.BaseOffset, nextExtentOffset)
            : TextSelection.Collapsed(nextExtentOffset);
        return UpdateSelection(nextSelection);
    }

    internal bool MoveCaretToStart(bool extendSelection = false)
    {
        var nextSelection = extendSelection
            ? new TextSelection(_editingSelection.BaseOffset, 0)
            : TextSelection.Collapsed(0);
        return UpdateSelection(nextSelection);
    }

    internal bool MoveCaretToEnd(bool extendSelection = false)
    {
        var nextSelection = extendSelection
            ? new TextSelection(_editingSelection.BaseOffset, _text.Length)
            : TextSelection.Collapsed(_text.Length);
        return UpdateSelection(nextSelection);
    }

    internal bool MoveCaretToPreviousWord(bool extendSelection = false)
    {
        if (!extendSelection && !_editingSelection.IsCollapsed)
        {
            return UpdateSelection(TextSelection.Collapsed(_editingSelection.Start));
        }

        int nextExtentOffset = FindPreviousWordBoundary(_editingSelection.ExtentOffset);
        var nextSelection = extendSelection
            ? new TextSelection(_editingSelection.BaseOffset, nextExtentOffset)
            : TextSelection.Collapsed(nextExtentOffset);
        return UpdateSelection(nextSelection);
    }

    internal bool MoveCaretToNextWord(bool extendSelection = false)
    {
        if (!extendSelection && !_editingSelection.IsCollapsed)
        {
            return UpdateSelection(TextSelection.Collapsed(_editingSelection.End));
        }

        int nextExtentOffset = FindNextWordBoundary(_editingSelection.ExtentOffset, includeWordAfterSeparator: false);
        var nextSelection = extendSelection
            ? new TextSelection(_editingSelection.BaseOffset, nextExtentOffset)
            : TextSelection.Collapsed(nextExtentOffset);
        return UpdateSelection(nextSelection);
    }

    internal bool MoveCaretToParagraphStart(bool extendSelection = false)
    {
        if (!extendSelection && !_editingSelection.IsCollapsed)
        {
            return UpdateSelection(TextSelection.Collapsed(_editingSelection.Start));
        }

        int nextExtentOffset = FindParagraphStart(_editingSelection.ExtentOffset);
        var nextSelection = extendSelection
            ? new TextSelection(_editingSelection.BaseOffset, nextExtentOffset)
            : TextSelection.Collapsed(nextExtentOffset);
        return UpdateSelection(nextSelection);
    }

    internal bool MoveCaretToParagraphEnd(bool extendSelection = false)
    {
        if (!extendSelection && !_editingSelection.IsCollapsed)
        {
            return UpdateSelection(TextSelection.Collapsed(_editingSelection.End));
        }

        int nextExtentOffset = FindParagraphEnd(_editingSelection.ExtentOffset);
        var nextSelection = extendSelection
            ? new TextSelection(_editingSelection.BaseOffset, nextExtentOffset)
            : TextSelection.Collapsed(nextExtentOffset);
        return UpdateSelection(nextSelection);
    }

    internal bool Insert(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        int start = _editingSelection.Start;
        int end = _editingSelection.End;
        string nextText = _text[..start] + text + _text[end..];
        int caretOffset = start + text.Length;
        return ApplyAndReportChange(
            text: nextText,
            selection: TextSelection.Collapsed(caretOffset),
            composing: null);
    }

    internal bool SetComposing(string text)
    {
        string composingText = text ?? string.Empty;
        int rangeStart = _composing.IsValid ? _composing.Start : _editingSelection.Start;
        int rangeEnd = _composing.IsValid ? _composing.End : _editingSelection.End;
        int clampedStart = Math.Clamp(rangeStart, 0, _text.Length);
        int clampedEnd = Math.Clamp(rangeEnd, 0, _text.Length);

        string nextText = _text[..clampedStart] + composingText + _text[clampedEnd..];
        int composingEnd = clampedStart + composingText.Length;
        var nextComposing = new TextRange(clampedStart, composingEnd);
        var collapsedSelection = TextSelection.Collapsed(composingEnd);
        return ApplyAndReportChange(nextText, collapsedSelection, nextComposing);
    }

    internal bool CommitComposing(string text)
    {
        if (!_composing.IsValid)
        {
            return Insert(text);
        }

        string composingText = text ?? string.Empty;
        var currentComposing = _composing.Clamp(_text.Length);
        string nextText = _text[..currentComposing.Start] + composingText + _text[currentComposing.End..];
        var collapsedSelection = TextSelection.Collapsed(currentComposing.Start + composingText.Length);
        return ApplyAndReportChange(nextText, collapsedSelection, composing: null);
    }

    public bool ClearComposing()
    {
        TextEditingValue previousValue = Value;
        Value = Value.CopyWith(composing: TextRange.Empty);
        return previousValue != Value;
    }

    internal bool DeleteBackward()
    {
        if (_editingSelection.IsCollapsed && _editingSelection.ExtentOffset <= 0)
        {
            return false;
        }

        int start = _editingSelection.Start;
        int end = _editingSelection.End;
        if (start == end)
        {
            start = FindPreviousTextElementBoundary(end);
        }

        string nextText = _text[..start] + _text[end..];
        return ApplyAndReportChange(
            text: nextText,
            selection: TextSelection.Collapsed(start),
            composing: null);
    }

    internal bool DeleteBackwardByWord()
    {
        if (!_editingSelection.IsCollapsed)
        {
            return DeleteBackward();
        }

        int end = _editingSelection.ExtentOffset;
        if (end <= 0)
        {
            return false;
        }

        int start = FindPreviousWordBoundary(end);
        if (start >= end)
        {
            return false;
        }

        string nextText = _text[..start] + _text[end..];
        return ApplyAndReportChange(
            text: nextText,
            selection: TextSelection.Collapsed(start),
            composing: null);
    }

    internal bool DeleteForward()
    {
        if (_editingSelection.IsCollapsed && _editingSelection.ExtentOffset >= _text.Length)
        {
            return false;
        }

        int start = _editingSelection.Start;
        int end = _editingSelection.End;
        if (start == end)
        {
            end = FindNextTextElementBoundary(start);
        }

        string nextText = _text[..start] + _text[end..];
        return ApplyAndReportChange(
            text: nextText,
            selection: TextSelection.Collapsed(start),
            composing: null);
    }

    internal bool DeleteForwardByWord()
    {
        if (!_editingSelection.IsCollapsed)
        {
            return DeleteForward();
        }

        int start = _editingSelection.ExtentOffset;
        if (start >= _text.Length)
        {
            return false;
        }

        int end = FindNextWordBoundary(start, includeWordAfterSeparator: true);
        if (end <= start)
        {
            return false;
        }

        string nextText = _text[..start] + _text[end..];
        return ApplyAndReportChange(
            text: nextText,
            selection: TextSelection.Collapsed(start),
            composing: null);
    }

    public void Clear()
    {
        SetValue(
            text: string.Empty,
            selection: TextSelection.Collapsed(0),
            composing: null);
    }

    internal string SelectedText
    {
        get
        {
            int start = _editingSelection.Start;
            int end = _editingSelection.End;
            if (start >= end)
            {
                return string.Empty;
            }

            return _text[start..end];
        }
    }

    private bool UpdateSelection(TextSelection nextSelection)
    {
        return ApplyAndReportChange(_text, nextSelection, composing: null);
    }

    private int FindPreviousWordBoundary(int offset)
    {
        int index = Math.Clamp(offset, 0, _text.Length);
        while (index > 0 && !IsWordCharacter(_text[index - 1]))
        {
            index--;
        }

        while (index > 0 && IsWordCharacter(_text[index - 1]))
        {
            index--;
        }

        return index;
    }

    private int FindNextWordBoundary(int offset, bool includeWordAfterSeparator)
    {
        int index = Math.Clamp(offset, 0, _text.Length);
        if (index >= _text.Length)
        {
            return _text.Length;
        }

        if (IsWordCharacter(_text[index]))
        {
            while (index < _text.Length && IsWordCharacter(_text[index]))
            {
                index++;
            }

            return index;
        }

        while (index < _text.Length && !IsWordCharacter(_text[index]))
        {
            index++;
        }

        if (!includeWordAfterSeparator)
        {
            return index;
        }

        while (index < _text.Length && IsWordCharacter(_text[index]))
        {
            index++;
        }

        return index;
    }

    private static bool IsWordCharacter(char character)
    {
        return char.IsLetterOrDigit(character) || character == '_';
    }

    private int FindPreviousTextElementBoundary(int offset)
    {
        int index = Math.Clamp(offset, 0, _text.Length);
        if (index <= 0 || string.IsNullOrEmpty(_text))
        {
            return 0;
        }

        int[] boundaries = StringInfo.ParseCombiningCharacters(_text);
        if (boundaries.Length == 0)
        {
            return Math.Max(0, index - 1);
        }

        int previous = 0;
        foreach (int boundary in boundaries)
        {
            if (boundary >= index)
            {
                break;
            }

            previous = boundary;
        }

        return previous;
    }

    private int FindNextTextElementBoundary(int offset)
    {
        int index = Math.Clamp(offset, 0, _text.Length);
        if (index >= _text.Length || string.IsNullOrEmpty(_text))
        {
            return _text.Length;
        }

        int[] boundaries = StringInfo.ParseCombiningCharacters(_text);
        if (boundaries.Length == 0)
        {
            return Math.Min(_text.Length, index + 1);
        }

        for (int i = 0; i < boundaries.Length; i++)
        {
            int start = boundaries[i];
            int end = i + 1 < boundaries.Length ? boundaries[i + 1] : _text.Length;
            if (index < end)
            {
                return end;
            }
        }

        return _text.Length;
    }

    private int FindParagraphStart(int offset)
    {
        int index = Math.Clamp(offset, 0, _text.Length);
        if (index <= 0)
        {
            return 0;
        }

        int searchFrom = index - 1;
        if (searchFrom >= 0 && _text[searchFrom] == '\n')
        {
            searchFrom -= 1;
        }

        if (searchFrom < 0)
        {
            return 0;
        }

        int lastNewline = _text.LastIndexOf('\n', searchFrom);
        return lastNewline < 0 ? 0 : lastNewline + 1;
    }

    private int FindParagraphEnd(int offset)
    {
        int index = Math.Clamp(offset, 0, _text.Length);
        if (index >= _text.Length)
        {
            return _text.Length;
        }

        int searchFrom = _text[index] == '\n' ? index + 1 : index;
        if (searchFrom >= _text.Length)
        {
            return _text.Length;
        }

        int nextNewline = _text.IndexOf('\n', searchFrom);
        return nextNewline < 0 ? _text.Length : nextNewline;
    }

    private bool ApplyAndReportChange(
        string text,
        TextSelection selection,
        TextRange? composing)
    {
        string previousText = _text;
        var previousSelection = _selection;
        var previousComposing = _composing;
        SetValue(text, selection, composing);
        return !string.Equals(previousText, _text, StringComparison.Ordinal)
               || !previousSelection.Equals(_selection)
               || previousComposing != _composing;
    }
}

/// <summary>Legacy switches controlling which editing commands appear in a text toolbar. Every
/// switch defaults to false, like Dart's deprecated <c>ToolbarOptions</c>.</summary>
public sealed record ToolbarOptions(
    bool Copy = false,
    bool Cut = false,
    bool Paste = false,
    bool SelectAll = false)
{
    /// <summary>An instance with no options set to true.</summary>
    public static ToolbarOptions Empty { get; } = new();
}

/// <summary>Configures the ability to insert media content through the soft keyboard, currently only
/// used on Android.</summary>
public class ContentInsertionConfiguration
{
    /// <summary>Creates a configuration; <paramref name="allowedMimeTypes"/> defaults to
    /// <see cref="EditableText.DefaultContentInsertionMimeTypes"/> and cannot be empty.</summary>
    public ContentInsertionConfiguration(
        Action<KeyboardInsertedContent> onContentInserted,
        IReadOnlyList<string>? allowedMimeTypes = null)
    {
        ArgumentNullException.ThrowIfNull(onContentInserted);
        if (allowedMimeTypes is { Count: 0 })
        {
            throw new ArgumentException("allowedMimeTypes cannot be an empty list.", nameof(allowedMimeTypes));
        }

        OnContentInserted = onContentInserted;
        AllowedMimeTypes = allowedMimeTypes ?? EditableText.DefaultContentInsertionMimeTypes;
    }

    /// <summary>Called when a user inserts content through the on-screen keyboard.</summary>
    public Action<KeyboardInsertedContent> OnContentInserted { get; }

    /// <summary>The MIME types the keyboard is allowed to insert.</summary>
    public IReadOnlyList<string> AllowedMimeTypes { get; }
}

/// <summary>Signature for the callback that reports the app private command results. Dart parity
/// source: <c>AppPrivateCommandCallback</c>.</summary>
public delegate void AppPrivateCommandCallback(string action, IDictionary data);

public sealed partial class EditableText : StatefulWidget
{
    public EditableText(
        TextEditingController controller,
        FocusNode focusNode,
        TextStyle style,
        Color cursorColor,
        Color backgroundCursorColor,
        UndoHistoryController? undoController = null,
        Action<string>? onChanged = null,
        bool autofocus = false,
        int? minLines = null,
        int? maxLines = 1,
        bool expands = false,
        Color? selectionColor = null,
        MouseCursor? mouseCursor = null,
        StrutStyle? strutStyle = null,
        bool readOnly = false,
        bool obscureText = false,
        string obscuringCharacter = "•",
        Action? onEditingComplete = null,
        Action<string>? onSubmitted = null,
        TextAlign textAlign = TextAlign.Start,
        TextDirection? textDirection = null,
        TextInputType? keyboardType = null,
        TextInputActionType? textInputAction = null,
        TextCapitalization textCapitalization = TextCapitalization.None,
        SmartDashesType? smartDashesType = null,
        SmartQuotesType? smartQuotesType = null,
        EdgeInsets? scrollPadding = null,
        ScrollController? scrollController = null,
        ScrollPhysics? scrollPhysics = null,
        bool? autocorrect = null,
        bool enableSuggestions = true,
        IReadOnlyList<TextInputFormatter>? inputFormatters = null,
        bool? showCursor = null,
        double cursorWidth = 2.0,
        double? cursorHeight = null,
        Radius? cursorRadius = null,
        BoxHeightStyle? selectionHeightStyle = null,
        BoxWidthStyle? selectionWidthStyle = null,
        bool cursorOpacityAnimates = false,
        Offset? cursorOffset = null,
        bool paintCursorAboveText = false,
        bool? enableInteractiveSelection = null,
        bool? selectAllOnFocus = null,
        ToolbarOptions? toolbarOptions = null,
        EditableTextContextMenuBuilder? contextMenuBuilder = null,
        TextMagnifierConfiguration? magnifierConfiguration = null,
        TextSelectionControls? selectionControls = null,
        bool showSelectionHandles = false,
        Action? onSelectionHandleTapped = null,
        SpellCheckConfiguration? spellCheckConfiguration = null,
        Action<TextSelection, SelectionChangedCause?>? onSelectionChanged = null,
        bool rendererIgnoresPointer = false,
        IReadOnlyList<string>? autofillHints = null,
        IAutofillClient? autofillClient = null,
        Brightness keyboardAppearance = Brightness.Light,
        bool enableIMEPersonalizedLearning = true,
        bool? enableInlinePrediction = null,
        ContentInsertionConfiguration? contentInsertionConfiguration = null,
        bool scribbleEnabled = true,
        bool stylusHandwritingEnabled = DefaultStylusHandwritingEnabled,
        Clip clipBehavior = Clip.HardEdge,
        Color? autocorrectionTextRectColor = null,
        ScrollBehavior? scrollBehavior = null,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        string? restorationId = null,
        Action<PointerDownEvent>? onTapOutside = null,
        Action<PointerUpEvent>? onTapUpOutside = null,
        object? groupId = null,
        AppPrivateCommandCallback? onAppPrivateCommand = null,
        Locale? locale = null,
        double? textScaleFactor = null,
        TextScaler? textScaler = null,
        bool forceLine = true,
        TextHeightBehavior? textHeightBehavior = null,
        TextWidthBasis textWidthBasis = TextWidthBasis.Parent,
        IReadOnlyList<Locale>? hintLocales = null,
        Key? key = null) : base(key)
    {
        if (textScaler is not null && textScaleFactor is not null)
        {
            throw new ArgumentException(
                "textScaleFactor is deprecated and cannot be specified when textScaler is specified.",
                nameof(textScaleFactor));
        }

        if (string.IsNullOrEmpty(obscuringCharacter) || obscuringCharacter.Length != 1)
        {
            throw new ArgumentException(
                "obscuringCharacter must contain exactly one UTF-16 character.",
                nameof(obscuringCharacter));
        }

        if (maxLines.HasValue && maxLines.Value <= 0) throw new ArgumentOutOfRangeException(nameof(maxLines));
        if (minLines.HasValue && minLines.Value <= 0) throw new ArgumentOutOfRangeException(nameof(minLines));
        if (maxLines.HasValue && minLines.HasValue && minLines.Value > maxLines.Value)
            throw new ArgumentException("minLines cannot be greater than maxLines.", nameof(minLines));
        if (expands && (minLines.HasValue || maxLines.HasValue))
            throw new ArgumentException("minLines and maxLines must be null when expands is true.", nameof(expands));
        Controller = controller;
        FocusNode = focusNode;
        Style = style;
        CursorColor = cursorColor;
        BackgroundCursorColor = backgroundCursorColor;
        UndoController = undoController;
        OnChanged = onChanged;
        Autofocus = autofocus;
        MinLines = minLines;
        MaxLines = maxLines;
        Expands = expands;
        SelectionColor = selectionColor;
        MouseCursor = mouseCursor;
        _strutStyle = strutStyle;
        ReadOnly = readOnly;
        ObscureText = obscureText;
        ObscuringCharacter = obscuringCharacter;
        OnEditingComplete = onEditingComplete;
        OnSubmitted = onSubmitted;
        TextAlign = textAlign;
        TextDirection = textDirection;
        AutofillHints = ReferenceEquals(autofillHints, AutofillDisabled) ? null : autofillHints ?? [];
        AutofillClient = autofillClient;
        KeyboardType = keyboardType ?? InferKeyboardType(AutofillHints, multiline: maxLines != 1);
        TextInputAction = textInputAction;
        TextCapitalization = textCapitalization;
        SmartDashesType = smartDashesType ?? (obscureText ? SmartDashesType.Disabled : SmartDashesType.Enabled);
        SmartQuotesType = smartQuotesType ?? (obscureText ? SmartQuotesType.Disabled : SmartQuotesType.Enabled);
        ScrollPadding = scrollPadding ?? EdgeInsets.All(20);
        ScrollController = scrollController;
        ScrollPhysics = scrollPhysics;
        Autocorrect = autocorrect ?? InferAutocorrect(AutofillHints);
        EnableSuggestions = enableSuggestions;
        // Dart prepends the single-line formatter to a one-line field's formatters.
        InputFormatters = MaxLines == 1
            ? [FilteringTextInputFormatter.SingleLineFormatter, .. inputFormatters ?? []]
            : inputFormatters;
        OnTapOutside = onTapOutside;
        OnTapUpOutside = onTapUpOutside;
        GroupId = groupId ?? typeof(EditableText);
        OnAppPrivateCommand = onAppPrivateCommand;
        ShowCursor = showCursor ?? !readOnly;
        CursorWidth = cursorWidth;
        CursorHeight = cursorHeight;
        CursorRadius = cursorRadius;
        SelectionHeightStyle = selectionHeightStyle ?? EditableText.DefaultSelectionHeightStyle;
        SelectionWidthStyle = selectionWidthStyle ?? EditableText.DefaultSelectionWidthStyle;
        CursorOpacityAnimates = cursorOpacityAnimates;
        CursorOffset = cursorOffset;
        PaintCursorAboveText = paintCursorAboveText;
        EnableInteractiveSelection = enableInteractiveSelection ?? (!readOnly || !obscureText);
        SelectAllOnFocus = selectAllOnFocus ?? DefaultSelectAllOnFocus();
        ToolbarOptions = selectionControls is ITextSelectionHandleControls && toolbarOptions is null
            ? ToolbarOptions.Empty
            : toolbarOptions ?? DefaultToolbarOptions(readOnly, obscureText);
        ContextMenuBuilder = contextMenuBuilder;
        MagnifierConfiguration = magnifierConfiguration ?? TextMagnifierConfiguration.Disabled;
        SelectionControls = selectionControls;
        ShowSelectionHandles = showSelectionHandles;
        OnSelectionHandleTapped = onSelectionHandleTapped;
        SpellCheckConfiguration = spellCheckConfiguration;
        if (spellCheckConfiguration is { SpellCheckEnabled: true, MisspelledTextStyle: null })
        {
            throw new ArgumentException(
                "An enabled spellCheckConfiguration must specify misspelledTextStyle.",
                nameof(spellCheckConfiguration));
        }
        OnSelectionChanged = onSelectionChanged;
        RendererIgnoresPointer = rendererIgnoresPointer;
        KeyboardAppearance = keyboardAppearance;
        EnableIMEPersonalizedLearning = enableIMEPersonalizedLearning;
        EnableInlinePrediction = enableInlinePrediction;
        ContentInsertionConfiguration = contentInsertionConfiguration;
        ScribbleEnabled = scribbleEnabled;
        StylusHandwritingEnabled = stylusHandwritingEnabled;
        ClipBehavior = clipBehavior;
        AutocorrectionTextRectColor = autocorrectionTextRectColor;
        ScrollBehavior = scrollBehavior;
        DragStartBehavior = dragStartBehavior;
        RestorationId = restorationId;
        Locale = locale;
        TextScaleFactor = textScaleFactor;
        TextScaler = textScaler;
        ForceLine = forceLine;
        TextHeightBehavior = textHeightBehavior;
        TextWidthBasis = textWidthBasis;
        HintLocales = hintLocales;
    }

    /// <summary>The mime types accepted when a <see cref="Widgets.ContentInsertionConfiguration"/> does
    /// not list its own. Dart's <c>kDefaultContentInsertionMimeTypes</c>.</summary>
    public static IReadOnlyList<string> DefaultContentInsertionMimeTypes { get; } =
    [
        "image/png",
        "image/bmp",
        "image/jpg",
        "image/tiff",
        "image/gif",
        "image/jpeg",
        "image/webp",
    ];

    /// <summary>Used to select a font when the same Unicode character can be rendered differently,
    /// depending on the locale; null uses the enclosing app's locale.</summary>
    public Locale? Locale { get; }

    /// <summary>Deprecated in Flutter; use <see cref="TextScaler"/>. The number of font pixels for each
    /// logical pixel.</summary>
    public double? TextScaleFactor { get; }

    /// <summary>The font scaling strategy to use; null uses the ambient
    /// <see cref="MediaQueryData.TextScaler"/>.</summary>
    public TextScaler? TextScaler { get; }

    /// <summary>Whether the text will take the full width regardless of the text width.</summary>
    public bool ForceLine { get; }

    /// <summary>Defines how to apply <see cref="TextStyle.Height"/> over and under the text; null uses
    /// the ambient <see cref="DefaultTextHeightBehavior"/>.</summary>
    public TextHeightBehavior? TextHeightBehavior { get; }

    /// <summary>Defines how to measure the width of the rendered text.</summary>
    public TextWidthBasis TextWidthBasis { get; }

    /// <summary>The languages the input method is asked to offer, most preferred first; only Android
    /// uses them.</summary>
    public IReadOnlyList<Locale>? HintLocales { get; }

    /// Dart's `switch ((widget.textScaler, widget.textScaleFactor))`.
    private TextScaler EffectiveTextScaler(BuildContext context) => (TextScaler, TextScaleFactor) switch
    {
        ({ } textScaler, _) => textScaler,
        (null, { } textScaleFactor) => Painting.TextScaler.Linear(textScaleFactor),
        (null, null) => MediaQuery.TextScalerOf(context),
    };

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        object nullDefault = DiagnosticsDefaults.NullValue;
        properties.Add(new DiagnosticsProperty<TextEditingController>("controller", Controller));
        properties.Add(new DiagnosticsProperty<FocusNode>("focusNode", FocusNode));
        properties.Add(new DiagnosticsProperty<bool>("obscureText", ObscureText, defaultValue: false));
        properties.Add(new DiagnosticsProperty<bool>("readOnly", ReadOnly, defaultValue: false));
        properties.Add(new DiagnosticsProperty<bool>("autocorrect", Autocorrect, defaultValue: nullDefault));
        properties.Add(new EnumProperty<SmartDashesType>(
            "smartDashesType",
            SmartDashesType,
            defaultValue: ObscureText ? SmartDashesType.Disabled : SmartDashesType.Enabled));
        properties.Add(new EnumProperty<SmartQuotesType>(
            "smartQuotesType",
            SmartQuotesType,
            defaultValue: ObscureText ? SmartQuotesType.Disabled : SmartQuotesType.Enabled));
        properties.Add(new DiagnosticsProperty<bool>("enableSuggestions", EnableSuggestions, defaultValue: true));
        Style.DebugFillProperties(properties);
        properties.Add(new EnumProperty<TextAlign>("textAlign", TextAlign, defaultValue: nullDefault));
        properties.Add(new EnumProperty<TextDirection>("textDirection", TextDirection, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<Locale>("locale", Locale, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<TextScaler>("textScaler", TextScaler, defaultValue: nullDefault));
        properties.Add(new IntProperty("maxLines", MaxLines, defaultValue: 1));
        properties.Add(new IntProperty("minLines", MinLines, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<bool>("expands", Expands, defaultValue: false));
        properties.Add(new DiagnosticsProperty<bool>("autofocus", Autofocus, defaultValue: false));
        properties.Add(new DiagnosticsProperty<TextInputType>(
            "keyboardType", KeyboardType, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<ScrollController>(
            "scrollController", ScrollController, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<ScrollPhysics>(
            "scrollPhysics", ScrollPhysics, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<IReadOnlyList<string>>(
            "autofillHints", AutofillHints, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<TextHeightBehavior?>(
            "textHeightBehavior", TextHeightBehavior, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<bool>("scribbleEnabled", ScribbleEnabled, defaultValue: true));
        properties.Add(new DiagnosticsProperty<bool>(
            "stylusHandwritingEnabled",
            StylusHandwritingEnabled,
            defaultValue: DefaultStylusHandwritingEnabled));
        properties.Add(new DiagnosticsProperty<bool>(
            "enableIMEPersonalizedLearning", EnableIMEPersonalizedLearning, defaultValue: true));
        properties.Add(new DiagnosticsProperty<bool?>(
            "enableInlinePrediction", EnableInlinePrediction, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<bool>(
            "enableInteractiveSelection", EnableInteractiveSelection, defaultValue: true));
        properties.Add(new DiagnosticsProperty<UndoHistoryController>(
            "undoController", UndoController, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<SpellCheckConfiguration>(
            "spellCheckConfiguration", SpellCheckConfiguration, defaultValue: nullDefault));
        properties.Add(ContentCommitMimeTypesProperty(ContentInsertionConfiguration));
        properties.Add(new DiagnosticsProperty<IReadOnlyList<Locale>>(
            "hintLocales", HintLocales, defaultValue: nullDefault));
    }

    /// The `contentCommitMimeTypes` property the text fields share.
    internal static DiagnosticsNode ContentCommitMimeTypesProperty(ContentInsertionConfiguration? configuration)
    {
        return new DiagnosticsProperty<IReadOnlyList<string>>(
            "contentCommitMimeTypes",
            configuration is null ? [] : configuration.AllowedMimeTypes,
            defaultValue: configuration is null
                ? Array.Empty<string>()
                : DefaultContentInsertionMimeTypes);
    }

    /// <summary>Controls the text being edited.</summary>
    public TextEditingController Controller { get; }

    /// <summary>Controls whether this widget has keyboard focus.</summary>
    public FocusNode FocusNode { get; }

    public UndoHistoryController? UndoController { get; }

    public Action<string>? OnChanged { get; }

    public bool Autofocus { get; }

    public int? MinLines { get; }
    public int? MaxLines { get; }
    public bool Expands { get; }

    /// <summary>The color to use when painting the cursor.</summary>
    public Color CursorColor { get; }
    public Color? SelectionColor { get; }
    public MouseCursor? MouseCursor { get; }

    /// <summary>The text style to use for the editable text.</summary>
    public TextStyle Style { get; }

    private readonly StrutStyle? _strutStyle;

    /// <summary>The strut style used for the vertical layout: built from <see cref="Style"/> with a forced
    /// strut height by default; otherwise omitted properties inherit from <see cref="Style"/>.</summary>
    public StrutStyle StrutStyle =>
        _strutStyle?.InheritFromTextStyle(Style)
        ?? Plumix.Widgets.StrutStyle.FromTextStyle(Style, forceStrutHeight: true);

    public bool ReadOnly { get; }
    public bool ObscureText { get; }
    public string ObscuringCharacter { get; }
    public Action? OnEditingComplete { get; }
    public Action<string>? OnSubmitted { get; }
    public TextAlign TextAlign { get; }
    public TextDirection? TextDirection { get; }
    public TextInputType KeyboardType { get; }
    public TextInputActionType? TextInputAction { get; }
    public TextCapitalization TextCapitalization { get; }
    public SmartDashesType SmartDashesType { get; }
    public SmartQuotesType SmartQuotesType { get; }
    public EdgeInsets ScrollPadding { get; }
    public ScrollController? ScrollController { get; }
    public ScrollPhysics? ScrollPhysics { get; }
    public bool Autocorrect { get; }
    public bool EnableSuggestions { get; }

    /// <summary>Formatters applied, in order, to every user-driven edit.</summary>
    public IReadOnlyList<TextInputFormatter>? InputFormatters { get; }

    /// <summary>Called for each tap down that occurs outside of the <see cref="TextFieldTapRegion"/>
    /// group while the field is focused; null invokes <see cref="EditableTextTapOutsideIntent"/>.</summary>
    public Action<PointerDownEvent>? OnTapOutside { get; }

    /// <summary>Called for each tap up that occurs outside of the <see cref="TextFieldTapRegion"/>
    /// group after a tap down outside of it; null invokes <see cref="EditableTextTapUpOutsideIntent"/>.
    /// </summary>
    public Action<PointerUpEvent>? OnTapUpOutside { get; }

    /// <summary>The group identifier for the <see cref="TextFieldTapRegion"/> of this field.</summary>
    public object GroupId { get; }

    /// <summary>Called when the result of an app private command is received. Dart parity source:
    /// <c>EditableText.onAppPrivateCommand</c>.</summary>
    public AppPrivateCommandCallback? OnAppPrivateCommand { get; }

    /// <summary>Whether to show the cursor; defaults to <c>!readOnly</c>.</summary>
    public bool ShowCursor { get; }
    public double CursorWidth { get; }
    /// <summary>Overrides the caret height; <c>null</c> uses the preferred line height.</summary>
    public double? CursorHeight { get; }
    public Radius? CursorRadius { get; }
    public BoxHeightStyle SelectionHeightStyle { get; }
    public BoxWidthStyle SelectionWidthStyle { get; }
    public bool CursorOpacityAnimates { get; }
    public Offset? CursorOffset { get; }
    public bool PaintCursorAboveText { get; }
    public bool EnableInteractiveSelection { get; }

    /// <summary>Whether to enable user interface affordances for changing the text selection.
    /// Dart's <c>selectionEnabled</c>.</summary>
    public bool SelectionEnabled => EnableInteractiveSelection;

    /// Dart's `_userSelectionEnabled`: a read-only obscured field never lets the user select.
    internal bool UserSelectionEnabled => EnableInteractiveSelection && (!ReadOnly || !ObscureText);
    public bool SelectAllOnFocus { get; }
    public ToolbarOptions ToolbarOptions { get; }
    public EditableTextContextMenuBuilder? ContextMenuBuilder { get; }
    public TextMagnifierConfiguration MagnifierConfiguration { get; }
    public TextSelectionControls? SelectionControls { get; }
    public bool ShowSelectionHandles { get; }
    public SpellCheckConfiguration? SpellCheckConfiguration { get; }
    public Action<TextSelection, SelectionChangedCause?>? OnSelectionChanged { get; }
    public bool RendererIgnoresPointer { get; }

    /// <summary>
    /// A list of strings that helps the autofill service identify the type of this text input.
    /// </summary>
    /// <remarks>
    /// <c>null</c> disables autofill for this field. Dart spells that as <c>autofillHints: null</c>
    /// and defaults the parameter to <c>const &lt;String&gt;[]</c>; C# cannot express a non-null
    /// default for an optional reference parameter, so the constructor treats an omitted argument as
    /// the empty list and <see cref="AutofillDisabled"/> as Dart's <c>null</c>.
    /// </remarks>
    public IReadOnlyList<string>? AutofillHints { get; }

    /// <summary>The <see cref="IAutofillClient"/> that directs the autofill of this field, when it
    /// is not the <see cref="EditableTextState"/> itself.</summary>
    public IAutofillClient? AutofillClient { get; }
    public Brightness KeyboardAppearance { get; }
    public bool EnableIMEPersonalizedLearning { get; }
    public bool? EnableInlinePrediction { get; }
    public ContentInsertionConfiguration? ContentInsertionConfiguration { get; }
    public bool ScribbleEnabled { get; }
    public bool StylusHandwritingEnabled { get; }
    public Clip ClipBehavior { get; }

    /// <summary>The color of the regular cursor while the floating cursor is shown (Dart's
    /// <c>backgroundCursorColor</c>, typically <c>CupertinoColors.inactiveGray</c>).</summary>
    public Color BackgroundCursorColor { get; }

    /// <summary>The color of the rect the iOS keyboard asks for before autocorrecting a range;
    /// null disables painting it.</summary>
    public Color? AutocorrectionTextRectColor { get; }

    /// <summary>The <see cref="Widgets.ScrollBehavior"/> of the field's own <see cref="Scrollable"/>.
    /// Null copies the inherited behavior with scrollbars only when multiline and no overscroll.
    /// </summary>
    public ScrollBehavior? ScrollBehavior { get; }

    /// <summary>How the field's <see cref="Scrollable"/> starts a drag.</summary>
    public DragStartBehavior DragStartBehavior { get; }

    /// <summary>Called when the user taps on a selection handle. Dart's
    /// <c>onSelectionHandleTapped</c>.</summary>
    public Action? OnSelectionHandleTapped { get; }

    /// <summary>The default value for <see cref="StylusHandwritingEnabled"/>.</summary>
    public const bool DefaultStylusHandwritingEnabled = true;

    /// <summary>Restoration id of the field's <see cref="Scrollable"/> (its scroll offset).</summary>
    public string? RestorationId { get; }

    /// <summary>Pass as <c>autofillHints</c> to disable autofill, the way Dart passes <c>null</c>.
    /// </summary>
    public static IReadOnlyList<string> AutofillDisabled { get; } = new List<string>();

    /// <summary>Dart's <c>EditableText._inferKeyboardType</c>.</summary>
    internal static TextInputType InferKeyboardType(
        IReadOnlyList<string>? autofillHints,
        bool multiline)
    {
        if (autofillHints is null || autofillHints.Count == 0)
        {
            return multiline ? TextInputType.Multiline : TextInputType.Text;
        }

        string effectiveHint = autofillHints[0];
        if (!OperatingSystem.IsBrowser())
        {
            switch (PlatformDefaults.TargetPlatform)
            {
                case TargetPlatform.IOS:
                case TargetPlatform.MacOS:
                    if (AppleKeyboardTypes.TryGetValue(effectiveHint, out TextInputType? appleType))
                    {
                        return appleType;
                    }

                    break;
                default:
                    break;
            }
        }

        if (multiline)
        {
            return TextInputType.Multiline;
        }

        return InferredKeyboardTypes.TryGetValue(effectiveHint, out TextInputType? inferred)
            ? inferred
            : TextInputType.Text;
    }

    /// <summary>Dart's <c>EditableText._inferAutocorrect</c>.</summary>
    internal static bool InferAutocorrect(IReadOnlyList<string>? autofillHints)
    {
        if (autofillHints is null || autofillHints.Count == 0 || OperatingSystem.IsBrowser())
        {
            return true;
        }

        if (PlatformDefaults.TargetPlatform != TargetPlatform.IOS)
        {
            return true;
        }

        // username, password and newPassword are password related hints; newUsername is not
        // supported on iOS. Autocorrect is turned off so the password bar does not flash.
        bool passwordRelatedHint = autofillHints.Any(
            hint => hint is UI.AutofillHints.Username
                or UI.AutofillHints.Password
                or UI.AutofillHints.NewPassword);
        return !passwordRelatedHint;
    }

    private static readonly Dictionary<string, TextInputType> AppleKeyboardTypes = new()
    {
        [UI.AutofillHints.AddressCity] = TextInputType.Name,
        [UI.AutofillHints.AddressCityAndState] = TextInputType.Name,
        [UI.AutofillHints.AddressState] = TextInputType.Name,
        [UI.AutofillHints.CountryName] = TextInputType.Name,
        [UI.AutofillHints.CreditCardNumber] = TextInputType.Number,
        [UI.AutofillHints.Email] = TextInputType.EmailAddress,
        [UI.AutofillHints.FamilyName] = TextInputType.Name,
        [UI.AutofillHints.FullStreetAddress] = TextInputType.Name,
        [UI.AutofillHints.GivenName] = TextInputType.Name,
        [UI.AutofillHints.JobTitle] = TextInputType.Name,
        [UI.AutofillHints.Location] = TextInputType.Name,
        [UI.AutofillHints.MiddleName] = TextInputType.Name,
        [UI.AutofillHints.Name] = TextInputType.Name,
        [UI.AutofillHints.NamePrefix] = TextInputType.Name,
        [UI.AutofillHints.NameSuffix] = TextInputType.Name,
        [UI.AutofillHints.NewPassword] = TextInputType.Text,
        [UI.AutofillHints.NewUsername] = TextInputType.Text,
        [UI.AutofillHints.Nickname] = TextInputType.Name,
        [UI.AutofillHints.OneTimeCode] = TextInputType.Number,
        [UI.AutofillHints.OrganizationName] = TextInputType.Text,
        [UI.AutofillHints.Password] = TextInputType.Text,
        [UI.AutofillHints.PostalCode] = TextInputType.Name,
        [UI.AutofillHints.StreetAddressLine1] = TextInputType.Name,
        [UI.AutofillHints.StreetAddressLine2] = TextInputType.Name,
        [UI.AutofillHints.Sublocality] = TextInputType.Name,
        [UI.AutofillHints.TelephoneNumber] = TextInputType.Name,
        [UI.AutofillHints.Url] = TextInputType.Url,
        [UI.AutofillHints.Username] = TextInputType.Text,
    };

    private static readonly Dictionary<string, TextInputType> InferredKeyboardTypes = new()
    {
        [UI.AutofillHints.AddressCity] = TextInputType.StreetAddress,
        [UI.AutofillHints.AddressCityAndState] = TextInputType.StreetAddress,
        [UI.AutofillHints.AddressState] = TextInputType.StreetAddress,
        [UI.AutofillHints.Birthday] = TextInputType.Datetime,
        [UI.AutofillHints.BirthdayDay] = TextInputType.Datetime,
        [UI.AutofillHints.BirthdayMonth] = TextInputType.Datetime,
        [UI.AutofillHints.BirthdayYear] = TextInputType.Datetime,
        [UI.AutofillHints.CountryCode] = TextInputType.Number,
        [UI.AutofillHints.CountryName] = TextInputType.Text,
        [UI.AutofillHints.CreditCardExpirationDate] = TextInputType.Datetime,
        [UI.AutofillHints.CreditCardExpirationDay] = TextInputType.Datetime,
        [UI.AutofillHints.CreditCardExpirationMonth] = TextInputType.Datetime,
        [UI.AutofillHints.CreditCardExpirationYear] = TextInputType.Datetime,
        [UI.AutofillHints.CreditCardFamilyName] = TextInputType.Name,
        [UI.AutofillHints.CreditCardGivenName] = TextInputType.Name,
        [UI.AutofillHints.CreditCardMiddleName] = TextInputType.Name,
        [UI.AutofillHints.CreditCardName] = TextInputType.Name,
        [UI.AutofillHints.CreditCardNumber] = TextInputType.Number,
        [UI.AutofillHints.CreditCardSecurityCode] = TextInputType.Number,
        [UI.AutofillHints.CreditCardType] = TextInputType.Text,
        [UI.AutofillHints.Email] = TextInputType.EmailAddress,
        [UI.AutofillHints.FamilyName] = TextInputType.Name,
        [UI.AutofillHints.FullStreetAddress] = TextInputType.StreetAddress,
        [UI.AutofillHints.Gender] = TextInputType.Text,
        [UI.AutofillHints.GivenName] = TextInputType.Name,
        [UI.AutofillHints.Impp] = TextInputType.Url,
        [UI.AutofillHints.JobTitle] = TextInputType.Text,
        [UI.AutofillHints.Language] = TextInputType.Text,
        [UI.AutofillHints.Location] = TextInputType.StreetAddress,
        [UI.AutofillHints.MiddleInitial] = TextInputType.Name,
        [UI.AutofillHints.MiddleName] = TextInputType.Name,
        [UI.AutofillHints.Name] = TextInputType.Name,
        [UI.AutofillHints.NamePrefix] = TextInputType.Name,
        [UI.AutofillHints.NameSuffix] = TextInputType.Name,
        [UI.AutofillHints.NewPassword] = TextInputType.Text,
        [UI.AutofillHints.NewUsername] = TextInputType.Text,
        [UI.AutofillHints.Nickname] = TextInputType.Text,
        [UI.AutofillHints.OneTimeCode] = TextInputType.Text,
        [UI.AutofillHints.OrganizationName] = TextInputType.Text,
        [UI.AutofillHints.Password] = TextInputType.Text,
        [UI.AutofillHints.Photo] = TextInputType.Text,
        [UI.AutofillHints.PostalAddress] = TextInputType.StreetAddress,
        [UI.AutofillHints.PostalAddressExtended] = TextInputType.StreetAddress,
        [UI.AutofillHints.PostalAddressExtendedPostalCode] = TextInputType.Number,
        [UI.AutofillHints.PostalCode] = TextInputType.Number,
        [UI.AutofillHints.StreetAddressLevel1] = TextInputType.StreetAddress,
        [UI.AutofillHints.StreetAddressLevel2] = TextInputType.StreetAddress,
        [UI.AutofillHints.StreetAddressLevel3] = TextInputType.StreetAddress,
        [UI.AutofillHints.StreetAddressLevel4] = TextInputType.StreetAddress,
        [UI.AutofillHints.StreetAddressLine1] = TextInputType.StreetAddress,
        [UI.AutofillHints.StreetAddressLine2] = TextInputType.StreetAddress,
        [UI.AutofillHints.StreetAddressLine3] = TextInputType.StreetAddress,
        [UI.AutofillHints.Sublocality] = TextInputType.StreetAddress,
        [UI.AutofillHints.TelephoneNumber] = TextInputType.Phone,
        [UI.AutofillHints.TelephoneNumberAreaCode] = TextInputType.Phone,
        [UI.AutofillHints.TelephoneNumberCountryCode] = TextInputType.Phone,
        [UI.AutofillHints.TelephoneNumberDevice] = TextInputType.Phone,
        [UI.AutofillHints.TelephoneNumberExtension] = TextInputType.Phone,
        [UI.AutofillHints.TelephoneNumberLocal] = TextInputType.Phone,
        [UI.AutofillHints.TelephoneNumberLocalPrefix] = TextInputType.Phone,
        [UI.AutofillHints.TelephoneNumberLocalSuffix] = TextInputType.Phone,
        [UI.AutofillHints.TelephoneNumberNational] = TextInputType.Phone,
        [UI.AutofillHints.TransactionAmount] = TextInputType.NumberWithOptions(isDecimal: true),
        [UI.AutofillHints.TransactionCurrency] = TextInputType.Text,
        [UI.AutofillHints.Url] = TextInputType.Url,
        [UI.AutofillHints.Username] = TextInputType.Text,
    };

    public override State CreateState()
    {
        return new EditableTextState();
    }

    /// <summary>The default value for <see cref="SelectionHeightStyle"/>: <see cref="BoxHeightStyle.Max"/>
    /// on the web, <see cref="BoxHeightStyle.IncludeLineSpacingMiddle"/> on every native platform.
    /// Dart's <c>defaultSelectionHeightStyle</c>.</summary>
    public static BoxHeightStyle DefaultSelectionHeightStyle =>
        Constants.KIsWeb ? BoxHeightStyle.Max : BoxHeightStyle.IncludeLineSpacingMiddle;

    /// <summary>The default value for <see cref="SelectionWidthStyle"/>: <see cref="BoxWidthStyle.Max"/>
    /// on native platforms; on the web, <see cref="BoxWidthStyle.Max"/> for iOS and Safari (webkit)
    /// browsers and <see cref="BoxWidthStyle.Tight"/> otherwise. Dart's <c>defaultSelectionWidthStyle</c>.
    /// </summary>
    public static BoxWidthStyle DefaultSelectionWidthStyle
    {
        get
        {
            if (PlatformDefaults.IsWeb)
            {
                if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS || WebBrowserDetection.IsSafari)
                {
                    // On macOS web, the selection width behavior differs when running on Chrom(e|ium)
                    // (blink) or Safari (webkit).
                    return BoxWidthStyle.Max;
                }

                return BoxWidthStyle.Tight;
            }

            return BoxWidthStyle.Max;
        }
    }

    private static bool DefaultSelectAllOnFocus()
    {
        if (OperatingSystem.IsBrowser())
        {
            return true;
        }

        return PlatformDefaults.TargetPlatform is TargetPlatform.Linux
            or TargetPlatform.MacOS
            or TargetPlatform.Windows;
    }

    private static ToolbarOptions DefaultToolbarOptions(bool readOnly, bool obscureText)
    {
        if (obscureText)
        {
            return readOnly
                // No point in even offering "Select All" in a read-only obscured field.
                ? ToolbarOptions.Empty
                // Writable, but obscured.
                : new ToolbarOptions(SelectAll: true, Paste: true);
        }

        return readOnly
            // Read-only, not obscured.
            ? new ToolbarOptions(SelectAll: true, Copy: true)
            // Writable, not obscured.
            : new ToolbarOptions(Copy: true, Cut: true, SelectAll: true, Paste: true);
    }

    public sealed partial class EditableTextState
        : State<EditableText>, ITextSelectionDelegate, IAutofillClient, ITextInputClient, WidgetsBindingObserver
    {
        private AutofillGroupState? _currentAutofillScope;
        private TextInputConnection? _textInputConnection;
        private int? _viewId;

        private TextEditingController? _controller;
        private FocusNode? _focusNode;
        private readonly ValueNotifier<bool> _cursorVisibilityNotifier = new(false);
        private readonly GlobalKey _editableRenderKey = new EditableRenderKey(Guid.NewGuid());
        private RenderEditable? _renderEditable;
        private readonly GlobalKey<ScrollableState> _scrollableKey =
            new LabeledGlobalKey<ScrollableState>("EditableText scrollable");
        private ScrollController? _internalScrollController;
        private bool _showCaretOnScreenScheduled;
        private double _lastBottomViewInset;
        private bool _observingMetrics;
        private TextRange? _currentPromptRectRange;
        private Offset? _startCaretCenter;
        private TextPosition? _lastTextPosition;
        private Offset? _pointOffsetOrigin;
        private Offset? _lastBoundedOffset;
        private AnimationController? _floatingCursorResetController;
        private ScrollNotificationObserverState? _scrollNotificationObserver;
        private (TextEditingValue Value, Rect SelectionBounds)? _dataWhenToolbarShowScheduled;
        private bool _listeningToScrollNotificationObserver;
        private bool _showToolbarOnScreenScheduled;
        private Orientation? _lastOrientation;
        private readonly bool _platformSupportsFadeOnScroll = PlatformDefaults.TargetPlatform switch
        {
            TargetPlatform.Android or TargetPlatform.IOS => true,
            _ => false,
        };

        private static readonly TimeSpan CaretAnimationDuration = TimeSpan.FromMilliseconds(100);
        private static readonly Curve CaretAnimationCurve = Curves.FastOutSlowIn;
        private static readonly TimeSpan FloatingCursorResetTime = TimeSpan.FromMilliseconds(125);
        private readonly LayerLink _startHandleLayerLink = new();
        private readonly LayerLink _endHandleLayerLink = new();
        private readonly LayerLink _toolbarLayerLink = new();
        private TextSelectionOverlay? _selectionOverlay;
        private SpellCheckConfiguration _spellCheckConfiguration = SpellCheckConfiguration.Disabled;

        private sealed class EditableRenderKey(Guid id) : GlobalKey
        {
            public Guid Id { get; } = id;
        }
        private bool _didAutoFocus;

        internal bool ContextMenuIsVisible => _selectionOverlay?.ToolbarIsVisible ?? false;

        public TextEditingValue CurrentTextEditingValue => _controller!.Value;

        /// <summary>Configuration that determines how spell check will be performed: if possible,
        /// this infers a default for the <see cref="ISpellCheckService"/>.</summary>
        public SpellCheckConfiguration SpellCheckConfiguration => _spellCheckConfiguration;

        /// <summary>Whether or not spell check is enabled. Spell check is enabled when a
        /// <see cref="Widgets.SpellCheckConfiguration"/> has been specified for the widget.</summary>
        public bool SpellCheckEnabled => _spellCheckConfiguration.SpellCheckEnabled;

        /// <summary>The most up-to-date spell check results for text input: Dart's settable
        /// <c>spellCheckResults</c>.</summary>
        public SpellCheckResults? SpellCheckResults { get; set; }

        private bool SpellCheckResultsReceived =>
            SpellCheckEnabled && SpellCheckResults is { SuggestionSpans.Count: > 0 };

        public TextSelectionOverlay? SelectionOverlay => _selectionOverlay;

        // ------------------------------------------------------------- autofill

        /// <inheritdoc/>
        public IAutofillScope? CurrentAutofillScope => _currentAutofillScope;

        /// <inheritdoc/>
        public string AutofillId => $"EditableText-{GetHashCode()}";

        /// <inheritdoc/>
        public TextInputConfiguration TextInputConfiguration
        {
            get
            {
                IReadOnlyList<string>? autofillHints = Widget.AutofillHints;
                AutofillConfiguration autofillConfiguration = autofillHints != null
                    ? new AutofillConfiguration(
                        uniqueIdentifier: AutofillId,
                        autofillHints: autofillHints,
                        currentEditingValue: CurrentTextEditingValue)
                    : AutofillConfiguration.Disabled;
                // Dart reads `View.of(context)`; a tree mounted outside a `View` (the hand-rolled test
                // harnesses) sends no view id, and the host plugin falls back to view 0.
                _viewId = View.MaybeOf(Context)?.ViewId;
                return new TextInputConfiguration(
                    viewId: _viewId,
                    inputType: Widget.KeyboardType,
                    readOnly: Widget.ReadOnly,
                    obscureText: Widget.ObscureText,
                    autocorrect: Widget.Autocorrect,
                    smartDashesType: Widget.SmartDashesType,
                    smartQuotesType: Widget.SmartQuotesType,
                    enableSuggestions: Widget.EnableSuggestions,
                    enableInteractiveSelection: Widget.UserSelectionEnabled,
                    inputAction: Widget.TextInputAction
                                 ?? (Equals(Widget.KeyboardType, TextInputType.Multiline)
                                     ? TextInputActionType.Newline
                                     : TextInputActionType.Done),
                    textCapitalization: Widget.TextCapitalization,
                    keyboardAppearance: Widget.KeyboardAppearance,
                    autofillConfiguration: autofillConfiguration,
                    enableIMEPersonalizedLearning: Widget.EnableIMEPersonalizedLearning,
                    enableInlinePrediction: Widget.EnableInlinePrediction,
                    allowedMimeTypes: Widget.ContentInsertionConfiguration?.AllowedMimeTypes ?? [],
                    hintLocales: Widget.HintLocales);
            }
        }

        /// <inheritdoc/>
        public void Autofill(TextEditingValue newEditingValue) => UpdateEditingValue(newEditingValue);

        /// <inheritdoc/>
        public void PerformAction(TextInputActionType action)
        {
            switch (action)
            {
                case TextInputActionType.Newline:
                    // If this is a multiline EditableText, do nothing for a "newline" action; the
                    // newline is already inserted. Otherwise, finalize editing.
                    if (!IsMultiline)
                    {
                        FinalizeEditing(action, shouldUnfocus: true);
                    }

                    break;
                case TextInputActionType.Done:
                case TextInputActionType.Go:
                case TextInputActionType.Next:
                case TextInputActionType.Previous:
                case TextInputActionType.Search:
                case TextInputActionType.Send:
                    FinalizeEditing(action, shouldUnfocus: true);
                    break;
                case TextInputActionType.ContinueAction:
                case TextInputActionType.EmergencyCall:
                case TextInputActionType.Join:
                case TextInputActionType.None:
                case TextInputActionType.Route:
                case TextInputActionType.Unspecified:
                    // Finalize editing, but don't give up focus because this keyboard action does
                    // not imply the user is done inputting information.
                    FinalizeEditing(action, shouldUnfocus: false);
                    break;
            }
        }

        private void FinalizeEditing(TextInputActionType action, bool shouldUnfocus)
        {
            // Take any actions necessary now that the user has completed editing.
            if (Widget.OnEditingComplete is { } onEditingComplete)
            {
                try
                {
                    onEditingComplete();
                }
                catch (Exception exception)
                {
                    FlutterError.ReportError(new FlutterErrorDetails(
                        exception: exception,
                        stack: exception.StackTrace,
                        library: "widgets",
                        context: new ErrorDescription($"while calling onEditingComplete for {action}")));
                }
            }
            else
            {
                // Default behavior if the developer did not provide an onEditingComplete callback:
                // finalize editing and remove focus, or move it to the next/previous field.
                _ = _controller!.ClearComposing();
                if (shouldUnfocus)
                {
                    switch (action)
                    {
                        case TextInputActionType.Next:
                            _ = _focusNode!.NextFocus();
                            break;
                        case TextInputActionType.Previous:
                            _ = _focusNode!.PreviousFocus();
                            break;
                        default:
                            _focusNode!.Unfocus();
                            break;
                    }
                }
            }

            Action<string>? onSubmitted = Widget.OnSubmitted;
            if (onSubmitted is null)
            {
                return;
            }

            // Invoke optional callback with the user's submitted content.
            try
            {
                onSubmitted(_controller!.Text);
            }
            catch (Exception exception)
            {
                FlutterError.ReportError(new FlutterErrorDetails(
                    exception: exception,
                    stack: exception.StackTrace,
                    library: "widgets",
                    context: new ErrorDescription($"while calling onSubmitted for {action}")));
            }

            // If `shouldUnfocus` is true, the text field should no longer be focused after the
            // microtask queue is drained. But in case the developer cancelled the focus change in
            // the `onSubmitted` callback by focusing this input field again, reset the soft keyboard.
            if (shouldUnfocus)
            {
                ScheduleRestartConnection();
            }
        }

        private void ScheduleRestartConnection()
        {
            if (_restartConnectionScheduled)
            {
                return;
            }

            _restartConnectionScheduled = true;
            EventLoop.ScheduleMicrotask(RestartConnectionIfNeeded);
        }

        // Discards the current TextInputConnection and establishes a new one, so the platform's
        // input control is reset.
        private void RestartConnectionIfNeeded()
        {
            _restartConnectionScheduled = false;
            if (!HasInputConnection || !ShouldCreateInputConnection)
            {
                return;
            }

            _textInputConnection!.Close();
            _textInputConnection = null;
            _lastKnownRemoteTextEditingValue = null;

            IAutofillScope? currentAutofillScope = NeedsAutofill ? _currentAutofillScope : null;
            TextInputConnection newConnection =
                currentAutofillScope?.Attach(this, TextInputConfiguration)
                ?? UI.TextInput.Attach(this, EffectiveAutofillClient.TextInputConfiguration);
            _textInputConnection = newConnection;

            newConnection.Show();
            newConnection.UpdateStyle(GetTextInputStyle());
            newConnection.SetEditingState(TextEditingValue);
            _lastKnownRemoteTextEditingValue = TextEditingValue;
        }


        /// <inheritdoc/>
        public void ConnectionClosed()
        {
            if (HasInputConnection)
            {
                _textInputConnection!.ConnectionClosedReceived();
                _textInputConnection = null;
                _lastKnownRemoteTextEditingValue = null;
                _focusNode!.Unfocus();
            }
        }

        /// <inheritdoc/>
        TextEditingValue? ITextInputClient.CurrentTextEditingValue =>
            _controller is null ? null : _controller.Value;

        /// <inheritdoc/>
        /// <remarks>Dart's <c>EditableTextState.insertContent</c>.</remarks>
        public void InsertContent(KeyboardInsertedContent content)
        {
            DebugAssertions.Assert(
                Widget.ContentInsertionConfiguration?.AllowedMimeTypes.Contains(content.MimeType) ?? false,
                "The inserted content's MIME type is not one the field accepts.");
            Widget.ContentInsertionConfiguration?.OnContentInserted(content);
        }

        /// <inheritdoc/>
        /// <remarks>Dart's <c>EditableTextState.performPrivateCommand</c>.</remarks>
        public void PerformPrivateCommand(string action, IDictionary data)
        {
            Widget.OnAppPrivateCommand?.Invoke(action, data);
        }

        /// <inheritdoc/>
        void ITextInputClient.ShowToolbar() => ShowToolbar();

        private IAutofillClient EffectiveAutofillClient => Widget.AutofillClient ?? this;

        private bool NeedsAutofill =>
            EffectiveAutofillClient.TextInputConfiguration.AutofillConfiguration.Enabled;

        private void OpenInputConnection()
        {
            if (!ShouldCreateInputConnection)
            {
                return;
            }

            if (_textInputConnection is { Attached: true })
            {
                _textInputConnection.Show();
                return;
            }

            TextInputConfiguration configuration = EffectiveAutofillClient.TextInputConfiguration;
            _textInputConnection = NeedsAutofill && _currentAutofillScope != null
                ? _currentAutofillScope.Attach(this, configuration)
                : UI.TextInput.Attach(this, configuration);
            if (RenderEditable is { HasSize: true, Attached: true })
            {
                UpdateSizeAndTransform();
            }

            SchedulePeriodicPostFrameCallbacks();
            TextEditingValue localValue = CurrentTextEditingValue;
            _textInputConnection.UpdateStyle(GetTextInputStyle());
            _textInputConnection.SetEditingState(localValue);
            _textInputConnection.Show();
            if (NeedsAutofill)
            {
                // Request autofill AFTER the size and the transform have been sent to the platform
                // text input plugin.
                _textInputConnection.RequestAutofill();
            }

            _lastKnownRemoteTextEditingValue = localValue;
        }

        /// Dart's `_getTextInputStyle`: `_style` with the ambient letter and word spacing overrides.
        private TextInputStyle GetTextInputStyle()
        {
            double? letterSpacingOverride = MediaQuery.MaybeLetterSpacingOverrideOf(Context);
            double? wordSpacingOverride = MediaQuery.MaybeWordSpacingOverrideOf(Context);

            return new TextInputStyle(
                fontFamily: _style.FontFamily,
                fontSize: _style.FontSize,
                fontWeight: _style.FontWeight,
                textDirection: Widget.TextDirection ?? Directionality.Of(Context),
                textAlign: Widget.TextAlign,
                letterSpacing: letterSpacingOverride ?? _style.LetterSpacing,
                wordSpacing: wordSpacingOverride ?? _style.WordSpacing,
                // preferredLineHeight already includes lineHeightScaleFactor from
                // _OverridingTextStyleTextSpanUtils.applyTextSpacingOverrides.
                lineHeight: RenderEditable?.PreferredLineHeight);
        }

        /// Dart's `didChangeDependencies` tail: a view change reconfigures the connection, and the
        /// style is re-sent after layout.
        private void DidChangeDependenciesForInputConnection()
        {
            if (!HasInputConnection)
            {
                return;
            }

            int? newViewId = View.MaybeOf(Context)?.ViewId;
            if (newViewId != _viewId)
            {
                _textInputConnection!.UpdateConfig(EffectiveAutofillClient.TextInputConfiguration);
            }

            // The style may have changed due to dependency changes.
            ScheduleStyleUpdate();
        }

        /// Schedules `_textInputConnection.updateStyle` after layout, so `preferredLineHeight` is
        /// computed with the new style.
        private void ScheduleStyleUpdate()
        {
            SchedulerBinding.Instance.AddPostFrameCallback(
                _ =>
                {
                    if (!Mounted || !HasInputConnection)
                    {
                        return;
                    }

                    _textInputConnection!.UpdateStyle(GetTextInputStyle());
                },
                "EditableText.updateStyle");
        }

        private void CloseInputConnectionIfNeeded()
        {
            if (!HasInputConnection)
            {
                return;
            }

            _textInputConnection!.Close();
            _textInputConnection = null;
            _lastKnownRemoteTextEditingValue = null;
            _scribbleCacheKey = null;
            RemoveTextPlaceholder();
        }

        private void UpdateAutofillRegistration()
        {
            AutofillGroupState? newAutofillGroup = AutofillGroup.MaybeOf(Context);
            if (ReferenceEquals(_currentAutofillScope, newAutofillGroup))
            {
                return;
            }

            _currentAutofillScope?.Unregister(AutofillId);
            _currentAutofillScope = newAutofillGroup;
            _currentAutofillScope?.Register(EffectiveAutofillClient);
        }

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();

            _style = ResolveStyle();
            UpdateAutofillRegistration();

            if (!_didAutoFocus && Widget.Autofocus)
            {
                _didAutoFocus = true;
                SchedulerBinding.Instance.AddPostFrameCallback(_ =>
                {
                    if (Mounted && RenderEditable is { HasSize: true })
                    {
                        FlagInternalFocus();
                        FocusScope.Of(Context).Autofocus(_focusNode!);
                    }
                }, "EditableText.autofocus");
            }

            DidChangeDependenciesForCursor();
            DidChangeDependenciesForInputConnection();
            DidChangeDependenciesForContextMenu();
        }

        public override void InitState()
        {
            _liveTextInputStatus?.AddListener(OnChangedLiveTextInputStatus);
            ClipboardStatus.AddListener(OnChangedClipboardStatus);
            _spellCheckConfiguration = InferSpellCheckConfiguration(Widget.SpellCheckConfiguration);
            AttachController(Widget.Controller);
            AttachFocusNode(Widget.FocusNode);
            UpdateKeepAlive();
            _appLifecycleListener = new AppLifecycleListener(onResume: OnResume);
            EventLoop.RunAsync(InitProcessTextActions);
        }

        public override void DidUpdateWidget(EditableText oldWidget)
        {
            var oldEditableText = (EditableText)oldWidget;
            if (!ReferenceEquals(oldEditableText.Controller, Widget.Controller))
            {
                DetachController();
                AttachController(Widget.Controller);
                UpdateRemoteEditingValueIfNeeded();
            }

            DidUpdateWidgetForSelectionOverlay(oldEditableText);
            if (!ReferenceEquals(oldEditableText.AutofillClient, Widget.AutofillClient))
            {
                _currentAutofillScope?.Unregister(oldEditableText.AutofillClient?.AutofillId ?? AutofillId);
                _currentAutofillScope?.Register(EffectiveAutofillClient);
            }

            if (!ReferenceEquals(oldEditableText.FocusNode, Widget.FocusNode))
            {
                DetachFocusNode();
                AttachFocusNode(Widget.FocusNode);
                UpdateKeepAlive();
            }

            if (!ShouldCreateInputConnection)
            {
                CloseInputConnectionIfNeeded();
            }
            else if (oldEditableText.ReadOnly && _focusNode!.HasFocus)
            {
                // OpenInputConnection must be called after layout information is available.
                // See https://github.com/flutter/flutter/issues/126312
                SchedulerBinding.Instance.AddPostFrameCallback(
                    _ => OpenInputConnection(),
                    "EditableText.openInputConnection");
            }

            if (PlatformDefaults.IsWeb && HasInputConnection && oldEditableText.ReadOnly != Widget.ReadOnly)
            {
                _textInputConnection!.UpdateConfig(EffectiveAutofillClient.TextInputConfiguration);
            }

            if (HasInputConnection)
            {
                bool obscureTextChanged = oldEditableText.ObscureText != Widget.ObscureText;
                if (obscureTextChanged || !Equals(oldEditableText.KeyboardType, Widget.KeyboardType))
                {
                    if (obscureTextChanged)
                    {
                        // When obscureText is toggled, reset its state so the last character is not
                        // visible between the state changes.
                        _obscureShowCharTicksPending = 0;
                        _obscureLatestCharIndex = null;
                    }

                    _textInputConnection!.UpdateConfig(EffectiveAutofillClient.TextInputConfiguration);
                }
            }

            // Spell check is re-inferred whenever an input that feeds IsPasswordInput changes.
            if (oldEditableText.SpellCheckConfiguration != Widget.SpellCheckConfiguration
                || oldEditableText.ObscureText != Widget.ObscureText
                || !Equals(oldEditableText.KeyboardType, Widget.KeyboardType)
                || !AutofillHintsEqual(oldEditableText.AutofillHints, Widget.AutofillHints))
            {
                _spellCheckConfiguration = InferSpellCheckConfiguration(Widget.SpellCheckConfiguration);
                if (SpellCheckEnabled)
                {
                    string text = TextEditingValue.Text;
                    if (text.Length > 0)
                    {
                        EventLoop.RunAsync(() => PerformSpellCheck(text));
                    }
                }
                else
                {
                    SpellCheckResults = null;
                }
            }

            if (!Equals(Widget.Style, oldEditableText.Style))
            {
                // The _textInputConnection will pick up the new style when it attaches in
                // _openInputConnection.
                _style = ResolveStyle();
                if (HasInputConnection)
                {
                    // Schedule the style update after layout to ensure preferredLineHeight is computed
                    // with the new style.
                    ScheduleStyleUpdate();
                }
            }

            if (oldEditableText.ShowCursor != Widget.ShowCursor)
            {
                StartOrStopCursorTimerIfNeeded();
            }

            UpdateClipboardStatusAfterWidgetUpdate();
        }

        private static bool AutofillHintsEqual(IReadOnlyList<string>? a, IReadOnlyList<string>? b)
        {
            if (ReferenceEquals(a, b))
            {
                return true;
            }

            return a is not null && b is not null && a.SequenceEqual(b, StringComparer.Ordinal);
        }

        public override void Dispose()
        {
            FocusManager.Instance.RemoveListener(UnflagInternalFocus);
            _internalScrollController?.Dispose();
            _floatingCursorResetController?.Dispose();
            _floatingCursorResetController = null;
            CloseInputConnectionIfNeeded();
            _currentAutofillScope?.Unregister(AutofillId);
            _currentAutofillScope = null;
            _selectionOverlay?.Dispose();
            _selectionOverlay = null;
            _liveTextInputStatus?.RemoveListener(OnChangedLiveTextInputStatus);
            _liveTextInputStatus?.Dispose();
            ClipboardStatus.RemoveListener(OnChangedClipboardStatus);
            ClipboardStatus.Dispose();
            _appLifecycleListener?.Dispose();
            FocusManager.Instance.RemoveListener(ResetJustResumed);
            DetachController();
            DetachFocusNode();
            _cursorTimer?.Cancel();
            _cursorTimer = null;
            _backingCursorBlinkOpacityController?.Dispose();
            StopObservingMetrics();
            _cursorVisibilityNotifier.Dispose();
            DisposeScrollNotificationObserver();

            base.Dispose();
            DebugAssertions.Assert(_batchEditDepth <= 0, $"unfinished batch edits: {_batchEditDepth}");
        }

        /// Dart's `_style`: <see cref="EditableText.Style"/> merged with a bold font weight when
        /// <see cref="MediaQuery.BoldTextOf"/> asks for it. Set in `didChangeDependencies` and when the
        /// style changes in `didUpdateWidget`.
        private TextStyle _style = new();

        private TextStyle ResolveStyle()
        {
            return MediaQuery.BoldTextOf(Context)
                ? Widget.Style.Merge(new TextStyle(FontWeight: FontWeight.Bold))
                : Widget.Style;
        }

        // The text spacing overrides the last build read.
        private double? _lineHeightScaleFactor;
        private double? _letterSpacing;
        private double? _wordSpacing;

        /// Dart's `_OverridingTextStyleTextSpanUtils.applyTextSpacingOverrides(textSpan: buildTextSpan())`,
        /// the span `build` hands to `_Editable`.
        private TextSpan BuildEditableTextSpan()
        {
            return OverridingTextStyleTextSpanUtils.ApplyTextSpacingOverrides(
                lineHeightScaleFactor: _lineHeightScaleFactor,
                letterSpacing: _letterSpacing,
                wordSpacing: _wordSpacing,
                textSpan: BuildTextSpan());
        }

        /// Builds the text span the editable displays. Dart's `EditableTextState.buildTextSpan`:
        /// obscured text is replaced by the obscuring character, received spell check results style the
        /// misspelled words, and otherwise the controller builds the span, underlining the composing
        /// region while the field is focused and editable.
        public TextSpan BuildTextSpan()
        {
            TextStyle style = _style;
            TextEditingValue value = _controller!.Value;
            if (Widget.ObscureText)
            {
                return new TextSpan(style: style, text: BuildObscuredText(value.Text));
            }

            if (BuildTextSpanWithScribblePlaceholder(style) is { } placeholderSpan)
            {
                return placeholderSpan;
            }

            bool withComposing = !Widget.ReadOnly && _focusNode!.HasFocus;
            if (SpellCheckResultsReceived)
            {
                bool composingRegionOutOfRange = !value.IsComposingRangeValid || !withComposing;
                return SpellCheckTextSpans.BuildTextSpanWithSpellCheckSuggestions(
                    value,
                    composingRegionOutOfRange,
                    style,
                    _spellCheckConfiguration.MisspelledTextStyle!,
                    SpellCheckResults!);
            }

            return _controller.BuildTextSpan(Context, style, withComposing);
        }

        /// Dart's `EditableTextState._cursorColor`: the cursor color faded by the blink opacity.
        private Color CursorColor()
        {
            Color cursorColor = Widget.CursorColor;
            double effectiveOpacity = Math.Min(cursorColor.Alpha / 255.0, CursorBlinkOpacityController.Value);
            return cursorColor.WithOpacity(effectiveOpacity);
        }

        public override Widget Build(BuildContext context)
        {
            _lineHeightScaleFactor = MediaQuery.MaybeLineHeightScaleFactorOverrideOf(context);
            _letterSpacing = MediaQuery.MaybeLetterSpacingOverrideOf(context);
            _wordSpacing = MediaQuery.MaybeWordSpacingOverrideOf(context);
            if (WantKeepAlive)
            {
                _keepAlive.Ensure(context);
            }

            UpdateCursorVisibility();
            SemanticsInputType inputType;
            if (Widget.KeyboardType.Equals(TextInputType.Phone))
            {
                inputType = SemanticsInputType.Phone;
            }
            else if (Widget.KeyboardType.Equals(TextInputType.Url))
            {
                inputType = SemanticsInputType.Url;
            }
            else if (Widget.KeyboardType.Equals(TextInputType.EmailAddress))
            {
                inputType = SemanticsInputType.Email;
            }
            else
            {
                inputType = SemanticsInputType.Text;
            }

            Widget BuildEditable(ViewportOffset offset) => new EditableRenderObjectWidget(
                key: _editableRenderKey,
                inlineSpan: BuildEditableTextSpan(),
                value: _controller!.Value,
                startHandleLayerLink: _startHandleLayerLink,
                endHandleLayerLink: _endHandleLayerLink,
                cursorColor: CursorColor(),
                showCursor: _cursorVisibilityNotifier,
                forceLine: Widget.ForceLine,
                readOnly: Widget.ReadOnly,
                hasFocus: _focusNode!.HasFocus,
                maxLines: Widget.MaxLines,
                minLines: Widget.MinLines,
                expands: Widget.Expands,
                strutStyle: Widget.StrutStyle.Merge(new StrutStyle(Height: _lineHeightScaleFactor)),
                selectionColor: _selectionOverlay?.SpellCheckToolbarIsVisible ?? false
                    ? _spellCheckConfiguration.MisspelledSelectionColor ?? Widget.SelectionColor
                    : Widget.SelectionColor,
                textScaler: Widget.EffectiveTextScaler(context),
                textAlign: Widget.TextAlign,
                textDirection: Widget.TextDirection ?? Directionality.Of(context),
                locale: (Widget.Locale ?? Localizations.MaybeLocaleOf(context))?.ToLanguageTag(),
                textHeightBehavior: Widget.TextHeightBehavior ?? DefaultTextHeightBehavior.MaybeOf(context),
                textWidthBasis: Widget.TextWidthBasis,
                obscuringCharacter: Widget.ObscuringCharacter,
                obscureText: Widget.ObscureText,
                offset: offset,
                rendererIgnoresPointer: Widget.RendererIgnoresPointer,
                cursorWidth: Widget.CursorWidth,
                cursorHeight: Widget.CursorHeight,
                cursorRadius: Widget.CursorRadius,
                cursorOffset: Widget.CursorOffset ?? default,
                paintCursorAboveText: Widget.PaintCursorAboveText,
                selectionHeightStyle: Widget.SelectionHeightStyle,
                selectionWidthStyle: Widget.SelectionWidthStyle,
                enableInteractiveSelection: Widget.UserSelectionEnabled,
                textSelectionDelegate: this,
                devicePixelRatio: MediaQuery.MaybeDevicePixelRatioOf(context) ?? 1.0,
                clipBehavior: Widget.ClipBehavior,
                backgroundCursorColor: Widget.BackgroundCursorColor,
                promptRectRange: _currentPromptRectRange,
                promptRectColor: Widget.AutocorrectionTextRectColor);

            Widget BuildViewport(ViewportOffset offset) => new CompositedTransformTarget(
                link: _toolbarLayerLink,
                child: new Semantics(
                    inputType: inputType,
                    onCopy: SemanticsOnCopy(Widget.SelectionControls),
                    onCut: SemanticsOnCut(Widget.SelectionControls),
                    onPaste: SemanticsOnPaste(Widget.SelectionControls),
                    child: new ScribbleFocusable(
                        editableKey: _editableRenderKey,
                        enabled: StylusHandwritingEnabled,
                        focusNode: _focusNode,
                        updateSelectionRects: () =>
                        {
                            OpenInputConnection();
                            UpdateSelectionRects(force: true);
                        },
                        child: new SizeChangedLayoutNotifier(
                            child: BuildEditable(offset)))));

            return new EditableTextCompositionCallback(
                compositeCallback: CompositeCallback,
                enabled: HasInputConnection,
                child: new Actions(
                    actions: ActionsMap,
                    child: new Builder(builder: actionsContext => new TextFieldTapRegion(
                        groupId: Widget.GroupId,
                        onTapOutside: _focusNode!.HasFocus
                            ? @event => OnTapOutside(actionsContext, @event)
                            : null,
                        onTapUpOutside: @event => OnTapUpOutside(actionsContext, @event),
                        debugLabel: Constants.KReleaseMode ? null : "EditableText",
                        child: new MouseRegion(
                            cursor: Widget.MouseCursor ?? SystemMouseCursors.Text,
                            child: new UndoHistory<TextEditingValue>(
                                value: Widget.Controller,
                                onTriggered: value =>
                                    UserUpdateTextEditingValue(value, SelectionChangedCause.Keyboard),
                                shouldChangeUndoStack: ShouldChangeUndoStack,
                                undoStackModifier: value =>
                                    PlatformDefaults.TargetPlatform == TargetPlatform.Android
                                        ? new TextEditingValue(value.Text, value.Selection)
                                        : value,
                                focusNode: _focusNode,
                                controller: Widget.UndoController,
                                child: new Focus(
                                    focusNode: _focusNode,
                                    includeSemantics: false,
                                    debugLabel: Constants.KReleaseMode ? null : "EditableText",
                                    child: BuildScrollable(context, BuildViewport))))))));
        }

        /// Dart's `shouldChangeUndoStack` for the text field's `UndoHistory`.
        private bool ShouldChangeUndoStack(TextEditingValue oldValue, TextEditingValue newValue)
        {
            if (!newValue.Selection.IsValid)
            {
                return false;
            }

            // `UndoHistory` hands a value type's missing previous value over as `default`.
            if (oldValue.Equals(default(TextEditingValue)))
            {
                return true;
            }

            switch (PlatformDefaults.TargetPlatform)
            {
                case TargetPlatform.IOS:
                case TargetPlatform.MacOS:
                case TargetPlatform.Fuchsia:
                case TargetPlatform.Linux:
                case TargetPlatform.Windows:
                    // Composing text is not counted in history coalescing.
                    if (_controller!.Value.Composing is { IsCollapsed: false })
                    {
                        return false;
                    }

                    break;
                case TargetPlatform.Android:
                    // Gboard on Android puts non-CJK words in composing regions. Coalesce composing
                    // text in order to allow the saving of partial words in that case.
                    break;
            }

            return !string.Equals(oldValue.Text, newValue.Text, StringComparison.Ordinal)
                   || oldValue.Composing != newValue.Composing;
        }

        /// <summary>Express interest in interacting with the keyboard. Dart's
        /// <c>requestKeyboard</c>: opens the input connection of a focused field, or focuses it.</summary>
        public void RequestKeyboard()
        {
            if (_focusNode!.HasFocus)
            {
                OpenInputConnection();
            }
            else
            {
                FlagInternalFocus();
                _focusNode.RequestFocus();
            }
        }

        public TextEditingValue TextEditingValue => _controller!.Value;

        private void AttachController(TextEditingController controller)
        {
            _controller = controller;
            _controller.AddListener(DidChangeTextEditingValue);
        }

        private void DetachController()
        {
            if (_controller == null)
            {
                return;
            }

            _controller.RemoveListener(DidChangeTextEditingValue);
            _controller = null;
        }

        private void AttachFocusNode(FocusNode focusNode)
        {
            _focusNode = focusNode;
            _focusNode.AddListener(HandleFocusNodeChanged);
        }

        private void DetachFocusNode()
        {
            if (_focusNode == null)
            {
                return;
            }

            _focusNode.RemoveListener(HandleFocusNodeChanged);
            _focusNode = null;
        }

        /// Dart's `_openOrCloseInputConnectionIfNeeded`.
        private void OpenOrCloseInputConnectionIfNeeded()
        {
            if (_focusNode!.HasFocus && _focusNode.ConsumeKeyboardToken())
            {
                OpenInputConnection();
            }
            else if (!_focusNode.HasFocus)
            {
                CloseInputConnectionIfNeeded();
                _ = _controller!.ClearComposing();
            }
        }

        /// Dart's `_handleFocusChanged`.
        private void HandleFocusNodeChanged()
        {
            OpenOrCloseInputConnectionIfNeeded();
            StartOrStopCursorTimerIfNeeded();
            UpdateOrDisposeSelectionOverlayIfNeeded();
            if (_focusNode!.HasFocus)
            {
                // Listen for changing viewInsets, which indicates keyboard showing up.
                StartObservingMetrics();
                if (!Widget.ReadOnly)
                {
                    ScheduleShowCaretOnScreen(withAnimation: true);
                }

                if (AdjustedSelectionWhenFocused() is { } updatedSelection)
                {
                    HandleSelectionChanged(updatedSelection, null);
                }
            }
            else
            {
                StopObservingMetrics();
                SetState(() => _currentPromptRectRange = null);
            }

            UpdateKeepAlive();
        }

        // ---------------------------------------------- AutomaticKeepAliveClientMixin

        private readonly AutomaticKeepAliveClient _keepAlive = new();

        /// Dart's `wantKeepAlive`: a focused field stays alive when scrolled away.
        private bool WantKeepAlive => _focusNode?.HasFocus == true;

        private void UpdateKeepAlive()
        {
            if (WantKeepAlive)
            {
                _keepAlive.Ensure(Context);
            }
            else
            {
                _keepAlive.Release();
            }
        }

        public override void Deactivate()
        {
            _keepAlive.Release();
            base.Deactivate();
        }

        // Whether the next focus change comes from this field itself (a tap, `requestKeyboard`),
        // which must not select the text the way a focus traversal does.
        private bool _nextFocusChangeIsInternal;

        /// Dart's `_flagInternalFocus`: flags the next focus change as internal until the focus
        /// manager reports it.
        private void FlagInternalFocus()
        {
            _nextFocusChangeIsInternal = true;
            FocusManager.Instance.AddListener(UnflagInternalFocus);
        }

        private void UnflagInternalFocus()
        {
            _nextFocusChangeIsInternal = false;
            FocusManager.Instance.RemoveListener(UnflagInternalFocus);
        }

        /// Dart's `_adjustedSelectionWhenFocused`: a focus traversal into a one-line field selects
        /// all of it where the platform does, unless the focus comes back after the app resumed; an
        /// invalid selection becomes a caret at the end.
        private TextSelection? AdjustedSelectionWhenFocused()
        {
            TextSelection? selection = null;
            bool shouldSelectAll = Widget.SelectAllOnFocus
                                   && Widget.SelectionEnabled
                                   && !IsMultiline
                                   && !_nextFocusChangeIsInternal
                                   && !_justResumed;
            // Reset _justResumed as soon as it has been consumed.
            _justResumed = false;
            if (shouldSelectAll)
            {
                // On native web and desktop platforms, single line <input> tags select all when
                // receiving focus.
                selection = new TextSelection(0, EditingValue.Text.Length);
            }
            else if (!EditingValue.Selection.IsValid)
            {
                // Place cursor at the end if the selection is invalid when we receive focus.
                selection = TextSelection.Collapsed(EditingValue.Text.Length);
            }

            return selection;
        }

        public SuggestionSpan? FindSuggestionSpanAtCursorIndex(int cursorIndex)
        {
            if (!SpellCheckResultsReceived || SpellCheckResults!.SuggestionSpans[^1].Range.End < cursorIndex)
            {
                // No spell check results have been received or the cursor index is out
                // of range that suggestionSpans covers.
                return null;
            }

            IReadOnlyList<SuggestionSpan> suggestionSpans = SpellCheckResults.SuggestionSpans;
            int leftIndex = 0;
            int rightIndex = suggestionSpans.Count - 1;
            while (leftIndex <= rightIndex)
            {
                int midIndex = (leftIndex + rightIndex) / 2;
                TextRange range = suggestionSpans[midIndex].Range;
                if (cursorIndex <= range.End && cursorIndex >= range.Start)
                {
                    return suggestionSpans[midIndex];
                }

                if (cursorIndex <= range.Start)
                {
                    rightIndex = midIndex - 1;
                }
                else
                {
                    leftIndex = midIndex + 1;
                }
            }

            return null;
        }

        public void ReplaceText(TextRange range, string replacement)
        {
            TextRange normalized = range.Clamp(_controller!.Text.Length);
            string next = _controller.Text[..normalized.Start] + replacement + _controller.Text[normalized.End..];
            UserUpdateTextEditingValue(
                new TextEditingValue(next, TextSelection.Collapsed(normalized.Start + replacement.Length)),
                SelectionChangedCause.Toolbar);
            HideToolbar();
        }

        /// Dart's `late final renderEditable`: found once through the editable's key, then kept, so a
        /// callback that runs while the element is inactive (the floating cursor's reset tick, a
        /// post-frame callback) still reaches it.
        private RenderEditable? RenderEditable =>
            _renderEditable ??= _editableRenderKey.CurrentContext?.FindRenderObject() as RenderEditable;

        /// Dart's `EditableText._isPasswordInput`: spell check never runs on password input,
        /// whatever the [SpellCheckConfiguration] says.
        private bool IsPasswordInput =>
            Widget.ObscureText
            || Equals(Widget.KeyboardType, TextInputType.VisiblePassword)
            || Widget.AutofillHints?.Any(
                hint => hint is UI.AutofillHints.Password or UI.AutofillHints.NewPassword) == true;

        /// Infers the [SpellCheckConfiguration] used to perform spell check: Dart's
        /// `EditableTextState._inferSpellCheckConfiguration`. If spell check is enabled, this will
        /// try to infer a value for the spell check service if left unspecified.
        private SpellCheckConfiguration InferSpellCheckConfiguration(SpellCheckConfiguration? configuration)
        {
            ISpellCheckService? spellCheckService = configuration?.SpellCheckService;
            bool spellCheckServiceIsConfigured =
                spellCheckService is not null || PlatformDispatcher.Instance.NativeSpellCheckServiceDefined;
            if (IsPasswordInput || configuration is not { SpellCheckEnabled: true })
            {
                return SpellCheckConfiguration.Disabled;
            }

            if (!spellCheckServiceIsConfigured)
            {
                // Only enable spell check if a non-disabled configuration is provided
                // for non-password input and, if that configuration does not specify a
                // spell check service, a native spell checker must be supported.
                if (Constants.KDebugMode)
                {
                    FlutterError.ReportError(new FlutterErrorDetails(
                        exception: new FlutterError(
                            "Spell check was enabled with spellCheckConfiguration, but the "
                            + "current platform does not have a supported spell check "
                            + "service, and none was provided. Consider disabling spell "
                            + "check for this platform or passing a SpellCheckConfiguration "
                            + "with a specified spell check service."),
                        library: "widget library",
                        stack: Environment.StackTrace));
                }

                return SpellCheckConfiguration.Disabled;
            }

            return configuration.CopyWith(spellCheckService: spellCheckService ?? new DefaultSpellCheckService());
        }

        private async Task PerformSpellCheck(string text)
        {
            try
            {
                Locale? localeForSpellChecking = Widget.Locale ?? Localizations.MaybeLocaleOf(Context);
                if (localeForSpellChecking is null)
                {
                    throw new AssertionError(
                        "Locale must be specified in widget or Localization widget must be in scope");
                }

                IReadOnlyList<SuggestionSpan>? suggestions = await _spellCheckConfiguration.SpellCheckService!
                    .FetchSpellCheckSuggestions(localeForSpellChecking, text);

                if (suggestions is null || !Mounted || !SpellCheckEnabled)
                {
                    // The request to fetch spell check suggestions was canceled due to ongoing request,
                    // the widget was unmounted, or spell check was disabled before the
                    // request completed.
                    return;
                }

                SpellCheckResults = new SpellCheckResults(text, suggestions);
                SetState(static () => { });
            }
            catch (Exception exception)
            {
                FlutterError.ReportError(new FlutterErrorDetails(
                    exception: exception,
                    stack: exception.StackTrace,
                    library: "widgets",
                    context: new ErrorDescription("while performing spell check")));
            }
        }
    }
}

/// <summary>The render object widget of <see cref="EditableText"/>: Dart's private <c>_Editable</c>,
/// which configures a <see cref="RenderEditable"/> and hosts the widgets of the text's
/// <see cref="WidgetSpan"/>s as its children.</summary>
internal sealed class EditableRenderObjectWidget : MultiChildRenderObjectWidget
{
    public EditableRenderObjectWidget(
        InlineSpan inlineSpan,
        TextEditingValue value,
        LayerLink startHandleLayerLink,
        LayerLink endHandleLayerLink,
        ValueNotifier<bool> showCursor,
        bool forceLine,
        bool readOnly,
        bool hasFocus,
        int? maxLines,
        bool expands,
        TextScaler textScaler,
        TextAlign textAlign,
        TextDirection textDirection,
        string obscuringCharacter,
        bool obscureText,
        ViewportOffset offset,
        double cursorWidth,
        Offset cursorOffset,
        bool paintCursorAboveText,
        ITextSelectionDelegate textSelectionDelegate,
        double devicePixelRatio,
        Clip clipBehavior,
        Color? cursorColor = null,
        Color? backgroundCursorColor = null,
        TextHeightBehavior? textHeightBehavior = null,
        TextWidthBasis textWidthBasis = TextWidthBasis.Parent,
        int? minLines = null,
        StrutStyle? strutStyle = null,
        Color? selectionColor = null,
        string? locale = null,
        bool rendererIgnoresPointer = false,
        double? cursorHeight = null,
        Radius? cursorRadius = null,
        BoxHeightStyle? selectionHeightStyle = null,
        BoxWidthStyle? selectionWidthStyle = null,
        bool enableInteractiveSelection = true,
        TextRange? promptRectRange = null,
        Color? promptRectColor = null,
        Key? key = null)
        : base(WidgetSpan.ExtractFromInlineSpan(inlineSpan, textScaler), key)
    {
        InlineSpan = inlineSpan;
        Value = value;
        CursorColor = cursorColor;
        StartHandleLayerLink = startHandleLayerLink;
        EndHandleLayerLink = endHandleLayerLink;
        BackgroundCursorColor = backgroundCursorColor;
        ShowCursor = showCursor;
        ForceLine = forceLine;
        ReadOnly = readOnly;
        HasFocus = hasFocus;
        MaxLines = maxLines;
        MinLines = minLines;
        Expands = expands;
        StrutStyle = strutStyle;
        SelectionColor = selectionColor;
        TextScaler = textScaler;
        TextAlign = textAlign;
        TextDirection = textDirection;
        Locale = locale;
        ObscuringCharacter = obscuringCharacter;
        ObscureText = obscureText;
        TextHeightBehavior = textHeightBehavior;
        TextWidthBasis = textWidthBasis;
        Offset = offset;
        RendererIgnoresPointer = rendererIgnoresPointer;
        CursorWidth = cursorWidth;
        CursorHeight = cursorHeight;
        CursorRadius = cursorRadius;
        CursorOffset = cursorOffset;
        PaintCursorAboveText = paintCursorAboveText;
        SelectionHeightStyle = selectionHeightStyle ?? EditableText.DefaultSelectionHeightStyle;
        SelectionWidthStyle = selectionWidthStyle ?? EditableText.DefaultSelectionWidthStyle;
        EnableInteractiveSelection = enableInteractiveSelection;
        TextSelectionDelegate = textSelectionDelegate;
        DevicePixelRatio = devicePixelRatio;
        PromptRectRange = promptRectRange;
        PromptRectColor = promptRectColor;
        ClipBehavior = clipBehavior;
    }

    public InlineSpan InlineSpan { get; }
    public TextEditingValue Value { get; }
    public Color? CursorColor { get; }
    public LayerLink StartHandleLayerLink { get; }
    public LayerLink EndHandleLayerLink { get; }
    public Color? BackgroundCursorColor { get; }
    public ValueNotifier<bool> ShowCursor { get; }
    public bool ForceLine { get; }
    public bool ReadOnly { get; }
    public bool HasFocus { get; }
    public int? MaxLines { get; }
    public int? MinLines { get; }
    public bool Expands { get; }
    public StrutStyle? StrutStyle { get; }
    public Color? SelectionColor { get; }
    public TextScaler TextScaler { get; }
    public TextAlign TextAlign { get; }
    public TextDirection TextDirection { get; }
    public string? Locale { get; }
    public string ObscuringCharacter { get; }
    public bool ObscureText { get; }
    public TextHeightBehavior? TextHeightBehavior { get; }
    public TextWidthBasis TextWidthBasis { get; }
    public ViewportOffset Offset { get; }
    public bool RendererIgnoresPointer { get; }
    public double CursorWidth { get; }
    public double? CursorHeight { get; }
    public Radius? CursorRadius { get; }
    public Offset CursorOffset { get; }
    public bool PaintCursorAboveText { get; }
    public BoxHeightStyle SelectionHeightStyle { get; }
    public BoxWidthStyle SelectionWidthStyle { get; }
    public bool EnableInteractiveSelection { get; }
    public ITextSelectionDelegate TextSelectionDelegate { get; }
    public double DevicePixelRatio { get; }
    public TextRange? PromptRectRange { get; }
    public Color? PromptRectColor { get; }
    public Clip ClipBehavior { get; }

    public override RenderObject CreateRenderObject(BuildContext context)
    {
        return new RenderEditable(
            text: InlineSpan,
            cursorColor: CursorColor,
            startHandleLayerLink: StartHandleLayerLink,
            endHandleLayerLink: EndHandleLayerLink,
            backgroundCursorColor: BackgroundCursorColor,
            showCursor: ShowCursor,
            forceLine: ForceLine,
            readOnly: ReadOnly,
            hasFocus: HasFocus,
            maxLines: MaxLines,
            minLines: MinLines,
            expands: Expands,
            strutStyle: StrutStyle,
            selectionColor: SelectionColor,
            textScaler: TextScaler,
            textAlign: TextAlign,
            textDirection: TextDirection,
            locale: Locale,
            selection: Value.Selection,
            offset: Offset,
            ignorePointer: RendererIgnoresPointer,
            obscuringCharacter: ObscuringCharacter,
            obscureText: ObscureText,
            textHeightBehavior: TextHeightBehavior,
            textWidthBasis: TextWidthBasis,
            cursorWidth: CursorWidth,
            cursorHeight: CursorHeight,
            cursorRadius: CursorRadius,
            cursorOffset: CursorOffset,
            paintCursorAboveText: PaintCursorAboveText,
            selectionHeightStyle: SelectionHeightStyle,
            selectionWidthStyle: SelectionWidthStyle,
            enableInteractiveSelection: EnableInteractiveSelection,
            textSelectionDelegate: TextSelectionDelegate,
            devicePixelRatio: DevicePixelRatio,
            promptRectRange: PromptRectRange,
            promptRectColor: PromptRectColor,
            clipBehavior: ClipBehavior);
    }

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var render = (RenderEditable)renderObject;
        render.Text = InlineSpan;
        render.CursorColor = CursorColor;
        render.StartHandleLayerLink = StartHandleLayerLink;
        render.EndHandleLayerLink = EndHandleLayerLink;
        render.BackgroundCursorColor = BackgroundCursorColor;
        render.ShowCursor = ShowCursor;
        render.ForceLine = ForceLine;
        render.ReadOnly = ReadOnly;
        render.HasFocus = HasFocus;
        render.MaxLines = MaxLines;
        render.MinLines = MinLines;
        render.Expands = Expands;
        render.StrutStyle = StrutStyle;
        render.SelectionColor = SelectionColor;
        render.TextScaler = TextScaler;
        render.TextAlign = TextAlign;
        render.TextDirection = TextDirection;
        render.Locale = Locale;
        render.Selection = Value.Selection;
        render.Offset = Offset;
        render.IgnorePointer = RendererIgnoresPointer;
        render.TextHeightBehavior = TextHeightBehavior;
        render.TextWidthBasis = TextWidthBasis;
        render.ObscuringCharacter = ObscuringCharacter;
        render.ObscureText = ObscureText;
        render.CursorWidth = CursorWidth;
        render.CursorHeight = CursorHeight;
        render.CursorRadius = CursorRadius;
        render.CursorOffset = CursorOffset;
        render.SelectionHeightStyle = SelectionHeightStyle;
        render.SelectionWidthStyle = SelectionWidthStyle;
        render.EnableInteractiveSelection = EnableInteractiveSelection;
        render.TextSelectionDelegate = TextSelectionDelegate;
        render.DevicePixelRatio = DevicePixelRatio;
        render.PaintCursorAboveText = PaintCursorAboveText;
        render.PromptRectColor = PromptRectColor;
        render.ClipBehavior = ClipBehavior;
        render.SetPromptRectRange(PromptRectRange);
    }
}
