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

// Dart parity source: cupertino_ui/test/cupertino_focus_halo_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoFocusHaloUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "CupertinoFocusHalo.withRect draws a correct shape")]
    public void CupertinoFocusHaloWithRectDrawsACorrectShape()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var haloKey = new LabeledGlobalKey<State<StatefulWidget>>(null);

        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new CupertinoApp(home: new Center(child: CupertinoFocusHalo.WithRect(
            key: haloKey,
            child: new Focus(focusNode: focusNode, child: new SizedBox(width: 100, height: 50))))));

        Assert.Equal(GetExpectedRectHaloBorder(hasFocus: false), FindBorder(haloKey, tester));

        focusNode.RequestFocus();
        tester.PumpAndSettle();

        Assert.Equal(GetExpectedRectHaloBorder(hasFocus: true), FindBorder(haloKey, tester));
    }

    [Fact(DisplayName = "CupertinoFocusHalo.withRRect draws a correct shape")]
    public void CupertinoFocusHaloWithRRectDrawsACorrectShape()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var haloKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var borderRadius = BorderRadius.All(Radius.Circular(12.0));

        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new CupertinoApp(home: new Center(child: CupertinoFocusHalo.WithRRect(
            key: haloKey,
            borderRadius: borderRadius,
            child: new Focus(focusNode: focusNode, child: new SizedBox(width: 100, height: 50))))));

        Assert.Equal(
            GetExpectedRRectHaloBorder(hasFocus: false, borderRadius: borderRadius),
            FindBorder(haloKey, tester));

        focusNode.RequestFocus();
        tester.PumpAndSettle();

        Assert.Equal(
            GetExpectedRRectHaloBorder(hasFocus: true, borderRadius: borderRadius),
            FindBorder(haloKey, tester));
    }

    [Fact(DisplayName = "CupertinoFocusHalo.withRoundedSuperellipse draws a correct shape")]
    public void CupertinoFocusHaloWithRoundedSuperellipseDrawsACorrectShape()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var haloKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        var borderRadius = BorderRadius.All(Radius.Circular(12.0));

        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new CupertinoApp(home: new Center(child: CupertinoFocusHalo.WithRoundedSuperellipse(
            key: haloKey,
            borderRadius: borderRadius,
            child: new Focus(focusNode: focusNode, child: new SizedBox(width: 100, height: 50))))));

        Assert.Equal(
            GetExpectedSuperellipseHaloBorder(hasFocus: false, borderRadius: borderRadius),
            FindBorder(haloKey, tester));

        focusNode.RequestFocus();
        tester.PumpAndSettle();

        Assert.Equal(
            GetExpectedSuperellipseHaloBorder(hasFocus: true, borderRadius: borderRadius),
            FindBorder(haloKey, tester));
    }

    private static ShapeBorder GetExpectedRectHaloBorder(bool hasFocus) =>
        new RoundedRectangleBorder(side: GetExpectedBorderSide(hasFocus: hasFocus));

    private static ShapeBorder GetExpectedRRectHaloBorder(bool hasFocus, BorderRadius borderRadius)
    {
        return new RoundedRectangleBorder(
            borderRadius: borderRadius,
            side: GetExpectedBorderSide(hasFocus: hasFocus));
    }

    private static ShapeBorder GetExpectedSuperellipseHaloBorder(bool hasFocus, BorderRadius borderRadius)
    {
        return new RoundedSuperellipseBorder(
            borderRadius: borderRadius,
            side: GetExpectedBorderSide(hasFocus: hasFocus));
    }

    private static BorderSide GetExpectedBorderSide(bool hasFocus)
    {
        if (!hasFocus)
        {
            return BorderSide.None;
        }

        return new BorderSide(
            color: HSLColor.FromColor(
                CupertinoColors.ActiveBlue.WithOpacity(CupertinoConstants.CupertinoFocusColorOpacity)).WithLightness(
                    CupertinoConstants.CupertinoFocusColorBrightness).WithSaturation(
                        CupertinoConstants.CupertinoFocusColorSaturation).ToColor(),
            width: 3.5);
    }

    private static ShapeBorder FindBorder(GlobalKey<State<StatefulWidget>> groupKey, FrameworkDartTester tester)
    {
        Finder groupDecoratedBoxFinder = Find.Descendant(
            of: Find.ByKey(groupKey),
            matching: Find.ByType<DecoratedBox>());

        var box = (DecoratedBox)tester.Widget<Widget>(groupDecoratedBoxFinder);
        var decoration = ((ShapeDecoration)box.Decoration);

        return decoration.Shape;
    }
}
