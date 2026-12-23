using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Plumix.Cupertino;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/magnifier_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class MagnifierUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly MagnifierController MagnifierControllerValue = new MagnifierController();

    private static readonly Rect ReasonableTextField = Rect.FromLTRB(50, 100, 200, 100);

    private static readonly Offset BasicOffset = new Offset(
        Magnifier.DefaultMagnifierSize.Width / 2,
        Magnifier.StandardVerticalFocalPointShift + Magnifier.DefaultMagnifierSize.Height);

    private Offset GetMagnifierPosition(FrameworkDartTester tester, bool animated = false)
    {
        if (animated)
        {
            AnimatedPositioned animatedPositioned =
                tester.FirstWidget<AnimatedPositioned>(Find.ByType<AnimatedPositioned>());
            return new Offset(animatedPositioned.Left ?? 0, animatedPositioned.Top ?? 0);
        }
        else
        {
            Positioned positioned = tester.FirstWidget<Positioned>(Find.ByType<Positioned>());
            return new Offset(positioned.Left ?? 0, positioned.Top ?? 0);
        }
    }

    private void ShowMagnifier(
        BuildContext context,
        FrameworkDartTester tester,
        ValueNotifier<MagnifierInfo> magnifierInfo)
    {
        Task magnifierShown = MagnifierControllerValue.Show(
            context: context,
            builder: _ => new TextMagnifier(magnifierInfo: magnifierInfo));

        SchedulerBinding.Instance.ScheduleFrame();
        tester.PumpAndSettle();

        // Verify that the magnifier is shown.
        Assert.True(magnifierShown.IsCompletedSuccessfully);
    }

    public override void Dispose()
    {
        MagnifierControllerValue.RemoveFromOverlay();
        MagnifierControllerValue.AnimationController = null;
        base.Dispose();
    }

    [Fact(DisplayName = "adaptiveMagnifierControllerBuilder should return a TextEditingMagnifier on Android")]
    public void AdaptiveMagnifierControllerBuilderShouldReturnATextEditingMagnifierOnAndroid()
    {
        using IDisposable variant = TargetPlatformVariant.Override(TargetPlatform.Android);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierPositioner = new ValueNotifier<MagnifierInfo>(MagnifierInfo.Empty);
        AddTearDown(() => magnifierPositioner.Dispose());

        Widget? builtWidget = TextMagnifier.AdaptiveMagnifierConfiguration.MagnifierBuilder(
            context,
            new MagnifierController(),
            magnifierPositioner);

        Assert.IsAssignableFrom<TextMagnifier>(builtWidget);
    }

    [Fact(DisplayName = "adaptiveMagnifierControllerBuilder should return a CupertinoMagnifier on iOS")]
    public void AdaptiveMagnifierControllerBuilderShouldReturnACupertinoMagnifierOnIOS()
    {
        using IDisposable variant = TargetPlatformVariant.Override(TargetPlatform.IOS);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierPositioner = new ValueNotifier<MagnifierInfo>(MagnifierInfo.Empty);
        AddTearDown(() => magnifierPositioner.Dispose());

        Widget? builtWidget = TextMagnifier.AdaptiveMagnifierConfiguration.MagnifierBuilder(
            context,
            new MagnifierController(),
            magnifierPositioner);

        Assert.IsAssignableFrom<CupertinoTextMagnifier>(builtWidget);
    }

    [Theory(DisplayName = "adaptiveMagnifierControllerBuilder should return null on all platforms not Android, iOS")]
    [InlineData(TargetPlatform.Fuchsia)]
    [InlineData(TargetPlatform.Linux)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void AdaptiveMagnifierControllerBuilderShouldReturnNullOnAllPlatformsNotAndroidIOS(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierPositioner = new ValueNotifier<MagnifierInfo>(MagnifierInfo.Empty);
        AddTearDown(() => magnifierPositioner.Dispose());

        Widget? builtWidget = TextMagnifier.AdaptiveMagnifierConfiguration.MagnifierBuilder(
            context,
            new MagnifierController(),
            magnifierPositioner);

        Assert.Null(builtWidget);
    }

    [Fact(DisplayName = "magnifier position should never move outside the right bounds of the editing line")]
    public void MagnifierPositionShouldNeverMoveOutsideTheRightBoundsOfTheEditingLine()
    {
        using FrameworkDartTester tester = CreateTester();
        const double gestureOutsideLine = 100;

        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        ValueNotifier<MagnifierInfo> magnifierPositioner = null!;
        AddTearDown(() => magnifierPositioner.Dispose());

        ShowMagnifier(
            context,
            tester,
            magnifierPositioner = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
                CurrentLineBoundaries: ReasonableTextField,
                // Inflate these two to make sure we're bounding on the
                // current line boundaries, not anything else.
                FieldBounds: ReasonableTextField.Inflate(gestureOutsideLine),
                CaretRect: ReasonableTextField.Inflate(gestureOutsideLine),
                // The tap position is far out of the right side of the app.
                GlobalGesturePosition: new Offset(ReasonableTextField.Right + gestureOutsideLine, 0))));

        // Should be less than the right edge, since we have padding.
        Assert.True(GetMagnifierPosition(tester).Dx <= ReasonableTextField.Right);
    }

    [Fact(DisplayName = "magnifier position should never move outside the left bounds of the editing line")]
    public void MagnifierPositionShouldNeverMoveOutsideTheLeftBoundsOfTheEditingLine()
    {
        using FrameworkDartTester tester = CreateTester();
        const double gestureOutsideLine = 100;

        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        ValueNotifier<MagnifierInfo> magnifierPositioner = null!;
        AddTearDown(() => magnifierPositioner.Dispose());

        ShowMagnifier(
            context,
            tester,
            magnifierPositioner = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
                CurrentLineBoundaries: ReasonableTextField,
                // Inflate these two to make sure we're bounding on the
                // current line boundaries, not anything else.
                FieldBounds: ReasonableTextField.Inflate(gestureOutsideLine),
                CaretRect: ReasonableTextField.Inflate(gestureOutsideLine),
                // The tap position is far out of the left side of the app.
                GlobalGesturePosition: new Offset(ReasonableTextField.Left - gestureOutsideLine, 0))));

        Assert.True(GetMagnifierPosition(tester).Dx + BasicOffset.Dx >= ReasonableTextField.Left);
    }

    [Fact(DisplayName = "magnifier position should position vertically at the center of the line")]
    public void MagnifierPositionShouldPositionVerticallyAtTheCenterOfTheLine()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        ValueNotifier<MagnifierInfo> magnifierPositioner = null!;
        AddTearDown(() => magnifierPositioner.Dispose());

        ShowMagnifier(
            context,
            tester,
            magnifierPositioner = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
                CurrentLineBoundaries: ReasonableTextField,
                FieldBounds: ReasonableTextField,
                CaretRect: ReasonableTextField,
                GlobalGesturePosition: ReasonableTextField.Center)));

        Assert.Equal(ReasonableTextField.Center.Dy - BasicOffset.Dy, GetMagnifierPosition(tester).Dy);
    }

    [Fact(DisplayName = "magnifier position should reposition vertically if mashed against the ceiling")]
    public void MagnifierPositionShouldRepositionVerticallyIfMashedAgainstTheCeiling()
    {
        using FrameworkDartTester tester = CreateTester();
        var topOfScreenTextFieldRect = Rect.FromPoints(Offset.Zero, new Offset(200, 0));

        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        ValueNotifier<MagnifierInfo> magnifierPositioner = null!;
        AddTearDown(() => magnifierPositioner.Dispose());

        ShowMagnifier(
            context,
            tester,
            magnifierPositioner = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
                CurrentLineBoundaries: topOfScreenTextFieldRect,
                FieldBounds: topOfScreenTextFieldRect,
                CaretRect: topOfScreenTextFieldRect,
                GlobalGesturePosition: topOfScreenTextFieldRect.TopCenter)));

        Assert.True(GetMagnifierPosition(tester).Dy >= 0);
    }

    private Offset GetMagnifierAdditionalFocalPoint(FrameworkDartTester tester)
    {
        Magnifier magnifier = tester.FirstWidget<Magnifier>(Find.ByType<Magnifier>());
        return magnifier.AdditionalFocalPointOffset;
    }

    [Fact(DisplayName = "magnifier focal point should shift focal point so that the lens sees nothing out of bounds")]
    public void MagnifierFocalPointShouldShiftFocalPointSoThatTheLensSeesNothingOutOfBounds()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        ValueNotifier<MagnifierInfo> magnifierPositioner = null!;
        AddTearDown(() => magnifierPositioner.Dispose());

        ShowMagnifier(
            context,
            tester,
            magnifierPositioner = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
                CurrentLineBoundaries: ReasonableTextField,
                FieldBounds: ReasonableTextField,
                CaretRect: ReasonableTextField,
                // Gesture on the far right of the magnifier.
                GlobalGesturePosition: ReasonableTextField.TopLeft)));

        Assert.True(GetMagnifierAdditionalFocalPoint(tester).Dx < ReasonableTextField.Left);
    }

    [Fact(
        DisplayName = "magnifier focal point focal point should shift if mashed against the top to always point "
            + "to text")]
    public void MagnifierFocalPointFocalPointShouldShiftIfMashedAgainstTheTopToAlwaysPointToText()
    {
        using FrameworkDartTester tester = CreateTester();
        var topOfScreenTextFieldRect = Rect.FromPoints(Offset.Zero, new Offset(200, 0));

        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        ValueNotifier<MagnifierInfo> magnifierPositioner = null!;
        AddTearDown(() => magnifierPositioner.Dispose());

        ShowMagnifier(
            context,
            tester,
            magnifierPositioner = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
                CurrentLineBoundaries: topOfScreenTextFieldRect,
                FieldBounds: topOfScreenTextFieldRect,
                CaretRect: topOfScreenTextFieldRect,
                GlobalGesturePosition: topOfScreenTextFieldRect.TopCenter)));

        Assert.True(GetMagnifierAdditionalFocalPoint(tester).Dy < 0);
    }

    private bool GetIsAnimated(FrameworkDartTester tester)
    {
        AnimatedPositioned animatedPositioned =
            tester.FirstWidget<AnimatedPositioned>(Find.ByType<AnimatedPositioned>());
        return animatedPositioned.Duration.CompareTo(TimeSpan.Zero) != 0;
    }

    [Fact(DisplayName = "magnifier animation state should not be animated on the initial state")]
    public void MagnifierAnimationStateShouldNotBeAnimatedOnTheInitialState()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        ValueNotifier<MagnifierInfo> magnifierInfo = null!;
        AddTearDown(() => magnifierInfo.Dispose());

        ShowMagnifier(
            context,
            tester,
            magnifierInfo = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
                CurrentLineBoundaries: ReasonableTextField,
                FieldBounds: ReasonableTextField,
                CaretRect: ReasonableTextField,
                GlobalGesturePosition: ReasonableTextField.Center)));

        Assert.False(GetIsAnimated(tester));
    }

    [Fact(DisplayName = "magnifier animation state should not be animated on horizontal shifts")]
    public void MagnifierAnimationStateShouldNotBeAnimatedOnHorizontalShifts()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierPositioner = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField,
            FieldBounds: ReasonableTextField,
            CaretRect: ReasonableTextField,
            GlobalGesturePosition: ReasonableTextField.Center));
        AddTearDown(() => magnifierPositioner.Dispose());

        ShowMagnifier(context, tester, magnifierPositioner);

        // New position has a horizontal shift.
        magnifierPositioner.Value = new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField,
            FieldBounds: ReasonableTextField,
            CaretRect: ReasonableTextField,
            GlobalGesturePosition: ReasonableTextField.Center + new Offset(200, 0));
        tester.PumpAndSettle();

        Assert.False(GetIsAnimated(tester));
    }

    [Fact(DisplayName = "magnifier animation state should be animated on vertical shifts")]
    public void MagnifierAnimationStateShouldBeAnimatedOnVerticalShifts()
    {
        using FrameworkDartTester tester = CreateTester();
        var verticalShift = new Offset(0, 200);

        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierPositioner = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField,
            FieldBounds: ReasonableTextField,
            CaretRect: ReasonableTextField,
            GlobalGesturePosition: ReasonableTextField.Center));
        AddTearDown(() => magnifierPositioner.Dispose());

        ShowMagnifier(context, tester, magnifierPositioner);

        // New position has a vertical shift.
        magnifierPositioner.Value = new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField.Shift(verticalShift),
            FieldBounds: Rect.FromPoints(
                ReasonableTextField.TopLeft,
                ReasonableTextField.BottomRight + verticalShift),
            CaretRect: ReasonableTextField.Shift(verticalShift),
            GlobalGesturePosition: ReasonableTextField.Center + verticalShift);

        tester.Pump();
        Assert.True(GetIsAnimated(tester));
    }

    [Fact(DisplayName = "magnifier animation state should stop being animated when timer is up")]
    public void MagnifierAnimationStateShouldStopBeingAnimatedWhenTimerIsUp()
    {
        using FrameworkDartTester tester = CreateTester();
        var verticalShift = new Offset(0, 200);

        tester.PumpWidget(new MaterialApp(home: new Placeholder()));

        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierPositioner = new ValueNotifier<MagnifierInfo>(new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField,
            FieldBounds: ReasonableTextField,
            CaretRect: ReasonableTextField,
            GlobalGesturePosition: ReasonableTextField.Center));
        AddTearDown(() => magnifierPositioner.Dispose());

        ShowMagnifier(context, tester, magnifierPositioner);

        // New position has a vertical shift.
        magnifierPositioner.Value = new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField.Shift(verticalShift),
            FieldBounds: Rect.FromPoints(
                ReasonableTextField.TopLeft,
                ReasonableTextField.BottomRight + verticalShift),
            CaretRect: ReasonableTextField.Shift(verticalShift),
            GlobalGesturePosition: ReasonableTextField.Center + verticalShift);

        tester.Pump();
        Assert.True(GetIsAnimated(tester));
        tester.Pump(TextMagnifier.JumpBetweenLinesAnimationDuration + TimeSpan.FromSeconds(2));
        Assert.False(GetIsAnimated(tester));
    }
}
