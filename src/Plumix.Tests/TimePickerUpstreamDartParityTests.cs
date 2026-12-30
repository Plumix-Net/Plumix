using System.Collections;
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

// Dart parity source: material_ui/test/time_picker_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class TimePickerUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly string OkString = "OK";

    private static readonly string AmString = "AM";

    private static readonly string PmString = "PM";

    private static Material.Material GetMaterialFromDialog(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<Dialog>(),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static Finder FindBorderPainter()
    {
        return Find.Descendant(
            of: Find.ByType<BorderContainer>(),
            matching: Find.ByWidgetPredicate(w => w is CustomPaint));
    }

    [Fact(DisplayName = "Material2 - Dialog size - dial mode")]
    public void Material2DialogSizeDialMode()
    {
        using FrameworkDartTester tester = CreateTester();
        var timePickerPortraitSize = new Size(310, 468);
        var timePickerLandscapeSize = new Size(524, 342);
        var timePickerLandscapeSizeM2 = new Size(508, 300);
        var padding = EdgeInsets.FromLTRB(8, 18, 8, 8);
        double width = default;
        double height = default;

        // portrait
        tester.View.PhysicalSize = new Size(800, 800.5);
        tester.View.DevicePixelRatio = 1;
        MediaQueryBoilerplate(tester, materialType: MaterialType.Material2);

        width = timePickerPortraitSize.Width + padding.Horizontal;
        height = timePickerPortraitSize.Height + padding.Vertical;
        Assert.Equal(new Size(width, height), tester.GetSize(Find.ByWidget(GetMaterialFromDialog(tester))));

        tester.Tap(Find.Text(OkString)); // dismiss the dialog
        tester.PumpAndSettle();

        // landscape
        tester.View.PhysicalSize = new Size(800.5, 800);
        tester.View.DevicePixelRatio = 1;
        MediaQueryBoilerplate(tester, alwaysUse24HourFormat: true, materialType: MaterialType.Material2);

        width = timePickerLandscapeSize.Width + padding.Horizontal;
        height = timePickerLandscapeSizeM2.Height + padding.Vertical;
        Assert.Equal(new Size(width, height), tester.GetSize(Find.ByWidget(GetMaterialFromDialog(tester))));
    }

    [Fact(DisplayName = "Material2 - Dialog size - input mode")]
    public void Material2DialogSizeInputMode()
    {
        using FrameworkDartTester tester = CreateTester();
        TimePickerEntryMode entryMode = TimePickerEntryMode.Input;
        var timePickerInputSize = new Size(312, 252);
        var dayPeriodPortraitSize = new Size(52, 80);
        var padding = EdgeInsets.FromLTRB(8, 18, 8, 8);
        double height = timePickerInputSize.Height + padding.Vertical;
        double width = default;

        MediaQueryBoilerplate(tester, entryMode: entryMode, materialType: MaterialType.Material2);

        width = timePickerInputSize.Width + padding.Horizontal;
        Size size = tester.GetSize(Find.ByWidget(GetMaterialFromDialog(tester)));
        Assert.Equal(width, size.Width);
        Assert.True(size.Height < height);

        tester.Tap(Find.Text(OkString)); // dismiss the dialog
        tester.PumpAndSettle();

        MediaQueryBoilerplate(
            tester,
            alwaysUse24HourFormat: true,
            entryMode: entryMode,
            materialType: MaterialType.Material2);
        width = timePickerInputSize.Width - dayPeriodPortraitSize.Width - 12 + padding.Horizontal + 16;
        size = tester.GetSize(Find.ByWidget(GetMaterialFromDialog(tester)));
        Assert.Equal(width, size.Width);
        Assert.True(size.Height < height);
    }

    [Fact(DisplayName = "Material2 - respects MediaQueryData.alwaysUse24HourFormat == true")]
    public void Material2RespectsMediaQueryDataAlwaysUse24HourFormatTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        MediaQueryBoilerplate(tester, alwaysUse24HourFormat: true, materialType: MaterialType.Material2);

        var labels00To22 = Enumerable.Range(0, 12)
            .Select<int, string>(index =>
            {
                return (index * 2).ToString().PadLeft(2, '0');
            })
            .ToList();
        CustomPaint dialPaint = tester.Widget<CustomPaint>(FindDialPaint);
        var dialPainter = Assert.IsType<TimeDialPainter>(dialPaint.Painter);
        var primaryLabels = dialPainter.PrimaryLabels;
        Assert.Equal(labels00To22, primaryLabels.Select(label => ((TextSpan)label.Painter.Text!).Text));

        var selectedLabels = dialPainter.SelectedLabels;
        Assert.Equal(labels00To22, selectedLabels.Select(label => ((TextSpan)label.Painter.Text!).Text));
    }

    [Fact(DisplayName = "Material3 - Dialog size - dial mode")]
    public void Material3DialogSizeDialMode()
    {
        using FrameworkDartTester tester = CreateTester();
        var timePickerPortraitSize = new Size(310, 468);
        var timePickerLandscapeSize = new Size(524, 342);
        var padding = EdgeInsets.All(24.0);
        double width = default;
        double height = default;

        // portrait
        tester.View.PhysicalSize = new Size(800, 800.5);
        tester.View.DevicePixelRatio = 1;
        MediaQueryBoilerplate(tester, materialType: MaterialType.Material3);

        width = timePickerPortraitSize.Width + padding.Horizontal;
        height = timePickerPortraitSize.Height + padding.Vertical;
        Assert.Equal(new Size(width, height), tester.GetSize(Find.ByWidget(GetMaterialFromDialog(tester))));

        tester.Tap(Find.Text(OkString)); // dismiss the dialog
        tester.PumpAndSettle();

        // landscape
        tester.View.PhysicalSize = new Size(800.5, 800);
        tester.View.DevicePixelRatio = 1;
        MediaQueryBoilerplate(tester, alwaysUse24HourFormat: true, materialType: MaterialType.Material3);

        width = timePickerLandscapeSize.Width + padding.Horizontal;
        height = timePickerLandscapeSize.Height + padding.Vertical;
        Assert.Equal(new Size(width, height), tester.GetSize(Find.ByWidget(GetMaterialFromDialog(tester))));
    }

    [Fact(DisplayName = "Material3 - Dialog size - input mode")]
    public void Material3DialogSizeInputMode()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        TimePickerEntryMode entryMode = TimePickerEntryMode.Input;
        double textScaleFactor = 1.0;
        var timePickerMinInputSize = new Size(312, 252);
        var dayPeriodPortraitSize = new Size(52, 80);
        var padding = EdgeInsets.All(24.0);
        double height = timePickerMinInputSize.Height * textScaleFactor + padding.Vertical;
        double width = default;

        MediaQueryBoilerplate(tester, entryMode: entryMode, materialType: MaterialType.Material3);

        width = timePickerMinInputSize.Width - (theme.UseMaterial3 ? 32 : 0) + padding.Horizontal;
        Size size = tester.GetSize(Find.ByWidget(GetMaterialFromDialog(tester)));
        Assert.Equal(width, size.Width);
        Assert.True(size.Height < height);

        tester.Tap(Find.Text(OkString)); // dismiss the dialog
        tester.PumpAndSettle();

        MediaQueryBoilerplate(
            tester,
            alwaysUse24HourFormat: true,
            entryMode: entryMode,
            materialType: MaterialType.Material3);

        width = timePickerMinInputSize.Width - dayPeriodPortraitSize.Width - 12 + padding.Horizontal;
        size = tester.GetSize(Find.ByWidget(GetMaterialFromDialog(tester)));
        Assert.Equal(width, size.Width);
        Assert.True(size.Height < height);
    }

    [Fact(DisplayName = "Material3 - respects MediaQueryData.alwaysUse24HourFormat == true")]
    public void Material3RespectsMediaQueryDataAlwaysUse24HourFormatTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        MediaQueryBoilerplate(tester, alwaysUse24HourFormat: true, materialType: MaterialType.Material3);

        var labels00To23 = Enumerable.Range(0, 24)
            .Select<int, string>(index =>
            {
                return index == 0 ? "00" : index.ToString();
            })
            .ToList();
        var inner0To23 = Enumerable.Range(0, 24)
            .Select<int, bool>(index => index >= 12)
            .ToList();

        CustomPaint dialPaint = tester.Widget<CustomPaint>(FindDialPaint);
        var dialPainter = Assert.IsType<TimeDialPainter>(dialPaint.Painter);
        var primaryLabels = dialPainter.PrimaryLabels;
        Assert.Equal(labels00To23, primaryLabels.Select(label => ((TextSpan)label.Painter.Text!).Text));
        Assert.Equal(inner0To23, primaryLabels.Select(label => label.Inner));

        var selectedLabels = dialPainter.SelectedLabels;
        Assert.Equal(labels00To23, selectedLabels.Select(label => ((TextSpan)label.Painter.Text!).Text));
        Assert.Equal(inner0To23, selectedLabels.Select(label => label.Inner));
    }

    // Regression test for https://github.com/flutter/flutter/issues/164860
    [Fact(DisplayName = "Material3 - formats 24-hour numbers correctly in Farsi")]
    public void Material3Formats24HourNumbersCorrectlyInFarsi()
    {
        using FrameworkDartTester tester = CreateTester();
        MediaQueryBoilerplate(tester, locale: new Locale("fa", "IR"), materialType: MaterialType.Material3);

        List<string> labels00To23 = [
            "۰",
            "۱",
            "۲",
            "۳",
            "۴",
            "۵",
            "۶",
            "۷",
            "۸",
            "۹",
            "۱۰",
            "۱۱",
            "۱۲",
            "۱۳",
            "۱۴",
            "۱۵",
            "۱۶",
            "۱۷",
            "۱۸",
            "۱۹",
            "۲۰",
            "۲۱",
            "۲۲",
            "۲۳"
        ];
        var inner0To23 = Enumerable.Range(0, 24)
            .Select<int, bool>(index => index >= 12)
            .ToList();

        CustomPaint dialPaint = tester.Widget<CustomPaint>(FindDialPaint);
        var dialPainter = Assert.IsType<TimeDialPainter>(dialPaint.Painter);
        var primaryLabels = dialPainter.PrimaryLabels;
        Assert.Equal(labels00To23, primaryLabels.Select(label => ((TextSpan)label.Painter.Text!).Text));
        Assert.Equal(inner0To23, primaryLabels.Select(label => label.Inner));

        var selectedLabels = dialPainter.SelectedLabels;
        Assert.Equal(labels00To23, selectedLabels.Select(label => ((TextSpan)label.Painter.Text!).Text));
        Assert.Equal(inner0To23, selectedLabels.Select(label => label.Inner));
    }

    [Fact(DisplayName = "tap-select an hour")]
    public void TapSelectAnHour()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay? result = null;

            Offset center = (StartPicker(
                tester,
                time =>
                {
                    result = time;
                },
                materialType: materialType))!.Value;
            tester.TapAt(new Offset(center.Dx, center.Dy - 50)); // 12:00 AM
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 0, minute: 0), result);

            center = (StartPicker(
                tester,
                time =>
                {
                    result = time;
                },
                materialType: materialType))!.Value;
            tester.TapAt(new Offset(center.Dx + 50, center.Dy));
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 3, minute: 0), result);

            center = (StartPicker(
                tester,
                time =>
                {
                    result = time;
                },
                materialType: materialType))!.Value;
            tester.TapAt(new Offset(center.Dx, center.Dy + 50));
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 6, minute: 0), result);

            center = (StartPicker(
                tester,
                time =>
                {
                    result = time;
                },
                materialType: materialType))!.Value;
            tester.TapAt(new Offset(center.Dx, center.Dy + 50));
            tester.TapAt(new Offset(center.Dx - 50, center.Dy));
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 9, minute: 0), result);
        }
    }

    [Fact(DisplayName = "drag-select an hour")]
    public void DragSelectAnHour()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay result = default;

            Offset center = (StartPicker(
                tester,
                time =>
                {
                    result = time!.Value;
                },
                materialType: materialType))!.Value;
            var hour0 = new Offset(center.Dx, center.Dy - 50); // 12:00 AM
            var hour3 = new Offset(center.Dx + 50, center.Dy);
            var hour6 = new Offset(center.Dx, center.Dy + 50);
            var hour9 = new Offset(center.Dx - 50, center.Dy);

            TestGesture gesture = null!;

            gesture = tester.StartGesture(hour3, PointerDeviceKind.Touch);
            gesture.MoveBy(hour0 - hour3);
            gesture.Up();
            FinishPicker(tester);
            Assert.Equal(0, result.Hour);

            Assert.Equal(
                center,
                StartPicker(
                    tester,
                    time =>
                    {
                        result = time!.Value;
                    },
                    materialType: materialType));
            gesture = tester.StartGesture(hour0, PointerDeviceKind.Touch);
            gesture.MoveBy(hour3 - hour0);
            gesture.Up();
            FinishPicker(tester);
            Assert.Equal(3, result.Hour);

            Assert.Equal(
                center,
                StartPicker(
                    tester,
                    time =>
                    {
                        result = time!.Value;
                    },
                    materialType: materialType));
            gesture = tester.StartGesture(hour3, PointerDeviceKind.Touch);
            gesture.MoveBy(hour6 - hour3);
            gesture.Up();
            FinishPicker(tester);
            Assert.Equal(6, result.Hour);

            Assert.Equal(
                center,
                StartPicker(
                    tester,
                    time =>
                    {
                        result = time!.Value;
                    },
                    materialType: materialType));
            gesture = tester.StartGesture(hour6, PointerDeviceKind.Touch);
            gesture.MoveBy(hour9 - hour6);
            gesture.Up();
            FinishPicker(tester);
            Assert.Equal(9, result.Hour);
        }
    }

    [Fact(DisplayName = "tap-select switches from hour to minute")]
    public void TapSelectSwitchesFromHourToMinute()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay result = default;

            Offset center = (StartPicker(
                tester,
                time =>
                {
                    result = time!.Value;
                },
                materialType: materialType))!.Value;
            var hour6 = new Offset(center.Dx, center.Dy + 50); // 6:00
            var min45 = new Offset(center.Dx - 50, center.Dy); // 45 mins (or 9:00 hours)

            tester.TapAt(hour6);
            tester.Pump(Ms(50));
            tester.TapAt(min45);
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 6, minute: 45), result);
        }
    }

    [Fact(DisplayName = "drag-select switches from hour to minute")]
    public void DragSelectSwitchesFromHourToMinute()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay result = default;

            Offset center = (StartPicker(
                tester,
                time =>
                {
                    result = time!.Value;
                },
                materialType: materialType))!.Value;
            var hour3 = new Offset(center.Dx + 50, center.Dy);
            var hour6 = new Offset(center.Dx, center.Dy + 50);
            var hour9 = new Offset(center.Dx - 50, center.Dy);

            TestGesture gesture = tester.StartGesture(hour6, PointerDeviceKind.Touch);
            gesture.MoveBy(hour9 - hour6);
            gesture.Up();
            tester.Pump(Ms(50));
            gesture = tester.StartGesture(hour6, PointerDeviceKind.Touch);
            gesture.MoveBy(hour3 - hour6);
            gesture.Up();
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 9, minute: 15), result);
        }
    }

    [Fact(DisplayName = "tap-select rounds down to nearest 5 minute increment")]
    public void TapSelectRoundsDownToNearest5MinuteIncrement()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay result = default;

            Offset center = (StartPicker(
                tester,
                time =>
                {
                    result = time!.Value;
                },
                materialType: materialType))!.Value;
            var hour6 = new Offset(center.Dx, center.Dy + 50); // 6:00
            var min46 = new Offset(center.Dx - 50, center.Dy - 5); // 46 mins

            tester.TapAt(hour6);
            tester.Pump(Ms(50));
            tester.TapAt(min46);
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 6, minute: 45), result);
        }
    }

    [Fact(DisplayName = "tap-select rounds up to nearest 5 minute increment")]
    public void TapSelectRoundsUpToNearest5MinuteIncrement()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay result = default;

            Offset center = (StartPicker(
                tester,
                time =>
                {
                    result = time!.Value;
                },
                materialType: materialType))!.Value;
            var hour6 = new Offset(center.Dx, center.Dy + 50); // 6:00
            var min48 = new Offset(center.Dx - 50, center.Dy - 15); // 48 mins

            tester.TapAt(hour6);
            tester.Pump(Ms(50));
            tester.TapAt(min48);
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 6, minute: 50), result);
        }
    }

    private static readonly TimeSpan KFastFeedbackInterval = Ms(10);

    private static readonly TimeSpan KSlowFeedbackInterval = Ms(200);

    [Fact(DisplayName = "tap-select vibrates once")]
    public void TapSelectVibratesOnce()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using var feedback = new FeedbackTester();
            using FrameworkDartTester tester = CreateTester();
            Offset center = (StartPicker(tester, _ => { }, materialType: materialType))!.Value;
            tester.TapAt(new Offset(center.Dx, center.Dy - 50));
            FinishPicker(tester);
            Assert.Equal(1, feedback.HapticCount);
        }
    }

    [Fact(DisplayName = "quick successive tap-selects vibrate once")]
    public void QuickSuccessiveTapSelectsVibrateOnce()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using var feedback = new FeedbackTester();
            using FrameworkDartTester tester = CreateTester();
            Offset center = (StartPicker(tester, _ => { }, materialType: materialType))!.Value;
            tester.TapAt(new Offset(center.Dx, center.Dy - 50));
            tester.Pump(KFastFeedbackInterval);
            tester.TapAt(new Offset(center.Dx, center.Dy + 50));
            FinishPicker(tester);
            Assert.Equal(1, feedback.HapticCount);
        }
    }

    [Fact(DisplayName = "slow successive tap-selects vibrate once per tap")]
    public void SlowSuccessiveTapSelectsVibrateOncePerTap()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using var feedback = new FeedbackTester();
            using FrameworkDartTester tester = CreateTester();
            Offset center = (StartPicker(tester, _ => { }, materialType: materialType))!.Value;
            tester.TapAt(new Offset(center.Dx, center.Dy - 50));
            tester.Pump(KSlowFeedbackInterval);
            tester.TapAt(new Offset(center.Dx, center.Dy + 50));
            tester.Pump(KSlowFeedbackInterval);
            tester.TapAt(new Offset(center.Dx, center.Dy - 50));
            FinishPicker(tester);
            Assert.Equal(3, feedback.HapticCount);
        }
    }

    [Fact(DisplayName = "drag-select vibrates once")]
    public void DragSelectVibratesOnce()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using var feedback = new FeedbackTester();
            using FrameworkDartTester tester = CreateTester();
            Offset center = (StartPicker(tester, _ => { }, materialType: materialType))!.Value;
            var hour0 = new Offset(center.Dx, center.Dy - 50);
            var hour3 = new Offset(center.Dx + 50, center.Dy);

            TestGesture gesture = tester.StartGesture(hour3, PointerDeviceKind.Touch);
            gesture.MoveBy(hour0 - hour3);
            gesture.Up();
            FinishPicker(tester);
            Assert.Equal(1, feedback.HapticCount);
        }
    }

    [Fact(DisplayName = "quick drag-select vibrates once")]
    public void QuickDragSelectVibratesOnce()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using var feedback = new FeedbackTester();
            using FrameworkDartTester tester = CreateTester();
            Offset center = (StartPicker(tester, _ => { }, materialType: materialType))!.Value;
            var hour0 = new Offset(center.Dx, center.Dy - 50);
            var hour3 = new Offset(center.Dx + 50, center.Dy);

            TestGesture gesture = tester.StartGesture(hour3, PointerDeviceKind.Touch);
            gesture.MoveBy(hour0 - hour3);
            tester.Pump(KFastFeedbackInterval);
            gesture.MoveBy(hour3 - hour0);
            tester.Pump(KFastFeedbackInterval);
            gesture.MoveBy(hour0 - hour3);
            gesture.Up();
            FinishPicker(tester);
            Assert.Equal(1, feedback.HapticCount);
        }
    }

    [Fact(DisplayName = "slow drag-select vibrates once")]
    public void SlowDragSelectVibratesOnce()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using var feedback = new FeedbackTester();
            using FrameworkDartTester tester = CreateTester();
            Offset center = (StartPicker(tester, _ => { }, materialType: materialType))!.Value;
            var hour0 = new Offset(center.Dx, center.Dy - 50);
            var hour3 = new Offset(center.Dx + 50, center.Dy);

            TestGesture gesture = tester.StartGesture(hour3, PointerDeviceKind.Touch);
            gesture.MoveBy(hour0 - hour3);
            tester.Pump(KSlowFeedbackInterval);
            gesture.MoveBy(hour3 - hour0);
            tester.Pump(KSlowFeedbackInterval);
            gesture.MoveBy(hour0 - hour3);
            gesture.Up();
            FinishPicker(tester);
            Assert.Equal(3, feedback.HapticCount);
        }
    }

    [Theory(DisplayName = "Material2/Material3 - Widgets have correct label capitalization")]
    [InlineData(true)]
    [InlineData(false)]
    public void WidgetsHaveCorrectLabelCapitalization(bool material3)
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            StartPicker(tester, _ => { }, materialType: (material3 ? MaterialType.Material3 : MaterialType.Material2));
            Finds.OneWidget(Find.Text((material3 ? "Select time" : "SELECT TIME")));
            Finds.OneWidget(Find.Text((material3 ? "Cancel" : "CANCEL")));
        }
    }

    [Theory(DisplayName = "Material2/Material3 - Widgets have correct label capitalization in input mode")]
    [InlineData(true)]
    [InlineData(false)]
    public void WidgetsHaveCorrectLabelCapitalizationInInputMode(bool material3)
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            StartPicker(
                tester,
                _ => { },
                entryMode: TimePickerEntryMode.Input,
                materialType: (material3 ? MaterialType.Material3 : MaterialType.Material2));
            Finds.OneWidget(Find.Text((material3 ? "Enter time" : "ENTER TIME")));
            Finds.OneWidget(Find.Text((material3 ? "Cancel" : "CANCEL")));
        }
    }

    [Theory(DisplayName = "Material3 - large actions label should not overflow in input mode")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void Material3LargeActionsLabelShouldNotOverflowInInputMode(TargetPlatform platform)
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using IDisposable platformScope = TargetPlatformVariant.Override(platform);
            using FrameworkDartTester tester = CreateTester();
            StartPicker(
                tester,
                _ => { },
                entryMode: TimePickerEntryMode.Input,
                materialType: MaterialType.Material3,
                cancelText: "Very very very long cancel text",
                confirmText: "Very very very long confirm text");

            // Verify that no overflow errors occur.
            Assert.Null(tester.TakeException());
        }
    }

    [Fact(DisplayName = "respects MediaQueryData.alwaysUse24HourFormat == false")]
    public void RespectsMediaQueryDataAlwaysUse24HourFormatFalse()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            MediaQueryBoilerplate(tester, materialType: materialType);
            List<string> labels12To11 = ["12", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11"];

            CustomPaint dialPaint = tester.Widget<CustomPaint>(FindDialPaint);
            var dialPainter = Assert.IsType<TimeDialPainter>(dialPaint.Painter);
            var primaryLabels = dialPainter.PrimaryLabels;
            Assert.Equal(labels12To11, primaryLabels.Select(label => ((TextSpan)label.Painter.Text!).Text));

            var selectedLabels = dialPainter.SelectedLabels;
            Assert.Equal(labels12To11, selectedLabels.Select(label => ((TextSpan)label.Painter.Text!).Text));
        }
    }

    [Fact(DisplayName = "when change orientation, should reflect in render objects")]
    public void WhenChangeOrientationShouldReflectInRenderObjects()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            // portrait
            tester.View.PhysicalSize = new Size(800, 800.5);
            tester.View.DevicePixelRatio = 1;
            MediaQueryBoilerplate(tester, materialType: materialType);

            var render = tester.RenderObject<RenderDayPeriodInputPadding>(Find.ByType<DayPeriodInputPadding>());
            Assert.Equal(Orientation.Portrait, render.Orientation);

            // landscape
            tester.View.PhysicalSize = new Size(800.5, 800);
            tester.View.DevicePixelRatio = 1;
            MediaQueryBoilerplate(tester, tapButton: false, materialType: materialType);

            render = tester.RenderObject<RenderDayPeriodInputPadding>(Find.ByType<DayPeriodInputPadding>());
            Assert.Equal(Orientation.Landscape, render.Orientation);
        }
    }

    [Fact(DisplayName = "setting orientation should override MediaQuery orientation")]
    public void SettingOrientationShouldOverrideMediaQueryOrientation()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            // portrait media query
            tester.View.PhysicalSize = new Size(800, 800.5);
            tester.View.DevicePixelRatio = 1;
            MediaQueryBoilerplate(tester, orientation: Orientation.Landscape, materialType: materialType);

            var render = tester.RenderObject<RenderDayPeriodInputPadding>(Find.ByType<DayPeriodInputPadding>());
            Assert.Equal(Orientation.Landscape, render.Orientation);
        }
    }

    [Fact(DisplayName = "builder parameter")]
    public void BuilderParameter()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            Widget BuildFrame(TextDirection textDirection)
            {
                return new MaterialApp(home: new Material
                    .Material(child: new Center(child: new Builder(builder: context =>
                {
                    return new ElevatedButton(
                        child: new Text("X"),
                        onPressed: () =>
                        {
                            MaterialTimePickers.ShowTimePicker(
                                context: context,
                                initialTime: new TimeOfDay(hour: 7, minute: 0),
                                builder: (_, child) =>
                                {
                                    return new Directionality(textDirection: textDirection, child: child!);
                                });
                        });
                }))));
            }

            tester.PumpWidget(BuildFrame(TextDirection.Ltr));
            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle();
            double ltrOkRight = tester.GetBottomRight(Find.Text(OkString)).Dx;

            tester.Tap(Find.Text(OkString)); // dismiss the dialog
            tester.PumpAndSettle();

            tester.PumpWidget(BuildFrame(TextDirection.Rtl));
            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle();

            // Verify that the time picker is being laid out RTL.
            // We expect the left edge of the 'OK' button in the RTL
            // layout to match the gap between right edge of the 'OK'
            // button and the right edge of the 800 wide view.
            Near(800 - ltrOkRight, tester.GetBottomLeft(Find.Text(OkString)).Dx);
        }
    }

    [Fact(DisplayName = "Barrier is dismissible with default parameter")]
    public void BarrierIsDismissibleWithDefaultParameter()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            var rootObserver = new PickerObserver();
            using FrameworkDartTester tester = CreateTester();
            tester.PumpWidget(new MaterialApp(
                navigatorObservers: [rootObserver],
                home: new Material.Material(child: new Center(child: new Builder(builder: context =>
                {
                    return new ElevatedButton(
                        child: new Text("X"),
                        onPressed: () => MaterialTimePickers.ShowTimePicker(
                            context: context,
                            initialTime: new TimeOfDay(hour: 7, minute: 0)));
                })))));

            // Open the dialog.
            tester.Tap(Find.ByType<ElevatedButton>());
            tester.PumpAndSettle();
            Assert.Equal(1, rootObserver.PickerCount);

            // Tap on the barrier.
            tester.TapAt(new Offset(10.0, 10.0));
            tester.PumpAndSettle();
            Assert.Equal(0, rootObserver.PickerCount);
        }
    }

    [Fact(DisplayName = "Barrier is not dismissible with barrierDismissible is false")]
    public void BarrierIsNotDismissibleWithBarrierDismissibleIsFalse()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            var rootObserver = new PickerObserver();
            using FrameworkDartTester tester = CreateTester();
            tester.PumpWidget(new MaterialApp(
                navigatorObservers: [rootObserver],
                home: new Material.Material(child: new Center(child: new Builder(builder: context =>
                {
                    return new ElevatedButton(
                        child: new Text("X"),
                        onPressed: () => MaterialTimePickers.ShowTimePicker(
                            context: context,
                            barrierDismissible: false,
                            initialTime: new TimeOfDay(hour: 7, minute: 0)));
                })))));

            // Open the dialog.
            tester.Tap(Find.ByType<ElevatedButton>());
            tester.PumpAndSettle();
            Assert.Equal(1, rootObserver.PickerCount);

            // Tap on the barrier, which shouldn't do anything this time.
            tester.TapAt(new Offset(10.0, 10.0));
            tester.PumpAndSettle();
            Assert.Equal(1, rootObserver.PickerCount);
        }
    }

    [Fact(DisplayName = "uses root navigator by default")]
    public void UsesRootNavigatorByDefault()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            var rootObserver = new PickerObserver();
            var nestedObserver = new PickerObserver();

            tester.PumpWidget(new MaterialApp(
                navigatorObservers: [rootObserver],
                home: new Navigator(
                    observers: [nestedObserver],
                    onGenerateRoute: _ =>
                    {
                        return new MaterialPageRoute<object?>(builder: context =>
                        {
                            return new ElevatedButton(
                                onPressed: () =>
                                {
                                    MaterialTimePickers.ShowTimePicker(
                                        context: context,
                                        initialTime: new TimeOfDay(hour: 7, minute: 0));
                                },
                                child: new Text("Show Picker"));
                        });
                    })));

            // Open the dialog.
            tester.Tap(Find.ByType<ElevatedButton>());

            Assert.Equal(1, rootObserver.PickerCount);
            Assert.Equal(0, nestedObserver.PickerCount);
        }
    }

    [Fact(DisplayName = "uses nested navigator if useRootNavigator is false")]
    public void UsesNestedNavigatorIfUseRootNavigatorIsFalse()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            var rootObserver = new PickerObserver();
            var nestedObserver = new PickerObserver();

            tester.PumpWidget(new MaterialApp(
                navigatorObservers: [rootObserver],
                home: new Navigator(
                    observers: [nestedObserver],
                    onGenerateRoute: _ =>
                    {
                        return new MaterialPageRoute<object?>(builder: context =>
                        {
                            return new ElevatedButton(
                                onPressed: () =>
                                {
                                    MaterialTimePickers.ShowTimePicker(
                                        context: context,
                                        useRootNavigator: false,
                                        initialTime: new TimeOfDay(hour: 7, minute: 0));
                                },
                                child: new Text("Show Picker"));
                        });
                    })));

            // Open the dialog.
            tester.Tap(Find.ByType<ElevatedButton>());

            Assert.Equal(0, rootObserver.PickerCount);
            Assert.Equal(1, nestedObserver.PickerCount);
        }
    }

    [Fact(DisplayName = "optional text parameters are utilized")]
    public void OptionalTextParametersAreUtilized()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            string cancelText = "Custom Cancel";
            string confirmText = "Custom OK";
            string helperText = "Custom Help";
            tester.PumpWidget(new MaterialApp(home: new Material
                .Material(child: new Center(child: new Builder(builder: context =>
            {
                return new ElevatedButton(
                    child: new Text("X"),
                    onPressed: () =>
                    {
                        MaterialTimePickers.ShowTimePicker(
                            context: context,
                            initialTime: new TimeOfDay(hour: 7, minute: 0),
                            cancelText: cancelText,
                            confirmText: confirmText,
                            helpText: helperText);
                    });
            })))));

            // Open the picker.
            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle(TimeSpan.FromSeconds(1));

            Finds.OneWidget(Find.Text(cancelText));
            Finds.OneWidget(Find.Text(confirmText));
            Finds.OneWidget(Find.Text(helperText));
        }
    }

    [Fact(DisplayName = "Material2 - OK Cancel button and helpText layout")]
    public void Material2OKCancelButtonAndHelpTextLayout()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            string selectTimeString = "SELECT TIME";
            string cancelString = "CANCEL";
            Widget BuildFrame(TextDirection textDirection)
            {
                return new MaterialApp(
                    theme: new ThemeData(useMaterial3: false),
                    home: new Material.Material(child: new Center(child: new Builder(builder: context =>
                    {
                        return new ElevatedButton(
                            child: new Text("X"),
                            onPressed: () =>
                            {
                                MaterialTimePickers.ShowTimePicker(
                                    context: context,
                                    initialTime: new TimeOfDay(hour: 7, minute: 0),
                                    builder: (_, child) =>
                                    {
                                        return new Directionality(textDirection: textDirection, child: child!);
                                    });
                            });
                    }))));
            }

            tester.PumpWidget(BuildFrame(TextDirection.Ltr));
            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle();

            Assert.Equal(new Offset(154, 155), tester.GetTopLeft(Find.Text(selectTimeString)));
            Assert.Equal(new Offset(280.5, 165), tester.GetBottomRight(Find.Text(selectTimeString)));
            Assert.Equal(644.0, tester.GetBottomRight(Find.Text(OkString)).Dx);
            Assert.Equal(616.0, tester.GetBottomLeft(Find.Text(OkString)).Dx);
            Assert.Equal(582.0, tester.GetBottomRight(Find.Text(cancelString)).Dx);

            tester.Tap(Find.Text(OkString));
            tester.PumpAndSettle();

            tester.PumpWidget(BuildFrame(TextDirection.Rtl));
            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle();

            Assert.Equal(new Offset(519.5, 155), tester.GetTopLeft(Find.Text(selectTimeString)));
            Assert.Equal(new Offset(646, 165), tester.GetBottomRight(Find.Text(selectTimeString)));
            Assert.Equal(156.0, tester.GetBottomLeft(Find.Text(OkString)).Dx);
            Assert.Equal(184.0, tester.GetBottomRight(Find.Text(OkString)).Dx);
            Assert.Equal(218.0, tester.GetBottomLeft(Find.Text(cancelString)).Dx);

            tester.Tap(Find.Text(OkString));
            tester.PumpAndSettle();
        }
    }

    [Fact(DisplayName = "Material3 - OK Cancel button and helpText layout")]
    public void Material3OKCancelButtonAndHelpTextLayout()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            string selectTimeString = "Select time";
            string cancelString = "Cancel";
            Widget BuildFrame(TextDirection textDirection)
            {
                return new MaterialApp(home: new Material
                    .Material(child: new Center(child: new Builder(builder: context =>
                {
                    return new ElevatedButton(
                        child: new Text("X"),
                        onPressed: () =>
                        {
                            MaterialTimePickers.ShowTimePicker(
                                context: context,
                                initialTime: new TimeOfDay(hour: 7, minute: 0),
                                builder: (_, child) =>
                                {
                                    return new Directionality(textDirection: textDirection, child: child!);
                                });
                        });
                }))));
            }

            tester.PumpWidget(BuildFrame(TextDirection.Ltr));
            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle();

            Assert.Equal(new Offset(138, 129), tester.GetTopLeft(Find.Text(selectTimeString)));
            Assert.Equal(new Offset(294.75, 149.0), tester.GetBottomRight(Find.Text(selectTimeString)));
            Near(615.9, tester.GetBottomLeft(Find.Text(OkString)).Dx, 0.001);
            Assert.Equal(578.0, tester.GetBottomRight(Find.Text(cancelString)).Dx);

            tester.Tap(Find.Text(OkString));
            tester.PumpAndSettle();

            tester.PumpWidget(BuildFrame(TextDirection.Rtl));
            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle();

            Assert.Equal(new Offset(505.25, 129.0), tester.GetTopLeft(Find.Text(selectTimeString)));
            Assert.Equal(new Offset(662, 149), tester.GetBottomRight(Find.Text(selectTimeString)));
            Near(155.9, tester.GetBottomLeft(Find.Text(OkString)).Dx, 0.001);
            Near(184.1, tester.GetBottomRight(Find.Text(OkString)).Dx, 0.001);
            Assert.Equal(222.0, tester.GetBottomLeft(Find.Text(cancelString)).Dx);

            tester.Tap(Find.Text(OkString));
            tester.PumpAndSettle();
        }
    }

    [Fact(DisplayName = "text scale affects certain elements and not others")]
    public void TextScaleAffectsCertainElementsAndNotOthers()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            MediaQueryBoilerplate(
                tester,
                initialTime: new TimeOfDay(hour: 7, minute: 41),
                materialType: materialType);

            double minutesDisplayHeight = tester.GetSize(Find.Text("41")).Height;
            double amHeight = tester.GetSize(Find.Text(AmString)).Height;

            tester.Tap(Find.Text(OkString)); // dismiss the dialog
            tester.PumpAndSettle();

            // Verify that the time display is not affected by text scale.
            MediaQueryBoilerplate(
                tester,
                textScaler: TextScaler.Linear(2),
                initialTime: new TimeOfDay(hour: 7, minute: 41),
                materialType: materialType);

            double amHeight2x = tester.GetSize(Find.Text(AmString)).Height;
            Assert.Equal(minutesDisplayHeight, tester.GetSize(Find.Text("41")).Height);
            Assert.Equal(Math.Min(38.0, amHeight * 2), amHeight2x);

            tester.Tap(Find.Text(OkString)); // dismiss the dialog
            tester.PumpAndSettle();

            // Verify that text scale for AM/PM is at most 2x.
            MediaQueryBoilerplate(
                tester,
                textScaler: TextScaler.Linear(3),
                initialTime: new TimeOfDay(hour: 7, minute: 41),
                materialType: materialType);

            Assert.Equal(minutesDisplayHeight, tester.GetSize(Find.Text("41")).Height);
            Assert.Equal(Math.Min(38.0, amHeight * 2), tester.GetSize(Find.Text(AmString)).Height);
        }
    }

    [Fact(DisplayName = "positioning with anchorPoint")]
    public void PositioningWithAnchorPoint()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            tester.PumpWidget(new MaterialApp(
                builder: (_, child) =>
                {
                    return new MediaQuery(
                        data: new MediaQueryData(
                            Size: new Size(800, 600),
                            DisplayFeatures: [
                                new DisplayFeature(
                                    Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                    Type: DisplayFeatureType.Hinge,
                                    State: DisplayFeatureState.Unknown)
                            ]),
                        child: child!);
                },
                home: new Center(child: new Text("Test"))));
            BuildContext context = tester.Element(Find.Text("Test"));

            MaterialTimePickers.ShowTimePicker(
                context: context,
                initialTime: new TimeOfDay(hour: 7, minute: 0),
                anchorPoint: new Offset(1000, 0));

            tester.PumpAndSettle();
            // Should take the right side of the screen
            Assert.Equal(new Offset(410, 0), tester.GetTopLeft(Find.ByType<TimePickerDialog>()));
            Assert.Equal(new Offset(800, 600), tester.GetBottomRight(Find.ByType<TimePickerDialog>()));
        }
    }

    [Fact(DisplayName = "positioning with Directionality")]
    public void PositioningWithDirectionality()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            tester.PumpWidget(new MaterialApp(
                builder: (_, child) =>
                {
                    return new MediaQuery(
                        data: new MediaQueryData(
                            Size: new Size(800, 600),
                            DisplayFeatures: [
                                new DisplayFeature(
                                    Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                    Type: DisplayFeatureType.Hinge,
                                    State: DisplayFeatureState.Unknown)
                            ]),
                        child: new Directionality(textDirection: TextDirection.Rtl, child: child!));
                },
                home: new Center(child: new Text("Test"))));
            BuildContext context = tester.Element(Find.Text("Test"));

            // By default it should place the dialog on the right screen
            MaterialTimePickers.ShowTimePicker(context: context, initialTime: new TimeOfDay(hour: 7, minute: 0));

            tester.PumpAndSettle();
            Assert.Equal(new Offset(410, 0), tester.GetTopLeft(Find.ByType<TimePickerDialog>()));
            Assert.Equal(new Offset(800, 600), tester.GetBottomRight(Find.ByType<TimePickerDialog>()));
        }
    }

    [Fact(DisplayName = "positioning with defaults")]
    public void PositioningWithDefaults()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            tester.PumpWidget(new MaterialApp(
                builder: (_, child) =>
                {
                    return new MediaQuery(
                        data: new MediaQueryData(
                            Size: new Size(800, 600),
                            DisplayFeatures: [
                                new DisplayFeature(
                                    Bounds: Rect.FromLTRB(390, 0, 410, 600),
                                    Type: DisplayFeatureType.Hinge,
                                    State: DisplayFeatureState.Unknown)
                            ]),
                        child: child!);
                },
                home: new Center(child: new Text("Test"))));
            BuildContext context = tester.Element(Find.Text("Test"));

            // By default it should place the dialog on the left screen
            MaterialTimePickers.ShowTimePicker(context: context, initialTime: new TimeOfDay(hour: 7, minute: 0));

            tester.PumpAndSettle();
            Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<TimePickerDialog>()));
            Assert.Equal(new Offset(390, 600), tester.GetBottomRight(Find.ByType<TimePickerDialog>()));
        }
    }

    [DebugOnlyFact(DisplayName = "Draws dial without overflows at $size")]
    public void DrawsDialWithoutOverflowsAtSize()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            foreach (var size in ((Size[])[new Size(100, 100), new Size(300, 300), new Size(800, 600)]))
            {
                using FrameworkDartTester tester = CreateTester();
                tester.View.PhysicalSize = size;

                MediaQueryBoilerplate(tester, entryMode: TimePickerEntryMode.Input, materialType: materialType);
                tester.PumpAndSettle();
                tester.TakeException();
            }
        }
    }

    [DebugOnlyFact(DisplayName = "Draws input without overflows at $size")]
    public void DrawsInputWithoutOverflowsAtSize()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            foreach (var size in ((Size[])[new Size(100, 100), new Size(300, 300), new Size(800, 600)]))
            {
                using FrameworkDartTester tester = CreateTester();
                tester.View.PhysicalSize = size;

                MediaQueryBoilerplate(tester, materialType: materialType);
                tester.PumpAndSettle();
                tester.TakeException();
            }
        }
    }

    [Fact(DisplayName = "provides semantics information for AM/PM indicator")]
    public void ProvidesSemanticsInformationForAMPMIndicator()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            var semantics = new SemanticsTester(tester);
            MediaQueryBoilerplate(tester, materialType: materialType);

            semantics.ExpectIncludesNodeWith(
                label: AmString,
                actions: SemanticsActions.Tap | SemanticsActions.Focus,
                flags: SemanticsFlags.IsButton
                | SemanticsFlags.IsChecked
                | SemanticsFlags.IsInMutuallyExclusiveGroup
                | SemanticsFlags.HasCheckedState
                | SemanticsFlags.IsFocusable);
            semantics.ExpectIncludesNodeWith(
                label: PmString,
                actions: SemanticsActions.Tap | SemanticsActions.Focus,
                flags: SemanticsFlags.IsButton
                | SemanticsFlags.IsInMutuallyExclusiveGroup
                | SemanticsFlags.HasCheckedState
                | SemanticsFlags.IsFocusable);

            semantics.Dispose();
        }
    }

    [Theory(DisplayName = "Material2/Material3 - provides semantics information for header and footer")]
    [InlineData(true)]
    [InlineData(false)]
    public void ProvidesSemanticsInformationForHeaderAndFooter(bool material3)
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            var semantics = new SemanticsTester(tester);
            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                materialType: (material3 ? MaterialType.Material3 : MaterialType.Material2));

            Assert.False(semantics.IncludesNodeWith(label: ":"));
            Assert.Equal(1, semantics.NodesWith(value: "Select minutes 00").Count);
            Assert.Equal(1, semantics.NodesWith(value: "Select hours 07").Count);
            semantics.ExpectIncludesNodeWith(label: (material3 ? "Cancel" : "CANCEL"));
            semantics.ExpectIncludesNodeWith(label: OkString);

            // In 24-hour mode we don't have AM/PM control.
            Assert.False(semantics.IncludesNodeWith(label: AmString));
            Assert.False(semantics.IncludesNodeWith(label: PmString));

            semantics.Dispose();
        }
    }

    [Fact(DisplayName = "TimePicker dialog displays centered separator between hour and minute selectors")]
    public void TimePickerDialogDisplaysCenteredSeparatorBetweenHourAndMinuteSelectors()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            tester.View.PhysicalSize = new Size(400, 800);
            tester.View.DevicePixelRatio = 1.0;

            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Material.Material(child: new TimePickerDialog(initialTime: new TimeOfDay(
                    hour: 12,
                    minute: 0)))));
            tester.PumpAndSettle();

            // golden: matchesGoldenFile('m2_time_picker.dialog.separator.alignment.png')
        }
    }

    [Fact(DisplayName = "TimePicker dialog displays centered separator between hour and minute selectors")]
    public void TimePickerDialogDisplaysCenteredSeparatorBetweenHourAndMinuteSelectors2()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            tester.View.PhysicalSize = new Size(400, 800);
            tester.View.DevicePixelRatio = 1.0;

            tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new TimePickerDialog(
                initialTime: new TimeOfDay(
                hour: 12,
                minute: 0)))));
            tester.PumpAndSettle();

            // golden: matchesGoldenFile('m3_time_picker.dialog.separator.alignment.png')
        }
    }

    [Fact(DisplayName =
        "TimePicker dialog displays centered separator between hour and minute inputs for non-english locale")]
    public void TimePickerDialogDisplaysCenteredSeparatorBetweenHourAndMinuteInputsForNonEnglishLocale()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            tester.View.PhysicalSize = new Size(400, 800);
            tester.View.DevicePixelRatio = 1.0;

            tester.PumpWidget(new MaterialApp(
                localizationsDelegates: GlobalMaterialLocalizations.Delegates,
                supportedLocales: [new Locale("en"), new Locale("es")],
                locale: new Locale("es"),
                home: new Material.Material(child: new TimePickerDialog(
                    initialTime: new TimeOfDay(hour: 12, minute: 0),
                    initialEntryMode: TimePickerEntryMode.Input))));
            tester.PumpAndSettle();

            // golden: matchesGoldenFile('time_picker.dialog.separator.alignment.non_english_locale.png')
        }
    }

    [Fact(DisplayName = "provides semantics information for text fields")]
    public void ProvidesSemanticsInformationForTextFields()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            var semantics = new SemanticsTester(tester);
            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                entryMode: TimePickerEntryMode.Input,
                accessibleNavigation: true,
                materialType: materialType);

            semantics.ExpectIncludesNodeWith(
                label: "Hour",
                value: "07",
                actions: SemanticsActions.Tap | SemanticsActions.Focus,
                flags: SemanticsFlags.IsTextField
                | SemanticsFlags.IsFocusable
                | SemanticsFlags.HasEnabledState
                | SemanticsFlags.IsEnabled
                | SemanticsFlags.IsMultiline);
            semantics.ExpectIncludesNodeWith(
                label: "Minute",
                value: "00",
                actions: SemanticsActions.Tap | SemanticsActions.Focus,
                flags: SemanticsFlags.IsTextField
                | SemanticsFlags.IsFocusable
                | SemanticsFlags.HasEnabledState
                | SemanticsFlags.IsEnabled
                | SemanticsFlags.IsMultiline);

            semantics.Dispose();
        }
    }

    [DebugOnlyFact(DisplayName = "can increment and decrement hours")]
    public void CanIncrementAndDecrementHours()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            var semantics = new SemanticsTester(tester);

            void ActAndExpect(string initialValue, SemanticsActions action, string finalValue)
            {
                SemanticsNode elevenHours = semantics.NodesWith(
                    value: $"Select hours {initialValue}",
                    ancestor: tester.RenderObject<RenderObject>(DialHourControl).DebugSemantics).Single();
                tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(elevenHours.Id, action);
                tester.PumpAndSettle();
                Finds.OneWidget(Find.Descendant(of: DialHourControl, matching: Find.Text(finalValue)));
            }

            // 12-hour format
            MediaQueryBoilerplate(
                tester,
                initialTime: new TimeOfDay(hour: 11, minute: 0),
                materialType: materialType);
            ActAndExpect(initialValue: "11", action: SemanticsActions.Increase, finalValue: "12");
            ActAndExpect(initialValue: "12", action: SemanticsActions.Increase, finalValue: "1");

            // Ensure we preserve day period as we roll over.
            TimePickerBodyState pickerState = tester.State<TimePickerBodyState>(TimePicker);
            Assert.Equal(new TimeOfDay(hour: 1, minute: 0), pickerState.SelectedTime);

            ActAndExpect(initialValue: "1", action: SemanticsActions.Decrease, finalValue: "12");
            tester.PumpWidget(new Container()); // clear old boilerplate

            // 24-hour format
            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                initialTime: new TimeOfDay(hour: 23, minute: 0),
                materialType: materialType);
            ActAndExpect(initialValue: "23", action: SemanticsActions.Increase, finalValue: "00");
            ActAndExpect(initialValue: "00", action: SemanticsActions.Increase, finalValue: "01");
            ActAndExpect(initialValue: "01", action: SemanticsActions.Decrease, finalValue: "00");
            ActAndExpect(initialValue: "00", action: SemanticsActions.Decrease, finalValue: "23");

            semantics.Dispose();
        }
    }

    [DebugOnlyFact(DisplayName = "can increment and decrement minutes")]
    public void CanIncrementAndDecrementMinutes()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            var semantics = new SemanticsTester(tester);

            void ActAndExpect(string initialValue, SemanticsActions action, string finalValue)
            {
                SemanticsNode elevenHours = semantics.NodesWith(
                    value: $"Select minutes {initialValue}",
                    ancestor: tester.RenderObject<RenderObject>(DialMinuteControl).DebugSemantics).Single();
                tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(elevenHours.Id, action);
                tester.PumpAndSettle();
                Finds.OneWidget(Find.Descendant(of: DialMinuteControl, matching: Find.Text(finalValue)));
            }

            MediaQueryBoilerplate(
                tester,
                initialTime: new TimeOfDay(hour: 11, minute: 58),
                materialType: materialType);
            ActAndExpect(initialValue: "58", action: SemanticsActions.Increase, finalValue: "59");
            ActAndExpect(initialValue: "59", action: SemanticsActions.Increase, finalValue: "00");

            // Ensure we preserve hour period as we roll over.
            TimePickerBodyState pickerState = tester.State<TimePickerBodyState>(TimePicker);
            Assert.Equal(new TimeOfDay(hour: 11, minute: 0), pickerState.SelectedTime);

            ActAndExpect(initialValue: "00", action: SemanticsActions.Decrease, finalValue: "59");
            ActAndExpect(initialValue: "59", action: SemanticsActions.Decrease, finalValue: "58");

            semantics.Dispose();
        }
    }

    [Fact(DisplayName = "header touch regions are large enough")]
    public void HeaderTouchRegionsAreLargeEnough()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            // Ensure picker is displayed in portrait mode.
            tester.View.PhysicalSize = new Size(400, 800);
            tester.View.DevicePixelRatio = 1;

            MediaQueryBoilerplate(tester, materialType: materialType);

            Size dayPeriodControlSize = tester.GetSize(Find.ByType<DayPeriodControl>());
            Assert.True(dayPeriodControlSize.Width >= 48);
            Assert.True(dayPeriodControlSize.Height >= 80);

            Size hourSize = tester.GetSize(Find.Ancestor(of: Find.Text("7"), matching: Find.ByType<InkWell>()));
            Assert.True(hourSize.Width >= 48);
            Assert.True(hourSize.Height >= 48);

            Size minuteSize = tester.GetSize(Find.Ancestor(of: Find.Text("00"), matching: Find.ByType<InkWell>()));
            Assert.True(minuteSize.Width >= 48);
            Assert.True(minuteSize.Height >= 48);
        }
    }

    [Fact(DisplayName = "Period selector touch target respects accessibility guidelines - Portrait mode")]
    public void PeriodSelectorTouchTargetRespectsAccessibilityGuidelinesPortraitMode()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            var semantics = new SemanticsTester(tester);
            var minInteractiveSize = new Size(
                WidgetConstants.MinInteractiveDimension,
                WidgetConstants.MinInteractiveDimension);

            // Ensure picker is displayed in portrait mode.
            tester.View.PhysicalSize = new Size(600, 1000);

            MediaQueryBoilerplate(tester, materialType: materialType);

            SemanticsNode amButton = semantics.NodesWith(label: AmString).Single();
            Assert.True(amButton.Rect.Size >= minInteractiveSize);

            SemanticsNode pmButton = semantics.NodesWith(label: PmString).Single();
            Assert.True(pmButton.Rect.Size >= minInteractiveSize);

            semantics.Dispose();
        }
    }

    [Fact(DisplayName = "Period selector touch target respects accessibility guidelines - Landscape mode")]
    public void PeriodSelectorTouchTargetRespectsAccessibilityGuidelinesLandscapeMode()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            var semantics = new SemanticsTester(tester);
            var minInteractiveSize = new Size(
                WidgetConstants.MinInteractiveDimension,
                WidgetConstants.MinInteractiveDimension);

            MediaQueryBoilerplate(tester, materialType: materialType);

            SemanticsNode amButton = semantics.NodesWith(label: AmString).Single();
            Assert.True(amButton.Rect.Size >= minInteractiveSize);

            SemanticsNode pmButton = semantics.NodesWith(label: PmString).Single();
            Assert.True(pmButton.Rect.Size >= minInteractiveSize);

            semantics.Dispose();
        }
    }

    [Fact(DisplayName = "Initial entry mode is used")]
    public void InitialEntryModeIsUsed()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                entryMode: TimePickerEntryMode.Input,
                materialType: materialType);
            Finds.NWidgets(Find.ByType<TextField>(), 2);
        }
    }

    [Fact(DisplayName = "Initial time is the default")]
    public void InitialTimeIsTheDefault()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay result = default;
            StartPicker(
                tester,
                time =>
                {
                    result = time!.Value;
                },
                entryMode: TimePickerEntryMode.Input,
                materialType: materialType);
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 7, minute: 0), result);
        }
    }

    [Fact(DisplayName = "Help text is used - Input")]
    public void HelpTextIsUsedInput()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            string helpText = "help";
            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                entryMode: TimePickerEntryMode.Input,
                helpText: helpText,
                materialType: materialType);
            Finds.OneWidget(Find.Text(helpText));
        }
    }

    [Fact(DisplayName = "Help text is used in Material3 - Input")]
    public void HelpTextIsUsedInMaterial3Input()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            string helpText = "help";
            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                entryMode: TimePickerEntryMode.Input,
                helpText: helpText,
                materialType: materialType);
            Finds.OneWidget(Find.Text(helpText));
        }
    }

    [Fact(DisplayName = "Hour label text is used - Input")]
    public void HourLabelTextIsUsedInput()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            string hourLabelText = "Custom hour label";
            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                entryMode: TimePickerEntryMode.Input,
                hourLabelText: hourLabelText,
                materialType: materialType);
            Finds.OneWidget(Find.Text(hourLabelText));
        }
    }

    [Fact(DisplayName = "Minute label text is used - Input")]
    public void MinuteLabelTextIsUsedInput()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            string minuteLabelText = "Custom minute label";
            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                entryMode: TimePickerEntryMode.Input,
                minuteLabelText: minuteLabelText,
                materialType: materialType);
            Finds.OneWidget(Find.Text(minuteLabelText));
        }
    }

    [Fact(DisplayName = "Invalid error text is used - Input")]
    public void InvalidErrorTextIsUsedInput()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            string errorInvalidText = "Custom validation error";
            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                entryMode: TimePickerEntryMode.Input,
                errorInvalidText: errorInvalidText,
                materialType: materialType);
            // Input invalid time (hour) to force validation error
            tester.EnterText(Find.ByType<TextField>().First, "88");
            MaterialLocalizations materialLocalizations = MaterialLocalizations.Of(
                tester.Element(Find.ByType<TextButton>().First));
            // Tap the ok button to trigger the validation error with custom translation
            tester.Tap(Find.Text(materialLocalizations.OkButtonLabel));
            tester.PumpAndSettle(TimeSpan.FromSeconds(1));
            Finds.OneWidget(Find.Text(errorInvalidText));
        }
    }

    [Fact(DisplayName = "TimePicker default entry icons")]
    public void TimePickerDefaultEntryIcons()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            tester.PumpWidget(new MaterialApp(home: new TimePickerDialog(initialTime: TimeOfDay.Now())));

            // Check that the default icon for the dial mode is displayed.
            Finds.OneWidget(Find.ByIcon(Icons.KeyboardOutlined));
            Finds.Nothing(Find.ByIcon(Icons.AccessTime));
            // Tap the icon to switch to input mode.
            tester.Tap(Find.ByIcon(Icons.KeyboardOutlined));
            tester.PumpAndSettle();
            // Check that the icon for the input mode is displayed.
            Finds.OneWidget(Find.ByIcon(Icons.AccessTime));
            Finds.Nothing(Find.ByIcon(Icons.KeyboardOutlined));
        }
    }

    [Fact(DisplayName = "Can override TimePicker entry icons")]
    public void CanOverrideTimePickerEntryIcons()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            var customInputIcon = new Icon(Icons.TextFields);
            var customTimerIcon = new Icon(Icons.Watch);

            tester.PumpWidget(new MaterialApp(home: new TimePickerDialog(
                initialTime: TimeOfDay.Now(),
                switchToInputEntryModeIcon: customInputIcon,
                switchToTimerEntryModeIcon: customTimerIcon)));

            // Check that the custom icons are displayed.
            Finds.OneWidget(Find.ByIcon(Icons.TextFields));
            Finds.Nothing(Find.ByIcon(Icons.Watch));
            // Tap the custom icon to switch to input mode.
            tester.Tap(Find.ByIcon(Icons.TextFields));
            tester.PumpAndSettle();
            // Check that the custom icon for the input mode is displayed.
            Finds.Nothing(Find.ByIcon(Icons.TextFields));
            Finds.OneWidget(Find.ByIcon(Icons.Watch));
        }
    }

    [Fact(DisplayName = "Can switch from input to dial entry mode")]
    public void CanSwitchFromInputToDialEntryMode()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                entryMode: TimePickerEntryMode.Input,
                materialType: materialType);
            tester.Tap(Find.ByIcon(Icons.AccessTime));
            tester.PumpAndSettle();
            Finds.Nothing(Find.ByType<TextField>());
        }
    }

    [Fact(DisplayName = "Can switch from dial to input entry mode")]
    public void CanSwitchFromDialToInputEntryMode()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            MediaQueryBoilerplate(tester, alwaysUse24HourFormat: true, materialType: materialType);
            tester.Tap(Find.ByIcon(Icons.KeyboardOutlined));
            tester.PumpAndSettle();
            Finds.Widgets(Find.ByType<TextField>());
        }
    }

    [Fact(DisplayName = "Can not switch out of inputOnly mode")]
    public void CanNotSwitchOutOfInputOnlyMode()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                entryMode: TimePickerEntryMode.InputOnly,
                materialType: materialType);
            Finds.Widgets(Find.ByType<TextField>());
            Finds.Nothing(Find.ByIcon(Icons.AccessTime));
        }
    }

    [Fact(DisplayName = "Can not switch out of dialOnly mode")]
    public void CanNotSwitchOutOfDialOnlyMode()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                entryMode: TimePickerEntryMode.DialOnly,
                materialType: materialType);
            Finds.Nothing(Find.ByType<TextField>());
            Finds.Nothing(Find.ByIcon(Icons.KeyboardOutlined));
        }
    }

    [Fact(DisplayName = "Switching to dial entry mode triggers entry callback")]
    public void SwitchingToDialEntryModeTriggersEntryCallback()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            bool triggeredCallback = false;

            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                entryMode: TimePickerEntryMode.Input,
                onEntryModeChange: mode =>
                {
                    if (mode == TimePickerEntryMode.Dial)
                    {
                        triggeredCallback = true;
                    }
                },
                materialType: materialType);

            tester.Tap(Find.ByIcon(Icons.AccessTime));
            tester.PumpAndSettle();
            Assert.True(triggeredCallback);
        }
    }

    [Fact(DisplayName = "Switching to input entry mode triggers entry callback")]
    public void SwitchingToInputEntryModeTriggersEntryCallback()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            bool triggeredCallback = false;

            MediaQueryBoilerplate(
                tester,
                alwaysUse24HourFormat: true,
                onEntryModeChange: mode =>
                {
                    if (mode == TimePickerEntryMode.Input)
                    {
                        triggeredCallback = true;
                    }
                },
                materialType: materialType);

            tester.Tap(Find.ByIcon(Icons.KeyboardOutlined));
            tester.PumpAndSettle();
            Assert.True(triggeredCallback);
        }
    }

    [Fact(DisplayName = "Can double tap hours (when selected) to enter input mode")]
    public void CanDoubleTapHoursWhenSelectedToEnterInputMode()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            MediaQueryBoilerplate(tester, materialType: materialType);
            Finder hourFinder = Find.Ancestor(of: Find.Text("7"), matching: Find.ByType<InkWell>());

            Finds.Nothing(Find.ByType<TextField>());

            // Double tap the hour.
            tester.Tap(hourFinder);
            tester.Pump(Ms(100));
            tester.Tap(hourFinder);
            tester.PumpAndSettle();

            Finds.Widgets(Find.ByType<TextField>());
        }
    }

    [Fact(DisplayName = "Can not double tap hours (when not selected) to enter input mode")]
    public void CanNotDoubleTapHoursWhenNotSelectedToEnterInputMode()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            MediaQueryBoilerplate(tester, materialType: materialType);
            Finder hourFinder = Find.Ancestor(of: Find.Text("7"), matching: Find.ByType<InkWell>());
            Finder minuteFinder = Find.Ancestor(of: Find.Text("00"), matching: Find.ByType<InkWell>());

            Finds.Nothing(Find.ByType<TextField>());

            // Switch to minutes mode.
            tester.Tap(minuteFinder);
            tester.PumpAndSettle();

            // Double tap the hour.
            tester.Tap(hourFinder);
            tester.Pump(Ms(100));
            tester.Tap(hourFinder);
            tester.PumpAndSettle();

            Finds.Nothing(Find.ByType<TextField>());
        }
    }

    [Fact(DisplayName = "Can double tap minutes (when selected) to enter input mode")]
    public void CanDoubleTapMinutesWhenSelectedToEnterInputMode()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            MediaQueryBoilerplate(tester, materialType: materialType);
            Finder minuteFinder = Find.Ancestor(of: Find.Text("00"), matching: Find.ByType<InkWell>());

            Finds.Nothing(Find.ByType<TextField>());

            // Switch to minutes mode.
            tester.Tap(minuteFinder);
            tester.PumpAndSettle();

            // Double tap the minutes.
            tester.Tap(minuteFinder);
            tester.Pump(Ms(100));
            tester.Tap(minuteFinder);
            tester.PumpAndSettle();

            Finds.Widgets(Find.ByType<TextField>());
        }
    }

    [Fact(DisplayName = "Can not double tap minutes (when not selected) to enter input mode")]
    public void CanNotDoubleTapMinutesWhenNotSelectedToEnterInputMode()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            MediaQueryBoilerplate(tester, materialType: materialType);
            Finder minuteFinder = Find.Ancestor(of: Find.Text("00"), matching: Find.ByType<InkWell>());

            Finds.Nothing(Find.ByType<TextField>());

            // Double tap the minutes.
            tester.Tap(minuteFinder);
            tester.Pump(Ms(100));
            tester.Tap(minuteFinder);
            tester.PumpAndSettle();

            Finds.Nothing(Find.ByType<TextField>());
        }
    }

    [Fact(DisplayName = "Entered text returns time")]
    public void EnteredTextReturnsTime()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay result = default;
            StartPicker(
                tester,
                time =>
                {
                    result = time!.Value;
                },
                entryMode: TimePickerEntryMode.Input,
                materialType: materialType);
            tester.EnterText(Find.ByType<TextField>().First, "9");
            tester.EnterText(Find.ByType<TextField>().Last, "12");
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 9, minute: 12), result);
        }
    }

    [Fact(DisplayName = "Toggle to dial mode keeps selected time")]
    public void ToggleToDialModeKeepsSelectedTime()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay result = default;
            StartPicker(
                tester,
                time =>
                {
                    result = time!.Value;
                },
                entryMode: TimePickerEntryMode.Input,
                materialType: materialType);
            tester.EnterText(Find.ByType<TextField>().First, "8");
            tester.EnterText(Find.ByType<TextField>().Last, "15");
            tester.Tap(Find.ByIcon(Icons.AccessTime));
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 8, minute: 15), result);
        }
    }

    [Fact(DisplayName = "Invalid text prevents dismissing")]
    public void InvalidTextPreventsDismissing()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay? result = null;
            StartPicker(
                tester,
                time =>
                {
                    result = time;
                },
                entryMode: TimePickerEntryMode.Input,
                materialType: materialType);

            // Invalid hour.
            tester.EnterText(Find.ByType<TextField>().First, "88");
            tester.EnterText(Find.ByType<TextField>().Last, "15");
            FinishPicker(tester);
            Assert.Null(result);

            // Invalid minute.
            tester.EnterText(Find.ByType<TextField>().First, "8");
            tester.EnterText(Find.ByType<TextField>().Last, "95");
            FinishPicker(tester);
            Assert.Null(result);

            tester.EnterText(Find.ByType<TextField>().First, "8");
            tester.EnterText(Find.ByType<TextField>().Last, "15");
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 8, minute: 15), result);
        }
    }

    // Fixes regression that was reverted in
    // https://github.com/flutter/flutter/pull/64094#pullrequestreview-469836378.
    [Fact(DisplayName = "Ensure hour/minute fields are top-aligned with the separator")]
    public void EnsureHourMinuteFieldsAreTopAlignedWithTheSeparator()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            StartPicker(tester, _ => { }, entryMode: TimePickerEntryMode.Input, materialType: materialType);
            double hourFieldTop = tester.GetTopLeft(Find.ByType<HourTextField>()).Dy;
            double minuteFieldTop = tester.GetTopLeft(Find.ByType<MinuteTextField>()).Dy;
            double separatorTop = tester.GetTopLeft(Find.ByType<TimeSelectorSeparator>()).Dy;
            Assert.Equal(separatorTop, hourFieldTop);
            Assert.Equal(separatorTop, minuteFieldTop);
        }
    }

    [Fact(DisplayName = "Can switch between hour/minute fields using keyboard input action")]
    public void CanSwitchBetweenHourMinuteFieldsUsingKeyboardInputAction()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            StartPicker(tester, _ => { }, entryMode: TimePickerEntryMode.Input, materialType: materialType);

            Finder hourFinder = Find.ByType<TextField>().First;
            TextField hourField = tester.Widget<TextField>(hourFinder);
            tester.Tap(hourFinder);
            Assert.True(hourField.FocusNode!.HasFocus);

            tester.EnterText(Find.ByType<TextField>().First, "08");
            Finder minuteFinder = Find.ByType<TextField>().Last;
            TextField minuteField = tester.Widget<TextField>(minuteFinder);
            Assert.False(hourField.FocusNode!.HasFocus);
            Assert.True(minuteField.FocusNode!.HasFocus);

            Assert.Equal("TextInputAction.done", tester.TestTextInput.SetClientArgs!["inputAction"]);
            tester.TestTextInput.ReceiveAction(TextInputAction.Done);
            EventLoop.FlushMicrotasks(); // The focus change applies in a microtask.
            Assert.False(hourField.FocusNode!.HasFocus);
            Assert.False(minuteField.FocusNode!.HasFocus);
        }
    }

    [Fact(DisplayName = "Time Picker state restoration test - dial mode")]
    public void TimePickerStateRestorationTestDialMode()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay? result = null;
            Offset center = (StartPicker(
                tester,
                time =>
                {
                    result = time;
                },
                restorationId: "restorable_time_picker",
                materialType: materialType))!.Value;
            var hour6 = new Offset(center.Dx, center.Dy + 50); // 6:00
            var min45 = new Offset(center.Dx - 50, center.Dy); // 45 mins (or 9:00 hours)

            tester.TapAt(hour6);
            tester.Pump(Ms(50));
            tester.RestartAndRestore();
            tester.TapAt(min45);
            tester.Pump(Ms(50));
            TestRestorationData restorationData = tester.GetRestorationData();
            tester.RestartAndRestore();
            // Setting to PM adds 12 hours (18:45)
            tester.Tap(Find.Text(PmString));
            tester.Pump(Ms(50));
            tester.RestartAndRestore();
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 18, minute: 45), result);

            // Test restoring from before PM was selected (6:45)
            tester.RestoreFrom(restorationData);
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 6, minute: 45), result);
        }
    }

    [Fact(DisplayName = "Time Picker state restoration test - input mode")]
    public void TimePickerStateRestorationTestInputMode()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay? result = null;
            StartPicker(
                tester,
                time =>
                {
                    result = time;
                },
                entryMode: TimePickerEntryMode.Input,
                restorationId: "restorable_time_picker",
                materialType: materialType);
            tester.EnterText(Find.ByType<TextField>().First, "9");
            tester.Pump(Ms(50));
            tester.RestartAndRestore();

            tester.EnterText(Find.ByType<TextField>().Last, "12");
            tester.Pump(Ms(50));
            TestRestorationData restorationData = tester.GetRestorationData();
            tester.RestartAndRestore();

            // Setting to PM adds 12 hours (21:12)
            tester.Tap(Find.Text(PmString));
            tester.Pump(Ms(50));
            tester.RestartAndRestore();

            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 21, minute: 12), result);

            // Restoring from before PM was set (9:12)
            tester.RestoreFrom(restorationData);
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 9, minute: 12), result);
        }
    }

    [Fact(DisplayName = "Time Picker state restoration test - switching modes")]
    public void TimePickerStateRestorationTestSwitchingModes()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay? result = null;
            Offset center = (StartPicker(
                tester,
                time =>
                {
                    result = time;
                },
                restorationId: "restorable_time_picker",
                materialType: materialType))!.Value;

            TestRestorationData restorationData = tester.GetRestorationData();
            // Switch to input mode from dial mode.
            tester.Tap(Find.ByIcon(Icons.KeyboardOutlined));
            tester.Pump(Ms(50));
            tester.RestartAndRestore();

            // Select time using input mode controls.
            tester.EnterText(Find.ByType<TextField>().First, "9");
            tester.EnterText(Find.ByType<TextField>().Last, "12");
            tester.Pump(Ms(50));
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 9, minute: 12), result);

            // Restoring from dial mode.
            tester.RestoreFrom(restorationData);
            var hour6 = new Offset(center.Dx, center.Dy + 50); // 6:00
            var min45 = new Offset(center.Dx - 50, center.Dy); // 45 mins (or 9:00 hours)

            tester.TapAt(hour6);
            tester.Pump(Ms(50));
            tester.RestartAndRestore();
            tester.TapAt(min45);
            tester.Pump(Ms(50));
            FinishPicker(tester);
            Assert.Equal(new TimeOfDay(hour: 6, minute: 45), result);
        }
    }

    [Fact(DisplayName = "Fields are empty and show correct hints when emptyInitialInput is true")]
    public void FieldsAreEmptyAndShowCorrectHintsWhenEmptyInitialInputIsTrue()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            StartPicker(
                tester,
                _ => { },
                entryMode: TimePickerEntryMode.Input,
                materialType: materialType,
                emptyInitialInput: true);
            tester.Pump();

            List<TextField> textFields = tester.WidgetList<TextField>(Find.ByType<TextField>()).ToList();

            Assert.Equal("", textFields[0].Controller?.Text); // hour
            Assert.Equal("", textFields[1].Controller?.Text); // minute
            Assert.Null(textFields[0].Decoration?.HintText);
            Assert.Null(textFields[1].Decoration?.HintText);
            FinishPicker(tester);
        }
    }

    [Fact(DisplayName = "User sets hour/minute after initially empty fields")]
    public void UserSetsHourMinuteAfterInitiallyEmptyFields()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay result = default;
            StartPicker(
                tester,
                time =>
                {
                    result = time!.Value;
                },
                entryMode: TimePickerEntryMode.Input,
                materialType: materialType,
                emptyInitialInput: true);

            List<TextField> textFields = tester.WidgetList<TextField>(Find.ByType<TextField>()).ToList();

            Assert.Equal("", textFields[0].Controller?.Text); // hour
            Assert.Equal("", textFields[1].Controller?.Text); // minute
            Assert.Null(textFields[0].Decoration?.HintText);
            Assert.Null(textFields[1].Decoration?.HintText);

            tester.EnterText(Find.ByType<TextField>().First, "11");
            tester.EnterText(Find.ByType<TextField>().Last, "30");
            FinishPicker(tester);

            Assert.Equal(new TimeOfDay(hour: 11, minute: 30), result);
        }
    }

    [Fact(DisplayName = "User overrides default values when emptyInitialInput is false")]
    public void UserOverridesDefaultValuesWhenEmptyInitialInputIsFalse()
    {
        foreach (MaterialType materialType in Enum.GetValues<MaterialType>())
        {
            using FrameworkDartTester tester = CreateTester();
            TimeOfDay result = default;
            StartPicker(
                tester,
                time =>
                {
                    result = time!.Value;
                },
                entryMode: TimePickerEntryMode.Input,
                materialType: materialType);

            List<TextField> textFields = tester.WidgetList<TextField>(Find.ByType<TextField>()).ToList();

            Assert.Equal("7", textFields[0].Controller?.Text); // hour
            Assert.Equal("00", textFields[1].Controller?.Text); // minute

            tester.EnterText(Find.ByType<TextField>().First, "8");
            tester.EnterText(Find.ByType<TextField>().Last, "15");
            tester.Pump();
            FinishPicker(tester);

            Assert.Equal(new TimeOfDay(hour: 8, minute: 15), result);
        }
    }

    [Theory(DisplayName = "Material2/Material3 - Time selector separator default text style")]
    [InlineData(true)]
    [InlineData(false)]
    public void TimeSelectorSeparatorDefaultTextStyle(bool material3)
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: material3);
        StartPicker(tester, _ => { }, theme: theme);

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text(":"));
        Assert.Equal(theme.ColorScheme.OnSurface, paragraph.Text.Style!.Color);
        Assert.Equal((material3 ? 57.0 : 56.0), paragraph.Text.Style!.FontSize);
    }

    [Fact(DisplayName = "provides semantics information for hour/minute mode announcement")]
    public void ProvidesSemanticsInformationForHourMinuteModeAnnouncement()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var time = new TimeOfDay(hour: 8, minute: 12);

        MediaQueryBoilerplate(tester, initialTime: time, materialType: MaterialType.Material3);

        MaterialLocalizations localizations = MaterialLocalizations.Of(tester.Element(Find.ByType<TimePickerDialog>()));

        string formattedHour = localizations.FormatHour(time);
        string formattedMinute = localizations.FormatMinute(time);

        Assert.Single(semantics.NodesWith(value: $"{localizations.TimePickerHourModeAnnouncement} {formattedHour}"));
        Assert.Single(
            semantics.NodesWith(value: $"{localizations.TimePickerMinuteModeAnnouncement} {formattedMinute}"));

        semantics.Dispose();
    }

    [Fact(DisplayName = "provides semantics information for the header (selected time)")]
    public void ProvidesSemanticsInformationForTheHeaderSelectedTime()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var initialTime = new TimeOfDay(hour: 7, minute: 15);

        MediaQueryBoilerplate(tester, initialTime: initialTime, materialType: MaterialType.Material3);

        MaterialLocalizations localizations = MaterialLocalizations.Of(tester.Element(Find.ByType<TimePickerDialog>()));
        string expectedLabel12Hour = localizations.FormatTimeOfDay(initialTime);
        string expectedHelpText = localizations.TimePickerDialHelpText;

        semantics.ExpectIncludesNodeWith(label: $"{expectedLabel12Hour}\n{expectedHelpText}");

        semantics.Dispose();
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/153549.
    [Fact(DisplayName = "Time picker hour minute does not resize on error")]
    public void TimePickerHourMinuteDoesNotResizeOnError()
    {
        using FrameworkDartTester tester = CreateTester();
        StartPicker(tester, _ => { }, entryMode: TimePickerEntryMode.Input);

        Assert.Equal(new Size(96.0, 70.0), tester.GetSize(FindBorderPainter().First));

        // Enter invalid hour.
        tester.EnterText(Find.ByType<TextField>().First, "AB");
        tester.Tap(Find.Text(OkString));

        Assert.Equal(new Size(96.0, 70.0), tester.GetSize(FindBorderPainter().First));
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/153549.
    [Fact(DisplayName = "Material2 - Time picker hour minute does not resize on error")]
    public void Material2TimePickerHourMinuteDoesNotResizeOnError()
    {
        using FrameworkDartTester tester = CreateTester();
        StartPicker(tester, _ => { }, entryMode: TimePickerEntryMode.Input, materialType: MaterialType.Material2);

        Assert.Equal(new Size(96.0, 70.0), tester.GetSize(FindBorderPainter().First));

        // Enter invalid hour.
        tester.EnterText(Find.ByType<TextField>().First, "AB");
        tester.Tap(Find.Text(OkString));

        Assert.Equal(new Size(96.0, 70.0), tester.GetSize(FindBorderPainter().First));
    }

    // Regression test for https://github.com/flutter/flutter/issues/162229.
    [Fact(DisplayName =
        "Time picker spacing between time control and day period control for locales using \"a h:mm\" pattern")]
    public void TimePickerSpacingBetweenTimeControlAndDayPeriodControlForLocalesUsingAHMmPattern()
    {
        using FrameworkDartTester tester = CreateTester();
        Finder amMaterialFinder = Find.Descendant(
            of: Find.ByType<AmPmButton>().First,
            matching: Find.ByType<Material.Material>());
        Finder timeControlFinder = Find.Ancestor(of: Find.Text("7"), matching: Find.ByType<Row>()).First;

        // Render in portrait mode.
        tester.View.PhysicalSize = new Size(800, 800.5);
        tester.View.DevicePixelRatio = 1;
        MediaQueryBoilerplate(tester, materialType: MaterialType.Material3, locale: new Locale("ko", "KR"));

        double dayPeriodPortraitGap = 12.0; // From Material spec.
        Assert.Equal(
            dayPeriodPortraitGap,
            tester.GetBottomLeft(timeControlFinder).Dx - tester.GetBottomRight(amMaterialFinder).Dx);

        // Dismiss the dialog.
        MaterialLocalizations materialLocalizations = MaterialLocalizations.Of(
            tester.Element(Find.ByType<TextButton>().First));
        tester.Tap(Find.Text(materialLocalizations.OkButtonLabel));
        tester.PumpAndSettle();

        // Render in landscape mode.
        tester.View.PhysicalSize = new Size(800.5, 800);
        tester.View.DevicePixelRatio = 1;
        MediaQueryBoilerplate(tester, materialType: MaterialType.Material3, locale: new Locale("ko", "KR"));

        double dayPeriodLandscapeGap = 16.0; // From Material spec.
        Assert.Equal(
            dayPeriodLandscapeGap,
            tester.GetTopLeft(timeControlFinder).Dy - tester.GetBottomLeft(amMaterialFinder).Dy);
    }

    [Theory(DisplayName = "AM/PM buttons have correct selected/checked semantics for platform variant")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void AMPMButtonsHaveCorrectSelectedCheckedSemanticsForPlatformVariant(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/173302
        tester.PumpWidget(new MaterialApp(home: new Builder(builder: context =>
        {
            return new TextButton(
                onPressed: () =>
                {
                    MaterialTimePickers.ShowTimePicker(
                        context: context,
                        initialTime: new TimeOfDay(hour: 14, minute: 0));
                },
                child: new Text("Open Picker"));
        })));

        tester.Tap(Find.Text("Open Picker"));
        tester.PumpAndSettle();

        Finder pmButtonSemantics = Find.Ancestor(
            of: Find.WidgetWithText<InkWell>("PM"),
            matching: Find.ByWidgetPredicate(widget => widget is Semantics { Properties.Button: true }));

        Finder amButtonSemantics = Find.Ancestor(
            of: Find.WidgetWithText<InkWell>("AM"),
            matching: Find.ByWidgetPredicate(widget => widget is Semantics { Properties.Button: true }));

        bool? GetPlatformSemanticProperty(Semantics semantics)
        {
            return PlatformDefaults.TargetPlatform switch
            {
                TargetPlatform.IOS => semantics.Properties.Selected,
                _ => semantics.Properties.Checked,
            };
        }

        Assert.True(GetPlatformSemanticProperty(tester.Widget<Semantics>(pmButtonSemantics)));
        Assert.False(GetPlatformSemanticProperty(tester.Widget<Semantics>(amButtonSemantics)));
    }

    [Fact(DisplayName = "TimePickerDialog does not crash at zero area")]
    public void TimePickerDialogDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new TimePickerDialog(
            initialTime: new TimeOfDay(
            hour: 10,
            minute: 12))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<TimePickerDialog>()));
    }

    private static readonly Finder FindDialPaint = Find.Descendant(
        of: Find.ByType<Dial>(),
        matching: Find.ByWidgetPredicate(w => w is CustomPaint));

    private sealed class PickerObserver : NavigatorObserver
    {
        public int PickerCount { get; set; } = 0;

        public override void DidPush(Route route, Route? previousRoute)
        {
            if (route is DialogRoute<TimeOfDay?>)
            {
                PickerCount++;
            }
            base.DidPush(route, previousRoute);
        }

        public override void DidPop(Route route, Route? previousRoute)
        {
            if (route is DialogRoute<TimeOfDay?>)
            {
                PickerCount--;
            }
            base.DidPop(route, previousRoute);
        }
    }

    private static void MediaQueryBoilerplate(
        FrameworkDartTester tester,
        MaterialType materialType,
        bool alwaysUse24HourFormat = false,
        TimeOfDay? initialTime = null,
        TextScaler? textScaler = null,
        TimePickerEntryMode entryMode = TimePickerEntryMode.Dial,
        string? helpText = null,
        string? hourLabelText = null,
        string? minuteLabelText = null,
        string? errorInvalidText = null,
        bool accessibleNavigation = false,
        EntryModeChangeCallback? onEntryModeChange = null,
        bool tapButton = true,
        Orientation? orientation = null,
        Locale? locale = null)
    {
        TimeOfDay initialTimeValue = initialTime ?? new TimeOfDay(hour: 7, minute: 0);
        TextScaler textScalerValue = textScaler ?? TextScaler.NoScaling;
        Locale localeValue = locale ?? new Locale("en", "US");
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: materialType == MaterialType.Material3),
            locale: localeValue,
            supportedLocales: [localeValue],
            localizationsDelegates: GlobalMaterialLocalizations.Delegates,
            builder: (_, child) =>
            {
                return new MediaQuery(
                    data: new MediaQueryData(
                        AlwaysUse24HourFormat: alwaysUse24HourFormat,
                        TextScaler: textScalerValue,
                        AccessibleNavigation: accessibleNavigation,
                        Size: tester.View.PhysicalSize / tester.View.DevicePixelRatio),
                    child: child!);
            },
            home: new Builder(builder: context =>
            {
                return new TextButton(
                    onPressed: () =>
                    {
                        MaterialTimePickers.ShowTimePicker(
                            context: context,
                            initialTime: initialTimeValue,
                            initialEntryMode: entryMode,
                            helpText: helpText,
                            hourLabelText: hourLabelText,
                            minuteLabelText: minuteLabelText,
                            errorInvalidText: errorInvalidText,
                            onEntryModeChanged: onEntryModeChange,
                            orientation: orientation);
                    },
                    child: new Text("X"));
            })));
        if (tapButton)
        {
            tester.Tap(Find.Text("X"));
        }
        tester.PumpAndSettle();
    }

    private static readonly Finder DialHourControl = Find.ByType<DialHourControl>();

    private static readonly Finder DialMinuteControl = Find.ByType<DialMinuteControl>();

    private static readonly Finder TimePicker = Find.ByType<TimePickerBody>();

    private sealed class TimePickerLauncher : StatefulWidget
    {
        public TimePickerLauncher(
            Action<TimeOfDay?> onChanged,
            bool emptyInitialInput,
            TimePickerEntryMode entryMode = TimePickerEntryMode.Dial,
            string? restorationId = null,
            string? cancelText = null,
            string? confirmText = null)
        {
            OnChanged = onChanged;
            EntryMode = entryMode;
            RestorationId = restorationId;
            CancelText = cancelText;
            ConfirmText = confirmText;
            EmptyInitialInput = emptyInitialInput;
        }

        public Action<TimeOfDay?> OnChanged { get; }

        public TimePickerEntryMode EntryMode { get; }

        public string? RestorationId { get; }

        public string? CancelText { get; }

        public string? ConfirmText { get; }

        public bool EmptyInitialInput { get; }

        public override TimePickerLauncherState CreateState() => new TimePickerLauncherState();
    }

    private sealed class TimePickerLauncherState : RestorationState<TimePickerLauncher>
    {
        protected override string? RestorationId => Widget.RestorationId;

        private RestorableRouteFuture<TimeOfDay?>? _routeFuture;

        private RestorableRouteFuture<TimeOfDay?> RestorableTimePickerRouteFuture =>
            _routeFuture ??= new RestorableRouteFuture<TimeOfDay?>(
                onComplete: SelectTime,
                onPresent: (navigator, _) => navigator.RestorablePush(
                    TimePickerRoute,
                    arguments: new Dictionary<string, object?>
                    {
                        ["entry_mode"] = (int)Widget.EntryMode,
                        ["cancel_text"] = Widget.CancelText,
                        ["confirm_text"] = Widget.ConfirmText,
                    }));

        public override void Dispose()
        {
            RestorableTimePickerRouteFuture.Dispose();
            base.Dispose();
        }

        private static Route TimePickerRoute(BuildContext context, object? arguments)
        {
            var args = (IDictionary)arguments!;
            var entryMode = (TimePickerEntryMode)Convert.ToInt32(args["entry_mode"]);
            string? cancelText = (string?)args["cancel_text"];
            string? confirmText = (string?)args["confirm_text"];
            return new DialogRoute<TimeOfDay?>(
                context: context,
                builder: _ =>
                {
                    return new TimePickerDialog(
                        restorationId: "time_picker_dialog",
                        initialTime: new TimeOfDay(hour: 7, minute: 0),
                        initialEntryMode: entryMode,
                        cancelText: cancelText,
                        confirmText: confirmText);
                });
        }

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
        {
            RegisterForRestoration(RestorableTimePickerRouteFuture, "time_picker_route_future");
        }

        private void SelectTime(TimeOfDay? newSelectedTime)
        {
            Widget.OnChanged(newSelectedTime);
        }

        public override Widget Build(BuildContext context)
        {
            return new Material.Material(child: new Center(child: new Builder(builder: context =>
            {
                return new ElevatedButton(
                    child: new Text("X"),
                    onPressed: async () =>
                    {
                        if (Widget.RestorationId is null)
                        {
                            Widget.OnChanged(await MaterialTimePickers.ShowTimePicker(
                                context: context,
                                initialTime: new TimeOfDay(hour: 7, minute: 0),
                                initialEntryMode: Widget.EntryMode,
                                emptyInitialInput: Widget.EmptyInitialInput));
                        }
                        else
                        {
                            RestorableTimePickerRouteFuture.Present();
                        }
                    });
            })));
        }
    }

    public enum MaterialType
    {
        Material2,
        Material3,
    }

    private static Offset? StartPicker(
        FrameworkDartTester tester,
        Action<TimeOfDay?> onChanged,
        TimePickerEntryMode entryMode = TimePickerEntryMode.Dial,
        string? restorationId = null,
        ThemeData? theme = null,
        MaterialType? materialType = null,
        string? cancelText = null,
        string? confirmText = null,
        bool emptyInitialInput = false,
        Locale? locale = null,
        bool? alwaysUse24HourFormat = null)
    {
        tester.PumpWidget(new MaterialApp(
            theme: theme ?? new ThemeData(useMaterial3: materialType == MaterialType.Material3),
            restorationScopeId: "app",
            locale: locale,
            supportedLocales: locale is null ? [new Locale("en", "US")] : [locale],
            localizationsDelegates: locale is null ? null : GlobalMaterialLocalizations.Delegates,
            builder: alwaysUse24HourFormat is null
                ? null
                : (context, child) =>
                {
                    return new MediaQuery(
                        data: MediaQuery.Of(context).CopyWith(alwaysUse24HourFormat: alwaysUse24HourFormat),
                        child: child!);
                },
            home: new TimePickerLauncher(
                onChanged: onChanged,
                entryMode: entryMode,
                restorationId: restorationId,
                cancelText: cancelText,
                confirmText: confirmText,
                emptyInitialInput: emptyInitialInput)));
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Finder customPaintFinder = Find.Descendant(
            of: Find.ByType<Dial>(),
            matching: Find.ByType<CustomPaint>());
        return entryMode == TimePickerEntryMode.Dial ? tester.GetCenter(customPaintFinder) : null;
    }

    private static void FinishPicker(FrameworkDartTester tester)
    {
        MaterialLocalizations materialLocalizations = MaterialLocalizations.Of(
            tester.Element(Find.ByType<ElevatedButton>()));
        tester.Tap(Find.Text(materialLocalizations.OkButtonLabel));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
    }

    [DebugOnlyFact(DisplayName = "Material3 - Dial background uses correct default color")]
    public void Material3DialBackgroundUsesCorrectDefaultColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        Widget BuildTimePicker(ThemeData themeData)
        {
            return new MaterialApp(
                theme: themeData,
                home: new Material.Material(child: new Center(child: new Builder(builder: context =>
                {
                    return new ElevatedButton(
                        child: new Text("X"),
                        onPressed: () =>
                        {
                            MaterialTimePickers.ShowTimePicker(
                                context: context,
                                initialTime: new TimeOfDay(hour: 7, minute: 0));
                        });
                }))));
        }

        tester.PumpWidget(BuildTimePicker(theme));

        // Open the time picker dialog.
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        // Test default dial background color.
        RenderBox dial = tester.FirstRenderObject<RenderBox>(Find.ByType<CustomPaint>());
        PaintAssert.Paints(
            dial,
            PaintPattern.Paints
                .Circle(color: theme.ColorScheme.SurfaceContainerHighest)
                .Circle(color: new Color(theme.ColorScheme.Primary.Value)));

        tester.Tap(Find.Text(OkString)); // dismiss the dialog
        tester.PumpAndSettle();

        // Test dial background color when theme color scheme is changed.
        theme = theme.CopyWith(colorScheme: theme.ColorScheme.CopyWith(surfaceVariant: new Color(0xffff0000)));
        tester.PumpWidget(BuildTimePicker(theme));

        // Open the time picker dialog.
        tester.Tap(Find.Text("X"));
        tester.PumpAndSettle();

        dial = tester.FirstRenderObject<RenderBox>(Find.ByType<CustomPaint>());
        PaintAssert.Paints(
            dial,
            PaintPattern.Paints
                .Circle(color: theme.ColorScheme.SurfaceContainerHighest)
                .Circle(color: new Color(theme.ColorScheme.Primary.Value)));
    }

    [Fact(DisplayName = "Barrier color")]
    public void BarrierColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material
            .Material(child: new Center(child: new Builder(builder: context =>
        {
            return new ElevatedButton(
                child: new Text("X"),
                onPressed: () => MaterialTimePickers.ShowTimePicker(
                    context: context,
                    initialTime: new TimeOfDay(hour: 7, minute: 0)));
        })))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        Assert.Equal(
            Theme.Of(tester.Element(Find.ByType<ElevatedButton>())).ColorScheme.Scrim.WithAlpha(0x52),
            tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last).Color);

        // Dismiss the dialog.
        tester.TapAt(new Offset(10.0, 10.0));

        tester.PumpWidget(new MaterialApp(home: new Material
            .Material(child: new Center(child: new Builder(builder: context =>
        {
            return new ElevatedButton(
                child: new Text("X"),
                onPressed: () => MaterialTimePickers.ShowTimePicker(
                    context: context,
                    barrierColor: MaterialColors.Pink,
                    initialTime: new TimeOfDay(hour: 7, minute: 0)));
        })))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        Assert.Equal(MaterialColors.Pink, tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last).Color);
    }

    [Fact(DisplayName = "Barrier Label")]
    public void BarrierLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material
            .Material(child: new Center(child: new Builder(builder: context =>
        {
            return new ElevatedButton(
                child: new Text("X"),
                onPressed: () => MaterialTimePickers.ShowTimePicker(
                    context: context,
                    barrierLabel: "Custom Label",
                    initialTime: new TimeOfDay(hour: 7, minute: 0)));
        })))));

        // Open the dialog.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.PumpAndSettle();
        Assert.Equal(
            "Custom Label",
            tester.Widget<ModalBarrier>(Find.ByType<ModalBarrier>().Last).SemanticsLabel);
    }
}
