using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/circle_avatar_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class CircleAvatarUpstreamDartParityTests : UpstreamDartTestBase
{
    private static Widget BuildWrap(Widget child) => new Directionality(
        textDirection: TextDirection.Ltr,
        child: new MediaQuery(
            data: new MediaQueryData(),
            child: new MaterialApp(theme: new ThemeData(useMaterial3: false), home: new Center(child: child))));

    [Fact(DisplayName = "CircleAvatar with dark background color")]
    public void CircleAvatarWithDarkBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Blue.Shade900;
        tester.PumpWidget(BuildWrap(
            child: new CircleAvatar(backgroundColor: backgroundColor, radius: 50.0, child: new Text("Z"))));

        RenderConstrainedBox box = tester.RenderObject<RenderConstrainedBox>(Find.ByType<CircleAvatar>());
        Assert.Equal(new Size(100.0, 100.0), box.Size);
        var child = (RenderDecoratedBox)box.Child!;
        var decoration = (BoxDecoration)child.Decoration;
        Assert.Equal(backgroundColor, decoration.Color);

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text("Z"));
        Assert.Equal(ThemeData.Fallback.PrimaryColorLight, paragraph.Text.Style!.Color);
    }

    [Fact(DisplayName = "CircleAvatar with light background color")]
    public void CircleAvatarWithLightBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Blue.Shade100;
        tester.PumpWidget(BuildWrap(
            child: new CircleAvatar(backgroundColor: backgroundColor, radius: 50.0, child: new Text("Z"))));

        RenderConstrainedBox box = tester.RenderObject<RenderConstrainedBox>(Find.ByType<CircleAvatar>());
        Assert.Equal(new Size(100.0, 100.0), box.Size);
        var child = (RenderDecoratedBox)box.Child!;
        var decoration = (BoxDecoration)child.Decoration;
        Assert.Equal(backgroundColor, decoration.Color);

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text("Z"));
        Assert.Equal(ThemeData.Fallback.PrimaryColorDark, paragraph.Text.Style!.Color);
    }

    [Fact(DisplayName = "CircleAvatar with image background")]
    public void CircleAvatarWithImageBackground()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildWrap(
            child: new CircleAvatar(
                backgroundImage: new MemoryImage(TestImageData.TransparentImage),
                radius: 50.0)));

        RenderConstrainedBox box = tester.RenderObject<RenderConstrainedBox>(Find.ByType<CircleAvatar>());
        Assert.Equal(new Size(100.0, 100.0), box.Size);
        var child = (RenderDecoratedBox)box.Child!;
        var decoration = (BoxDecoration)child.Decoration;
        Assert.Equal(BoxFit.Cover, decoration.Image!.Fit);
    }

    [Fact(DisplayName = "CircleAvatar with image foreground")]
    public void CircleAvatarWithImageForeground()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildWrap(
            child: new CircleAvatar(
                foregroundImage: new MemoryImage(TestImageData.BlueRectPng),
                radius: 50.0)));

        RenderConstrainedBox box = tester.RenderObject<RenderConstrainedBox>(Find.ByType<CircleAvatar>());
        Assert.Equal(new Size(100.0, 100.0), box.Size);
        var child = (RenderDecoratedBox)box.Child!;
        var decoration = (BoxDecoration)child.Decoration;
        Assert.Equal(BoxFit.Cover, decoration.Image!.Fit);
    }

    [Fact(DisplayName = "CircleAvatar backgroundImage is used as a fallback for foregroundImage")]
    public void CircleAvatarBackgroundImageIsUsedAsAFallbackForForegroundImage()
    {
        using FrameworkDartTester tester = CreateTester();
        AddTearDown(() => ImageCache.Shared.Clear());
        var errorImage = new ErrorImageProvider();
        bool caughtForegroundImageError = false;
        tester.PumpWidget(BuildWrap(
            child: new RepaintBoundary(
                child: new CircleAvatar(
                    foregroundImage: errorImage,
                    backgroundImage: new MemoryImage(TestImageData.BlueRectPng),
                    radius: 50.0,
                    onForegroundImageError: (_, _) => caughtForegroundImageError = true))));

        Assert.True(caughtForegroundImageError);
        RenderConstrainedBox box = tester.RenderObject<RenderConstrainedBox>(Find.ByType<CircleAvatar>());
        Assert.Equal(new Size(100.0, 100.0), box.Size);
        var child = (RenderDecoratedBox)box.Child!;
        var decoration = (BoxDecoration)child.Decoration;
        Assert.Equal(BoxFit.Cover, decoration.Image!.Fit);
    }

    [Fact(DisplayName = "CircleAvatar with foreground color")]
    public void CircleAvatarWithForegroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color foregroundColor = MaterialColors.Red.Shade100;
        tester.PumpWidget(BuildWrap(
            child: new CircleAvatar(foregroundColor: foregroundColor, child: new Text("Z"))));

        var fallback = ThemeData.Fallback;

        RenderConstrainedBox box = tester.RenderObject<RenderConstrainedBox>(Find.ByType<CircleAvatar>());
        Assert.Equal(new Size(40.0, 40.0), box.Size);
        var child = (RenderDecoratedBox)box.Child!;
        var decoration = (BoxDecoration)child.Decoration;
        Assert.Equal(fallback.PrimaryColorDark, decoration.Color);

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text("Z"));
        Assert.Equal(foregroundColor, paragraph.Text.Style!.Color);
    }

    [Fact(DisplayName = "Material3 - CircleAvatar default colors")]
    public void Material3CircleAvatarDefaultColors()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        tester.PumpWidget(BuildWrap(child: new Theme(data: theme, child: new CircleAvatar(child: new Text("Z")))));

        RenderConstrainedBox box = tester.RenderObject<RenderConstrainedBox>(Find.ByType<CircleAvatar>());
        var child = (RenderDecoratedBox)box.Child!;
        var decoration = (BoxDecoration)child.Decoration;
        Assert.Equal(theme.ColorScheme.PrimaryContainer, decoration.Color);

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text("Z"));
        Assert.Equal(theme.ColorScheme.OnPrimaryContainer, paragraph.Text.Style!.Color);
    }

    [Fact(DisplayName = "CircleAvatar text does not expand with textScaler")]
    public void CircleAvatarTextDoesNotExpandWithTextScaler()
    {
        using FrameworkDartTester tester = CreateTester();
        Color foregroundColor = MaterialColors.Red.Shade100;
        tester.PumpWidget(BuildWrap(
            child: new CircleAvatar(foregroundColor: foregroundColor, child: new Text("Z"))));

        Assert.Equal(new Size(16.0, 16.0), tester.GetSize(Find.Text("Z")));

        tester.PumpWidget(BuildWrap(
            child: new MediaQuery(
                data: new MediaQueryData(
                    TextScaler: TextScaler.Linear(2.0),
                    Size: new Size(111.0, 111.0),
                    DevicePixelRatio: 1.1,
                    Padding: EdgeInsets.All(11.0)),
                child: new CircleAvatar(
                    child: new Builder(builder: context =>
                    {
                        MediaQueryData data = MediaQuery.Of(context);

                        // These should not change.
                        Assert.Equal(new Size(111.0, 111.0), data.Size);
                        Assert.Equal(1.1, data.DevicePixelRatio);
                        Assert.Equal(EdgeInsets.All(11.0), data.Padding);

                        // This should be overridden to 1.0.
                        Assert.Equal(TextScaler.NoScaling, data.TextScaler);
                        return new Text("Z");
                    })))));
        Assert.Equal(new Size(16.0, 16.0), tester.GetSize(Find.Text("Z")));
    }

    [Fact(DisplayName = "CircleAvatar respects minRadius")]
    public void CircleAvatarRespectsMinRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Blue.Shade900;
        tester.PumpWidget(BuildWrap(
            child: new UnconstrainedBox(
                child: new CircleAvatar(backgroundColor: backgroundColor, minRadius: 50.0, child: new Text("Z")))));

        RenderConstrainedBox box = tester.RenderObject<RenderConstrainedBox>(Find.ByType<CircleAvatar>());
        Assert.Equal(new Size(100.0, 100.0), box.Size);
        var child = (RenderDecoratedBox)box.Child!;
        var decoration = (BoxDecoration)child.Decoration;
        Assert.Equal(backgroundColor, decoration.Color);

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text("Z"));
        Assert.Equal(ThemeData.Fallback.PrimaryColorLight, paragraph.Text.Style!.Color);
    }

    [Fact(DisplayName = "CircleAvatar respects maxRadius")]
    public void CircleAvatarRespectsMaxRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Blue.Shade900;
        tester.PumpWidget(BuildWrap(
            child: new CircleAvatar(backgroundColor: backgroundColor, maxRadius: 50.0, child: new Text("Z"))));

        RenderConstrainedBox box = tester.RenderObject<RenderConstrainedBox>(Find.ByType<CircleAvatar>());
        Assert.Equal(new Size(100.0, 100.0), box.Size);
        var child = (RenderDecoratedBox)box.Child!;
        var decoration = (BoxDecoration)child.Decoration;
        Assert.Equal(backgroundColor, decoration.Color);

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text("Z"));
        Assert.Equal(ThemeData.Fallback.PrimaryColorLight, paragraph.Text.Style!.Color);
    }

    [Fact(DisplayName = "CircleAvatar respects setting both minRadius and maxRadius")]
    public void CircleAvatarRespectsSettingBothMinRadiusAndMaxRadius()
    {
        using FrameworkDartTester tester = CreateTester();
        Color backgroundColor = MaterialColors.Blue.Shade900;
        tester.PumpWidget(BuildWrap(
            child: new CircleAvatar(
                backgroundColor: backgroundColor,
                maxRadius: 50.0,
                minRadius: 50.0,
                child: new Text("Z"))));

        RenderConstrainedBox box = tester.RenderObject<RenderConstrainedBox>(Find.ByType<CircleAvatar>());
        Assert.Equal(new Size(100.0, 100.0), box.Size);
        var child = (RenderDecoratedBox)box.Child!;
        var decoration = (BoxDecoration)child.Decoration;
        Assert.Equal(backgroundColor, decoration.Color);

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text("Z"));
        Assert.Equal(ThemeData.Fallback.PrimaryColorLight, paragraph.Text.Style!.Color);
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(DisplayName = "Material 2 Material2 - CircleAvatar default colors with light theme")]
    public void Material2Material2CircleAvatarDefaultColorsWithLightTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false, primaryColor: MaterialColors.Grey.Shade100);
        tester.PumpWidget(BuildWrap(child: new Theme(data: theme, child: new CircleAvatar(child: new Text("Z")))));

        RenderConstrainedBox box = tester.RenderObject<RenderConstrainedBox>(Find.ByType<CircleAvatar>());
        var child = (RenderDecoratedBox)box.Child!;
        var decoration = (BoxDecoration)child.Decoration;
        Assert.Equal(theme.PrimaryColorLight, decoration.Color);

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text("Z"));
        Assert.Equal(theme.PrimaryTextTheme.TitleLarge!.Color, paragraph.Text.Style!.Color);
    }

    [Fact(DisplayName = "Material 2 Material2 - CircleAvatar default colors with dark theme")]
    public void Material2Material2CircleAvatarDefaultColorsWithDarkTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false, primaryColor: MaterialColors.Grey.Shade800);
        tester.PumpWidget(BuildWrap(child: new Theme(data: theme, child: new CircleAvatar(child: new Text("Z")))));

        RenderConstrainedBox box = tester.RenderObject<RenderConstrainedBox>(Find.ByType<CircleAvatar>());
        var child = (RenderDecoratedBox)box.Child!;
        var decoration = (BoxDecoration)child.Decoration;
        Assert.Equal(theme.PrimaryColorDark, decoration.Color);

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text("Z"));
        Assert.Equal(theme.PrimaryTextTheme.TitleLarge!.Color, paragraph.Text.Style!.Color);
    }

    [Fact(DisplayName = "CircleAvatar renders at zero area")]
    public void CircleAvatarRendersAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: SizedBox.Shrink(child: new CircleAvatar(child: new Text("X")))));
    }

    private sealed class ErrorImageProvider : ImageProvider<object>
    {
        protected override ImageStreamCompleter LoadImage(object key, ImageDecoderCallback decode)
        {
            throw new Exception("Simulated image loading failure");
        }

        public override ValueTask<object> ObtainKey(ImageConfiguration configuration) => new(this);
    }
}
