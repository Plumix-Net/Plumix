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

// Dart parity source: cupertino_ui/test/radio_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoRadioUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Show a checkmark when useCheckmarkStyle is true")]
    public void ShowACheckmarkWhenUseCheckmarkStyleIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoRadio<int>(
            value: 1,
            groupValue: 1,
            onChanged: _ => { }))));
        tester.PumpAndSettle();

        // Has no checkmark when useCheckmarkStyle is false
        PaintAssert.DoesNotPaint(
            tester.FirstRenderObject<RenderBox>(Find.ByType<CupertinoRadio<int>>()),
            PaintPattern.Paints
                .Path());

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoRadio<int>(
            value: 1,
            groupValue: 2,
            useCheckmarkStyle: true,
            onChanged: _ => { }))));
        tester.PumpAndSettle();

        // Has no checkmark when group value doesn't match the value
        PaintAssert.DoesNotPaint(
            tester.FirstRenderObject<RenderBox>(Find.ByType<CupertinoRadio<int>>()),
            PaintPattern.Paints
                .Path());

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoRadio<int>(
            value: 1,
            groupValue: 1,
            useCheckmarkStyle: true,
            onChanged: _ => { }))));
        tester.PumpAndSettle();

        // Draws a path to show the checkmark when toggled on
        PaintAssert.Paints(
            tester.FirstRenderObject<RenderBox>(Find.ByType<CupertinoRadio<int>>()),
            PaintPattern.Paints
                .Path());
    }

    [Fact(DisplayName = "Radio is slightly darkened when pressed in light mode")]
    public void RadioIsSlightlyDarkenedWhenPressedInLightMode()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeInnerColor = new Color(0xffffffff);
        var activeOuterColor = new Color(0xff007aff);
        var inactiveBorderColor = new Color(0xffd1d1d6);
        var inactiveOuterColor = new Color(0xffffffff);
        double innerRadius = 2.975;
        double outerRadius = 7.0;
        var pressedShadowColor = new Color(0x26ffffff);

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoRadio<int>(
            value: 1,
            groupValue: 2,
            onChanged: _ => { }))));

        TestGesture gesture1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<CupertinoRadio<int>>()),
            PointerDeviceKind.Touch);
        tester.Pump();

        PaintAssert.Paints(
            Find.ByType<CupertinoRadio<int>>(),
            PaintPattern.Paints
                .Circle(radius: outerRadius, style: PaintingStyle.Fill, color: inactiveOuterColor)
                .Circle(radius: outerRadius, style: PaintingStyle.Fill, color: pressedShadowColor)
                .Circle(radius: outerRadius, style: PaintingStyle.Stroke, color: inactiveBorderColor));

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoRadio<int>(
            value: 2,
            groupValue: 2,
            onChanged: _ => { }))));

        TestGesture gesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByType<CupertinoRadio<int>>()),
            PointerDeviceKind.Touch);
        tester.Pump();

        PaintAssert.Paints(
            Find.ByType<CupertinoRadio<int>>(),
            PaintPattern.Paints
                .Circle(radius: outerRadius, style: PaintingStyle.Fill, color: activeOuterColor)
                .Circle(radius: outerRadius, style: PaintingStyle.Fill, color: pressedShadowColor)
                .Circle(radius: innerRadius, style: PaintingStyle.Fill, color: activeInnerColor));

        // Finish gestures to release resources.
        gesture1.Up();
        gesture2.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "Radio is slightly lightened when pressed in dark mode")]
    public void RadioIsSlightlyLightenedWhenPressedInDarkMode()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeInnerColor = new Color(0xffffffff);
        var activeOuterColor = new Color(0xff007aff);
        var inactiveBorderColor = new Color(0x40000000);
        double innerRadius = 2.975;
        double outerRadius = 7.0;
        var pressedShadowColor = new Color(0x26ffffff);

        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Dark),
            home: new Center(child: new CupertinoRadio<int>(value: 1, groupValue: 2, onChanged: _ => { }))));

        TestGesture gesture1 = tester.StartGesture(
            tester.GetCenter(Find.ByType<CupertinoRadio<int>>()),
            PointerDeviceKind.Touch);
        tester.Pump();

        PaintAssert.Paints(
            Find.ByType<CupertinoRadio<int>>(),
            PaintPattern.Paints
                .Path()
                .Circle(radius: outerRadius, style: PaintingStyle.Fill, color: pressedShadowColor)
                .Circle(radius: outerRadius, style: PaintingStyle.Stroke, color: inactiveBorderColor));

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoRadio<int>(
            value: 2,
            groupValue: 2,
            onChanged: _ => { }))));

        TestGesture gesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByType<CupertinoRadio<int>>()),
            PointerDeviceKind.Touch);
        tester.Pump();

        PaintAssert.Paints(
            Find.ByType<CupertinoRadio<int>>(),
            PaintPattern.Paints
                .Circle(radius: outerRadius, style: PaintingStyle.Fill, color: activeOuterColor)
                .Circle(radius: outerRadius, style: PaintingStyle.Fill, color: pressedShadowColor)
                .Circle(radius: innerRadius, style: PaintingStyle.Fill, color: activeInnerColor));

        // Finish gestures to release resources.
        gesture1.Up();
        gesture2.Up();
        tester.Pump();
    }

    [Fact(DisplayName = "Radio is focusable and has correct focus colors")]
    public void RadioIsFocusableAndHasCorrectFocusColors()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeInnerColor = new Color(0xffffffff);
        var activeOuterColor = new Color(0xff007aff);
        Color defaultFocusColor = HSLColor.FromColor(
            CupertinoColors.ActiveBlue.WithOpacity(CupertinoConstants.CupertinoFocusColorOpacity)).WithLightness(
                CupertinoConstants.CupertinoFocusColorBrightness).WithSaturation(
                    CupertinoConstants.CupertinoFocusColorSaturation).ToColor();
        double innerRadius = 2.975;
        double outerRadius = 7.0;
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var node = new FocusNode();
        AddTearDown(() => node.Dispose());

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoRadio<int>(
            value: 1,
            groupValue: 1,
            onChanged: _ => { },
            focusNode: node,
            autofocus: true))));

        tester.Pump();
        Assert.True(node.HasPrimaryFocus);
        PaintAssert.Paints(
            Find.ByType<CupertinoRadio<int>>(),
            PaintPattern.Paints
                .Circle(radius: outerRadius, style: PaintingStyle.Fill, color: activeOuterColor)
                .Circle(radius: innerRadius, style: PaintingStyle.Fill, color: activeInnerColor)
                .Circle(strokeWidth: 3.0, style: PaintingStyle.Stroke, color: defaultFocusColor));
    }

    [Fact(DisplayName = "Radio can configure a focus color")]
    public void RadioCanConfigureAFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeInnerColor = new Color(0xffffffff);
        var activeOuterColor = new Color(0xff007aff);
        var focusColor = new Color(0x0000000A);
        double innerRadius = 2.975;
        double outerRadius = 7.0;
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var node = new FocusNode();
        AddTearDown(() => node.Dispose());

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoRadio<int>(
            value: 1,
            groupValue: 1,
            onChanged: _ => { },
            focusColor: focusColor,
            focusNode: node,
            autofocus: true))));

        tester.Pump();
        Assert.True(node.HasPrimaryFocus);
        PaintAssert.Paints(
            Find.ByType<CupertinoRadio<int>>(),
            PaintPattern.Paints
                .Circle(radius: outerRadius, style: PaintingStyle.Fill, color: activeOuterColor)
                .Circle(radius: innerRadius, style: PaintingStyle.Fill, color: activeInnerColor)
                .Circle(strokeWidth: 3.0, style: PaintingStyle.Stroke, color: focusColor));
    }

    [Fact(DisplayName = "Unselected radio should be vocalized via hint on iOS/macOS platform")]
    public void UnselectedRadioShouldBeVocalizedViaHintOnIOSMacOSPlatform()
    {
        using FrameworkDartTester tester = CreateTester();
        WidgetsLocalizations localizations = new DefaultWidgetsLocalizations();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoRadio<int>(
            value: 2,
            groupValue: 1,
            onChanged: _ => { }))));

        SemanticsNode semanticNode = tester.GetSemantics(Find.ByType<Focus>().Last);
        if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS)
        {
            Assert.Equal(localizations.RadioButtonUnselectedLabel, semanticNode.Hint);
        }
        else
        {
            Assert.True(string.IsNullOrEmpty(semanticNode.Hint));
        }
    }

    [Fact(DisplayName = "Selected radio should be vocalized via the selected flag on all platforms")]
    public void SelectedRadioShouldBeVocalizedViaTheSelectedFlagOnAllPlatforms()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoRadio<int>(
            value: 1,
            groupValue: 1,
            onChanged: _ => { }))));

        SemanticsNode semanticNode = tester.GetSemantics(Find.ByType<Focus>().Last);
        // Radio semantics should not have hint.
        Assert.True(string.IsNullOrEmpty(semanticNode.Hint));
    }

    [Fact(DisplayName = "CupertinoRadio does not crash at zero area")]
    public void CupertinoRadioDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(home: new Center(child: SizedBox.Shrink(child: new CupertinoRadio<bool>(value: false)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoRadio<bool>>()));
    }
}
