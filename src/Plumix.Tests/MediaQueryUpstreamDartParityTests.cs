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

// Dart parity source: flutter/packages/flutter/test/widgets/media_query_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MediaQueryUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "MediaQuery.of finds a MediaQueryData when there is one")]
    public void MediaQueryOfFindsAMediaQueryDataWhenThereIsOne()
    {
        using FrameworkDartTester tester = CreateTester();
        bool tested = false;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Builder(builder: context =>
            {
                MediaQueryData data = MediaQuery.Of(context);
                Assert.NotNull(data);
                tested = true;
                return new Container();
            })));
        object? exception = tester.TakeException();
        Assert.Null(exception);
        Assert.True(tested);
    }

    [Fact(DisplayName = "MediaQuery.maybeOf defaults to null")]
    public void MediaQueryMaybeOfDefaultsToNull()
    {
        using FrameworkDartTester tester = CreateTester();
        bool tested = false;
        // Cannot use tester.pumpWidget here because it wraps the widget in a View,
        // which introduces a MediaQuery ancestor.
        tester.PumpWidget(
            new Builder(builder: context =>
            {
                MediaQueryData? data = MediaQuery.MaybeOf(context);
                Assert.Null(data);
                tested = true;
                return new View(view: tester.View, child: new SizedBox());
            }),
            wrapWithView: false);
        Assert.True(tested);
    }

    [Fact(DisplayName = "MediaQuery.maybeOf finds a MediaQueryData when there is one")]
    public void MediaQueryMaybeOfFindsAMediaQueryDataWhenThereIsOne()
    {
        using FrameworkDartTester tester = CreateTester();
        bool tested = false;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Builder(builder: context =>
            {
                MediaQueryData? data = MediaQuery.MaybeOf(context);
                Assert.NotNull(data);
                tested = true;
                return new Container();
            })));
        Assert.True(tested);
    }

    [Fact(DisplayName = "MediaQueryData.copyWith defaults to source")]
    public void MediaQueryDataCopyWithDefaultsToSource()
    {
        using FrameworkDartTester tester = CreateTester();
        var data = MediaQueryData.FromView(tester.View);
        MediaQueryData copied = data.CopyWith();
        Assert.Equal(data.Size, copied.Size);
        Assert.Equal(data.DevicePixelRatio, copied.DevicePixelRatio);
        Assert.Equal(data.TextScaler, copied.TextScaler);
        Assert.Equal(data.Padding, copied.Padding);
        Assert.Equal(data.ViewPadding, copied.ViewPadding);
        Assert.Equal(data.ViewInsets, copied.ViewInsets);
        Assert.Equal(data.SystemGestureInsets, copied.SystemGestureInsets);
        Assert.Equal(data.AlwaysUse24HourFormat, copied.AlwaysUse24HourFormat);
        Assert.Equal(data.AccessibleNavigation, copied.AccessibleNavigation);
        Assert.Equal(data.InvertColors, copied.InvertColors);
        Assert.Equal(data.DisableAnimations, copied.DisableAnimations);
        Assert.Equal(data.BoldText, copied.BoldText);
        Assert.Equal(data.HighContrast, copied.HighContrast);
        Assert.Equal(data.OnOffSwitchLabels, copied.OnOffSwitchLabels);
        Assert.Equal(data.SupportsAnnounce, copied.SupportsAnnounce);
        Assert.Equal(data.PlatformBrightness, copied.PlatformBrightness);
        Assert.Equal(data.GestureSettings, copied.GestureSettings);
        Assert.Equal(data.DisplayFeatures, copied.DisplayFeatures);
        Assert.Equal(data.DisplayCornerRadii, copied.DisplayCornerRadii);
    }

    [Fact(DisplayName = "MediaQuery.copyWith copies specified values")]
    public void MediaQueryCopyWithCopiesSpecifiedValues()
    {
        using FrameworkDartTester tester = CreateTester();
        // Random and unique double values are used to ensure that the correct
        // values are copied over exactly
        var customSize = new Size(3.14, 2.72);
        const double customDevicePixelRatio = 1.41;
        var customTextScaler = TextScaler.Linear(1.23);
        var customPadding = EdgeInsets.All(9.10938);
        var customViewPadding = EdgeInsets.All(11.24031);
        var customViewInsets = EdgeInsets.All(1.67262);
        var customSystemGestureInsets = EdgeInsets.All(1.5556);
        var gestureSettings = new DeviceGestureSettings(TouchSlop: 8.0);
        List<DisplayFeature> customDisplayFeatures =
        [
            new DisplayFeature(Bounds: Rect.Zero, Type: DisplayFeatureType.Cutout, State: DisplayFeatureState.Unknown),
        ];

        var data = MediaQueryData.FromView(tester.View);
        MediaQueryData copied = data.CopyWith(
            size: customSize,
            devicePixelRatio: customDevicePixelRatio,
            textScaler: customTextScaler,
            padding: customPadding,
            viewPadding: customViewPadding,
            viewInsets: customViewInsets,
            systemGestureInsets: customSystemGestureInsets,
            alwaysUse24HourFormat: true,
            accessibleNavigation: true,
            invertColors: true,
            disableAnimations: true,
            boldText: true,
            highContrast: true,
            onOffSwitchLabels: true,
            supportsAnnounce: true,
            platformBrightness: Brightness.Dark,
            navigationMode: NavigationMode.Directional,
            gestureSettings: gestureSettings,
            displayFeatures: customDisplayFeatures);
        Assert.Equal(customSize, copied.Size);
        Assert.Equal(customDevicePixelRatio, copied.DevicePixelRatio);
        Assert.Equal(customTextScaler, copied.TextScaler);
        Assert.Equal(customPadding, copied.Padding);
        Assert.Equal(customViewPadding, copied.ViewPadding);
        Assert.Equal(customViewInsets, copied.ViewInsets);
        Assert.Equal(customSystemGestureInsets, copied.SystemGestureInsets);
        Assert.True(copied.AlwaysUse24HourFormat);
        Assert.True(copied.AccessibleNavigation);
        Assert.True(copied.InvertColors);
        Assert.True(copied.DisableAnimations);
        Assert.True(copied.BoldText);
        Assert.True(copied.HighContrast);
        Assert.True(copied.OnOffSwitchLabels);
        Assert.True(copied.SupportsAnnounce);
        Assert.Equal(Brightness.Dark, copied.PlatformBrightness);
        Assert.Equal(NavigationMode.Directional, copied.NavigationMode);
        Assert.Equal(gestureSettings, copied.GestureSettings);
        Assert.Equal(customDisplayFeatures, copied.DisplayFeatures);
    }

    [Fact(DisplayName = "MediaQuery.removeViewInsets removes specified viewInsets")]
    public void MediaQueryRemoveViewInsetsRemovesSpecifiedViewInsets()
    {
        using FrameworkDartTester tester = CreateTester();
        var size = new Size(2.0, 4.0);
        const double devicePixelRatio = 2.0;
        var textScaler = TextScaler.Linear(1.2);
        var padding = EdgeInsets.Only(top: 5.0, right: 6.0, left: 7.0, bottom: 8.0);
        var viewPadding = EdgeInsets.Only(top: 6.0, right: 8.0, left: 10.0, bottom: 12.0);
        var viewInsets = EdgeInsets.Only(top: 1.0, right: 2.0, left: 3.0, bottom: 4.0);
        List<DisplayFeature> displayFeatures =
        [
            new DisplayFeature(Bounds: Rect.Zero, Type: DisplayFeatureType.Cutout, State: DisplayFeatureState.Unknown),
        ];

        MediaQueryData unpadded = null!;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                Size: size,
                DevicePixelRatio: devicePixelRatio,
                TextScaler: textScaler,
                Padding: padding,
                ViewPadding: viewPadding,
                ViewInsets: viewInsets,
                AlwaysUse24HourFormat: true,
                AccessibleNavigation: true,
                InvertColors: true,
                DisableAnimations: true,
                BoldText: true,
                HighContrast: true,
                OnOffSwitchLabels: true,
                SupportsAnnounce: true,
                NavigationMode: NavigationMode.Directional,
                DisplayFeatures: displayFeatures),
            child: new Builder(builder: context => MediaQuery.RemoveViewInsets(
                context: context,
                removeLeft: true,
                removeTop: true,
                removeRight: true,
                removeBottom: true,
                child: new Builder(builder: context =>
                {
                    unpadded = MediaQuery.Of(context);
                    return new Container();
                })))));

        Assert.Equal(size, unpadded.Size);
        Assert.Equal(devicePixelRatio, unpadded.DevicePixelRatio);
        Assert.Equal(textScaler, unpadded.TextScaler);
        Assert.Equal(padding, unpadded.Padding);
        Assert.Equal(padding, unpadded.ViewPadding);
        Assert.Equal(EdgeInsets.Zero, unpadded.ViewInsets);
        Assert.True(unpadded.AlwaysUse24HourFormat);
        Assert.True(unpadded.AccessibleNavigation);
        Assert.True(unpadded.InvertColors);
        Assert.True(unpadded.DisableAnimations);
        Assert.True(unpadded.BoldText);
        Assert.True(unpadded.HighContrast);
        Assert.True(unpadded.OnOffSwitchLabels);
        Assert.True(unpadded.SupportsAnnounce);
        Assert.Equal(NavigationMode.Directional, unpadded.NavigationMode);
        Assert.Equal(displayFeatures, unpadded.DisplayFeatures);
    }

    [Fact(DisplayName = "MediaQuery.removeViewInsets removes only specified viewInsets")]
    public void MediaQueryRemoveViewInsetsRemovesOnlySpecifiedViewInsets()
    {
        using FrameworkDartTester tester = CreateTester();
        var size = new Size(2.0, 4.0);
        const double devicePixelRatio = 2.0;
        var textScaler = TextScaler.Linear(1.2);
        var padding = EdgeInsets.Only(top: 5.0, right: 6.0, left: 7.0, bottom: 8.0);
        var viewPadding = EdgeInsets.Only(top: 6.0, right: 8.0, left: 10.0, bottom: 12.0);
        var viewInsets = EdgeInsets.Only(top: 1.0, right: 2.0, left: 3.0, bottom: 4.0);
        List<DisplayFeature> displayFeatures =
        [
            new DisplayFeature(Bounds: Rect.Zero, Type: DisplayFeatureType.Cutout, State: DisplayFeatureState.Unknown),
        ];

        MediaQueryData unpadded = null!;
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(
                Size: size,
                DevicePixelRatio: devicePixelRatio,
                TextScaler: textScaler,
                Padding: padding,
                ViewPadding: viewPadding,
                ViewInsets: viewInsets,
                AlwaysUse24HourFormat: true,
                AccessibleNavigation: true,
                InvertColors: true,
                DisableAnimations: true,
                BoldText: true,
                HighContrast: true,
                OnOffSwitchLabels: true,
                SupportsAnnounce: true,
                NavigationMode: NavigationMode.Directional,
                DisplayFeatures: displayFeatures),
            child: new Builder(builder: context => MediaQuery.RemoveViewInsets(
                context: context,
                removeBottom: true,
                child: new Builder(builder: context =>
                {
                    unpadded = MediaQuery.Of(context);
                    return new Container();
                })))));

        Assert.Equal(size, unpadded.Size);
        Assert.Equal(devicePixelRatio, unpadded.DevicePixelRatio);
        Assert.Equal(textScaler, unpadded.TextScaler);
        Assert.Equal(padding, unpadded.Padding);
        Assert.Equal(viewPadding.CopyWith(bottom: 8.0), unpadded.ViewPadding);
        Assert.Equal(viewInsets.CopyWith(bottom: 0.0), unpadded.ViewInsets);
        Assert.True(unpadded.AlwaysUse24HourFormat);
        Assert.True(unpadded.AccessibleNavigation);
        Assert.True(unpadded.InvertColors);
        Assert.True(unpadded.DisableAnimations);
        Assert.True(unpadded.BoldText);
        Assert.True(unpadded.HighContrast);
        Assert.True(unpadded.OnOffSwitchLabels);
        Assert.True(unpadded.SupportsAnnounce);
        Assert.Equal(NavigationMode.Directional, unpadded.NavigationMode);
        Assert.Equal(displayFeatures, unpadded.DisplayFeatures);
    }

    [Fact(DisplayName = "MediaQuery.highContrastOf")]
    public void MediaQueryHighContrastOf()
    {
        using FrameworkDartTester tester = CreateTester();
        bool outsideHighContrast = default;
        bool insideHighContrast = default;

        tester.PumpWidget(new Builder(builder: context =>
        {
            outsideHighContrast = MediaQuery.HighContrastOf(context);
            return new MediaQuery(
                data: new MediaQueryData(HighContrast: true),
                child: new Builder(builder: context =>
                {
                    insideHighContrast = MediaQuery.HighContrastOf(context);
                    return new Container();
                }));
        }));

        Assert.False(outsideHighContrast);
        Assert.True(insideHighContrast);
    }

    [Fact(DisplayName = "MediaQuery.onOffSwitchLabelsOf")]
    public void MediaQueryOnOffSwitchLabelsOf()
    {
        using FrameworkDartTester tester = CreateTester();
        bool outsideOnOffSwitchLabels = default;
        bool insideOnOffSwitchLabels = default;

        tester.PumpWidget(new Builder(builder: context =>
        {
            outsideOnOffSwitchLabels = MediaQuery.OnOffSwitchLabelsOf(context);
            return new MediaQuery(
                data: new MediaQueryData(OnOffSwitchLabels: true),
                child: new Builder(builder: context =>
                {
                    insideOnOffSwitchLabels = MediaQuery.OnOffSwitchLabelsOf(context);
                    return new Container();
                }));
        }));

        Assert.False(outsideOnOffSwitchLabels);
        Assert.True(insideOnOffSwitchLabels);
    }

    [Fact(DisplayName = "DeviceGestureSettings has reasonable hashCode")]
    public void DeviceGestureSettingsHasReasonableHashCode()
    {
        var settingsA = new DeviceGestureSettings(TouchSlop: 16.0);
        var settingsB = new DeviceGestureSettings(TouchSlop: 8.0);
        var settingsC = new DeviceGestureSettings(TouchSlop: 16.0);

        Assert.Equal(settingsC.GetHashCode(), settingsA.GetHashCode());
        Assert.NotEqual(settingsB.GetHashCode(), settingsA.GetHashCode());
    }

    [Fact(DisplayName = "DeviceGestureSettings has reasonable equality")]
    public void DeviceGestureSettingsHasReasonableEquality()
    {
        var settingsA = new DeviceGestureSettings(TouchSlop: 16.0);
        var settingsB = new DeviceGestureSettings(TouchSlop: 8.0);
        var settingsC = new DeviceGestureSettings(TouchSlop: 16.0);

        Assert.Equal(settingsC, settingsA);
        Assert.NotEqual(settingsB, settingsA);
    }

    [Fact(DisplayName = "MediaQuery can be partially depended-on")]
    public void MediaQueryCanBePartiallyDependedOn()
    {
        using FrameworkDartTester tester = CreateTester();
        var data = new MediaQueryData(Size: new Size(800.0, 600.0), TextScaler: TextScaler.Linear(1.1));

        int sizeBuildCount = 0;
        int textScalerBuildCount = 0;

        Widget showSize = new Builder(builder: context =>
        {
            sizeBuildCount++;
            return new Text($"size: {MediaQuery.SizeOf(context)}");
        });

        Widget showTextScaler = new Builder(builder: context =>
        {
            textScalerBuildCount++;
            return new Text($"textScaler: {MediaQuery.TextScalerOf(context)}");
        });

        Widget page = new StatefulBuilder(builder: (context, setState) => new MediaQuery(
            data: data,
            child: new Center(child: new Column(
                children:
                [
                    showSize,
                    showTextScaler,
                    new TestButton(
                        onPressed: () => setState(() => data = data.CopyWith(size: new Size(
                            data.Size.Width + 100.0,
                            data.Size.Height))),
                        child: new Text("Increase width by 100")),
                    new TestButton(
                        onPressed: () => setState(() => data = data.CopyWith(textScaler: TextScaler.NoScaling)),
                        child: new Text("Disable text scaling")),
                ]))));

        tester.PumpWidget(new TestWidgetsApp(home: page));
        Finds.OneWidget(Find.Text("size: Size(800.0, 600.0)"));
        Finds.OneWidget(Find.Text("textScaler: linear (1.1x)"));
        Assert.Equal(1, sizeBuildCount);
        Assert.Equal(1, textScalerBuildCount);

        tester.Tap(Find.Text("Increase width by 100"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("size: Size(900.0, 600.0)"));
        Finds.OneWidget(Find.Text("textScaler: linear (1.1x)"));
        Assert.Equal(2, sizeBuildCount);
        Assert.Equal(1, textScalerBuildCount);

        tester.Tap(Find.Text("Disable text scaling"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("size: Size(900.0, 600.0)"));
        Finds.OneWidget(Find.Text("textScaler: no scaling"));
        Assert.Equal(2, sizeBuildCount);
        Assert.Equal(2, textScalerBuildCount);
    }

    [Fact(DisplayName = "MediaQuery width and height can be listened to independently")]
    public void MediaQueryWidthAndHeightCanBeListenedToIndependently()
    {
        using FrameworkDartTester tester = CreateTester();
        var data = new MediaQueryData(Size: new Size(800.0, 600.0));

        int widthBuildCount = 0;
        int heightBuildCount = 0;

        Widget showWidth = new Builder(builder: context =>
        {
            widthBuildCount++;
            return new Text($"width: {ToStringAsFixed(MediaQuery.WidthOf(context), 1)}");
        });

        Widget showHeight = new Builder(builder: context =>
        {
            heightBuildCount++;
            return new Text($"height: {ToStringAsFixed(MediaQuery.HeightOf(context), 1)}");
        });

        Widget page = new StatefulBuilder(builder: (context, setState) => new MediaQuery(
            data: data,
            child: new Center(child: new Column(
                children:
                [
                    showWidth,
                    showHeight,
                    new TestButton(
                        onPressed: () => setState(() => data = data.CopyWith(size: new Size(
                            data.Size.Width + 100.0,
                            data.Size.Height))),
                        child: new Text("Increase width by 100")),
                    new TestButton(
                        onPressed: () => setState(() => data = data.CopyWith(size: new Size(
                            data.Size.Width,
                            data.Size.Height + 100.0))),
                        child: new Text("Increase height by 100")),
                ]))));

        tester.PumpWidget(new TestWidgetsApp(home: page));
        Finds.OneWidget(Find.Text("width: 800.0"));
        Finds.OneWidget(Find.Text("height: 600.0"));
        Assert.Equal(1, widthBuildCount);
        Assert.Equal(1, heightBuildCount);

        tester.Tap(Find.Text("Increase width by 100"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("width: 900.0"));
        Finds.OneWidget(Find.Text("height: 600.0"));
        Assert.Equal(2, widthBuildCount);
        Assert.Equal(1, heightBuildCount);

        tester.Tap(Find.Text("Increase height by 100"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("width: 900.0"));
        Finds.OneWidget(Find.Text("height: 700.0"));
        Assert.Equal(2, widthBuildCount);
        Assert.Equal(2, heightBuildCount);
    }
}
