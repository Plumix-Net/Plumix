using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Plumix.Cupertino;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/magnifier_test.dart (material_ui 1.14.0)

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
            builder: _ => new TextMagnifier(controller: MagnifierControllerValue, magnifierInfo: magnifierInfo));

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
        // Close enough to the line that the magnifier is still shown.
        const double gestureOutsideLine = 20;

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
                // The tap position is past the right end of the line.
                GlobalGesturePosition: new Offset(ReasonableTextField.Right + gestureOutsideLine, 0))));

        Finds.OneWidget(Find.ByType<Magnifier>());
        // The gesture is past the end of the line, but the magnifier is clamped
        // so that its center stays at the end of the line.
        Near(ReasonableTextField.Right, GetMagnifierPosition(tester).Dx + BasicOffset.Dx);
    }

    [Fact(DisplayName = "magnifier position should never move outside the left bounds of the editing line")]
    public void MagnifierPositionShouldNeverMoveOutsideTheLeftBoundsOfTheEditingLine()
    {
        using FrameworkDartTester tester = CreateTester();
        // Close enough to the line that the magnifier is still shown.
        const double gestureOutsideLine = 20;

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
                // The tap position is past the left end of the line.
                GlobalGesturePosition: new Offset(ReasonableTextField.Left - gestureOutsideLine, 0))));

        Finds.OneWidget(Find.ByType<Magnifier>());
        // The gesture is past the start of the line, but the magnifier is
        // clamped so that its center stays at the start of the line.
        Near(ReasonableTextField.Left, GetMagnifierPosition(tester).Dx + BasicOffset.Dx);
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

        // New position has a horizontal shift, staying on the line so that the
        // magnifier is still shown.
        magnifierPositioner.Value = new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField,
            FieldBounds: ReasonableTextField,
            CaretRect: ReasonableTextField,
            GlobalGesturePosition: ReasonableTextField.CenterRight);
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByType<Magnifier>());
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

    // Regression tests for https://github.com/flutter/flutter/issues/159230.

    // Within half of the magnified content's width from the line, which is (77.37 / 2) / 1.25 ≈ 30.9.
    private const double CloseToLine = 20;

    // Further than half of the magnified content's width from the line.
    private const double FarFromLine = 100;

    private static MagnifierInfo InfoWithGestureAt(double dx) => new(
        CurrentLineBoundaries: ReasonableTextField,
        FieldBounds: ReasonableTextField.Inflate(FarFromLine * 2),
        CaretRect: ReasonableTextField,
        GlobalGesturePosition: new Offset(dx, ReasonableTextField.Center.Dy));

    private static MagnifierInfo InfoOnLineBelow(double dx)
    {
        var lineShift = new Offset(0, 50);
        return new MagnifierInfo(
            CurrentLineBoundaries: ReasonableTextField.Shift(lineShift),
            FieldBounds: ReasonableTextField.Inflate(FarFromLine * 2),
            CaretRect: ReasonableTextField.Shift(lineShift),
            GlobalGesturePosition: new Offset(dx, ReasonableTextField.Center.Dy + lineShift.Dy));
    }

    private static TimeSpan GetPositionAnimationDuration(FrameworkDartTester tester) =>
        tester.FirstWidget<AnimatedPositioned>(Find.ByType<AnimatedPositioned>()).Duration;

    /// <summary>Pumps a placeholder app with a magnifier whose gesture is at <paramref name="dx"/>.</summary>
    private ValueNotifier<MagnifierInfo> ShowMagnifierAt(FrameworkDartTester tester, double dx)
    {
        tester.PumpWidget(new MaterialApp(home: new Placeholder()));
        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierInfo = new ValueNotifier<MagnifierInfo>(InfoWithGestureAt(dx));
        AddTearDown(magnifierInfo.Dispose);

        ShowMagnifier(context, tester, magnifierInfo);
        return magnifierInfo;
    }

    [Fact(DisplayName = "visibility should be shown when the gesture is close to either end of the line")]
    public void VisibilityShouldBeShownWhenTheGestureIsCloseToEitherEndOfTheLine()
    {
        using FrameworkDartTester tester = CreateTester();
        ValueNotifier<MagnifierInfo> magnifierInfo =
            ShowMagnifierAt(tester, ReasonableTextField.Right + CloseToLine);
        Finds.OneWidget(Find.ByType<Magnifier>());

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Left - CloseToLine);
        tester.Pump();
        Finds.OneWidget(Find.ByType<Magnifier>());
    }

    [Theory(DisplayName = "visibility should be hidden when the gesture is far past the right or left end of the line")]
    [InlineData(true)]
    [InlineData(false)]
    public void VisibilityShouldBeHiddenWhenTheGestureIsFarPastAnEndOfTheLine(bool right)
    {
        using FrameworkDartTester tester = CreateTester();
        ShowMagnifierAt(
            tester,
            right ? ReasonableTextField.Right + FarFromLine : ReasonableTextField.Left - FarFromLine);

        Finds.OneWidget(Find.ByType<TextMagnifier>());
        Finds.Nothing(Find.ByType<Magnifier>());
    }

    [Fact(DisplayName =
        "visibility should hide at half of the magnified content width past either end of the line")]
    public void VisibilityShouldHideAtHalfOfTheMagnifiedContentWidthPastEitherEndOfTheLine()
    {
        using FrameworkDartTester tester = CreateTester();
        // Half of the magnified content's width, (77.37 / 2) / 1.25.
        double hideDistance = Magnifier.DefaultMagnifierSize.Width / 2 / 1.25;
        const double margin = 0.5;

        ValueNotifier<MagnifierInfo> magnifierInfo =
            ShowMagnifierAt(tester, ReasonableTextField.Right + hideDistance - margin);
        Finds.OneWidget(Find.ByType<Magnifier>());

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Right + hideDistance + margin);
        tester.Pump();
        Finds.Nothing(Find.ByType<Magnifier>());

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Left - hideDistance + margin);
        tester.Pump();
        Finds.OneWidget(Find.ByType<Magnifier>());

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Left - hideDistance - margin);
        tester.Pump();
        Finds.Nothing(Find.ByType<Magnifier>());
    }

    [Fact(DisplayName = "visibility should update the controller when hiding and reappearing")]
    public void VisibilityShouldUpdateTheControllerWhenHidingAndReappearing()
    {
        using FrameworkDartTester tester = CreateTester();
        ValueNotifier<MagnifierInfo> magnifierInfo = ShowMagnifierAt(tester, ReasonableTextField.Center.Dx);
        Assert.True(MagnifierControllerValue.Shown);

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Right + FarFromLine);
        tester.Pump();
        // Hidden, but still in the overlay so that it can reappear.
        Assert.False(MagnifierControllerValue.Shown);
        Assert.NotNull(MagnifierControllerValue.OverlayEntry);

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Right);
        tester.Pump();
        Assert.True(MagnifierControllerValue.Shown);
    }

    [Fact(DisplayName = "visibility should hide and reappear as the gesture leaves and returns to the line")]
    public void VisibilityShouldHideAndReappearAsTheGestureLeavesAndReturnsToTheLine()
    {
        using FrameworkDartTester tester = CreateTester();
        ValueNotifier<MagnifierInfo> magnifierInfo = ShowMagnifierAt(tester, ReasonableTextField.Center.Dx);
        Finds.OneWidget(Find.ByType<Magnifier>());

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Right + FarFromLine);
        tester.Pump();
        Finds.Nothing(Find.ByType<Magnifier>());

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Right);
        tester.Pump();
        Finds.OneWidget(Find.ByType<Magnifier>());
        // The magnifier tracks the gesture again.
        Near(ReasonableTextField.Right, GetMagnifierPosition(tester, animated: true).Dx + BasicOffset.Dx);
    }

    [Fact(DisplayName = "visibility should not animate when reappearing on a different line")]
    public void VisibilityShouldNotAnimateWhenReappearingOnADifferentLine()
    {
        using FrameworkDartTester tester = CreateTester();
        ValueNotifier<MagnifierInfo> magnifierInfo = ShowMagnifierAt(tester, ReasonableTextField.Center.Dx);
        Finds.OneWidget(Find.ByType<Magnifier>());

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Right + FarFromLine);
        tester.Pump();
        Finds.Nothing(Find.ByType<Magnifier>());

        // Come back to a line further down.
        magnifierInfo.Value = InfoOnLineBelow(ReasonableTextField.Center.Dx);
        tester.Pump();

        Finds.OneWidget(Find.ByType<Magnifier>());
        Assert.Equal(TimeSpan.Zero, GetPositionAnimationDuration(tester));
    }

    [Fact(DisplayName = "visibility should stop animating a jump between lines when hidden")]
    public void VisibilityShouldStopAnimatingAJumpBetweenLinesWhenHidden()
    {
        using FrameworkDartTester tester = CreateTester();
        ValueNotifier<MagnifierInfo> magnifierInfo = ShowMagnifierAt(tester, ReasonableTextField.Center.Dx);

        // Jump to the line below, which animates.
        magnifierInfo.Value = InfoOnLineBelow(ReasonableTextField.Center.Dx);
        tester.Pump();
        Assert.Equal(TextMagnifier.JumpBetweenLinesAnimationDuration, GetPositionAnimationDuration(tester));

        // Hide and come back on the same line before the jump animation is over.
        magnifierInfo.Value = InfoOnLineBelow(ReasonableTextField.Right + FarFromLine);
        tester.Pump();
        Finds.Nothing(Find.ByType<Magnifier>());

        magnifierInfo.Value = InfoOnLineBelow(ReasonableTextField.Center.Dx);
        tester.Pump();
        Finds.OneWidget(Find.ByType<Magnifier>());
        Assert.Equal(TimeSpan.Zero, GetPositionAnimationDuration(tester));
    }

    [Fact(DisplayName = "visibility should hide when hidden through the controller")]
    public void VisibilityShouldHideWhenHiddenThroughTheController()
    {
        using FrameworkDartTester tester = CreateTester();
        ValueNotifier<MagnifierInfo> magnifierInfo = ShowMagnifierAt(tester, ReasonableTextField.Center.Dx);
        Assert.True(MagnifierControllerValue.Shown);
        Finds.OneWidget(Find.ByType<Magnifier>());

        Await(MagnifierControllerValue.Hide(removeFromOverlay: false));
        tester.Pump();
        Assert.False(MagnifierControllerValue.Shown);
        Finds.Nothing(Find.ByType<Magnifier>());

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Right + FarFromLine);
        tester.Pump();
        Assert.False(MagnifierControllerValue.Shown);
        Finds.Nothing(Find.ByType<Magnifier>());
    }

    [Fact(DisplayName = "visibility should hide when hidden through the controller during a build")]
    public void VisibilityShouldHideWhenHiddenThroughTheControllerDuringABuild()
    {
        using FrameworkDartTester tester = CreateTester();
        StateSetter setHomeState = null!;
        bool hideDuringBuild = false;
        tester.PumpWidget(new MaterialApp(home: new StatefulBuilder(builder: (_, setState) =>
        {
            setHomeState = setState;
            if (hideDuringBuild)
            {
                hideDuringBuild = false;
                MagnifierControllerValue.Hide(removeFromOverlay: false);
            }
            return new Placeholder();
        })));
        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierInfo = new ValueNotifier<MagnifierInfo>(InfoWithGestureAt(ReasonableTextField.Center.Dx));
        AddTearDown(magnifierInfo.Dispose);

        ShowMagnifier(context, tester, magnifierInfo);
        Finds.OneWidget(Find.ByType<Magnifier>());

        // Hide the magnifier while another widget builds, when it can't rebuild
        // right away.
        setHomeState(() => hideDuringBuild = true);
        tester.Pump();
        Assert.False(MagnifierControllerValue.Shown);

        // It rebuilds once that frame is done.
        tester.Pump();
        Finds.Nothing(Find.ByType<Magnifier>());
    }

    [Fact(DisplayName = "visibility should hide and reappear without a controller")]
    public void VisibilityShouldHideAndReappearWithoutAController()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Placeholder()));
        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierInfo = new ValueNotifier<MagnifierInfo>(InfoWithGestureAt(ReasonableTextField.Center.Dx));
        AddTearDown(magnifierInfo.Dispose);

        _ = MagnifierControllerValue.Show(
            context: context,
            builder: _ => new TextMagnifier(magnifierInfo: magnifierInfo));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<Magnifier>());
        Assert.Null(MagnifierControllerValue.AnimationController);

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Right + FarFromLine);
        tester.Pump();
        Finds.OneWidget(Find.ByType<TextMagnifier>());
        Finds.Nothing(Find.ByType<Magnifier>());

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Right);
        tester.Pump();
        Finds.OneWidget(Find.ByType<Magnifier>());
    }

    [Fact(DisplayName = "visibility should move to a new controller")]
    public void VisibilityShouldMoveToANewController()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Placeholder()));
        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());

        var magnifierInfo = new ValueNotifier<MagnifierInfo>(InfoWithGestureAt(ReasonableTextField.Center.Dx));
        AddTearDown(magnifierInfo.Dispose);

        var otherController = new MagnifierController();
        MagnifierController currentController = MagnifierControllerValue;
        _ = MagnifierControllerValue.Show(
            context: context,
            builder: _ => new TextMagnifier(controller: currentController, magnifierInfo: magnifierInfo));
        tester.PumpAndSettle();
        Assert.NotNull(MagnifierControllerValue.AnimationController);

        currentController = otherController;
        MagnifierControllerValue.OverlayEntry!.MarkNeedsBuild();
        tester.Pump();
        Assert.Null(MagnifierControllerValue.AnimationController);
        Assert.NotNull(otherController.AnimationController);

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Right + FarFromLine);
        tester.Pump();
        Finds.Nothing(Find.ByType<Magnifier>());
        Assert.Equal(AnimationStatus.Dismissed, otherController.AnimationController.Status);
    }

    [Fact(DisplayName = "visibility should not detach a newer magnifier from the controller")]
    public void VisibilityShouldNotDetachANewerMagnifierFromTheController()
    {
        using FrameworkDartTester tester = CreateTester();
        ValueNotifier<MagnifierInfo> magnifierInfo = ShowMagnifierAt(tester, ReasonableTextField.Center.Dx);
        BuildContext context = tester.FirstElement(Find.ByType<Placeholder>());
        AnimationController? firstAnimationController = MagnifierControllerValue.AnimationController;
        Assert.NotNull(firstAnimationController);

        // Replace the magnifier. The new one attaches to the controller before
        // the old one is disposed.
        ShowMagnifier(context, tester, magnifierInfo);
        Assert.NotNull(MagnifierControllerValue.AnimationController);
        Assert.NotSame(firstAnimationController, MagnifierControllerValue.AnimationController);
        Assert.True(MagnifierControllerValue.Shown);

        magnifierInfo.Value = InfoWithGestureAt(ReasonableTextField.Right + FarFromLine);
        tester.Pump();
        Assert.False(MagnifierControllerValue.Shown);

        // Disposing the magnifier detaches it from the controller.
        MagnifierControllerValue.RemoveFromOverlay();
        tester.Pump();
        Assert.Null(MagnifierControllerValue.AnimationController);
    }
}
