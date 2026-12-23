using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/text_field_test.dart (cupertino_ui 1.1.7), its tap, drag and long press tests.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTextFieldGesturesDartParityTests : CupertinoTextFieldDartTestBase
{
    private const string TestValueA = "Now is the time for\nall good people\nto come to the aid\nof their country.";
    private const string TestValueB = "Today is the time for\nall good people\nto come to the aid\nof their country.";

    [Fact(DisplayName = "Tapping on a collapsed selection toggles the toolbar")]
    public void TappingACollapsedSelectionTogglesTheToolbar()
    {
        SetPlatform(TargetPlatform.IOS);
        const string line = "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neig";
        TextEditingController controller = PumpField(line + "se " + line + "es", maxLines: 2);
        double lineHeight = FindRenderEditable().PreferredLineHeight;
        Offset begin = TextOffsetToPosition(0);
        Offset end = TextOffsetToPosition(35) + new Offset(200.0, 0.0); // Index of 'Bonaventure|' + Offset(200.0, 0.0).
        Offset v = TextOffsetToPosition(29); // Index of 'Bonav|enture'.
        void ExpectAt(int offset, TextAffinity affinity = TextAffinity.Upstream) =>
            Assert.Equal(TextSelection.Collapsed(offset, affinity), controller.Selection);

        // This tap just puts the cursor somewhere different than where the double tap will occur.
        Tester.TapAt(TextOffsetToPosition(3));
        Tester.Pump(Ms(500));
        Tester.TapAt(v);
        Tester.Pump(Ms(500));
        // First tap moved the cursor. Here, tap the cursor to show the toolbar.
        ExpectSelection(controller, 35);
        ExpectNoToolbar();
        Tester.TapAt(v);
        Tester.PumpAndSettle(Ms(500));
        ExpectSelection(controller, 35);
        ExpectToolbarForCollapsedSelection();

        // Tap the 'v' position again to hide the toolbar.
        Tester.TapAt(v);
        Tester.PumpAndSettle();
        ExpectSelection(controller, 35);
        ExpectNoToolbar();

        // Long press at the end of the first line to move the cursor to the end of the first line, where the word
        // wrap is. Since there is a word wrap here and the direction of the text is LTR, the TextAffinity will be
        // upstream and against the natural direction.
        Tester.LongPressAt(end);
        Tester.PumpAndSettle(Ms(500));
        ExpectAt(46);
        ExpectToolbarForCollapsedSelection();

        // Tap at the same position to toggle the toolbar.
        Tester.TapAt(end);
        Tester.PumpAndSettle();
        ExpectAt(46);
        ExpectNoToolbar();

        // Tap at the beginning of the second line to move the cursor to the front of the first word on the second
        // line, where the word wrap is. The affinity is downstream, the natural direction.
        Tester.TapAt(begin + new Offset(0.0, lineHeight));
        Tester.PumpAndSettle();
        ExpectAt(46, TextAffinity.Downstream);
        ExpectNoToolbar();
    }

    [Fact(DisplayName = "Tapping on a non-collapsed selection toggles the toolbar and retains the selection")]
    public void TappingASelectionTogglesTheToolbarAndRetainsIt()
    {
        SetPlatform(TargetPlatform.IOS);
        TextEditingController controller = PumpField();
        Offset v = TextOffsetToPosition(29);
        Offset end = TextOffsetToPosition(35) + new Offset(7.0, 0.0);
        Tester.TapAt(TextOffsetToPosition(3));
        Tester.Pump(Ms(500));
        Tester.TapAt(v);
        Tester.Pump(Ms(50));
        ExpectSelection(controller, 35);
        Tester.TapAt(v);
        Tester.PumpAndSettle(Ms(500));
        for (int i = 0; i < 3; i++)
        {
            ExpectSelection(controller, 24, 35);
            if (i == 1)
            {
                ExpectNoToolbar();
            }
            else
            {
                ExpectToolbarForPartialSelection();
            }

            if (i < 2)
            {
                // Tap the selected word to toggle the toolbar and retain the selection.
                Tester.TapAt(v);
                Tester.PumpAndSettle();
            }
        }

        // Tap past the selected word to move the cursor and hide the toolbar.
        Tester.TapAt(end);
        Tester.PumpAndSettle();
        ExpectSelection(controller, 35);
        ExpectNoToolbar();
    }

    [Theory(DisplayName = "double tap selects word for non-Apple platforms (after a long press and a tap)")]
    [MemberData(nameof(NonApplePlatforms))]
    public void DoubleTapSelectsWordAfterALongPress(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField();
        // Long press to put the cursor after the "w".
        Tester.LongPressAt(TextOffsetToPosition(3));
        Tester.PumpAndSettle();
        ExpectSelection(controller, 0, 7);
        // Tap to collapse the selection.
        Tester.TapAt(TextOffsetToPosition(controller.Text.Length));
        Tester.Pump();
        Assert.Equal(TextSelection.Collapsed(35, TextAffinity.Upstream), controller.Selection);
        // Double tap to select the second word.
        Tester.TapAt(TextOffsetToPosition(10));
        Tester.Pump(Ms(50));
        Tester.TapAt(TextOffsetToPosition(10));
        Tester.PumpAndSettle();
        ExpectSelection(controller, 8, 12);
        ExpectToolbarForPartialSelection();
        // Tap the first word: the selection collapses there.
        Tester.TapAt(TextOffsetToPosition(3));
        Tester.PumpAndSettle();
        Assert.Equal(TextSelection.Collapsed(3), controller.Selection);
    }

    [Theory(DisplayName = "Can double click + drag with a mouse to select word by word / Can double tap + drag to "
        + "select word by word")]
    [InlineData(PointerDeviceKind.Mouse)]
    [InlineData(PointerDeviceKind.Touch)]
    public void DoubleTapDragSelectsWordByWord(PointerDeviceKind kind)
    {
        TextEditingController controller = PumpFieldAndEnterText("abc def ghi");
        Offset e = TextOffsetToPosition(5);
        TestGesture gesture = NewGesture(kind);
        // Tap on text field to gain focus, and set selection to '|e'.
        Click(gesture, e);
        Tester.Pump();
        ExpectSelection(controller, 5);
        // Here we tap on '|e' again, to register a double tap. This will select the word at the tapped position.
        gesture.Down(e);
        Tester.PumpAndSettle();
        ExpectSelection(controller, 4, 7);
        // Drag, right after the double tap, to select word by word. Moving to the position of 'h', will extend the
        // selection to 'ghi'.
        gesture.MoveTo(TextOffsetToPosition(9));
        Tester.PumpAndSettle();
        // Toolbar should be hidden during a drag.
        ExpectNoToolbar();
        ExpectSelection(controller, 4, 11);
        if (kind == PointerDeviceKind.Touch)
        {
            // Toolbar should re-appear after a drag.
            gesture.Up();
            Tester.Pump();
            ExpectToolbarForPartialSelection();
            Tester.Pump(Ms(150));
        }
    }

    [Theory(DisplayName = "double tap selects word and first tap of double tap moves cursor / tap after a double tap "
        + "select is not affected / long tap after a double tap select is not affected")]
    [InlineData(TargetPlatform.IOS, false)]
    [InlineData(TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.MacOS, false)]
    [InlineData(TargetPlatform.MacOS, true)]
    public void DoubleTapThenTap(TargetPlatform platform, bool longPress)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField();
        Offset e = TextOffsetToPosition(6); // Index of 'Atwate|r'
        Offset p = TextOffsetToPosition(9); // Index of 'P|eel'
        // This tap just puts the cursor somewhere different than where the double tap will occur.
        Tester.TapAt(e);
        Tester.Pump(Ms(500));
        Tester.TapAt(p);
        Tester.Pump(Ms(50));
        // First tap moved the cursor.
        ExpectSelection(controller, IsIOS ? 12 : 9);
        Tester.TapAt(p);
        Tester.PumpAndSettle();
        // Second tap selects the word around the cursor.
        ExpectSelection(controller, 8, 12);
        ExpectToolbarForPartialSelection();
        Tester.Pump(Ms(500));

        if (longPress)
        {
            Tester.LongPressAt(e);
            Tester.PumpAndSettle();
            Assert.Equal(TextSelection.Collapsed(6), controller.Selection);
            ExpectToolbarForCollapsedSelection();
        }
        else
        {
            Tester.TapAt(e);
            Tester.Pump();
            // Plain collapsed selection at the edge of first word. In iOS 12, the first tap after a double tap ends
            // up putting the cursor at where you tapped instead of the edge like every other single tap.
            ExpectSelection(controller, IsIOS ? 7 : 6);
            ExpectNoToolbar();
        }
    }

    [Theory(DisplayName = "double tap hold selects word")]
    [MemberData(nameof(AllPlatforms))]
    public void DoubleTapHoldSelectsWord(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField();
        Offset position = FieldStart + new Offset(150.0, 5.0);
        Tester.TapAt(position);
        Tester.Pump(Ms(50));
        TestGesture gesture = StartGesture(position);
        // Hold the press.
        Tester.PumpAndSettle();
        ExpectSelection(controller, 8, 12);
        ExpectToolbarForPartialSelection();
        gesture.Up();
        Tester.Pump();
        // Still selected.
        ExpectSelection(controller, 8, 12);
        ExpectToolbarForPartialSelection();
    }

    [Fact(DisplayName = "double tapping a space selects the previous word on iOS")]
    public void DoubleTappingASpaceSelectsThePreviousWordOnIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        TextEditingController controller = PumpField(" blah blah  \n  blah", maxLines: 2);
        ExpectSelection(controller, -1);
        // Double tapping a space: after 'blah', at the start, after the second 'blah' at the start of a line.
        foreach ((int index, int start, int end) in (ReadOnlySpan<(int, int, int)>)[(5, 1, 5), (0, 0, 1), (14, 6, 14)])
        {
            // Put the cursor at the end of the field.
            Tester.TapAt(TextOffsetToPosition(19));
            ExpectSelection(controller, 19);
            Tester.Pump(Ms(500));
            Tester.TapAt(TextOffsetToPosition(index));
            Tester.Pump(Ms(50));
            Tester.TapAt(TextOffsetToPosition(index));
            Tester.PumpAndSettle();
            ExpectSelection(controller, start, end);
        }
    }

    [Theory(DisplayName = "double tapping a space selects the space on Mac / double clicking a space selects the "
        + "space on Mac")]
    [InlineData(PointerDeviceKind.Touch)]
    [InlineData(PointerDeviceKind.Mouse)]
    public void DoubleTappingASpaceSelectsTheSpaceOnMac(PointerDeviceKind kind)
    {
        SetPlatform(TargetPlatform.MacOS);
        TextEditingController controller = PumpField(" blah blah");
        ExpectSelection(controller, -1);
        TestGesture gesture = NewGesture(kind);
        foreach (int index in (ReadOnlySpan<int>)[5, 0])
        {
            // Past the toolbar the double tap opens.
            Click(gesture, TextOffsetToPosition(10) + new Offset(200.0, 0.0));
            ExpectSelection(controller, 10);
            Tester.Pump(Ms(500));
            Click(gesture, TextOffsetToPosition(index));
            Tester.Pump(Ms(50));
            Click(gesture, TextOffsetToPosition(index));
            Tester.PumpAndSettle(DoubleTapTimeout);
            ExpectSelection(controller, index, index + 1);
        }
    }

    [Fact(DisplayName = "An obscured TextField has correct default context menu")]
    public void ObscuredContextMenu()
    {
        TextEditingController controller = NewController(Atwater);
        Tester.PumpWidget(new CupertinoApp(home: new Center(
            child: new CupertinoTextField(controller: controller, obscureText: true))));
        void DoubleTapHold(Offset at)
        {
            Tester.TapAt(at);
            Tester.Pump(Ms(50));
            Tester.LongPressAt(at);
            Tester.PumpAndSettle();
        }

        // Should only have paste option when whole obscure text is selected.
        DoubleTapHold(Tester.GetCenter(Field) + new Offset(150.0, 5.0));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Cut"));
        Finds.Nothing(Find.Text("Select All"));

        // Tap to cancel selection: then the options are paste and select all.
        DoubleTapHold(Tester.GetTopRight(Field) + new Offset(-10.0, 5.0));
        Finds.OneWidget(Find.Text("Paste"));
        Finds.OneWidget(Find.Text("Select All"));
        Finds.Nothing(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Cut"));
    }

    [Theory(DisplayName = "long press tap cannot initiate a double tap")]
    [MemberData(nameof(ApplePlatforms))]
    public void LongPressCannotInitiateADoubleTap(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField(autofocus: true);
        Offset e = TextOffsetToPosition(6);
        Tester.LongPressAt(e);
        Tester.PumpAndSettle(Ms(50));
        ExpectToolbarForCollapsedSelection();
        ExpectSelection(controller, 6);
        // Tap slightly behind the previous tap to avoid tapping the context menu on desktop.
        Tester.TapAt(IsIOS ? e : e + new Offset(-1.0, 0.0));
        Tester.Pump();
        // The cursor does not move and the toolbar is toggled.
        ExpectSelection(controller, 6);
        ExpectNoToolbar();
    }

    [Theory(DisplayName = "long press drag selects word by word / moves the cursor under the drag and shows toolbar on "
        + "lift")]
    [MemberData(nameof(AllPlatforms))]
    public void LongPressDrag(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField(autofocus: IsApple);
        TestGesture gesture = StartGesture(FieldStart + new Offset(50.0, 5.0));
        Tester.Pump(Ms(500));
        void Expect(int apple, int other)
        {
            Assert.Equal(
                IsApple ? TextSelection.Collapsed(apple, TextAffinity.Upstream) : new TextSelection(0, other),
                controller.Selection);
        }

        // Long press on iOS shows collapsed selection cursor, elsewhere the word is selected.
        Expect(apple: 3, other: 7);
        // Toolbar only shows up on long press up.
        ExpectNoToolbar();
        gesture.MoveBy(new Offset(IsApple ? 50 : 100, 0));
        Tester.Pump();
        Expect(apple: 6, other: 12);
        ExpectNoToolbar();
        gesture.MoveBy(new Offset(IsApple ? 50 : 200, 0));
        Tester.Pump();
        Expect(apple: 9, other: 23);
        ExpectNoToolbar();
        gesture.Up();
        Tester.PumpAndSettle();
        // The selection isn't affected by the gesture lift. The toolbar now shows up.
        Expect(apple: 9, other: 23);
        if (IsApple)
        {
            ExpectToolbarForCollapsedSelection();
        }
        else
        {
            ExpectToolbarForPartialSelection();
        }
    }

    [Theory(DisplayName = "long press drag can edge scroll on non-Apple platforms / on Apple platforms")]
    [MemberData(nameof(AllPlatforms))]
    public void LongPressDragCanEdgeScroll(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField(
            "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges",
            autofocus: IsApple);
        double EndpointX(int offset) => Assert.Single(
            FindRenderEditable().GetEndpointsForSelection(TextSelection.Collapsed(offset))).Point.Dx;
        void Expect(int extent, TextAffinity affinity = TextAffinity.Upstream) => Assert.Equal(
            IsApple ? TextSelection.Collapsed(extent, affinity) : new TextSelection(0, extent),
            controller.Selection);

        // Just testing the test and making sure that the last character is off the right side of the screen.
        Close(1094.73, EndpointX(66), 0.25);

        TestGesture gesture = StartGesture(FieldStart + (IsApple ? new Offset(300, 5) : Offset.Zero));
        Tester.Pump(Ms(500));
        Expect(IsApple ? 18 : 7);
        ExpectNoToolbar();
        // To the edge of the screen basically.
        gesture.MoveBy(IsApple ? new Offset(600, 0) : new Offset(950, 5));
        Tester.Pump();
        Expect(IsApple ? 54 : 59);
        // Keep moving out.
        gesture.MoveBy(new Offset(1, 0));
        Tester.Pump();
        Expect(IsApple ? 61 : 66);
        gesture.MoveBy(new Offset(1, 0));
        Tester.Pump();
        Expect(66); // We're at the edge now.
        ExpectNoToolbar();
        gesture.Up();
        Tester.PumpAndSettle();
        // The selection isn't affected by the gesture lift. The toolbar now shows up.
        Expect(66);
        if (IsApple)
        {
            ExpectToolbarForCollapsedSelection();
        }
        else
        {
            ExpectToolbarForFullSelection();
        }

        // The last character is now on screen near the right edge, the first one is out to the left.
        Close(785.0, EndpointX(66), 1);
        Close(-310.25, EndpointX(0), 1);
    }

    [Theory(DisplayName = "double tap after a long tap is not affected")]
    [MemberData(nameof(ApplePlatforms))]
    public void DoubleTapAfterALongTap(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField(autofocus: true);
        // The second tap is slightly higher to avoid tapping the context menu on desktop.
        Offset p = TextOffsetToPosition(9) + new Offset(0.0, -20.0);
        Tester.LongPressAt(TextOffsetToPosition(3));
        Tester.PumpAndSettle(Ms(50));
        ExpectSelection(controller, 3);
        ExpectToolbarForCollapsedSelection();
        Tester.TapAt(p);
        Tester.Pump(Ms(50));
        // First tap moved the cursor to the precise location or the edge of the word.
        ExpectNoToolbar();
        ExpectSelection(controller, IsIOS ? 12 : 9);
        Tester.TapAt(p);
        Tester.PumpAndSettle();
        // Double tap selection.
        ExpectSelection(controller, 8, 12);
        ExpectToolbarForPartialSelection();
    }

    [Fact(DisplayName = "double tap chains work")]
    public void DoubleTapChains()
    {
        SetPlatform(TargetPlatform.IOS);
        TextEditingController controller = PumpField();
        void Tap(double x) => Tester.TapAt(FieldStart + new Offset(x, 5.0));

        Tap(50.0);
        Tester.Pump(Ms(50));
        Assert.Equal(TextSelection.Collapsed(7, TextAffinity.Upstream), controller.Selection);
        Tap(50.0);
        Tester.PumpAndSettle();
        ExpectSelection(controller, 0, 7);
        ExpectToolbarForPartialSelection();

        // Double tap selecting the same word somewhere else is fine: the first tap hides the toolbar, and retains
        // the selection; the second shows the toolbar again.
        Tap(100.0);
        Tester.Pump(Ms(50));
        ExpectSelection(controller, 0, 7);
        ExpectNoToolbar();
        Tap(100.0);
        Tester.PumpAndSettle(DoubleTapTimeout);
        ExpectSelection(controller, 0, 7);
        ExpectToolbarForPartialSelection();

        // Hide the toolbar and move the cursor to another word, then select it.
        Tap(150.0);
        Tester.Pump(Ms(50));
        Assert.Equal(TextSelection.Collapsed(12, TextAffinity.Upstream), controller.Selection);
        ExpectNoToolbar();
        Tap(150.0);
        Tester.PumpAndSettle();
        ExpectSelection(controller, 8, 12);
        ExpectToolbarForPartialSelection();
    }

    // group('Triple tap/click')

    /// <summary>Three taps at <paramref name="at"/>, with the selection each of them leaves.</summary>
    private void TripleTap(
        TextEditingController controller,
        TestGesture gesture,
        Offset at,
        params (int Base, int Extent)[] expected)
    {
        for (int i = 0; i < expected.Length; i++)
        {
            Click(gesture, at);
            if (i == expected.Length - 1)
            {
                Tester.PumpAndSettle(DoubleTapTimeout);
            }
            else
            {
                Tester.Pump(Ms(i == 0 ? 50 : 0));
            }

            ExpectSelection(controller, expected[i].Base, expected[i].Extent);
        }
    }

    [Theory(DisplayName = "Can triple tap to select a paragraph on mobile platforms / Can triple tap to select all on "
        + "a single-line textfield on mobile platforms")]
    [InlineData(TargetPlatform.Android, true)]
    [InlineData(TargetPlatform.Fuchsia, true)]
    [InlineData(TargetPlatform.IOS, true)]
    [InlineData(TargetPlatform.Android, false)]
    [InlineData(TargetPlatform.Fuchsia, false)]
    [InlineData(TargetPlatform.IOS, false)]
    public void TripleTapOnMobile(TargetPlatform platform, bool multiline)
    {
        SetPlatform(platform);
        TextEditingController controller = multiline
            ? PumpFieldAndEnterText(TestValueB, maxLines: null)
            : PumpField(TestValueB);
        int tap = IsIOS ? 5 : 3;
        TripleTap(
            controller,
            NewGesture(),
            FieldStart + new Offset(50.0, 9.0),
            (tap, tap),
            (0, 5),
            (0, multiline ? 22 : 74));
    }

    [Theory(DisplayName = "Triple click at the beginning of a line should not select the previous paragraph / Triple "
        + "click at the end of text should select the previous paragraph")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void TripleClickAtTheEdges(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpFieldAndEnterText(TestValueB, maxLines: null);
        TestGesture gesture = NewGesture(PointerDeviceKind.Mouse);
        Offset thirdLine = TextOffsetToPosition(38);
        Click(gesture, thirdLine);
        Tester.Pump();
        ExpectSelection(controller, 38);
        // No frame between the second and the third click, as upstream; with one, the mobile platforms keep the word.
        gesture.Down(thirdLine);
        gesture.Up();
        ExpectSelection(controller, 38, 40);
        Click(gesture, thirdLine);
        Tester.PumpAndSettle();
        ExpectSelection(controller, 38, 57);
        Tester.Pump(Ms(500));
        TripleTap(controller, gesture, TextOffsetToPosition(74), (74, 74), (74, 74), (57, 74));
    }

    [Theory(DisplayName = "triple tap chains work on Non-Apple mobile platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void TripleTapChainsOnNonApple(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField();
        foreach ((double x, int tap, int start, int end) in
            (ReadOnlySpan<(double, int, int, int)>)[(50.0, 3, 0, 7), (100.0, 6, 0, 7), (150.0, 9, 8, 12)])
        {
            Offset at = FieldStart + new Offset(x, 9.0);
            Tester.TapAt(at);
            Tester.Pump(Ms(50));
            ExpectSelection(controller, tap);
            ExpectNoToolbar();
            Tester.TapAt(at);
            Tester.Pump();
            ExpectSelection(controller, start, end);
            ExpectToolbarForPartialSelection();
            Tester.TapAt(at);
            Tester.PumpAndSettle();
            ExpectSelection(controller, 0, 35);
            ExpectToolbarForFullSelection();
        }
    }

    [Fact(DisplayName = "triple tap chains work on Apple platforms")]
    public void TripleTapChainsOnApple()
    {
        SetPlatform(TargetPlatform.IOS);
        TextEditingController controller = PumpField(Atwater + "\nThe fox jumped over the fence.", maxLines: null);
        void Chain(Offset at, TextSelection first, bool toolbarAfterThree, params (int, int)[] then)
        {
            Tester.TapAt(FieldStart + at);
            Tester.Pump(Ms(50));
            Assert.Equal(first, controller.Selection);
            ExpectNoToolbar();
            Tester.TapAt(FieldStart + at);
            Tester.Pump();
            ExpectSelection(controller, then[0].Item1, then[0].Item2);
            ExpectToolbarForPartialSelection();
            Tester.TapAt(FieldStart + at);
            Tester.PumpAndSettle(DoubleTapTimeout);
            ExpectSelection(controller, then[1].Item1, then[1].Item2);
            if (toolbarAfterThree)
            {
                ExpectToolbarForPartialSelection();
            }
        }

        Chain(new Offset(50.0, 9.0), TextSelection.Collapsed(7, TextAffinity.Upstream), false, (0, 7), (0, 36));
        // Triple tap selecting the same paragraph somewhere else is fine: the first tap retains the selection.
        Chain(new Offset(100.0, 9.0), new TextSelection(0, 36), true, (0, 7), (0, 36));
        Chain(new Offset(150.0, 25.0), TextSelection.Collapsed(50, TextAffinity.Upstream), true, (44, 50), (36, 66));
    }

    [Theory(DisplayName = "triple click chains work / triple click after a click on desktop platforms")]
    [MemberData(nameof(DesktopPlatforms))]
    public void TripleClickChains(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField(TestValueA, maxLines: null);
        int end = platform == TargetPlatform.Linux ? 19 : 20;
        TestGesture gesture = NewGesture(PointerDeviceKind.Mouse);
        TripleTap(controller, gesture, FieldStart + new Offset(200.0, 9.0), (12, 12), (11, 15), (0, end));
        TripleTap(controller, gesture, FieldStart + new Offset(100.0, 9.0), (6, 6), (4, 6), (0, end));
        TripleTap(controller, gesture, FieldStart + new Offset(150.0, 9.0), (9, 9), (7, 10), (0, end));
        TripleTap(controller, gesture, FieldStart + new Offset(50.0, 9.0), (3, 3));
        TripleTap(controller, gesture, FieldStart + new Offset(150.0, 9.0), (9, 9), (7, 10), (0, end));
    }

    [Theory(DisplayName = "Can triple click to select all on a single-line textfield on desktop platforms")]
    [MemberData(nameof(DesktopPlatforms))]
    public void TripleClickSelectsAllOfASingleLine(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField(TestValueA, dragStartBehavior: DragStartBehavior.Down);
        TripleTap(
            controller,
            NewGesture(PointerDeviceKind.Mouse),
            TextOffsetToPosition(5),
            (5, 5),
            (4, 6),
            (0, 72));
    }

    [Theory(DisplayName = "Can triple click to select a line on Linux / to select a paragraph; + drag to select line "
        + "by line on Linux / paragraph by paragraph")]
    [MemberData(nameof(AllPlatforms))]
    public void TripleClickDrag(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpFieldAndEnterText(TestValueA, maxLines: null);
        Offset position = TextOffsetToPosition(5);
        TestGesture gesture = NewGesture(PointerDeviceKind.Mouse);
        Click(gesture, position);
        Tester.Pump();
        ExpectSelection(controller, 5);
        Click(gesture, position);
        Tester.Pump();
        ExpectSelection(controller, 4, 6);
        // Here we tap on the same position again, to register a triple tap.
        gesture.Down(position);
        Tester.PumpAndSettle();
        // Linux selects by line, without its line break.
        int[] ends = platform == TargetPlatform.Linux ? [19, 35, 54, 72] : [20, 36, 55, 72];
        ExpectSelection(controller, 0, ends[0]);
        // Drag, down after the triple tap, to select line by line, and back.
        foreach ((double dy, int line) in
            (ReadOnlySpan<(double, int)>)[(10.0, 1), (20.0, 2), (40.0, 3), (20.0, 2), (10.0, 1), (0.0, 0)])
        {
            gesture.MoveTo(position + new Offset(0, dy));
            Tester.PumpAndSettle();
            ExpectSelection(controller, 0, ends[line]);
        }
    }

    [Theory(DisplayName = "Going past triple click retains the selection on Apple platforms / Tap count resets when "
        + "going past a triple tap on Android, Fuchsia, and Linux / Double click and triple click alternate "
        + "on Windows")]
    [MemberData(nameof(AllPlatforms))]
    public void GoingPastATripleClick(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField(TestValueA, maxLines: null);
        Offset position = FieldStart + new Offset(200.0, 9.0);
        (int, int) all = (0, platform == TargetPlatform.Linux ? 19 : 20);
        (int, int) word = (11, 15);
        (int, int)[] expected = platform switch
        {
            TargetPlatform.IOS or TargetPlatform.MacOS => [(12, 12), word, all, all, all, all],
            TargetPlatform.Windows => [(12, 12), word, all, word, all, word, all, word, all],
            _ => [(12, 12), word, all, (12, 12), word, all, (12, 12), word, all],
        };
        TestGesture gesture = NewGesture(PointerDeviceKind.Mouse);
        for (int i = 0; i < expected.Length; i++)
        {
            Click(gesture, position);
            if (i % 3 == 2)
            {
                Tester.PumpAndSettle();
            }
            else
            {
                Tester.Pump(Ms(i % 3 == 0 ? 50 : 0));
            }

            ExpectSelection(controller, expected[i].Item1, expected[i].Item2);
        }
    }

    [Fact(DisplayName = "force press selects word")]
    public void ForcePressSelectsWord()
    {
        TextEditingController controller = PumpField();
        Offset position = FieldStart + new Offset(150.0, 5.0);
        TestGesture gesture = Tester.CreateGesture();
        gesture.DownWithCustomEvent(position, new PointerDownEvent(
            pointer: gesture.Pointer,
            position: position,
            pressure: 3.0,
            pressureMin: 0.0,
            pressureMax: 6.0));
        // We expect the force press to select a word at the given location.
        ExpectSelection(controller, 8, 12);
        gesture.Up();
        Tester.PumpAndSettle();
        // Shows toolbar.
        ExpectToolbarForPartialSelection();
    }

    [Theory(DisplayName = "force press on unsupported devices falls back to tap")]
    [MemberData(nameof(ApplePlatforms))]
    public void ForcePressOnUnsupportedDevicesFallsBackToTap(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField();
        Offset position = TextOffsetToPosition(9);
        TestGesture gesture = Tester.CreateGesture();
        // iPhone 6 and below report 0 across the board.
        gesture.DownWithCustomEvent(position, new PointerDownEvent(
            pointer: gesture.Pointer,
            position: position,
            pressure: 0,
            pressureMin: 0,
            pressureMax: 0));
        gesture.Up();
        // Fall back to a single tap which selects the edge of the word on iOS, and a precise position on macOS.
        ExpectSelection(controller, IsIOS ? 12 : 9);
        Tester.Pump();
        // Falling back to a single tap doesn't trigger a toolbar.
        ExpectNoToolbar();
    }

    [Theory(DisplayName = "Selection updates on tap down (Desktop platforms)")]
    [MemberData(nameof(DesktopPlatforms))]
    public void SelectionUpdatesOnTapDownOnDesktop(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpFieldAndEnterText("abc def ghi");
        TestGesture gesture = StartGesture(TextOffsetToPosition(5), PointerDeviceKind.Mouse);
        Tester.PumpAndSettle();
        ExpectSelection(controller, 5);
        gesture.Up();
        Tester.PumpAndSettle(DoubleTapTimeout);
        gesture.Down(TextOffsetToPosition(8));
        Tester.PumpAndSettle();
        // This should do nothing. The selection is set on tap down on desktop platforms.
        ExpectSelection(controller, 8);
        gesture.Up();
        ExpectSelection(controller, 8);
    }

    [Theory(DisplayName = "Selection updates on tap up (Mobile platforms)")]
    [MemberData(nameof(MobilePlatforms))]
    public void SelectionUpdatesOnTapUpOnMobile(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpFieldAndEnterText("abc def ghi");
        Offset e = TextOffsetToPosition(5);
        Offset g = TextOffsetToPosition(8);
        TestGesture mouse = StartGesture(e, PointerDeviceKind.Mouse);
        mouse.Up();
        Tester.PumpAndSettle(DoubleTapTimeout);
        mouse.Down(g);
        Tester.PumpAndSettle();
        ExpectSelection(controller, 5);
        mouse.Up();
        Tester.PumpAndSettle(DoubleTapTimeout);
        ExpectSelection(controller, 8);

        TestGesture touch = StartGesture(e);
        touch.Up();
        Tester.PumpAndSettle(DoubleTapTimeout);
        // On iOS a tap to select, selects the word edge instead of the exact tap position.
        int tapped = IsIOS ? 7 : 5;
        ExpectSelection(controller, tapped);
        // Selection should stay the same since it is set on tap up for mobile platforms.
        touch.Down(g);
        Tester.Pump();
        ExpectSelection(controller, tapped);
        touch.Up();
        Tester.PumpAndSettle();
        ExpectSelection(controller, 8);
    }

    [Fact(DisplayName = "Cursor should not move on a quick touch drag when touch does not begin on previous selection "
        + "(iOS)")]
    public void QuickDragAwayFromTheSelectionDoesNotMoveTheCursorOnIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        TextEditingController controller = PumpFieldAndEnterText("abc def ghi");
        Tester.TapAt(TextOffsetToPosition(0));
        Tester.PumpAndSettle(DoubleTapTimeout);
        ExpectSelection(controller, 0);
        // The position we tap during a drag start is not on the collapsed selection, so the cursor should not move.
        TestGesture gesture = StartGesture(TextOffsetToPosition(7));
        gesture.MoveTo(TextOffsetToPosition(10));
        Tester.PumpAndSettle();
        ExpectSelection(controller, 0);
    }

    [Theory(DisplayName = "Can move cursor when dragging, when tap is on collapsed selection (iOS), - multiline, - "
        + "ListView / Can move cursor when dragging (Android)")]
    [InlineData(TargetPlatform.IOS, "abc def ghi", 5, 7, new[] { 10 })]
    [InlineData(TargetPlatform.IOS, "abc\ndef\nghi", 0, 0, new[] { 10 })]
    [InlineData(TargetPlatform.IOS, "abc\ndef\nghi", 0, 0, new[] { 8, 10 })]
    [InlineData(TargetPlatform.Android, "abc def ghi", 5, 4, new[] { 8 })]
    [InlineData(TargetPlatform.Fuchsia, "abc def ghi", 5, 4, new[] { 8 })]
    public void DraggingMovesTheCursor(TargetPlatform platform, string text, int tap, int dragFrom, int[] dragTo)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpFieldAndEnterText(text, maxLines: text.Contains('\n') ? null : 1);
        TestGesture gesture = NewGesture();
        Click(gesture, TextOffsetToPosition(tap));
        Tester.PumpAndSettle(DoubleTapTimeout);
        ExpectSelection(controller, IsIOS ? dragFrom : tap);
        foreach (int to in dragTo)
        {
            // If the position we tap during a drag start is on the collapsed selection, then we can move the cursor
            // with a drag.
            gesture.Down(TextOffsetToPosition(dragFrom));
            Tester.Pump();
            gesture.MoveTo(TextOffsetToPosition(to));
            Tester.PumpAndSettle();
            ExpectSelection(controller, to);
            gesture.Up();
            Tester.PumpAndSettle();
            dragFrom = to;
        }
    }

    [Fact(DisplayName = "Continuous dragging does not cause flickering")]
    public void ContinuousDraggingDoesNotCauseFlickering()
    {
        TextEditingController controller = PumpField(
            "abc def ghi",
            fontSize: 10.0,
            dragStartBehavior: DragStartBehavior.Down);
        int changes = 0;
        controller.AddListener(() => changes++);
        Offset g = TextOffsetToPosition(8);
        // Drag from 'c' to 'g'.
        TestGesture gesture = StartGesture(TextOffsetToPosition(2), PointerDeviceKind.Mouse);
        Tester.Pump();
        gesture.MoveTo(g);
        Tester.PumpAndSettle();
        Assert.NotEqual(0, changes);
        changes = 0;
        ExpectSelection(controller, 2, 8);
        // Tiny movement shouldn't cause text selection to change.
        gesture.MoveTo(g + new Offset(2.0, 0.0));
        Tester.PumpAndSettle();
        Assert.Equal(0, changes);
        // Now a text selection change will occur after a significant movement.
        gesture.MoveTo(TextOffsetToPosition(9));
        Tester.Pump();
        gesture.Up();
        Tester.PumpAndSettle();
        Assert.Equal(1, changes);
        ExpectSelection(controller, 2, 9);
    }

    [Theory(DisplayName = "can shift + tap to select with a keyboard (Apple platforms) / (non-Apple platforms)")]
    [MemberData(nameof(AllPlatforms))]
    public void ShiftTap(TargetPlatform platform)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField();
        void TapAt(int offset)
        {
            Tester.TapAt(TextOffsetToPosition(offset));
            Tester.PumpAndSettle();
        }

        TapAt(13);
        ExpectSelection(controller, 13);
        Tester.Pump(DoubleTapTimeout);
        Tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        TapAt(20);
        ExpectSelection(controller, 13, 20);
        Tester.Pump(DoubleTapTimeout);
        TapAt(23);
        ExpectSelection(controller, 13, 23);
        Tester.Pump(DoubleTapTimeout);
        TapAt(4);
        ExpectSelection(controller, IsApple ? 23 : 13, 4);
        Tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        ExpectSelection(controller, IsApple ? 23 : 13, 4);
    }

    [Theory(DisplayName = "shift tapping an unfocused field")]
    [MemberData(nameof(AllPlatforms))]
    public void ShiftTappingAnUnfocusedField(TargetPlatform platform)
    {
        SetPlatform(platform);
        FocusNode focusNode = NewFocusNode();
        TextEditingController controller = PumpField(focusNode: focusNode);
        Assert.False(focusNode.HasFocus);
        // Put the cursor at the end of the field.
        Tester.TapAt(TextOffsetToPosition(controller.Text.Length));
        Tester.Pump(DoubleTapTimeout);
        Tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        ExpectSelection(controller, 35);
        // Unfocus the field, but the selection remains.
        focusNode.Unfocus();
        Tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        ExpectSelection(controller, 35);
        // Shift tap in the middle of the field.
        Tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        Tester.TapAt(TextOffsetToPosition(20));
        Tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        // Apple platforms start the selection from 0.
        ExpectSelection(controller, IsApple ? 0 : 35, 20);
        Tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
    }

    [Theory(DisplayName = "can shift + tap + drag to select with a keyboard (Apple platforms) / (non-Apple platforms)")]
    [MemberData(nameof(AllPlatforms))]
    public void ShiftDrag(TargetPlatform platform) => CheckShiftDrag(
        platform,
        origin: 8,
        first: 23,
        next: 24,
        // Going past the base of the selection flips it on Apple platforms: the base becomes the initial extent.
        [(28, false), (23, false), (8, false), (7, true), (4, true), (8, true), (9, false), (24, false)],
        last: 26);

    [Theory(DisplayName = "can shift + tap + drag to select with a keyboard, reversed (Apple platforms) / (non-Apple "
        + "platforms)")]
    [MemberData(nameof(AllPlatforms))]
    public void ShiftDragReversed(TargetPlatform platform) => CheckShiftDrag(
        platform,
        origin: 23,
        first: 8,
        next: 7,
        [(5, false), (8, false), (23, false), (24, true), (27, true), (23, true), (22, false), (16, false)],
        last: 14);

    private void CheckShiftDrag(
        TargetPlatform platform,
        int origin,
        int first,
        int next,
        (int To, bool Inverted)[] moves,
        int last)
    {
        SetPlatform(platform);
        TextEditingController controller = PumpField();
        Tester.TapAt(TextOffsetToPosition(origin));
        Tester.PumpAndSettle();
        ExpectSelection(controller, origin);
        Tester.Pump(DoubleTapTimeout);
        Tester.SendKeyDownEvent(LogicalKeyboardKey.Shift);
        TestGesture gesture = StartGesture(TextOffsetToPosition(first), PointerDeviceKind.Mouse);
        Tester.PumpAndSettle();
        if (IsMobile)
        {
            gesture.Up();
            // Not a double tap + drag.
            Tester.PumpAndSettle(DoubleTapTimeout);
        }

        ExpectSelection(controller, origin, first);
        // Expand the selection a bit.
        if (IsMobile)
        {
            gesture.Down(TextOffsetToPosition(next));
            Tester.PumpAndSettle();
        }

        foreach ((int to, bool inverted) in moves)
        {
            gesture.MoveTo(TextOffsetToPosition(to));
            Tester.PumpAndSettle();
            ExpectSelection(controller, inverted && IsApple ? first : origin, to);
        }

        // Releasing the shift key has no effect; the selection continues as the mouse continues to move.
        Tester.SendKeyUpEvent(LogicalKeyboardKey.Shift);
        ExpectSelection(controller, origin, moves[^1].To);
        gesture.MoveTo(TextOffsetToPosition(last));
        Tester.PumpAndSettle();
        ExpectSelection(controller, origin, last);
        gesture.Up();
        ExpectSelection(controller, origin, last);
    }
}
