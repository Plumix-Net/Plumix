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

// Dart parity source: material_ui/test/selectable_text_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class SelectableTextGesturesDartParityTests : SelectableTextDartTestBase
{
    [Fact(DisplayName = "Can use selection toolbar")]
    public void CanUseSelectionToolbar()
    {
        FrameworkDartTester tester = Tester;
        const string testValue = "abc def ghi";
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new SelectableText(testValue))));
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        TextEditingController controller = editableTextWidget.Controller;

        // Tap the selection handle to bring up the "paste / select all" menu.
        tester.TapAt(TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal)));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero
        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        // Tapping on the part of the handle's GestureDetector where it overlaps
        // with the text itself does not show the menu, so add a small vertical
        // offset to tap below the text.
        tester.TapAt(endpoints[0].Point + new Offset(1.0, 13.0));
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(200)); // skip past the frame where the opacity is zero

        // Select all should select all the text.
        tester.Tap(Find.Text("Select all"));
        tester.Pump();
        Assert.Equal(0, controller.Selection.BaseOffset);
        Assert.Equal(testValue.Length, controller.Selection.ExtentOffset);

        // Copy should reset the selection.
        tester.Tap(Find.Text("Copy"));
        SkipPastScrollingAnimation(tester);
        Assert.True(controller.Selection.IsCollapsed);
    }

    [Fact(DisplayName = "onTap is called upon tap")]
    public void OnTapIsCalledUponTap()
    {
        FrameworkDartTester tester = Tester;
        int tapCount = 0;
        tester.PumpWidget(
            OverlayWith(
                child: new SelectableText(
                    "something",
                    onTap: () =>
                    {
                        tapCount += 1;
                    })));

        Assert.Equal(0, tapCount);
        tester.Tap(Find.ByType<SelectableText>());
        // Wait a bit so they're all single taps and not double taps.
        tester.Pump(TimeSpan.FromMilliseconds(300));
        tester.Tap(Find.ByType<SelectableText>());
        tester.Pump(TimeSpan.FromMilliseconds(300));
        tester.Tap(Find.ByType<SelectableText>());
        tester.Pump(TimeSpan.FromMilliseconds(300));
        Assert.Equal(3, tapCount);
    }

    [Fact(DisplayName = "SelectableText style is merged with default text style")]
    public void SelectableTextStyleIsMergedWithDefaultTextStyle()
    {
        FrameworkDartTester tester = Tester;
        // Regression test for https://github.com/flutter/flutter/issues/23994
        var defaultStyle = new TextStyle(Color: MaterialColors.Blue[500]);
        Widget BuildFrame(TextStyle style)
        {
            return new MaterialApp(
                home: new MaterialWidget(
                    child: new DefaultTextStyle(
                        style: defaultStyle,
                        child: new Center(child: new SelectableText("something", style: style)))));
        }

        // Empty TextStyle is overridden by theme.
        tester.PumpWidget(BuildFrame(new TextStyle()));
        EditableText editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(defaultStyle.Color, editableText.Style.Color);
        Assert.Equal(defaultStyle.Background, editableText.Style.Background);
        Assert.Equal(defaultStyle.Shadows, editableText.Style.Shadows);
        Assert.Equal(defaultStyle.Decoration, editableText.Style.Decoration);
        Assert.Equal(defaultStyle.Locale, editableText.Style.Locale);
        Assert.Equal(defaultStyle.WordSpacing, editableText.Style.WordSpacing);

        // Properties set on TextStyle override theme.
        Color setColor = MaterialColors.Red;
        tester.PumpWidget(BuildFrame(new TextStyle(Color: setColor)));
        editableText = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(setColor, editableText.Style.Color);

        // inherit: false causes nothing to be merged in from theme.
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
            return new MaterialApp(home: new MaterialWidget(child: new SelectableText("something", style: style)));
        }

        tester.PumpWidget(
            BuildFrame(new TextStyle(Inherit: false, FontSize: 12.0, TextBaseline: TextBaseline.Alphabetic)));
        Assert.Null(tester.TakeException());

        // With inherit not set to false, will pickup required fields from theme.
        tester.PumpWidget(BuildFrame(new TextStyle(FontSize: 12.0)));
        Assert.Null(tester.TakeException());

        tester.PumpWidget(BuildFrame(new TextStyle(Inherit: false, FontSize: 12.0)));
        Assert.NotNull(tester.TakeException());
    }

    [Fact(DisplayName = "tap moves cursor to the edge of the word it tapped")]
    public void TapMovesCursorToTheEdgeOfTheWordItTapped()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;
        // We moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 7, affinity: TextAffinity.Upstream), controller.Selection);

        // But don't trigger the toolbar.
        Finds.Nothing(Find.ByType<CupertinoButton>());
    }

    [Theory(DisplayName = "tap moves cursor to the position tapped (Android)")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void TapMovesCursorToThePositionTappedAndroid(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // We moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 4, affinity: TextAffinity.Upstream), controller.Selection);

        // But don't trigger the toolbar.
        Finds.Nothing(Find.ByType<TextButton>());
    }

    [Fact(DisplayName = "two slow taps do not trigger a word selection on iOS")]
    public void TwoSlowTapsDoNotTriggerAWordSelectionOnIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // Plain collapsed selection.
        Assert.Equal(TextSelection.Collapsed(offset: 7, affinity: TextAffinity.Upstream), controller.Selection);

        // No toolbar.
        Finds.Nothing(Find.ByType<CupertinoButton>());
    }

    [Theory(DisplayName = "two slow taps do not trigger a word selection")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void TwoSlowTapsDoNotTriggerAWordSelection(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // Plain collapsed selection.
        Assert.Equal(TextSelection.Collapsed(offset: 4, affinity: TextAffinity.Upstream), controller.Selection);

        // No toolbar.
        Finds.Nothing(Find.ByType<CupertinoButton>());
    }

    [Theory(DisplayName = "double tap selects word and first tap of double tap moves cursor")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoubleTapSelectsWordAndFirstTapOfDoubleTapMovesCursor(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
        // TODO(bleroux): try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectCupertinoSelectionToolbar()
        {
            // This function is valid only for tests running on Apple platforms.
            Assert.True(
                PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS);

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Look Up"));
                Finds.OneWidget(Find.Text("Search Web"));
                Finds.OneWidget(Find.Text("Share..."));
            }
            else
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
                Finds.OneWidget(Find.Text("Copy"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        // This tap just puts the cursor somewhere different than where the double
        // tap will occur to test that the double tap moves the existing cursor first.
        tester.TapAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // First tap moved the cursor.
        // On iOS, this moves the cursor to the closest word edge.
        // On macOS, this moves the cursor to the tapped position.
        Assert.Equal(
            TextSelection.Collapsed(
                offset: PlatformDefaults.TargetPlatform == TargetPlatform.IOS ? 12 : 11,
                affinity: TextAffinity.Upstream),
            controller.Selection);
        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump();

        // Second tap selects the word around the cursor.
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);

        ExpectCupertinoSelectionToolbar();
    }

    [Fact(DisplayName = "double tap selects word and first tap of double tap moves cursor and shows toolbar (Android)")]
    public void DoubleTapSelectsWordAndFirstTapOfDoubleTapMovesCursorAndShowsToolbarAndroid()
    {
        FrameworkDartTester tester = Tester;
        // Check that the Material text selection toolbar is the expected one.
        // TODO(bleroux): Try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectMaterialSelectionToolbar()
        {
            if (PlatformDefaults.TargetPlatform == TargetPlatform.Android)
            {
                Finds.NWidgets(Find.ByType<TextButton>(), 3);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Share"));
                Finds.OneWidget(Find.Text("Select all"));
            }
            else
            {
                Finds.NWidgets(Find.ByType<TextButton>(), 2);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Select all"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        // This tap just puts the cursor somewhere different than where the double
        // tap will occur to test that the double tap moves the existing cursor first.
        tester.TapAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // First tap moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 11, affinity: TextAffinity.Upstream), controller.Selection);
        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump();

        // Second tap selects the word around the cursor.
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);

        ExpectMaterialSelectionToolbar();
    }

    [Fact(DisplayName = "double tap on top of cursor also selects word (Android)")]
    public void DoubleTapOnTopOfCursorAlsoSelectsWordAndroid()
    {
        FrameworkDartTester tester = Tester;
        // Check that the Material text selection toolbar is the expected one.
        // TODO(bleroux): Try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectMaterialSelectionToolbar()
        {
            if (PlatformDefaults.TargetPlatform == TargetPlatform.Android)
            {
                Finds.NWidgets(Find.ByType<TextButton>(), 3);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Share"));
                Finds.OneWidget(Find.Text("Select all"));
            }
            else
            {
                Finds.NWidgets(Find.ByType<TextButton>(), 2);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Select all"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        // Tap to put the cursor after the "w".
        const int index = 3;
        tester.TapAt(TextOffsetToPosition(tester, index));
        tester.Pump(TimeSpan.FromMilliseconds(500));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        Assert.Equal(TextSelection.Collapsed(offset: index), controller.Selection);

        // Double tap on the same location.
        tester.TapAt(TextOffsetToPosition(tester, index));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        // First tap doesn't change the selection.
        Assert.Equal(TextSelection.Collapsed(offset: index), controller.Selection);

        // Second tap selects the word around the cursor.
        tester.TapAt(TextOffsetToPosition(tester, index));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);

        ExpectMaterialSelectionToolbar();
    }

    [Theory(DisplayName = "double tap hold selects word")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoubleTapHoldSelectsWord(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
        // TODO(bleroux): try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectCupertinoSelectionToolbar()
        {
            // This function is valid only for tests running on Apple platforms.
            Assert.True(
                PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS);

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Look Up"));
                Finds.OneWidget(Find.Text("Search Web"));
                Finds.OneWidget(Find.Text("Share..."));
            }
            else
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
                Finds.OneWidget(Find.Text("Copy"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        TestGesture gesture = tester.StartGesture(
            selectableTextStart + new Offset(150.0, 5.0),
            kind: PointerDeviceKind.Touch);
        // Hold the press.
        tester.Pump(TimeSpan.FromMilliseconds(500));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);

        ExpectCupertinoSelectionToolbar();

        gesture.Up();
        tester.Pump();

        // Still selected.
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);
        // The toolbar is still showing.
        ExpectCupertinoSelectionToolbar();
    }

    [Theory(DisplayName = "double tap selects word with semantics label")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoubleTapSelectsWordWithSemanticsLabel(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: SelectableText.Rich(
                            new TextSpan(text: "Atwater Peel Sherbrooke Bonaventure", semanticsLabel: ""))))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(220.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(selectableTextStart + new Offset(220.0, 5.0));
        tester.Pump();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 23), controller.Selection);
    }

    [Fact(DisplayName = "tap after a double tap select is not affected (iOS)")]
    public void TapAfterADoubleTapSelectIsNotAffectedIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // First tap moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 12, affinity: TextAffinity.Upstream), controller.Selection);
        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.TapAt(selectableTextStart + new Offset(100.0, 5.0));
        tester.Pump();

        // Plain collapsed selection at the edge of first word. In iOS 12, the
        // first tap after a double tap ends up putting the cursor at where
        // you tapped instead of the edge like every other single tap. This is
        // likely a bug in iOS 12 and not present in other versions.
        Assert.Equal(TextSelection.Collapsed(offset: 7), controller.Selection);

        // No toolbar.
        Finds.Nothing(Find.ByType<CupertinoButton>());
    }

    [Fact(DisplayName = "tap after a double tap select is not affected (macOS)")]
    public void TapAfterADoubleTapSelectIsNotAffectedMacOS()
    {
        SetPlatform(TargetPlatform.MacOS);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // First tap moved the cursor.
        Assert.Equal(TextSelection.Collapsed(offset: 11, affinity: TextAffinity.Upstream), controller.Selection);
        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.TapAt(selectableTextStart + new Offset(100.0, 5.0));
        tester.Pump();

        // Collapse selection.
        Assert.Equal(TextSelection.Collapsed(offset: 7), controller.Selection);

        // No toolbar.
        Finds.Nothing(Find.ByType<CupertinoButton>());
    }

    [Theory(DisplayName = "long press selects word and shows toolbar (iOS)")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void LongPressSelectsWordAndShowsToolbarIOS(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
        // TODO(bleroux): try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectCupertinoSelectionToolbar()
        {
            // This function is valid only for tests running on Apple platforms.
            Assert.True(
                PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS);

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Look Up"));
                Finds.OneWidget(Find.Text("Search Web"));
                Finds.OneWidget(Find.Text("Share..."));
            }
            else
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
                Finds.OneWidget(Find.Text("Copy"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.LongPressAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // The long pressed word is selected.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);

        ExpectCupertinoSelectionToolbar();
    }

    [Fact(DisplayName = "long press selects word and shows toolbar (Android)")]
    public void LongPressSelectsWordAndShowsToolbarAndroid()
    {
        FrameworkDartTester tester = Tester;
        // Check that the Material text selection toolbar is the expected one.
        // TODO(bleroux): Try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectMaterialSelectionToolbar()
        {
            if (PlatformDefaults.TargetPlatform == TargetPlatform.Android)
            {
                Finds.NWidgets(Find.ByType<TextButton>(), 3);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Share"));
                Finds.OneWidget(Find.Text("Select all"));
            }
            else
            {
                Finds.NWidgets(Find.ByType<TextButton>(), 2);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Select all"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.LongPressAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);

        ExpectMaterialSelectionToolbar();
    }

    [Theory(DisplayName = "long press selects word and shows custom toolbar (Cupertino)")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void LongPressSelectsWordAndShowsCustomToolbarCupertino(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new SelectableText(
                            "Atwater Peel Sherbrooke Bonaventure",
                            selectionControls: CupertinoTextSelectionControls.Instance)))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.LongPressAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // The long pressed word is selected.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);

        // Toolbar shows one button (copy).
        Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
        Finds.OneWidget(Find.Text("Copy"));
    }

    [Theory(DisplayName = "long press selects word and shows custom toolbar (Material)")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void LongPressSelectsWordAndShowsCustomToolbarMaterial(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new SelectableText(
                            "Atwater Peel Sherbrooke Bonaventure",
                            selectionControls: MaterialTextSelectionControls.Instance)))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.LongPressAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);

        // Collapsed toolbar shows 2 buttons: copy, select all
        Finds.NWidgets(Find.ByType<TextButton>(), 2);
        Finds.OneWidget(Find.Text("Copy"));
        Finds.OneWidget(Find.Text("Select all"));
    }

    [Fact(DisplayName = "textSelectionControls is passed to EditableText")]
    public void TextSelectionControlsIsPassedToEditableText()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Scaffold(
                        body: new SelectableText(
                            "Atwater Peel Sherbrooke Bonaventure",
                            selectionControls: MaterialTextSelectionControls.Instance)))));

        EditableText widget = tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(MaterialTextSelectionControls.Instance, widget.SelectionControls);
    }

    [Fact(DisplayName = "PageView beats SelectableText drag gestures (iOS)")]
    public void PageViewBeatsSelectableTextDragGesturesIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        // This is a regression test for
        // https://github.com/flutter/flutter/issues/130198.
        var pageController = new PageController();
        AddTearDown(pageController.Dispose);
        const string testValue = "abc def ghi jkl mno pqr stu vwx yz";

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new PageView(
                        controller: pageController,
                        children: [
                            new Center(child: new SelectableText(testValue)),
                            new SizedBox(height: 200.0, child: new Center(child: new Text("Page 2")))
                        ]))));

        SkipPastScrollingAnimation(tester);

        Offset gPos = TextOffsetToPosition(tester, testValue.IndexOf("g", StringComparison.Ordinal));
        Offset pPos = TextOffsetToPosition(tester, testValue.IndexOf("p", StringComparison.Ordinal));

        // A double tap + drag should take precedence over parent drags.
        TestGesture gesture = tester.StartGesture(gPos, kind: PointerDeviceKind.Touch);
        tester.Pump();
        gesture.Up();
        tester.Pump();
        gesture.Down(gPos);
        tester.PumpAndSettle();
        gesture.MoveTo(pPos);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        TextEditingValue currentValue = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>()).TextEditingValue;
        Assert.Equal(
            new TextSelection(
                BaseOffset: testValue.IndexOf("g", StringComparison.Ordinal),
                ExtentOffset: testValue.IndexOf("p", StringComparison.Ordinal) + 3),
            currentValue.Selection);

        Assert.NotNull(pageController.Page);
        Assert.Equal(0.0, pageController.Page);
        // A horizontal drag directly on the SelectableText should move the page
        // view to the next page.
        Rect selectableTextRect = tester.GetRect(Find.ByType<SelectableText>());
        tester.DragFrom(selectableTextRect.CenterRight - new Offset(0.1, 0.0), new Offset(-500.0, 0.0));
        tester.PumpAndSettle();
        Assert.NotNull(pageController.Page);
        Assert.Equal(1.0, pageController.Page);
    }

    [Fact(DisplayName = "long press tap cannot initiate a double tap on macOS")]
    public void LongPressTapCannotInitiateADoubleTapOnMacOS()
    {
        SetPlatform(TargetPlatform.MacOS);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.LongPressAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        // Hide the toolbar so it doesn't interfere with taps on the text.
        EditableText.EditableTextState editableTextState = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableTextState.HideToolbar();
        tester.PumpAndSettle();

        tester.TapAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // Move the cursor to the tapped position.
        Assert.Equal(TextSelection.Collapsed(offset: 4, affinity: TextAffinity.Upstream), controller.Selection);

        Finds.Nothing(Find.ByType<CupertinoButton>());
    }

    [Fact(DisplayName = "long press tap cannot initiate a double tap on iOS")]
    public void LongPressTapCannotInitiateADoubleTapOnIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.LongPressAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        // Hide the toolbar so it doesn't interfere with taps on the text.
        EditableText.EditableTextState editableTextState = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableTextState.HideToolbar();
        tester.PumpAndSettle();

        tester.TapAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // Move the cursor to the edge of the same word and toggle the toolbar.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);

        Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
    }

    [Theory(
        DisplayName = "long press drag extends the selection to the word under the drag and shows toolbar "
            + "on lift on non-Apple platforms")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Windows)]
    public void LongPressDragExtendsTheSelectionToTheWordUnderTheDragAndShowsToolbarOnLiftOnNonApplePlatforms(
        TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        // Check that the Material text selection toolbar is the expected one.
        // TODO(bleroux): Try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectMaterialSelectionToolbar()
        {
            if (PlatformDefaults.TargetPlatform == TargetPlatform.Android)
            {
                Finds.NWidgets(Find.ByType<TextButton>(), 3);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Share"));
                Finds.OneWidget(Find.Text("Select all"));
            }
            else
            {
                Finds.NWidgets(Find.ByType<TextButton>(), 2);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Select all"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 18), kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // Long press selects the word at the long presses position.
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 23), controller.Selection);
        // Cursor move doesn't trigger a toolbar initially.
        Finds.Nothing(Find.ByType<TextButton>());

        gesture.MoveBy(new Offset(100, 0));
        tester.Pump();

        // The selection is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 35), controller.Selection);
        // Still no toolbar.
        Finds.Nothing(Find.ByType<TextButton>());

        // The selection is moved on a backwards drag.
        gesture.MoveBy(new Offset(-200, 0));
        tester.Pump();

        // The selection is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 23, ExtentOffset: 8), controller.Selection);
        // Still no toolbar.
        Finds.Nothing(Find.ByType<TextButton>());

        gesture.MoveBy(new Offset(-100, 0));
        tester.Pump();

        // The selection is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 23, ExtentOffset: 0), controller.Selection);
        // Still no toolbar.
        Finds.Nothing(Find.ByType<TextButton>());

        gesture.Up();
        tester.PumpAndSettle();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(new TextSelection(BaseOffset: 23, ExtentOffset: 0), controller.Selection);

        ExpectMaterialSelectionToolbar();
    }

    [Fact(
        DisplayName = "long press drag extends the selection to the word under the drag and shows toolbar "
            + "on lift (iOS)")]
    public void LongPressDragExtendsTheSelectionToTheWordUnderTheDragAndShowsToolbarOnLiftIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
        // TODO(bleroux): try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectCupertinoSelectionToolbar()
        {
            // This function is valid only for tests running on Apple platforms.
            Assert.True(
                PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS);

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Look Up"));
                Finds.OneWidget(Find.Text("Search Web"));
                Finds.OneWidget(Find.Text("Share..."));
            }
            else
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
                Finds.OneWidget(Find.Text("Copy"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        TestGesture gesture = tester.StartGesture(TextOffsetToPosition(tester, 18), kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // The long pressed word is selected.
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 23), controller.Selection);
        // Word select doesn't trigger a toolbar initially.
        Finds.Nothing(Find.ByType<CupertinoButton>());

        gesture.MoveBy(new Offset(100, 0));
        tester.Pump();

        // The selection is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 35), controller.Selection);
        // Still no toolbar.
        Finds.Nothing(Find.ByType<CupertinoButton>());

        // The selection is moved with a backwards drag.
        gesture.MoveBy(new Offset(-200, 0));
        tester.Pump();

        // The selection is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 23, ExtentOffset: 8), controller.Selection);
        // Still no toolbar.
        Finds.Nothing(Find.ByType<CupertinoButton>());

        // The selection is moved with a backwards drag.
        gesture.MoveBy(new Offset(-100, 0));
        tester.Pump();

        // The selection is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 23, ExtentOffset: 0), controller.Selection);
        // Still no toolbar.
        Finds.Nothing(Find.ByType<CupertinoButton>());

        gesture.Up();
        tester.Pump();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(new TextSelection(BaseOffset: 23, ExtentOffset: 0), controller.Selection);
        // The toolbar now shows up.
        ExpectCupertinoSelectionToolbar();
    }

    [Fact(DisplayName = "long press drag moves the cursor under the drag and shows toolbar on lift (macOS)")]
    public void LongPressDragMovesTheCursorUnderTheDragAndShowsToolbarOnLiftMacOS()
    {
        SetPlatform(TargetPlatform.MacOS);
        FrameworkDartTester tester = Tester;
        // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
        // TODO(bleroux): try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectCupertinoSelectionToolbar()
        {
            // This function is valid only for tests running on Apple platforms.
            Assert.True(
                PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS);

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Look Up"));
                Finds.OneWidget(Find.Text("Search Web"));
                Finds.OneWidget(Find.Text("Share..."));
            }
            else
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
                Finds.OneWidget(Find.Text("Copy"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        TestGesture gesture = tester.StartGesture(
            selectableTextStart + new Offset(50.0, 5.0),
            kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // The long pressed word is selected.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        // Cursor move doesn't trigger a toolbar initially.
        Finds.Nothing(Find.ByType<CupertinoButton>());

        gesture.MoveBy(new Offset(50, 0));
        tester.Pump();

        // The selection position is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 8), controller.Selection);
        // Still no toolbar.
        Finds.Nothing(Find.ByType<CupertinoButton>());

        gesture.MoveBy(new Offset(50, 0));
        tester.Pump();

        // The selection position is now moved with the drag.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), controller.Selection);
        // Still no toolbar.
        Finds.Nothing(Find.ByType<CupertinoButton>());

        gesture.Up();
        tester.Pump();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 12), controller.Selection);
        // The toolbar now shows up.
        ExpectCupertinoSelectionToolbar();
    }

    [Fact(DisplayName = "long press drag can edge scroll when inside a scrollable")]
    public void LongPressDragCanEdgeScrollWhenInsideAScrollable()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
        // TODO(bleroux): try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectCupertinoSelectionToolbar()
        {
            // This function is valid only for tests running on Apple platforms.
            Assert.True(
                PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS);

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Look Up"));
                Finds.OneWidget(Find.Text("Search Web"));
                Finds.OneWidget(Find.Text("Share..."));
            }
            else
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
                Finds.OneWidget(Find.Text("Copy"));
            }
        }

        // Check that the Material text selection toolbar is the expected one.
        // TODO(bleroux): Try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectMaterialSelectionToolbar()
        {
            if (PlatformDefaults.TargetPlatform == TargetPlatform.Android)
            {
                Finds.NWidgets(Find.ByType<TextButton>(), 3);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Share"));
                Finds.OneWidget(Find.Text("Select all"));
            }
            else
            {
                Finds.NWidgets(Find.ByType<TextButton>(), 2);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Select all"));
            }
        }

        // This is a regression test for https://github.com/flutter/flutter/issues/129590.
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new SizedBox(
                            width: 300.0,
                            child: new SingleChildScrollView(
                                scrollDirection: Axis.Horizontal,
                                child: new SelectableText(
                                    string.Concat(
                                        Enumerable.Repeat(
                                            "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges ",
                                            2)),
                                    maxLines: 1)))))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        TestGesture gesture = tester.StartGesture(
            selectableTextStart + new Offset(200.0, 0.0),
            kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 23), controller.Selection);

        gesture.MoveBy(new Offset(100, 0));
        // To the edge of the screen basically.
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 23), controller.Selection);
        // Keep moving out.
        gesture.MoveBy(new Offset(100, 0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 35), controller.Selection);
        gesture.MoveBy(new Offset(1600, 0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 134), controller.Selection);

        gesture.Up();
        tester.PumpAndSettle();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 134), controller.Selection);
        // The toolbar shows up.
        if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
        {
            ExpectCupertinoSelectionToolbar();
        }
        else
        {
            ExpectMaterialSelectionToolbar();
        }

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.True(endpoints.Count > 0);
        Assert.Equal(2, endpoints.Count);
        Assert.True(endpoints[0].Point.Dx < 0);
        Assert.True(endpoints[1].Point.Dx > 0);
    }

    [Theory(DisplayName = "Desktop mouse drag can edge scroll when inside a horizontal scrollable")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void DesktopMouseDragCanEdgeScrollWhenInsideAHorizontalScrollable(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        // This is a regression test for https://github.com/flutter/flutter/issues/129590.
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new SizedBox(
                            width: 300.0,
                            child: new SingleChildScrollView(
                                scrollDirection: Axis.Horizontal,
                                child: new SelectableText(
                                    string.Concat(
                                        Enumerable.Repeat(
                                            "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges ",
                                            2)),
                                    maxLines: 1)))))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        TestGesture gesture = tester.StartGesture(
            selectableTextStart + new Offset(200.0, 0.0),
            kind: PointerDeviceKind.Touch);
        tester.Pump();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        gesture.MoveBy(new Offset(100, 0));
        // To the edge of the screen basically.
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 14, ExtentOffset: 21), controller.Selection);
        // Keep moving out.
        gesture.MoveBy(new Offset(100, 0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 14, ExtentOffset: 28), controller.Selection);
        gesture.MoveBy(new Offset(1600, 0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 14, ExtentOffset: 134), controller.Selection);

        gesture.Up();
        tester.PumpAndSettle();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(new TextSelection(BaseOffset: 14, ExtentOffset: 134), controller.Selection);

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(controller.Selection),
            renderEditable);
        Assert.True(endpoints.Count > 0);
        Assert.Equal(2, endpoints.Count);
        Assert.True(endpoints[0].Point.Dx < 0);
        Assert.True(endpoints[1].Point.Dx > 0);
    }

    [Theory(DisplayName = "long press drag can edge scroll")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Android)]
    public void LongPressDragCanEdgeScroll(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
        // TODO(bleroux): try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectCupertinoSelectionToolbar()
        {
            // This function is valid only for tests running on Apple platforms.
            Assert.True(
                PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS);

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Look Up"));
                Finds.OneWidget(Find.Text("Search Web"));
                Finds.OneWidget(Find.Text("Share..."));
            }
            else
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
                Finds.OneWidget(Find.Text("Copy"));
            }
        }

        // Check that the Material text selection toolbar is the expected one.
        // TODO(bleroux): Try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectMaterialSelectionToolbar()
        {
            if (PlatformDefaults.TargetPlatform == TargetPlatform.Android)
            {
                Finds.NWidgets(Find.ByType<TextButton>(), 3);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Share"));
                Finds.OneWidget(Find.Text("Select all"));
            }
            else
            {
                Finds.NWidgets(Find.ByType<TextButton>(), 2);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Select all"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new SelectableText(
                            string.Concat(
                                Enumerable.Repeat(
                                    "Atwater Peel Sherbrooke Bonaventure Angrignon Peel Côte-des-Neiges ",
                                    2)),
                            maxLines: 1)))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        TestGesture gesture = tester.StartGesture(
            selectableTextStart + new Offset(300, 5),
            kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout);

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 23), controller.Selection);

        gesture.MoveBy(new Offset(300, 0));
        // To the edge of the screen basically.
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 45), controller.Selection);
        // Keep moving out.
        gesture.MoveBy(new Offset(300, 0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 66), controller.Selection);
        gesture.MoveBy(new Offset(400, 0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 102), controller.Selection);

        gesture.MoveBy(new Offset(700, 0));
        tester.Pump();
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 134), controller.Selection);

        gesture.Up();
        tester.PumpAndSettle();

        // The selection isn't affected by the gesture lift.
        Assert.Equal(new TextSelection(BaseOffset: 13, ExtentOffset: 134), controller.Selection);
        // The toolbar shows up.
        if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
        {
            ExpectCupertinoSelectionToolbar();
        }
        else
        {
            ExpectMaterialSelectionToolbar();
        }

        // Find the selection handle fade transition after the start handle has been
        // hidden because it is out of view.
        List<FadeTransition> transitionsAfter = Find.Descendant(
            of: Find.ByWidgetPredicate(w => w.GetType().Name == "SelectionHandleOverlay"),
            matching: Find.ByType<FadeTransition>()).Evaluate()
            .Select(e => e.Widget).Cast<FadeTransition>()
            .ToList();

        Assert.Equal(2, transitionsAfter.Count);

        FadeTransition startHandleAfter = transitionsAfter[0];
        FadeTransition endHandleAfter = transitionsAfter[1];

        Assert.Equal(0.0, startHandleAfter.Opacity.Value);
        Assert.Equal(1.0, endHandleAfter.Opacity.Value);
    }

    [Fact(DisplayName = "long tap still selects after a double tap select (iOS)")]
    public void LongTapStillSelectsAfterADoubleTapSelectIOS()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
        // TODO(bleroux): try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectCupertinoSelectionToolbar()
        {
            // This function is valid only for tests running on Apple platforms.
            Assert.True(
                PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS);

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Look Up"));
                Finds.OneWidget(Find.Text("Search Web"));
                Finds.OneWidget(Find.Text("Share..."));
            }
            else
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
                Finds.OneWidget(Find.Text("Copy"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // First tap moved the cursor to the beginning of the second word.
        Assert.Equal(TextSelection.Collapsed(offset: 12, affinity: TextAffinity.Upstream), controller.Selection);
        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.LongPressAt(selectableTextStart + new Offset(100.0, 5.0));
        tester.Pump();

        // Selected the "word" where the tap happened, which is the first space.
        // Because the "word" is a whitespace, the selection will shift to the
        // previous "word" that is not a whitespace.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);

        ExpectCupertinoSelectionToolbar();
    }

    [Fact(DisplayName = "long tap still selects after a double tap select (macOS)")]
    public void LongTapStillSelectsAfterADoubleTapSelectMacOS()
    {
        SetPlatform(TargetPlatform.MacOS);
        FrameworkDartTester tester = Tester;
        // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
        // TODO(bleroux): try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectCupertinoSelectionToolbar()
        {
            // This function is valid only for tests running on Apple platforms.
            Assert.True(
                PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS);

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Look Up"));
                Finds.OneWidget(Find.Text("Search Web"));
                Finds.OneWidget(Find.Text("Share..."));
            }
            else
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
                Finds.OneWidget(Find.Text("Copy"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // First tap moves the cursor to the tapped position.
        Assert.Equal(TextSelection.Collapsed(offset: 11, affinity: TextAffinity.Upstream), controller.Selection);
        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(500));

        tester.LongPressAt(selectableTextStart + new Offset(100.0, 5.0));
        tester.Pump();

        // Selected the "word" where the tap happened, which is the first space.
        Assert.Equal(new TextSelection(BaseOffset: 7, ExtentOffset: 8), controller.Selection);

        // The toolbar shows up.
        ExpectCupertinoSelectionToolbar();
    }

    //convert
    [Theory(DisplayName = "double tap after a long tap is not affected")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoubleTapAfterALongTapIsNotAffected(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
        // TODO(bleroux): try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectCupertinoSelectionToolbar()
        {
            // This function is valid only for tests running on Apple platforms.
            Assert.True(
                PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS);

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Look Up"));
                Finds.OneWidget(Find.Text("Search Web"));
                Finds.OneWidget(Find.Text("Share..."));
            }
            else
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
                Finds.OneWidget(Find.Text("Copy"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.LongPressAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        // Hide the toolbar so it doesn't interfere with taps on the text.
        EditableText.EditableTextState editableTextState = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableTextState.HideToolbar();
        tester.PumpAndSettle();

        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // First tap moved the cursor.
        Assert.Equal(
            TextSelection.Collapsed(
                offset: PlatformDefaults.TargetPlatform == TargetPlatform.IOS ? 12 : 11,
                affinity: TextAffinity.Upstream),
            controller.Selection);
        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump();

        // Double tap selection.
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);

        ExpectCupertinoSelectionToolbar();
    }

    [Theory(DisplayName = "double tap chains work")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DoubleTapChainsWork(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
        // TODO(bleroux): try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectCupertinoSelectionToolbar()
        {
            // This function is valid only for tests running on Apple platforms.
            Assert.True(
                PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS);

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Look Up"));
                Finds.OneWidget(Find.Text("Search Web"));
                Finds.OneWidget(Find.Text("Share..."));
            }
            else
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
                Finds.OneWidget(Find.Text("Copy"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure")))));
        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        Assert.Equal(
            TextSelection.Collapsed(
                offset: PlatformDefaults.TargetPlatform == TargetPlatform.IOS ? 7 : 4,
                affinity: TextAffinity.Upstream),
            controller.Selection);
        tester.TapAt(selectableTextStart + new Offset(50.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        ExpectCupertinoSelectionToolbar();

        // Double tap selecting the same word somewhere else is fine.
        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        tester.TapAt(selectableTextStart + new Offset(10.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        // First tap moved the cursor and toggled the toolbar.
        Finds.Nothing(Find.ByType<CupertinoButton>());
        Assert.Equal(
            PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                ? new TextSelection(BaseOffset: 0, ExtentOffset: 7)
                : TextSelection.Collapsed(offset: 1, affinity: TextAffinity.Upstream),
            controller.Selection);
        tester.TapAt(selectableTextStart + new Offset(10.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // Second tap toggled the toolbar, and on macOS also selects the word at the tapped position.
        // On iOS the selection remains the same.
        Assert.Equal(new TextSelection(BaseOffset: 0, ExtentOffset: 7), controller.Selection);
        ExpectCupertinoSelectionToolbar();

        // Hide the toolbar so it doesn't interfere with taps on the text.
        EditableText.EditableTextState editableTextState = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        editableTextState.HideToolbar();
        tester.PumpAndSettle();

        tester.PumpAndSettle(GestureConstants.DoubleTapTimeout);
        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // First tap moved the cursor.
        Assert.Equal(
            TextSelection.Collapsed(
                offset: PlatformDefaults.TargetPlatform == TargetPlatform.IOS ? 12 : 11,
                affinity: TextAffinity.Upstream),
            controller.Selection);
        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);
        ExpectCupertinoSelectionToolbar();
    }

    [Fact(DisplayName = "force press does not select a word on (android)")]
    public void ForcePressDoesNotSelectAWordOnAndroid()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure"))));

        Offset offset = tester.GetTopLeft(Find.ByType<SelectableText>()) + new Offset(150.0, 5.0);

        int pointerValue = tester.NextPointer;
        TestGesture gesture = tester.CreateGesture();
        gesture.DownWithCustomEvent(
            offset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: offset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));
        gesture.UpdateWithCustomEvent(
            new PointerMoveEvent(
                pointer: pointerValue,
                position: offset + new Offset(150.0, 5.0),
                pressure: 0.5,
                pressureMin: 0));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // We don't want this gesture to select any word on Android.
        Assert.Equal(TextSelection.Collapsed(offset: -1), controller.Selection);

        gesture.Up();
        tester.Pump();
        Finds.Nothing(Find.ByType<TextButton>());
    }

    [Fact(DisplayName = "force press selects word")]
    public void ForcePressSelectsWord()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        // Check that the Cupertino text selection toolbar is the expected one on iOS and macOS.
        // TODO(bleroux): try to merge this into text_selection_toolbar_utils.dart
        //                (for instance by adding a 'readOnly' flag).
        void ExpectCupertinoSelectionToolbar()
        {
            // This function is valid only for tests running on Apple platforms.
            Assert.True(
                PlatformDefaults.TargetPlatform == TargetPlatform.IOS
                    || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS);

            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 4);
                Finds.OneWidget(Find.Text("Copy"));
                Finds.OneWidget(Find.Text("Look Up"));
                Finds.OneWidget(Find.Text("Search Web"));
                Finds.OneWidget(Find.Text("Share..."));
            }
            else
            {
                Finds.NWidgets(Find.ByType<CupertinoButton>(), 1);
                Finds.OneWidget(Find.Text("Copy"));
            }
        }
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure"))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        int pointerValue = tester.NextPointer;
        Offset offset = selectableTextStart + new Offset(150.0, 5.0);
        TestGesture gesture = tester.CreateGesture();
        gesture.DownWithCustomEvent(
            offset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: offset,
                pressure: 0.0,
                pressureMax: 6.0,
                pressureMin: 0.0));

        gesture.UpdateWithCustomEvent(
            new PointerMoveEvent(
                pointer: pointerValue,
                position: selectableTextStart + new Offset(150.0, 5.0),
                pressure: 0.5,
                pressureMin: 0));

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // We expect the force press to select a word at the given location.
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);

        gesture.Up();
        tester.Pump();
        ExpectCupertinoSelectionToolbar();
    }

    [Fact(DisplayName = "tap on non-force-press-supported devices work")]
    public void TapOnNonForcePressSupportedDevicesWork()
    {
        SetPlatform(TargetPlatform.IOS);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(child: new SelectableText("Atwater Peel Sherbrooke Bonaventure"))));

        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        int pointerValue = tester.NextPointer;
        Offset offset = selectableTextStart + new Offset(150.0, 5.0);
        TestGesture gesture = tester.CreateGesture();
        gesture.DownWithCustomEvent(
            offset,
            new PointerDownEvent(
                pointer: pointerValue,
                position: offset,
                // iPhone 6 and below report 0 across the board.
                pressure: 0,
                pressureMax: 0,
                pressureMin: 0));

        gesture.UpdateWithCustomEvent(
            new PointerMoveEvent(
                pointer: pointerValue,
                position: selectableTextStart + new Offset(150.0, 5.0),
                pressure: 0.5,
                pressureMin: 0));
        gesture.Up();

        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);
        TextEditingController controller = editableTextWidget.Controller;

        // The event should fallback to a normal tap and move the cursor.
        // Single taps selects the edge of the word.
        Assert.Equal(TextSelection.Collapsed(offset: 12, affinity: TextAffinity.Upstream), controller.Selection);

        tester.Pump();
        // Single taps shouldn't trigger the toolbar.
        Finds.Nothing(Find.ByType<CupertinoButton>());
        // TODO(gspencergoog): Add in TargetPlatform.macOS in the line below when we
        // figure out what global state is leaking.
        // https://github.com/flutter/flutter/issues/43445
    }

    [Fact(DisplayName = "text span with tap gesture recognizer works in selectable rich text")]
    public void TextSpanWithTapGestureRecognizerWorksInSelectableRichText()
    {
        FrameworkDartTester tester = Tester;
        int spyTaps = 0;
        var spyRecognizer = new TapGestureRecognizer();
        spyRecognizer.OnTap = () =>
            {
                spyTaps += 1;
            };
        AddTearDown(spyRecognizer.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: SelectableText.Rich(
                            new TextSpan(children: [
                                new TextSpan(text: "Atwater "),
                                new TextSpan(text: "Peel", recognizer: spyRecognizer),
                                new TextSpan(text: " Sherbrooke Bonaventure")
                            ]))))));
        Assert.Equal(0, spyTaps);
        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        Assert.Equal(1, spyTaps);

        // Waits for a while to avoid double taps.
        tester.Pump(TimeSpan.FromSeconds(1));

        // Starts a long press.
        TestGesture gesture = tester.StartGesture(
            selectableTextStart + new Offset(150.0, 5.0),
            kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.Pump();
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);

        TextEditingController controller = editableTextWidget.Controller;
        // Long press still triggers selection.
        Assert.Equal(new TextSelection(BaseOffset: 8, ExtentOffset: 12), controller.Selection);
        // Long press does not trigger gesture recognizer.
        Assert.Equal(1, spyTaps);
    }

    [Fact(DisplayName = "text span with long press gesture recognizer works in selectable rich text")]
    public void TextSpanWithLongPressGestureRecognizerWorksInSelectableRichText()
    {
        FrameworkDartTester tester = Tester;
        int spyLongPress = 0;
        var spyRecognizer = new LongPressGestureRecognizer();
        spyRecognizer.OnLongPress = () =>
            {
                spyLongPress += 1;
            };
        AddTearDown(spyRecognizer.Dispose);

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: SelectableText.Rich(
                            new TextSpan(children: [
                                new TextSpan(text: "Atwater "),
                                new TextSpan(text: "Peel", recognizer: spyRecognizer),
                                new TextSpan(text: " Sherbrooke Bonaventure")
                            ]))))));
        Assert.Equal(0, spyLongPress);
        Offset selectableTextStart = tester.GetTopLeft(Find.ByType<SelectableText>());

        tester.TapAt(selectableTextStart + new Offset(150.0, 5.0));
        Assert.Equal(0, spyLongPress);

        // Waits for a while to avoid double taps.
        tester.Pump(TimeSpan.FromSeconds(1));

        // Starts a long press.
        TestGesture gesture = tester.StartGesture(
            selectableTextStart + new Offset(150.0, 5.0),
            kind: PointerDeviceKind.Touch);
        tester.Pump(TimeSpan.FromMilliseconds(500));
        gesture.Up();
        tester.Pump();
        EditableText editableTextWidget = tester.Widget<EditableText>(Find.ByType<EditableText>().First);

        TextEditingController controller = editableTextWidget.Controller;
        // Long press does not trigger selection if there is text span with long
        // press recognizer.
        Assert.Equal(
            new TextSelection(BaseOffset: 11, ExtentOffset: 11, Affinity: TextAffinity.Upstream),
            controller.Selection);
        // Long press triggers gesture recognizer.
        Assert.Equal(1, spyLongPress);
    }

    [DebugOnlyFact(DisplayName = "SelectableText changes mouse cursor when hovered")]
    public void SelectableTextChangesMouseCursorWhenHovered()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(home: new MaterialWidget(child: new Center(child: new SelectableText("test")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.Text("test")));

        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [Theory(DisplayName = "The handles show after pressing Select All")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void TheHandlesShowAfterPressingSelectAll(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new SelectableText("abc def ghi"))));

        // Long press at 'e' in 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5);
        tester.LongPressAt(ePos);
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Select all"));
        Finds.OneWidget(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Cut"));
        EditableText.EditableTextState editableText = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.True(editableText.SelectionOverlay!.HandlesAreVisible);
        Assert.True(editableText.SelectionOverlay!.ToolbarIsVisible);

        tester.Tap(Find.Text("Select all"));
        tester.Pump();
        Finds.OneWidget(Find.Text("Copy"));
        Finds.Nothing(Find.Text("Select all"));
        Finds.Nothing(Find.Text("Paste"));
        Finds.Nothing(Find.Text("Cut"));
        editableText = tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>());
        Assert.True(editableText.SelectionOverlay!.HandlesAreVisible);
    }

    [Theory(DisplayName = "The Select All calls on selection changed")]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void TheSelectAllCallsOnSelectionChanged(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextSelection? newSelection = null;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new SelectableText(
                        "abc def ghi",
                        onSelectionChanged: (selection, cause) =>
                        {
                            Assert.Null(newSelection);
                            newSelection = selection;
                        }))));

        // Long press at 'e' in 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5);
        tester.LongPressAt(ePos);
        tester.PumpAndSettle();

        Assert.Equal(4, newSelection!.Value.BaseOffset);
        Assert.Equal(7, newSelection!.Value.ExtentOffset);
        newSelection = null;

        tester.Tap(Find.Text("Select all"));
        tester.Pump();
        Assert.Equal(0, newSelection!.Value.BaseOffset);
        Assert.Equal(11, newSelection!.Value.ExtentOffset);
    }

    [Theory(DisplayName = "The Select All calls on selection changed with a mouse on windows and linux")]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    public void TheSelectAllCallsOnSelectionChangedWithAMouseOnWindowsAndLinux(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        const string @string = "abc def ghi";
        TextSelection? newSelection = null;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new SelectableText(
                        @string,
                        onSelectionChanged: (selection, cause) =>
                        {
                            Assert.Null(newSelection);
                            newSelection = selection;
                        }))));

        // Right-click on the 'e' in 'def'.
        Offset ePos = TextOffsetToPosition(tester, 5);
        TestGesture gesture = tester.StartGesture(
            ePos,
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();
        Assert.True(newSelection!.Value.IsCollapsed);
        Assert.Equal(5, newSelection!.Value.BaseOffset);
        newSelection = null;

        tester.Tap(Find.Text("Select all"));
        tester.Pump();
        Assert.Equal(0, newSelection!.Value.BaseOffset);
        Assert.Equal(11, newSelection!.Value.ExtentOffset);
    }

    [Fact(DisplayName = "Does not show handles when updated from the web engine")]
    public void DoesNotShowHandlesWhenUpdatedFromTheWebEngine()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(new MaterialApp(home: new MaterialWidget(child: new SelectableText("abc def ghi"))));

        // Interact with the selectable text to establish the input connection.
        Offset topLeft = tester.GetTopLeft(Find.ByType<EditableText>());
        TestGesture gesture = tester.StartGesture(topLeft + new Offset(0.0, 5.0), kind: PointerDeviceKind.Mouse);
        tester.Pump(TimeSpan.FromMilliseconds(50));
        gesture.Up();
        tester.PumpAndSettle();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());
        Assert.False(state.SelectionOverlay!.HandlesAreVisible);
        Assert.Equal(TextSelection.Collapsed(offset: 0), state.CurrentTextEditingValue.Selection);
    }

    [Fact(DisplayName = "onSelectionChanged is called when selection changes")]
    public void OnSelectionChangedIsCalledWhenSelectionChanges()
    {
        FrameworkDartTester tester = Tester;
        int onSelectionChangedCallCount = 0;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new SelectableText(
                        "abc def ghi",
                        onSelectionChanged: (selection, cause) =>
                        {
                            onSelectionChangedCallCount += 1;
                        }))));

        // Long press to select 'abc'.
        Offset aLocation = TextOffsetToPosition(tester, 1);
        tester.LongPressAt(aLocation);
        tester.Pump();
        Assert.Equal(1, onSelectionChangedCallCount);
        // Long press to select 'def'.
        tester.LongPressAt(TextOffsetToPosition(tester, 5));
        tester.Pump();
        Assert.Equal(2, onSelectionChangedCallCount);
        // Tap on 'Select all' option to select the whole text.
        tester.Tap(Find.Text("Select all"));
        Assert.Equal(3, onSelectionChangedCallCount);
    }

    [Theory(DisplayName = "selecting a space selects the previous word on mobile")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Android)]
    public void SelectingASpaceSelectsThePreviousWordOnMobile(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextSelection? selection = null;

        tester.PumpWidget(
            new MaterialApp(
                home: new SelectableText(
                    " blah blah",
                    onSelectionChanged: (newSelection, cause) =>
                    {
                        selection = newSelection;
                    })));

        Assert.Null(selection);

        // Put the cursor at the end of the field.
        tester.TapAt(TextOffsetToPosition(tester, 10));
        Assert.NotNull(selection);
        Assert.Equal(10, selection!.Value.BaseOffset);
        Assert.Equal(10, selection!.Value.ExtentOffset);

        // Long press on the second space and the previous word is selected.
        tester.LongPressAt(TextOffsetToPosition(tester, 5));
        tester.PumpAndSettle();
        Assert.NotNull(selection);
        Assert.Equal(1, selection!.Value.BaseOffset);
        Assert.Equal(5, selection!.Value.ExtentOffset);

        // Put the cursor at the end of the field.
        tester.TapAt(TextOffsetToPosition(tester, 10));
        Assert.NotNull(selection);
        Assert.Equal(10, selection!.Value.BaseOffset);
        Assert.Equal(10, selection!.Value.ExtentOffset);

        // Long press on the first space and the space is selected because there is
        // no previous word.
        tester.LongPressAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Assert.NotNull(selection);
        Assert.Equal(0, selection!.Value.BaseOffset);
        Assert.Equal(1, selection!.Value.ExtentOffset);
    }

    [Theory(DisplayName = "selecting a space selects the space on non-mobile platforms")]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.Fuchsia)]
    public void SelectingASpaceSelectsTheSpaceOnNonMobilePlatforms(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextSelection? selection = null;

        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new Center(
                        child: new SelectableText(
                            " blah blah",
                            onSelectionChanged: (newSelection, cause) =>
                            {
                                selection = newSelection;
                            })))));

        Assert.Null(selection);

        // Put the cursor at the end of the field.
        tester.TapAt(TextOffsetToPosition(tester, 10));
        Assert.NotNull(selection);
        Assert.Equal(10, selection!.Value.BaseOffset);
        Assert.Equal(10, selection!.Value.ExtentOffset);

        // Double tapping the second space selects it.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(TextOffsetToPosition(tester, 5));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 5));
        tester.PumpAndSettle();
        Assert.NotNull(selection);
        Assert.Equal(5, selection!.Value.BaseOffset);
        Assert.Equal(6, selection!.Value.ExtentOffset);

        // Tap at the beginning of the text to hide the toolbar, then at the end to
        // move the cursor to the end. On some platforms, the context menu would
        // otherwise block a tap on the end of the field.
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        tester.TapAt(TextOffsetToPosition(tester, 10));
        Assert.NotNull(selection);
        Assert.Equal(10, selection!.Value.BaseOffset);
        Assert.Equal(10, selection!.Value.ExtentOffset);

        // Double tapping the first space selects it.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Assert.NotNull(selection);
        Assert.Equal(0, selection!.Value.BaseOffset);
        Assert.Equal(1, selection!.Value.ExtentOffset);
    }

    [Theory(DisplayName = "double tapping a space selects the previous word on mobile")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.Android)]
    public void DoubleTappingASpaceSelectsThePreviousWordOnMobile(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextSelection? selection = null;

        tester.PumpWidget(
            new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new MaterialWidget(
                    child: new Center(
                        child: new SelectableText(
                            " blah blah  \n  blah",
                            onSelectionChanged: (newSelection, cause) =>
                            {
                                selection = newSelection;
                            })))));

        Assert.Null(selection);

        // Put the cursor at the end of the field.
        tester.TapAt(TextOffsetToPosition(tester, 19));
        Assert.NotNull(selection);
        Assert.Equal(19, selection!.Value.BaseOffset);
        Assert.Equal(19, selection!.Value.ExtentOffset);

        // Double tapping the second space selects the previous word.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(TextOffsetToPosition(tester, 5));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 5));
        tester.PumpAndSettle();
        Assert.NotNull(selection);
        Assert.Equal(1, selection!.Value.BaseOffset);
        Assert.Equal(5, selection!.Value.ExtentOffset);

        // Double tapping does the same thing for the first space.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 0));
        tester.PumpAndSettle();
        Assert.NotNull(selection);
        Assert.Equal(0, selection!.Value.BaseOffset);
        Assert.Equal(1, selection!.Value.ExtentOffset);

        // Put the cursor at the end of the field.
        tester.TapAt(TextOffsetToPosition(tester, 19));
        Assert.NotNull(selection);
        Assert.Equal(19, selection!.Value.BaseOffset);
        Assert.Equal(19, selection!.Value.ExtentOffset);

        // Double tapping the last space selects all previous contiguous spaces on
        // both lines and the previous word.
        tester.Pump(TimeSpan.FromMilliseconds(500));
        tester.TapAt(TextOffsetToPosition(tester, 14));
        tester.Pump(TimeSpan.FromMilliseconds(50));
        tester.TapAt(TextOffsetToPosition(tester, 14));
        tester.PumpAndSettle();
        Assert.NotNull(selection);
        Assert.Equal(6, selection!.Value.BaseOffset);
        Assert.Equal(14, selection!.Value.ExtentOffset);
    }

    [Fact(DisplayName = "magnifier Can drag handles to show, unshow, and update magnifier")]
    public void MagnifierCanDragHandlesToShowUnshowAndUpdateMagnifier()
    {
        FrameworkDartTester tester = Tester;
        ValueNotifier<MagnifierInfo> magnifierInfo = null!;
        Widget fakeMagnifier = new Container(key: new UniqueKey());
        const string testValue = "abc def ghi";
        var selectableText = new SelectableText(
            testValue,
            magnifierConfiguration: new TextMagnifierConfiguration(
                magnifierBuilder: (_, controller, localMagnifierInfo) =>
                {
                    magnifierInfo = localMagnifierInfo;
                    return fakeMagnifier;
                }));

        tester.PumpWidget(OverlayWith(child: selectableText));

        SkipPastScrollingAnimation(tester);

        // Double tap the 'e' to select 'def'.
        tester.TapAt(TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal)));
        tester.Pump(TimeSpan.FromMilliseconds(30));
        tester.TapAt(TextOffsetToPosition(tester, testValue.IndexOf("e", StringComparison.Ordinal)));
        tester.Pump(TimeSpan.FromMilliseconds(30));

        var selection = new TextSelection(
            BaseOffset: testValue.IndexOf("d", StringComparison.Ordinal),
            ExtentOffset: testValue.IndexOf("f", StringComparison.Ordinal));

        RenderEditable renderEditable = FindRenderEditable(tester);
        List<TextSelectionPoint> endpoints = Globalize(
            renderEditable.GetEndpointsForSelection(selection),
            renderEditable);

        // Drag the right handle 2 letters to the right.
        Offset handlePos = endpoints[^1].Point + new Offset(1.0, 1.0);
        TestGesture gesture = tester.StartGesture(handlePos, kind: PointerDeviceKind.Touch);

        Offset? firstDragGesturePosition = null;

        gesture.MoveTo(TextOffsetToPosition(tester, testValue.Length - 2));
        tester.Pump();

        Finds.OneWidget(Find.ByKey(fakeMagnifier.Key!));
        firstDragGesturePosition = magnifierInfo.Value.GlobalGesturePosition;

        gesture.MoveTo(TextOffsetToPosition(tester, testValue.Length));
        tester.Pump();

        // Expect the position the magnifier gets to have moved.
        Assert.NotEqual(magnifierInfo.Value.GlobalGesturePosition, firstDragGesturePosition);

        gesture.Up();
        tester.Pump();

        Finds.Nothing(Find.ByKey(fakeMagnifier.Key!));
    }
}
