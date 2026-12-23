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

// Dart parity source: flutter/packages/flutter/test/widgets/debug_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DebugUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "debugChildrenHaveDuplicateKeys control test")]
    public void DebugChildrenHaveDuplicateKeysControlTest()
    {
        var key = new ValueKey<string>("key");
        List<Widget> children = [new Container(key: key), new Container(key: key)];
        Widget widget = new Flex(direction: Axis.Vertical, children: children);
        FlutterError error = null!;
        try
        {
            WidgetsDebug.DebugChildrenHaveDuplicateKeys(widget, children);
        }
        catch (FlutterError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Equal(
                "FlutterError\n"
                    + "   Duplicate keys found.\n"
                    + "   If multiple keyed widgets exist as children of another widget,\n"
                    + "   they must have unique keys.\n"
                    + "   Flex(direction: vertical, mainAxisAlignment: start,\n"
                    + "   crossAxisAlignment: center) has multiple children with key\n"
                    + "   [<'key'>].\n",
                FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
        }
    }

    [DebugOnlyFact(DisplayName = "debugItemsHaveDuplicateKeys control test")]
    public void DebugItemsHaveDuplicateKeysControlTest()
    {
        var key = new ValueKey<string>("key");
        List<Widget> items = [new Container(key: key), new Container(key: key)];
        FlutterError error = null!;
        try
        {
            WidgetsDebug.DebugItemsHaveDuplicateKeys(items);
        }
        catch (FlutterError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Equal(
                "FlutterError\n" + "   Duplicate key found: [<'key'>].\n",
                FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
        }
    }

    [DebugOnlyFact(DisplayName = "debugWidgetBuilderValue control test")]
    public void DebugWidgetBuilderValueControlTest()
    {
        Widget widget = new Container();
        FlutterError? error = null;
        try
        {
            WidgetsDebug.DebugWidgetBuilderValue(widget, null);
        }
        catch (FlutterError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Equal(4, error!.Diagnostics.Count);
            Assert.IsAssignableFrom<DiagnosticsProperty<Widget>>(error.Diagnostics[1]);
            Assert.Equal(DiagnosticsTreeStyle.ErrorProperty, error.Diagnostics[1].Style);
            Assert.Equal(
                "The offending widget is:\n" + "  Container\n",
                FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[1].ToStringDeep()));
            Assert.Equal(DiagnosticLevel.Info, error.Diagnostics[2].Level);
            Assert.Equal(DiagnosticLevel.Hint, error.Diagnostics[3].Level);
            Assert.Equal(
                "To return an empty space that causes the building widget to fill\n"
                    + "available room, return \"Container()\". To return an empty space\n"
                    + "that takes as little room as possible, return \"Container(width:\n"
                    + "0.0, height: 0.0)\".\n",
                FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[3].ToStringDeep()));
            Assert.Equal(
                "FlutterError\n"
                    + "   A build function returned null.\n"
                    + "   The offending widget is:\n"
                    + "     Container\n"
                    + "   Build functions must never return null.\n"
                    + "   To return an empty space that causes the building widget to fill\n"
                    + "   available room, return \"Container()\". To return an empty space\n"
                    + "   that takes as little room as possible, return \"Container(width:\n"
                    + "   0.0, height: 0.0)\".\n",
                FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
            error = null;
        }
        try
        {
            WidgetsDebug.DebugWidgetBuilderValue(widget, widget);
        }
        catch (FlutterError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Equal(3, error!.Diagnostics.Count);
            Assert.IsAssignableFrom<DiagnosticsProperty<Widget>>(error.Diagnostics[1]);
            Assert.Equal(DiagnosticsTreeStyle.ErrorProperty, error.Diagnostics[1].Style);
            Assert.Equal(
                "The offending widget is:\n" + "  Container\n",
                FrameworkDartTester.IgnoringHashCodes(error.Diagnostics[1].ToStringDeep()));
            Assert.Equal(
                "FlutterError\n"
                    + "   A build function returned context.widget.\n"
                    + "   The offending widget is:\n"
                    + "     Container\n"
                    + "   Build functions must never return their BuildContext parameter's\n"
                    + "   widget or a child that contains \"context.widget\". Doing so\n"
                    + "   introduces a loop in the widget tree that can cause the app to\n"
                    + "   crash.\n",
                FrameworkDartTester.IgnoringHashCodes(error.ToStringDeep()));
        }
    }

    [DebugOnlyFact(DisplayName = "debugAssertAllWidgetVarsUnset")]
    public void DebugAssertAllWidgetVarsUnset()
    {
        WidgetsDebug.DebugHighlightDeprecatedWidgets = true;
        FlutterError error = null!;
        try
        {
            WidgetsDebug.DebugAssertAllWidgetVarsUnset(
                "The value of a widget debug variable was changed by the test.");
        }
        catch (FlutterError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Equal(1, error.Diagnostics.Count);
            Assert.Equal(
                "FlutterError\n" + "   The value of a widget debug variable was changed by the test.\n",
                error.ToStringDeep());
        }
        WidgetsDebug.DebugHighlightDeprecatedWidgets = false;
    }

    private Color _kPrimaryFocusColor = new Color(0xF000FF00);

    private Color _kAncestorOfPrimaryFocusColor = new Color(0xF00000FF);

    private Color _kFocusableColor = new Color(0xF000FFFF);

    private Color _kSkipTraversalColor = new Color(0xF0FFFF00);

    private Color _kNotFocusableColor = new Color(0xF0FF0000);

    [DebugOnlyFact(DisplayName = "debugPaintFocusBoxes adds a border on each Focus widget if enabled")]
    public void AddsABorderOnEachFocusWidgetIfEnabled()
    {
        using FrameworkDartTester tester = CreateTester();
        WidgetsDebug.DebugPaintFocusBoxes = true;

        var nodePrimary = new FocusNode(debugLabel: "primary");
        var nodeParent = new FocusNode(debugLabel: "parent");
        var nodeFocusable = new FocusNode(debugLabel: "focusable");
        var nodeSkipTraversal = new FocusNode(debugLabel: "skipTraversal", skipTraversal: true);
        var nodeNotFocusable = new FocusNode(debugLabel: "notFocusable", canRequestFocus: false);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Focus(
                        focusNode: nodeParent,
                        child: new Focus(focusNode: nodePrimary, child: new SizedBox(width: 10.0, height: 10.0))),
                    new Focus(focusNode: nodeFocusable, child: new SizedBox(width: 10.0, height: 10.0)),
                    new Focus(focusNode: nodeSkipTraversal, child: new SizedBox(width: 10.0, height: 10.0)),
                    new Focus(focusNode: nodeNotFocusable, child: new SizedBox(width: 10.0, height: 10.0)),
                ])));

        nodePrimary.RequestFocus();
        tester.PumpAndSettle();

        Color BorderColorOf(FocusNode node)
        {
            Finder finder = Find.Descendant(
                of: Find.ByWidgetPredicate(w => w is Focus && ((Focus)w).FocusNode == node),
                matching: Find.ByType<DecoratedBox>());
            DecoratedBox box = tester.Widget<DecoratedBox>(finder.First);
            return ((Border)((BoxDecoration)box.Decoration).Border!).Top.Color;
        }

        Assert.Equal(_kPrimaryFocusColor, BorderColorOf(nodePrimary));
        Assert.Equal(_kAncestorOfPrimaryFocusColor, BorderColorOf(nodeParent));
        Assert.Equal(_kFocusableColor, BorderColorOf(nodeFocusable));
        Assert.Equal(_kSkipTraversalColor, BorderColorOf(nodeSkipTraversal));
        Assert.Equal(_kNotFocusableColor, BorderColorOf(nodeNotFocusable));

        WidgetsDebug.DebugPaintFocusBoxes = false;
    }

    [Fact(DisplayName = "debugPaintFocusBoxes does not add a border if disabled")]
    public void DoesNotAddABorderIfDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Focus(focusNode: focusNode, child: new SizedBox(width: 100.0, height: 100.0))));

        Finds.Nothing(Find.ByType<DecoratedBox>());
    }

    [DebugOnlyFact(DisplayName = "debugPaintFocusBoxes border updates when focus changes")]
    public void BorderUpdatesWhenFocusChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        WidgetsDebug.DebugPaintFocusBoxes = true;
        var focusNode = new FocusNode();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Focus(focusNode: focusNode, child: new SizedBox(width: 100.0, height: 100.0))));

        Color BorderColor()
        {
            Finder finder = Find.Descendant(
                of: Find.ByWidgetPredicate(w => w is Focus && ((Focus)w).FocusNode == focusNode),
                matching: Find.ByType<DecoratedBox>());
            DecoratedBox box = tester.Widget<DecoratedBox>(finder.First);
            return ((Border)((BoxDecoration)box.Decoration).Border!).Top.Color;
        }

        // Start unfocused: cyan.
        Assert.Equal(_kFocusableColor, BorderColor());

        // Gain primary focus: green.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(_kPrimaryFocusColor, BorderColor());

        // Skip traversal but primary focus: green.
        focusNode.SkipTraversal = true;
        tester.PumpAndSettle();
        Assert.Equal(_kPrimaryFocusColor, BorderColor());

        // Lose primary focus and skip traversal: yellow.
        focusNode.Unfocus();
        tester.PumpAndSettle();
        Assert.Equal(_kSkipTraversalColor, BorderColor());

        // Not focusable: red.
        focusNode.CanRequestFocus = false;
        tester.PumpAndSettle();
        Assert.Equal(_kNotFocusableColor, BorderColor());

        WidgetsDebug.DebugPaintFocusBoxes = false;
    }

    [Fact(DisplayName = "debugPaintFocusBoxes no exceptions with multiple focus states")]
    public void NoExceptionsWithMultipleFocusStates()
    {
        using FrameworkDartTester tester = CreateTester();
        WidgetsDebug.DebugPaintFocusBoxes = true;
        var primary = new FocusNode();
        var unfocusable = new FocusNode(canRequestFocus: false);
        var skipTraversalNode = new FocusNode(skipTraversal: true);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Focus(focusNode: primary, child: new SizedBox(width: 10.0, height: 10.0)),
                    new Focus(focusNode: unfocusable, child: new SizedBox(width: 10.0, height: 10.0)),
                    new Focus(focusNode: skipTraversalNode, child: new SizedBox(width: 10.0, height: 10.0)),
                ])));

        primary.RequestFocus();
        tester.Pump();
        Assert.Null(tester.TakeException());

        WidgetsDebug.DebugPaintFocusBoxes = false;
    }
}
