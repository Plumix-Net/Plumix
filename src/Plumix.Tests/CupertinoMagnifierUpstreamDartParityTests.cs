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

// Dart parity source: cupertino_ui/test/magnifier_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoMagnifierUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Offset BasicOffset = new(
        CupertinoMagnifier.DefaultSize.Width / 2,
        CupertinoMagnifier.DefaultSize.Height - CupertinoMagnifier.MagnifierAboveFocalPoint);

    private static readonly Rect ReasonableTextField = Rect.FromLTRB(0, 100, 200, 200);

    private static readonly MagnifierController MagnifierController = new();

    private static void ShowCupertinoMagnifier(
        BuildContext context,
        FrameworkDartTester tester,
        ValueNotifier<MagnifierInfo> magnifierInfo)
    {
        MagnifierController.Show(
            context: context,
            builder: _ => new CupertinoTextMagnifier(controller: MagnifierController, magnifierInfo: magnifierInfo));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(2));
    }

    private void TearDown1()
    {
        MagnifierController.RemoveFromOverlay();
    }

    private static Offset GetMagnifierPosition(FrameworkDartTester tester)
    {
        AnimatedPositioned animatedPositioned = tester.FirstWidget<AnimatedPositioned>(
            Find.ByType<AnimatedPositioned>());
        return new Offset(animatedPositioned.Left ?? 0.0, animatedPositioned.Top ?? 0.0);
    }

    [Fact(DisplayName = "should never horizontally be outside of Screen Padding")]
    public void ShouldNeverHorizontallyBeOutsideOfScreenPadding()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(color: Color.FromARGB(7, 0, 129, 90), home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierInfo = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField,
            FieldBounds: ReasonableTextField,
            CaretRect: ReasonableTextField,
            GlobalGesturePosition: new Offset(MediaQuery.SizeOf(context).Width + 100, 0)));
        AddTearDown(() => magnifierInfo.Dispose());
        ShowCupertinoMagnifier(context, tester, magnifierInfo);

        // Should be less than the right edge, since we have padding.
        Assert.True(GetMagnifierPosition(tester).Dx < MediaQuery.SizeOf(context).Width);
    }

    [Fact(DisplayName = "should have some vertical drag")]
    public void ShouldHaveSomeVerticalDrag()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        double dragPositionBelowTextField = ReasonableTextField.Center.Dy + 30;

        tester.PumpWidget(new CupertinoApp(color: Color.FromARGB(7, 0, 129, 90), home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierInfo = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField,
            FieldBounds: ReasonableTextField,
            CaretRect: ReasonableTextField,
            GlobalGesturePosition: new Offset(MediaQuery.SizeOf(context).Width / 2, dragPositionBelowTextField)));
        AddTearDown(() => magnifierInfo.Dispose());
        ShowCupertinoMagnifier(context, tester, magnifierInfo);

        // The magnifier Y should be greater than the text field, since we "dragged" it down.
        Assert.True(GetMagnifierPosition(tester).Dy + BasicOffset.Dy > ReasonableTextField.Center.Dy);
        Assert.True(GetMagnifierPosition(tester).Dy + BasicOffset.Dy < dragPositionBelowTextField);
    }

    [Fact(DisplayName = "should hide if gesture is far below the text field")]
    public void ShouldHideIfGestureIsFarBelowTheTextField()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(color: Color.FromARGB(7, 0, 129, 90), home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierInfo = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField,
            FieldBounds: ReasonableTextField,
            CaretRect: ReasonableTextField,
            GlobalGesturePosition: new Offset(MediaQuery.SizeOf(context).Width / 2, ReasonableTextField.Top)));
        AddTearDown(() => magnifierInfo.Dispose());

        // Show the magnifier initially, so that we get it in a not hidden state.
        ShowCupertinoMagnifier(context, tester, magnifierInfo);

        // Move the gesture to one that should hide it.
        magnifierInfo.Value = new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField,
            FieldBounds: ReasonableTextField,
            CaretRect: ReasonableTextField,
            GlobalGesturePosition: magnifierInfo.Value.GlobalGesturePosition + new Offset(0, 100));
        tester.PumpAndSettle();

        Assert.False(MagnifierController.Shown);
        Assert.NotNull(MagnifierController.OverlayEntry);
    }

    [Fact(DisplayName = "should re-show if gesture moves back up")]
    public void ShouldReShowIfGestureMovesBackUp()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(color: Color.FromARGB(7, 0, 129, 90), home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierInfo = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField,
            FieldBounds: ReasonableTextField,
            CaretRect: ReasonableTextField,
            GlobalGesturePosition: new Offset(MediaQuery.SizeOf(context).Width / 2, ReasonableTextField.Top)));
        AddTearDown(() => magnifierInfo.Dispose());

        // Show the magnifier initially, so that we get it in a not hidden state.
        ShowCupertinoMagnifier(context, tester, magnifierInfo);

        // Move the gesture to one that should hide it.
        magnifierInfo.Value = new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField,
            FieldBounds: ReasonableTextField,
            CaretRect: ReasonableTextField,
            GlobalGesturePosition: magnifierInfo.Value.GlobalGesturePosition + new Offset(0, 100));
        tester.PumpAndSettle();

        Assert.False(MagnifierController.Shown);
        Assert.NotNull(MagnifierController.OverlayEntry);

        // Return the gesture to one that shows it.
        magnifierInfo.Value = new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField,
            FieldBounds: ReasonableTextField,
            CaretRect: ReasonableTextField,
            GlobalGesturePosition: new Offset(MediaQuery.SizeOf(context).Width / 2, ReasonableTextField.Top));
        tester.PumpAndSettle();

        Assert.True(MagnifierController.Shown);
        Assert.NotNull(MagnifierController.OverlayEntry);
    }

    [DebugOnlyFact(DisplayName = "Throws assertion error when magnificationScale is zero")]
    public void ThrowsAssertionErrorWhenMagnificationScaleIsZero()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(
            () => new CupertinoPageScaffold(child: new CupertinoMagnifier(magnificationScale: 0)));
    }

    [DebugOnlyFact(DisplayName = "Throws assertion error when magnificationScale is negative")]
    public void ThrowsAssertionErrorWhenMagnificationScaleIsNegative()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(
            () => new CupertinoPageScaffold(child: new CupertinoMagnifier(magnificationScale: -1.0)));
    }

    [Fact(DisplayName = "CupertinoMagnifier magnification scale defaults to 1")]
    public void CupertinoMagnifierMagnificationScaleDefaultsTo1()
    {
        AddTearDown(TearDown1);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new CupertinoMagnifier())));

        RawMagnifier value1 = Assert.IsAssignableFrom<RawMagnifier>(tester.Widget<Widget>(Find.ByType<RawMagnifier>()));
        Assert.Equal(1.0, value1.MagnificationScale);
    }
}
