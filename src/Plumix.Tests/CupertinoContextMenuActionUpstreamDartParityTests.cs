using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/context_menu_action_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoContextMenuActionUpstreamDartParityTests : UpstreamDartTestBase
{

    private static readonly FontWeight KDefaultActionWeight = FontWeight.W600;

    private static Widget GetApp(
        Action? onPressed = null,
        bool isDestructiveAction = false,
        bool isDefaultAction = false,
        Brightness? brightness = null)
    {
        var actionKey = new UniqueKey();
        var action = new CupertinoContextMenuAction(
            key: actionKey,
            onPressed: onPressed,
            trailingIcon: CupertinoIcons.Home,
            isDestructiveAction: isDestructiveAction,
            isDefaultAction: isDefaultAction,
            child: new Text("I am a CupertinoContextMenuAction"));

        return new CupertinoApp(
            theme: new CupertinoThemeData(brightness: brightness ?? Brightness.Light),
            home: new CupertinoPageScaffold(child: new Center(child: action)));
    }

    private static TextStyle GetTextStyle(FrameworkDartTester tester)
    {
        Finder finder = Find.Descendant(
            of: Find.ByType<CupertinoContextMenuAction>(),
            matching: Find.ByType<DefaultTextStyle>());
        Finds.OneWidget(finder);
        DefaultTextStyle defaultStyle = tester.Widget<DefaultTextStyle>(finder);
        return defaultStyle.Style;
    }

    [Fact(DisplayName = "textStyle is correct for defaultAction for Brightness.light")]
    public void TextStyleIsCorrectForDefaultActionForBrightnessLight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(GetApp(isDefaultAction: true));
        Assert.Equal(KDefaultActionWeight, GetTextStyle(tester).FontWeight);
        Element context = tester.Element(Find.ByType<CupertinoContextMenuAction>());
        // The dynamic color should have been resolved.
        Assert.Equal(CupertinoColors.Label.ResolveFrom(context), GetTextStyle(tester).Color);
    }

    [Fact(DisplayName = "textStyle is correct for defaultAction for Brightness.dark")]
    public void TextStyleIsCorrectForDefaultActionForBrightnessDark()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/144492.
        tester.PumpWidget(GetApp(isDefaultAction: true, brightness: Brightness.Dark));
        Assert.Equal(KDefaultActionWeight, GetTextStyle(tester).FontWeight);
        Element context = tester.Element(Find.ByType<CupertinoContextMenuAction>());
        // The dynamic color should have been resolved.
        Assert.Equal(CupertinoColors.Label.ResolveFrom(context), GetTextStyle(tester).Color);
    }
}
