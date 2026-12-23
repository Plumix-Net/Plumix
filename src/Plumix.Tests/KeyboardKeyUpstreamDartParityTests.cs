using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/services/keyboard_key_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class KeyboardKeyUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "PhysicalKeyboardKey Various classes of keys can be looked up by code.")]
    public void VariousClassesOfKeysCanBeLookedUpByCode()
    {
        // Check a letter key
        Assert.Equal(PhysicalKeyboardKey.KeyA, PhysicalKeyboardKey.FindKeyByCode(0x00070004));
        // Check a control key
        Assert.Equal(PhysicalKeyboardKey.Escape, PhysicalKeyboardKey.FindKeyByCode(0x00070029));
        // Check a modifier key
        Assert.Equal(PhysicalKeyboardKey.ShiftLeft, PhysicalKeyboardKey.FindKeyByCode(0x000700e1));
    }

    [Fact(DisplayName = "PhysicalKeyboardKey Values are equal")]
    public void ValuesAreEqual()
    {
        Assert.True(Equals(PhysicalKeyboardKey.KeyA, new PhysicalKeyboardKey(PhysicalKeyboardKey.KeyA.UsbHidUsage)));
        // ignore: prefer_const_constructors, intentionally test if a const key is equal to a non-const key
        Assert.True(Equals(new PhysicalKeyboardKey(0x12345), new PhysicalKeyboardKey(0x12345)));
    }

    [Fact(DisplayName = "LogicalKeyboardKey Various classes of keys can be looked up by code")]
    public void LogicalKeyboardKeyVariousClassesOfKeysCanBeLookedUpByCode()
    {
        // Check a letter key
        Assert.Equal(LogicalKeyboardKey.KeyA, LogicalKeyboardKey.FindKeyByKeyId(LogicalKeyboardKey.KeyA.KeyId));
        // Check a control key
        Assert.Equal(LogicalKeyboardKey.Escape, LogicalKeyboardKey.FindKeyByKeyId(LogicalKeyboardKey.Escape.KeyId));
        // Check a modifier key
        Assert.Equal(
            LogicalKeyboardKey.ShiftLeft,
            LogicalKeyboardKey.FindKeyByKeyId(LogicalKeyboardKey.ShiftLeft.KeyId));
    }

    [Fact(DisplayName = "LogicalKeyboardKey Control characters are recognized as such")]
    public void ControlCharactersAreRecognizedAsSuch()
    {
        // Check some common control characters
        Assert.True(LogicalKeyboardKey.IsControlCharacter("\u0008"));
        // BACKSPACE
        Assert.True(LogicalKeyboardKey.IsControlCharacter("\t"));
        // TAB
        Assert.True(LogicalKeyboardKey.IsControlCharacter("\n"));
        // LINE FEED
        Assert.True(LogicalKeyboardKey.IsControlCharacter("\r"));
        // RETURN
        Assert.True(LogicalKeyboardKey.IsControlCharacter("\u001b"));
        // ESC
        Assert.True(LogicalKeyboardKey.IsControlCharacter("\u007f"));
        // DELETE
        // Check non-control characters
        Assert.False(LogicalKeyboardKey.IsControlCharacter("A"));
        Assert.False(LogicalKeyboardKey.IsControlCharacter(" "));
        Assert.False(LogicalKeyboardKey.IsControlCharacter("~"));
        Assert.False(LogicalKeyboardKey.IsControlCharacter(" "));
    }

    [Fact(DisplayName = "LogicalKeyboardKey Control characters are not using incorrect values")]
    public void ControlCharactersAreNotUsingIncorrectValues()
    {
        // Check some common control characters to make sure they're using
        // their char code values, and not something else.
        Assert.Equal(LogicalKeyboardKey.UnprintablePlane + 0x08, LogicalKeyboardKey.Backspace.KeyId);
        Assert.Equal(LogicalKeyboardKey.UnprintablePlane + 0x09, LogicalKeyboardKey.Tab.KeyId);
        Assert.Equal(LogicalKeyboardKey.UnprintablePlane + 0x0d, LogicalKeyboardKey.Enter.KeyId);
        Assert.Equal(LogicalKeyboardKey.UnprintablePlane + 0x1b, LogicalKeyboardKey.Escape.KeyId);
        Assert.Equal(LogicalKeyboardKey.UnprintablePlane + 0x7f, LogicalKeyboardKey.Delete.KeyId);
    }

    [Fact(DisplayName = "LogicalKeyboardKey Basic synonyms can be looked up.")]
    public void BasicSynonymsCanBeLookedUp()
    {
        Assert.Equal(LogicalKeyboardKey.Shift, LogicalKeyboardKey.ShiftLeft.Synonyms.First());
        Assert.Equal(LogicalKeyboardKey.Control, LogicalKeyboardKey.ControlLeft.Synonyms.First());
        Assert.Equal(LogicalKeyboardKey.Alt, LogicalKeyboardKey.AltLeft.Synonyms.First());
        Assert.Equal(LogicalKeyboardKey.Meta, LogicalKeyboardKey.MetaLeft.Synonyms.First());
        Assert.Equal(LogicalKeyboardKey.Shift, LogicalKeyboardKey.ShiftRight.Synonyms.First());
        Assert.Equal(LogicalKeyboardKey.Control, LogicalKeyboardKey.ControlRight.Synonyms.First());
        Assert.Equal(LogicalKeyboardKey.Alt, LogicalKeyboardKey.AltRight.Synonyms.First());
        Assert.Equal(LogicalKeyboardKey.Meta, LogicalKeyboardKey.MetaRight.Synonyms.First());
    }

    [Fact(DisplayName = "LogicalKeyboardKey Synonyms get collapsed properly.")]
    public void SynonymsGetCollapsedProperly()
    {
        Assert.Empty(LogicalKeyboardKey.CollapseSynonyms((HashSet<LogicalKeyboardKey>)[]));
        Assert.Equal(
            (HashSet<LogicalKeyboardKey>)[LogicalKeyboardKey.Shift, LogicalKeyboardKey.Control,
                LogicalKeyboardKey.Alt, LogicalKeyboardKey.Meta],
            LogicalKeyboardKey.CollapseSynonyms((HashSet<LogicalKeyboardKey>)[
                    LogicalKeyboardKey.ShiftLeft,
                    LogicalKeyboardKey.ControlLeft,
                    LogicalKeyboardKey.AltLeft,
                    LogicalKeyboardKey.MetaLeft,
                ]));
        Assert.Equal(
            (HashSet<LogicalKeyboardKey>)[LogicalKeyboardKey.Shift, LogicalKeyboardKey.Control,
                LogicalKeyboardKey.Alt, LogicalKeyboardKey.Meta],
            LogicalKeyboardKey.CollapseSynonyms((HashSet<LogicalKeyboardKey>)[
                    LogicalKeyboardKey.ShiftRight,
                    LogicalKeyboardKey.ControlRight,
                    LogicalKeyboardKey.AltRight,
                    LogicalKeyboardKey.MetaRight,
                ]));
        Assert.Equal(
            (HashSet<LogicalKeyboardKey>)[LogicalKeyboardKey.Shift, LogicalKeyboardKey.Control,
                LogicalKeyboardKey.Alt, LogicalKeyboardKey.Meta],
            LogicalKeyboardKey.CollapseSynonyms((HashSet<LogicalKeyboardKey>)[
                    LogicalKeyboardKey.ShiftLeft,
                    LogicalKeyboardKey.ControlLeft,
                    LogicalKeyboardKey.AltLeft,
                    LogicalKeyboardKey.MetaLeft,
                    LogicalKeyboardKey.ShiftRight,
                    LogicalKeyboardKey.ControlRight,
                    LogicalKeyboardKey.AltRight,
                    LogicalKeyboardKey.MetaRight,
                ]));
    }

    [Fact(DisplayName = "LogicalKeyboardKey Values are equal")]
    public void LogicalKeyboardKeyValuesAreEqual()
    {
        Assert.True(Equals(LogicalKeyboardKey.KeyA, new LogicalKeyboardKey(LogicalKeyboardKey.KeyA.KeyId)));
        // ignore: prefer_const_constructors, intentionally test if a const key is equal to a non-const key
        Assert.True(Equals(new PhysicalKeyboardKey(0x12345), new PhysicalKeyboardKey(0x12345)));
    }

    [Fact(DisplayName = "LogicalKeyboardKey keyLabel")]
    public void KeyLabel()
    {
        Assert.Equal("A", LogicalKeyboardKey.KeyA.KeyLabel);
        Assert.Equal("\\", LogicalKeyboardKey.Backslash.KeyLabel);
        Assert.Equal("Ù", new LogicalKeyboardKey(0xD9).KeyLabel);
        Assert.Equal("Ù", new LogicalKeyboardKey(0xF9).KeyLabel);
        Assert.Equal("Shift Left", LogicalKeyboardKey.ShiftLeft.KeyLabel);
        Assert.Equal("Numpad Decimal", LogicalKeyboardKey.NumpadDecimal.KeyLabel);
        Assert.Equal("Numpad 1", LogicalKeyboardKey.Numpad1.KeyLabel);
        Assert.Equal("Delete", LogicalKeyboardKey.Delete.KeyLabel);
        Assert.Equal("F12", LogicalKeyboardKey.F12.KeyLabel);
        Assert.Equal("Media Play", LogicalKeyboardKey.MediaPlay.KeyLabel);
        Assert.Equal("", new LogicalKeyboardKey(0x100012345).KeyLabel);
    }
}
