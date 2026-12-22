using System.Text;
using Plumix.Foundation;
using Plumix.UI;

namespace Plumix.Rendering;

// Dart parity source: flutter/packages/flutter/lib/src/semantics/semantics.dart (SemanticsLabelBuilder)

/// <summary>
/// Builder for creating semantics labels by concatenating several parts, with a separator between them and
/// Unicode bidirectional marks around parts whose reading direction differs from the overall one.
/// </summary>
public sealed class SemanticsLabelBuilder
{
    private readonly List<(string Text, TextDirection? Direction)> _parts = [];

    public SemanticsLabelBuilder(string separator = " ", TextDirection? textDirection = null)
    {
        ArgumentNullException.ThrowIfNull(separator);
        Separator = separator;
        TextDirection = textDirection;
    }

    /// <summary>The separator used between parts.</summary>
    public string Separator { get; }

    /// <summary>The overall text direction for the concatenated label.</summary>
    public TextDirection? TextDirection { get; }

    /// <summary>Adds a label part. Empty labels are ignored.</summary>
    public void AddPart(string label, TextDirection? textDirection = null)
    {
        ArgumentNullException.ThrowIfNull(label);
        if (label.Length > 0)
        {
            _parts.Add((label, textDirection));
        }
    }

    /// <summary>Whether no parts have been added.</summary>
    public bool IsEmpty => _parts.Count == 0;

    /// <summary>The number of parts added.</summary>
    public int Length => _parts.Count;

    /// <summary>Builds the concatenated label. It can be called several times.</summary>
    public string Build()
    {
        if (_parts.Count == 0)
        {
            return string.Empty;
        }

        if (_parts.Count == 1)
        {
            return _parts[0].Text;
        }

        // Concatenate multiple parts with proper text direction handling
        var buffer = new StringBuilder(_parts[0].Text);
        foreach ((string partText, TextDirection? partTextDirection) in _parts.Skip(1))
        {
            TextDirection? partDirection = partTextDirection ?? TextDirection;
            buffer.Append(Separator);
            if (TextDirection is not null && partDirection is not null && TextDirection != partDirection)
            {
                buffer.Append(partDirection == UI.TextDirection.Rtl
                    ? UnicodeMarks.RightToLeftEmbedding
                    : UnicodeMarks.LeftToRightEmbedding);
                buffer.Append(partText);
                buffer.Append(UnicodeMarks.PopDirectionalFormatting);
            }
            else
            {
                buffer.Append(partText);
            }
        }

        return buffer.ToString();
    }

    /// <summary>Removes all parts so the builder can be reused.</summary>
    public void Clear() => _parts.Clear();
}
