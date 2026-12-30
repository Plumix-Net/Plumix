using System.Runtime.CompilerServices;

namespace Plumix.Foundation;

// Dart parity source: flutter/packages/flutter/lib/src/foundation/licenses.dart

/// <summary>
/// A string that represents one paragraph in a <see cref="LicenseEntry"/>.
/// </summary>
public class LicenseParagraph
{
    /// <summary>Creates a string for a license entry paragraph.</summary>
    public LicenseParagraph(string text, int indent)
    {
        Text = text;
        Indent = indent;
    }

    /// <summary>The text of the paragraph. Should not have any leading or trailing whitespace.</summary>
    public string Text { get; }

    /// <summary>
    /// How many steps of indentation the paragraph has; 0 means none, and <see cref="CenteredIndent"/> that the
    /// paragraph is centered.
    /// </summary>
    public int Indent { get; }

    /// <summary>A constant that represents "centered" alignment for <see cref="Indent"/>.</summary>
    public const int CenteredIndent = -1;
}

/// <summary>
/// A license that covers part of the application's software or assets, to show in an interface such as the
/// license page.
/// </summary>
public abstract class LicenseEntry
{
    /// <summary>The names of the packages that this license entry applies to.</summary>
    public abstract IEnumerable<string> Packages { get; }

    /// <summary>The paragraphs of the license, each as a <see cref="LicenseParagraph"/>.</summary>
    public abstract IEnumerable<LicenseParagraph> Paragraphs { get; }
}

/// <summary>
/// Variant of <see cref="LicenseEntry"/> for licenses that separate paragraphs with blank lines and that hard-wrap
/// text within paragraphs. Lines that begin with one or more space characters are also assumed to introduce new
/// paragraphs, unless they start with the same number of spaces as the previous line.
/// </summary>
public class LicenseEntryWithLineBreaks : LicenseEntry
{
    private readonly IReadOnlyList<string> _packages;

    private enum ParserState
    {
        BeforeParagraph,
        InParagraph,
    }

    /// <summary>
    /// Creates a license entry for a license whose text is hard-wrapped within paragraphs and has paragraph breaks
    /// denoted by blank lines or with indented text.
    /// </summary>
    public LicenseEntryWithLineBreaks(IReadOnlyList<string> packages, string text)
    {
        _packages = packages ?? throw new ArgumentNullException(nameof(packages));
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    /// <inheritdoc />
    public override IReadOnlyList<string> Packages => _packages;

    /// <summary>The text of the license, split into paragraphs by <see cref="Paragraphs"/>.</summary>
    public string Text { get; }

    /// <inheritdoc />
    public override IEnumerable<LicenseParagraph> Paragraphs
    {
        get
        {
            int lineStart = 0;
            int currentPosition = 0;
            int lastLineIndent = 0;
            int currentLineIndent = 0;
            int? currentParagraphIndentation = null;
            ParserState state = ParserState.BeforeParagraph;
            var lines = new List<string>();
            var result = new List<LicenseParagraph>();

            void AddLine()
            {
                DebugAssertions.Assert(lineStart < currentPosition);
                int lineEnd = currentPosition;
                // Drop the carriage return of a CRLF line ending, so it doesn't end up in the paragraph text.
                if (lineEnd > lineStart && Text[lineEnd - 1] == '\r')
                {
                    lineEnd -= 1;
                }

                lines.Add(Text[lineStart..lineEnd]);
            }

            LicenseParagraph GetParagraph()
            {
                DebugAssertions.Assert(lines.Count > 0);
                DebugAssertions.Assert(currentParagraphIndentation != null);
                var paragraph = new LicenseParagraph(string.Join(' ', lines), currentParagraphIndentation!.Value);
                DebugAssertions.Assert(paragraph.Text.TrimStart() == paragraph.Text);
                DebugAssertions.Assert(paragraph.Text.Length > 0);
                lines.Clear();
                return paragraph;
            }

            while (currentPosition < Text.Length)
            {
                char character = Text[currentPosition];
                switch (state)
                {
                    case ParserState.BeforeParagraph:
                        DebugAssertions.Assert(lineStart == currentPosition);
                        switch (character)
                        {
                            case ' ':
                                lineStart = currentPosition + 1;
                                currentLineIndent += 1;
                                break;
                            case '\t':
                                lineStart = currentPosition + 1;
                                currentLineIndent += 8;
                                break;
                            case '\r':
                            case '\n':
                            case '\f':
                                if (lines.Count > 0)
                                {
                                    result.Add(GetParagraph());
                                }

                                if (character == '\r'
                                    && currentPosition < Text.Length - 1
                                    && Text[currentPosition + 1] == '\n')
                                {
                                    currentPosition += 1;
                                }

                                lastLineIndent = 0;
                                currentLineIndent = 0;
                                currentParagraphIndentation = null;
                                lineStart = currentPosition + 1;
                                break;
                            case '[':
                                // This is a bit of a hack for the LGPL 2.1, which does something like this:
                                //
                                //   [this is a
                                //    single paragraph]
                                //
                                // ...near the top.
                                currentLineIndent += 1;
                                goto default;
                            default:
                                if (lines.Count > 0 && currentLineIndent > lastLineIndent)
                                {
                                    result.Add(GetParagraph());
                                    currentParagraphIndentation = null;
                                }

                                // The following is a wild heuristic for guessing the indentation level.
                                // It happens to work for common variants of the BSD and LGPL licenses.
                                currentParagraphIndentation ??= currentLineIndent > 10
                                    ? LicenseParagraph.CenteredIndent
                                    : currentLineIndent / 3;
                                state = ParserState.InParagraph;
                                break;
                        }

                        break;
                    case ParserState.InParagraph:
                        switch (character)
                        {
                            case '\n':
                                AddLine();
                                lastLineIndent = currentLineIndent;
                                currentLineIndent = 0;
                                lineStart = currentPosition + 1;
                                state = ParserState.BeforeParagraph;
                                break;
                            case '\f':
                                AddLine();
                                result.Add(GetParagraph());
                                lastLineIndent = 0;
                                currentLineIndent = 0;
                                currentParagraphIndentation = null;
                                lineStart = currentPosition + 1;
                                state = ParserState.BeforeParagraph;
                                break;
                        }

                        break;
                }

                currentPosition += 1;
            }

            switch (state)
            {
                case ParserState.BeforeParagraph:
                    if (lines.Count > 0)
                    {
                        result.Add(GetParagraph());
                    }

                    break;
                case ParserState.InParagraph:
                    AddLine();
                    result.Add(GetParagraph());
                    break;
            }

            return result;
        }
    }
}

public delegate IAsyncEnumerable<LicenseEntry> LicenseEntryCollector();

public static class LicenseRegistry
{
    private static readonly object Sync = new();
    private static readonly List<LicenseEntryCollector> Collectors = [];

    public static void AddLicense(LicenseEntryCollector collector)
    {
        ArgumentNullException.ThrowIfNull(collector);
        lock (Sync) Collectors.Add(collector);
    }

    public static void AddLicense(Func<IEnumerable<LicenseEntry>> collector)
    {
        ArgumentNullException.ThrowIfNull(collector);
        AddLicense(() => ToAsyncEnumerable(collector()));
    }

    public static async IAsyncEnumerable<LicenseEntry> Licenses(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        LicenseEntryCollector[] snapshot;
        lock (Sync) snapshot = Collectors.ToArray();
        foreach (var collector in snapshot)
        {
            await foreach (var entry in collector().WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                yield return entry;
            }
        }
    }

    public static void Reset()
    {
        lock (Sync) Collectors.Clear();
    }

    private static async IAsyncEnumerable<LicenseEntry> ToAsyncEnumerable(IEnumerable<LicenseEntry> entries)
    {
        foreach (var entry in entries)
        {
            yield return entry;
        }
        await Task.CompletedTask;
    }
}
