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

// Dart parity source: material_ui/test/banner_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class BannerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "MaterialBanner properties are respected")]
    public void MaterialBannerPropertiesAreRespected()
    {
        using FrameworkDartTester tester = CreateTester();
        string contentText = "Content";
        Color backgroundColor = MaterialColors.Pink;
        Color surfaceTintColor = MaterialColors.Green;
        Color shadowColor = MaterialColors.Blue;
        Color dividerColor = MaterialColors.Yellow;
        var contentTextStyle = new TextStyle(Color: MaterialColors.Pink);

        tester.PumpWidget(new MaterialApp(home: new MaterialBanner(
            backgroundColor: backgroundColor,
            surfaceTintColor: surfaceTintColor,
            shadowColor: shadowColor,
            dividerColor: dividerColor,
            contentTextStyle: contentTextStyle,
            content: new Text(contentText),
            actions: [new TextButton(child: new Text("Action"), onPressed: () => { })])));

        Material.Material material = GetMaterialFromBanner(tester);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(surfaceTintColor, material.SurfaceTintColor);
        Assert.Equal(shadowColor, material.ShadowColor);

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(contentTextStyle, content.Text.Style);

        Divider divider = tester.Widget<Divider>(Find.ByType<Divider>());
        Assert.Equal(dividerColor, divider.Color);
    }

    [Fact(DisplayName = "MaterialBanner properties are respected when presented by ScaffoldMessenger")]
    public void MaterialBannerPropertiesAreRespectedWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        string contentText = "Content";
        var tapTarget = new ValueKey<string>("tap-target");
        Color backgroundColor = MaterialColors.Pink;
        Color surfaceTintColor = MaterialColors.Green;
        Color shadowColor = MaterialColors.Blue;
        Color dividerColor = MaterialColors.Yellow;
        var contentTextStyle = new TextStyle(Color: MaterialColors.Pink);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                key: tapTarget,
                onTap: () =>
                {
                    ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                        content: new Text(contentText),
                        backgroundColor: backgroundColor,
                        surfaceTintColor: surfaceTintColor,
                        shadowColor: shadowColor,
                        dividerColor: dividerColor,
                        contentTextStyle: contentTextStyle,
                        actions: [
                            new TextButton(
                                child: new Text("DISMISS"),
                                onPressed: () => ScaffoldMessenger.Of(context).HideCurrentMaterialBanner())
                        ]));
                },
                behavior: HitTestBehavior.Opaque,
                child: new SizedBox(height: 100.0, width: 100.0));
        }))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Material.Material material = GetMaterialFromText(tester, contentText);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(backgroundColor, material.Color);
        Assert.Equal(surfaceTintColor, material.SurfaceTintColor);
        Assert.Equal(shadowColor, material.ShadowColor);

        RenderParagraph content = GetTextRenderObjectFromDialog(tester, contentText);
        Assert.Equal(contentTextStyle, content.Text.Style);

        Divider divider = tester.Widget<Divider>(Find.ByType<Divider>());
        Assert.Equal(dividerColor, divider.Color);
    }

    [Fact(DisplayName = "Actions laid out below content if more than one action")]
    public void ActionsLaidOutBelowContentIfMoreThanOneAction()
    {
        using FrameworkDartTester tester = CreateTester();
        string contentText = "Content";

        tester.PumpWidget(new MaterialApp(home: new MaterialBanner(
            content: new Text(contentText),
            actions: [
                new TextButton(child: new Text("Action 1"), onPressed: () => { }),
                new TextButton(child: new Text("Action 2"), onPressed: () => { })
            ])));

        Offset contentBottomLeft = tester.GetBottomLeft(Find.Text(contentText));
        Offset actionsTopLeft = tester.GetTopLeft(Find.ByType<OverflowBar>());
        Assert.True(contentBottomLeft.Dy < actionsTopLeft.Dy);
        Assert.True(contentBottomLeft.Dx < actionsTopLeft.Dx);
    }

    [Fact(DisplayName = "Actions laid out below content if more than one action when presented by ScaffoldMessenger")]
    public void ActionsLaidOutBelowContentIfMoreThanOneActionWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        string contentText = "Content";
        var tapTarget = new ValueKey<string>("tap-target");
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                key: tapTarget,
                onTap: () =>
                {
                    ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                        content: new Text(contentText),
                        actions: [
                            new TextButton(
                                child: new Text("OK"),
                                onPressed: () => ScaffoldMessenger.Of(context).HideCurrentMaterialBanner()),
                            new TextButton(
                                child: new Text("DISMISS"),
                                onPressed: () => ScaffoldMessenger.Of(context).HideCurrentMaterialBanner())
                        ]));
                },
                behavior: HitTestBehavior.Opaque,
                child: new SizedBox(height: 100.0, width: 100.0));
        }))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Offset contentBottomLeft = tester.GetBottomLeft(Find.Text(contentText));
        Offset actionsTopLeft = tester.GetTopLeft(Find.ByType<OverflowBar>());
        Assert.True(contentBottomLeft.Dy < actionsTopLeft.Dy);
        Assert.True(contentBottomLeft.Dx < actionsTopLeft.Dx);
    }

    [Fact(DisplayName = "Actions laid out beside content if only one action")]
    public void ActionsLaidOutBesideContentIfOnlyOneAction()
    {
        using FrameworkDartTester tester = CreateTester();
        string contentText = "Content";

        tester.PumpWidget(new MaterialApp(home: new MaterialBanner(
            content: new Text(contentText),
            actions: [new TextButton(child: new Text("Action"), onPressed: () => { })])));

        Offset contentBottomLeft = tester.GetBottomLeft(Find.Text(contentText));
        Offset actionsTopRight = tester.GetTopRight(Find.ByType<OverflowBar>());
        Assert.True(contentBottomLeft.Dy > actionsTopRight.Dy);
        Assert.True(contentBottomLeft.Dx < actionsTopRight.Dx);
    }

    [Fact(DisplayName = "Actions laid out beside content if only one action when presented by ScaffoldMessenger")]
    public void ActionsLaidOutBesideContentIfOnlyOneActionWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        string contentText = "Content";
        var tapTarget = new ValueKey<string>("tap-target");
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                key: tapTarget,
                onTap: () =>
                {
                    ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                        content: new Text(contentText),
                        actions: [
                            new TextButton(
                                child: new Text("DISMISS"),
                                onPressed: () => ScaffoldMessenger.Of(context).HideCurrentMaterialBanner())
                        ]));
                },
                behavior: HitTestBehavior.Opaque,
                child: new SizedBox(height: 100.0, width: 100.0));
        }))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Offset contentBottomLeft = tester.GetBottomLeft(Find.Text(contentText));
        Offset actionsTopRight = tester.GetTopRight(Find.ByType<OverflowBar>());
        Assert.True(contentBottomLeft.Dy > actionsTopRight.Dy);
        Assert.True(contentBottomLeft.Dx < actionsTopRight.Dx);
    }

    [Fact(DisplayName = "material banner content can scale and has maxScaleFactor")]
    public void MaterialBannerContentCanScaleAndHasMaxScaleFactor()
    {
        using FrameworkDartTester tester = CreateTester();
        string label = "A";
        Widget BuildApp(TextScaler textScaler)
        {
            return new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(TextScaler: textScaler),
                child: new MaterialBanner(
                    forceActionsBelow: true,
                    content: new SizedBox(child: new Center(child: new Text(label))),
                    actions: [new TextButton(child: new Text("B"), onPressed: () => { })])));
        }

        tester.PumpWidget(BuildApp(textScaler: TextScaler.NoScaling));
        Finds.OneWidget(Find.Text(label));

        Assert.Equal(new Size(14.25, 20.0), tester.GetSize(Find.Text(label)));

        tester.PumpWidget(BuildApp(textScaler: TextScaler.Linear(1.1)));
        tester.PumpAndSettle();
        Assert.True(SizeAlmostEqual(tester.GetSize(Find.Text(label)), new Size(15.65, 22.0)));

        tester.PumpWidget(BuildApp(textScaler: TextScaler.Linear(1.5)));
        Assert.True(SizeAlmostEqual(tester.GetSize(Find.Text(label)), new Size(21.25, 30)));

        tester.PumpWidget(BuildApp(textScaler: TextScaler.Linear(4)));
        Assert.True(SizeAlmostEqual(tester.GetSize(Find.Text(label)), new Size(21.25, 30)));
    }

    private static Widget BuildBanner(Key tapTarget, double? elevation = null, double? themeElevation = null)
    {
        return new MaterialApp(
            theme: new ThemeData(bannerTheme: new MaterialBannerThemeData(Elevation: themeElevation)),
            home: new Scaffold(body: new Builder(builder: context =>
            {
                return new GestureDetector(
                    key: tapTarget,
                    onTap: () =>
                    {
                        ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                            content: new Text("MaterialBanner"),
                            elevation: elevation,
                            actions: [
                                new TextButton(
                                    child: new Text("DISMISS"),
                                    onPressed: () => ScaffoldMessenger.Of(context).HideCurrentMaterialBanner())
                            ]));
                    },
                    behavior: HitTestBehavior.Opaque,
                    child: new SizedBox(height: 100.0, width: 100.0));
            })));
    }

    [Fact(DisplayName = "Elevation defaults to 0")]
    public void ElevationDefaultsTo0()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");

        tester.PumpWidget(BuildBanner(tapTarget));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();
        Assert.Equal(0.0, GetMaterialFromBanner(tester).Elevation);
        tester.Tap(Find.Text("DISMISS"));
        tester.PumpAndSettle();

        tester.PumpWidget(BuildBanner(tapTarget, themeElevation: 6.0));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();
        Assert.Equal(6.0, GetMaterialFromBanner(tester).Elevation);
        tester.Tap(Find.Text("DISMISS"));
        tester.PumpAndSettle();

        tester.PumpWidget(BuildBanner(tapTarget, elevation: 3.0, themeElevation: 6.0));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();
        Assert.Equal(3.0, GetMaterialFromBanner(tester).Elevation);
        tester.Tap(Find.Text("DISMISS"));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Uses elevation of MaterialBannerTheme by default")]
    public void UsesElevationOfMaterialBannerThemeByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");

        tester.PumpWidget(BuildBanner(tapTarget, themeElevation: 6.0));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();
        Assert.Equal(6.0, GetMaterialFromBanner(tester).Elevation);
        tester.Tap(Find.Text("DISMISS"));
        tester.PumpAndSettle();

        tester.PumpWidget(BuildBanner(tapTarget, elevation: 3.0, themeElevation: 6.0));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();
        Assert.Equal(3.0, GetMaterialFromBanner(tester).Elevation);
        tester.Tap(Find.Text("DISMISS"));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Scaffold body is pushed down if elevation is 0")]
    public void ScaffoldBodyIsPushedDownIfElevationIs0()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");

        tester.PumpWidget(BuildBanner(tapTarget, elevation: 0.0));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Offset contentTopLeft = tester.GetTopLeft(Find.ByKey(tapTarget));
        Offset bannerBottomLeft = tester.GetBottomLeft(Find.ByType<MaterialBanner>());

        Assert.Equal(0.0, contentTopLeft.Dx);
        Assert.True(contentTopLeft.Dy >= bannerBottomLeft.Dy);
    }

    [Fact(DisplayName = "MaterialBanner control test")]
    public void MaterialBannerControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        string helloMaterialBanner = "Hello MaterialBanner";
        var tapTarget = new ValueKey<string>("tap-target");
        var dismissTarget = new ValueKey<string>("dismiss-target");
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                key: tapTarget,
                onTap: () =>
                {
                    ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                        content: new Text(helloMaterialBanner),
                        actions: [
                            new TextButton(
                                key: dismissTarget,
                                child: new Text("DISMISS"),
                                onPressed: () => ScaffoldMessenger.Of(context).HideCurrentMaterialBanner())
                        ]));
                },
                behavior: HitTestBehavior.Opaque,
                child: new SizedBox(height: 100.0, width: 100.0));
        }))));
        Finds.Nothing(Find.Text(helloMaterialBanner));
        tester.Tap(Find.ByKey(tapTarget));
        Finds.Nothing(Find.Text(helloMaterialBanner));
        tester.Pump(); // schedule animation
        Finds.OneWidget(Find.Text(helloMaterialBanner));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text(helloMaterialBanner));
        // 0.75s // animation last frame; two second timer starts here
        tester.Pump(Ms(750));
        Finds.OneWidget(Find.Text(helloMaterialBanner));
        tester.Pump(Ms(750)); // 1.50s
        Finds.OneWidget(Find.Text(helloMaterialBanner));
        tester.Pump(Ms(750)); // 2.25s
        Finds.OneWidget(Find.Text(helloMaterialBanner));
        tester.Tap(Find.ByKey(dismissTarget));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text(helloMaterialBanner)); // frame 0 of dismiss animation
        // 3.75s // last frame of animation, material banner removed from build
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(helloMaterialBanner));
    }

    [Fact(DisplayName = "MaterialBanner twice test")]
    public void MaterialBannerTwiceTest()
    {
        using FrameworkDartTester tester = CreateTester();
        int materialBannerCount = 0;
        var tapTarget = new ValueKey<string>("tap-target");
        var dismissTarget = new ValueKey<string>("dismiss-target");
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                key: tapTarget,
                onTap: () =>
                {
                    materialBannerCount += 1;
                    ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                        content: new Text($"banner{materialBannerCount}"),
                        actions: [
                            new TextButton(
                                key: dismissTarget,
                                child: new Text("DISMISS"),
                                onPressed: () => ScaffoldMessenger.Of(context).HideCurrentMaterialBanner())
                        ]));
                },
                behavior: HitTestBehavior.Opaque,
                child: new SizedBox(height: 100.0, width: 100.0));
        }))));
        Finds.Nothing(Find.Text("banner1"));
        Finds.Nothing(Find.Text("banner2"));
        tester.Tap(Find.ByKey(tapTarget)); // queue banner1
        tester.Tap(Find.ByKey(tapTarget)); // queue banner2
        Finds.Nothing(Find.Text("banner1"));
        Finds.Nothing(Find.Text("banner2"));
        tester.Pump(); // schedule animation for banner1
        Finds.OneWidget(Find.Text("banner1"));
        Finds.Nothing(Find.Text("banner2"));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text("banner1"));
        Finds.Nothing(Find.Text("banner2"));
        tester.Pump(Ms(750)); // 0.75s // animation last frame
        Finds.OneWidget(Find.Text("banner1"));
        Finds.Nothing(Find.Text("banner2"));
        tester.Pump(Ms(750)); // 1.50s
        Finds.OneWidget(Find.Text("banner1"));
        Finds.Nothing(Find.Text("banner2"));
        tester.Pump(Ms(750)); // 2.25s
        Finds.OneWidget(Find.Text("banner1"));
        Finds.Nothing(Find.Text("banner2"));
        tester.Tap(Find.ByKey(dismissTarget));
        tester.Pump(); // begin animation
        Finds.OneWidget(Find.Text("banner1"));
        Finds.Nothing(Find.Text("banner2"));
        // 3.75s // last frame of animation, material banner removed from build, new material banner put
        // in its place
        tester.Pump(Ms(750));
        Finds.Nothing(Find.Text("banner1"));
        Finds.OneWidget(Find.Text("banner2"));
        tester.Pump(); // begin animation
        Finds.Nothing(Find.Text("banner1"));
        Finds.OneWidget(Find.Text("banner2"));
        tester.Pump(Ms(750)); // 4.50s // animation last frame
        Finds.Nothing(Find.Text("banner1"));
        Finds.OneWidget(Find.Text("banner2"));
        tester.Pump(Ms(750)); // 5.25s
        Finds.Nothing(Find.Text("banner1"));
        Finds.OneWidget(Find.Text("banner2"));
        tester.Pump(Ms(750)); // 6.00s
        Finds.Nothing(Find.Text("banner1"));
        Finds.OneWidget(Find.Text("banner2"));
        tester.Tap(Find.ByKey(dismissTarget)); // reverse animation is scheduled
        tester.Pump(); // begin animation
        Finds.Nothing(Find.Text("banner1"));
        Finds.OneWidget(Find.Text("banner2"));
        // 7.50s // last frame of animation, material banner removed from build
        tester.Pump(Ms(750));
        Finds.Nothing(Find.Text("banner1"));
        Finds.Nothing(Find.Text("banner2"));
    }

    [Fact(DisplayName = "ScaffoldMessenger does not duplicate a MaterialBanner when presenting a SnackBar.")]
    public void ScaffoldMessengerDoesNotDuplicateAMaterialBannerWhenPresentingASnackBar()
    {
        using FrameworkDartTester tester = CreateTester();
        var materialBannerTapTarget = new ValueKey<string>("materialbanner-tap-target");
        var snackBarTapTarget = new ValueKey<string>("snackbar-tap-target");
        string snackBarText = "SnackBar";
        string materialBannerText = "MaterialBanner";
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new Column(children: [
                new GestureDetector(
                    key: snackBarTapTarget,
                    onTap: () =>
                    {
                        ScaffoldMessenger.Of(context).ShowSnackBar(new SnackBar(content: new Text(snackBarText)));
                    },
                    behavior: HitTestBehavior.Opaque,
                    child: new SizedBox(height: 100.0, width: 100.0)),
                new GestureDetector(
                    key: materialBannerTapTarget,
                    onTap: () =>
                    {
                        ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                            content: new Text(materialBannerText),
                            actions: [
                                new TextButton(
                                    child: new Text("DISMISS"),
                                    onPressed: () => ScaffoldMessenger.Of(context).HideCurrentMaterialBanner())
                            ]));
                    },
                    behavior: HitTestBehavior.Opaque,
                    child: new SizedBox(height: 100.0, width: 100.0))
            ]);
        }))));
        tester.Tap(Find.ByKey(snackBarTapTarget));
        tester.Tap(Find.ByKey(materialBannerTapTarget));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text(snackBarText));
        Finds.OneWidget(Find.Text(materialBannerText));
    }

    // Regression test for https://github.com/flutter/flutter/issues/39574
    [Fact(DisplayName = "Single action laid out beside content but aligned to the trailing edge")]
    public void SingleActionLaidOutBesideContentButAlignedToTheTrailingEdge()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new MaterialBanner(
            content: new Text("Content"),
            actions: [new TextButton(child: new Text("Action"), onPressed: () => { })])));

        Offset actionsTopRight = tester.GetTopRight(Find.ByType<OverflowBar>());
        Offset bannerTopRight = tester.GetTopRight(Find.ByType<MaterialBanner>());
        Assert.Equal(bannerTopRight.Dx, actionsTopRight.Dx + 8); // actions OverflowBar is padded by 8
    }

    // Regression test for https://github.com/flutter/flutter/issues/39574
    [Fact(DisplayName =
        "Single action laid out beside content but aligned to the trailing edge when presented by ScaffoldMessenger")]
    public void SingleActionLaidOutBesideContentButAlignedToTheTrailingEdgeWhenPresentedByScaffoldMessenge()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                key: tapTarget,
                onTap: () =>
                {
                    ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                        content: new Text("Content"),
                        actions: [
                            new TextButton(
                                child: new Text("DISMISS"),
                                onPressed: () => ScaffoldMessenger.Of(context).HideCurrentMaterialBanner())
                        ]));
                },
                behavior: HitTestBehavior.Opaque,
                child: new SizedBox(height: 100.0, width: 100.0));
        }))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Offset actionsTopRight = tester.GetTopRight(Find.ByType<OverflowBar>());
        Offset bannerTopRight = tester.GetTopRight(Find.ByType<MaterialBanner>());
        Assert.Equal(bannerTopRight.Dx, actionsTopRight.Dx + 8); // actions OverflowBar is padded by 8
    }

    // Regression test for https://github.com/flutter/flutter/issues/39574
    [Fact(DisplayName = "Single action laid out beside content but aligned to the trailing edge - RTL")]
    public void SingleActionLaidOutBesideContentButAlignedToTheTrailingEdgeRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new MaterialBanner(
                content: new Text("Content"),
                actions: [new TextButton(child: new Text("Action"), onPressed: () => { })]))));

        Offset actionsTopLeft = tester.GetTopLeft(Find.ByType<OverflowBar>());
        Offset bannerTopLeft = tester.GetTopLeft(Find.ByType<MaterialBanner>());
        Near(bannerTopLeft.Dx, actionsTopLeft.Dx - 8); // actions OverflowBar is padded by 8
    }

    [Fact(DisplayName =
        "Single action laid out beside content but aligned to the trailing edge when presented by "
        + "ScaffoldMessenger - RTL")]
    public void SingleActionLaidOutBesideContentButAlignedToTheTrailingEdgeWhenPresentedByScaffoldMessenge2()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");
        tester.PumpWidget(new MaterialApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Scaffold(body: new Builder(builder: context =>
            {
                return new GestureDetector(
                    key: tapTarget,
                    onTap: () =>
                    {
                        ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                            content: new Text("Content"),
                            actions: [
                                new TextButton(
                                    child: new Text("DISMISS"),
                                    onPressed: () => ScaffoldMessenger.Of(context).HideCurrentMaterialBanner())
                            ]));
                    },
                    behavior: HitTestBehavior.Opaque,
                    child: new SizedBox(height: 100.0, width: 100.0));
            })))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Offset actionsTopLeft = tester.GetTopLeft(Find.ByType<OverflowBar>());
        Offset bannerTopLeft = tester.GetTopLeft(Find.ByType<MaterialBanner>());
        Near(bannerTopLeft.Dx, actionsTopLeft.Dx - 8); // actions OverflowBar is padded by 8
    }

    [Fact(DisplayName = "Actions laid out below content if forced override")]
    public void ActionsLaidOutBelowContentIfForcedOverride()
    {
        using FrameworkDartTester tester = CreateTester();
        string contentText = "Content";

        tester.PumpWidget(new MaterialApp(home: new MaterialBanner(
            forceActionsBelow: true,
            content: new Text(contentText),
            actions: [new TextButton(child: new Text("Action"), onPressed: () => { })])));

        Offset contentBottomLeft = tester.GetBottomLeft(Find.Text(contentText));
        Offset actionsTopLeft = tester.GetTopLeft(Find.ByType<OverflowBar>());
        Assert.True(contentBottomLeft.Dy < actionsTopLeft.Dy);
        Assert.True(contentBottomLeft.Dx < actionsTopLeft.Dx);
    }

    [Fact(DisplayName = "Actions laid out below content if forced override when presented by ScaffoldMessenger")]
    public void ActionsLaidOutBelowContentIfForcedOverrideWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        string contentText = "Content";
        var tapTarget = new ValueKey<string>("tap-target");
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                key: tapTarget,
                onTap: () =>
                {
                    ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                        content: new Text(contentText),
                        forceActionsBelow: true,
                        actions: [
                            new TextButton(
                                child: new Text("DISMISS"),
                                onPressed: () => ScaffoldMessenger.Of(context).HideCurrentMaterialBanner())
                        ]));
                },
                behavior: HitTestBehavior.Opaque,
                child: new SizedBox(height: 100.0, width: 100.0));
        }))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Offset contentBottomLeft = tester.GetBottomLeft(Find.Text(contentText));
        Offset actionsTopLeft = tester.GetTopLeft(Find.ByType<OverflowBar>());
        Assert.True(contentBottomLeft.Dy < actionsTopLeft.Dy);
        Assert.True(contentBottomLeft.Dx < actionsTopLeft.Dx);
    }

    [Fact(DisplayName = "Action widgets layout")]
    public void ActionWidgetsLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        // This regression test ensures that the action widgets layout matches what
        // it was, before ButtonBar was replaced by OverflowBar.
        Widget BuildFrame(int actionCount, TextDirection textDirection)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: textDirection,
                child: new MaterialBanner(
                    content: new SizedBox(width: 100, height: 100),
                    actions: Enumerable.Range(0, actionCount)
                        .Select<int, Widget>(index =>
                        {
                            return new SizedBox(width: 64, height: 48, key: new ValueKey<int>(index));
                        })
                        .ToList())));
        }

        Finder action0 = Find.ByKey(new ValueKey<int>(0));
        Finder action1 = Find.ByKey(new ValueKey<int>(1));
        Finder action2 = Find.ByKey(new ValueKey<int>(2));
        // The action coordinates that follow were obtained by running
        // the test code, before ButtonBar was replaced by OverflowBar.
        tester.PumpWidget(BuildFrame(1, TextDirection.Ltr));
        Assert.Equal(new Offset(728, 28), tester.GetTopLeft(action0));

        tester.PumpWidget(BuildFrame(1, TextDirection.Rtl));
        Assert.Equal(new Offset(8, 28), tester.GetTopLeft(action0));

        tester.PumpWidget(BuildFrame(3, TextDirection.Ltr));
        Assert.Equal(new Offset(584, 130), tester.GetTopLeft(action0));
        Assert.Equal(new Offset(656, 130), tester.GetTopLeft(action1));
        Assert.Equal(new Offset(728, 130), tester.GetTopLeft(action2));

        tester.PumpWidget(BuildFrame(3, TextDirection.Rtl));
        Assert.Equal(new Offset(152, 130), tester.GetTopLeft(action0));
        Assert.Equal(new Offset(80, 130), tester.GetTopLeft(action1));
        Assert.Equal(new Offset(8, 130), tester.GetTopLeft(action2));
    }

    [Fact(DisplayName = "Action widgets layout when presented by ScaffoldMessenger")]
    public void ActionWidgetsLayoutWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        // This regression test ensures that the action widgets layout matches what
        // it was, before ButtonBar was replaced by OverflowBar.
        Widget BuildFrame(int actionCount, TextDirection textDirection)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: textDirection,
                child: new Scaffold(body: new Builder(builder: context =>
                {
                    return new GestureDetector(
                        key: new ValueKey<string>("tap-target"),
                        onTap: () =>
                        {
                            ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                                content: new SizedBox(width: 100, height: 100),
                                actions: Enumerable.Range(0, actionCount)
                                    .Select<int, Widget>(index =>
                                    {
                                        if (index == 0)
                                        {
                                            return new SizedBox(
                                                width: 64,
                                                height: 48,
                                                key: new ValueKey<int>(index),
                                                child: new GestureDetector(
                                                    key: new ValueKey<string>("dismiss-target"),
                                                    onTap: () =>
                                                        ScaffoldMessenger.Of(context).HideCurrentMaterialBanner()));
                                        }

                                        return new SizedBox(width: 64, height: 48, key: new ValueKey<int>(index));
                                    })
                                    .ToList()));
                        });
                }))));
        }

        Finder tapTarget = Find.ByKey(new ValueKey<string>("tap-target"));
        Finder dismissTarget = Find.ByKey(new ValueKey<string>("dismiss-target"));
        Finder action0 = Find.ByKey(new ValueKey<int>(0));
        Finder action1 = Find.ByKey(new ValueKey<int>(1));
        Finder action2 = Find.ByKey(new ValueKey<int>(2));

        // The action coordinates that follow were obtained by running
        // the test code, before ButtonBar was replaced by OverflowBar.
        tester.PumpWidget(BuildFrame(1, TextDirection.Ltr));
        tester.Tap(tapTarget);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(728, 28), tester.GetTopLeft(action0));
        tester.Tap(dismissTarget);
        tester.PumpAndSettle();

        tester.PumpWidget(BuildFrame(1, TextDirection.Rtl));
        tester.Tap(tapTarget);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(8, 28), tester.GetTopLeft(action0));
        tester.Tap(dismissTarget);
        tester.PumpAndSettle();

        tester.PumpWidget(BuildFrame(3, TextDirection.Ltr));
        tester.Tap(tapTarget);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(584, 130), tester.GetTopLeft(action0));
        Assert.Equal(new Offset(656, 130), tester.GetTopLeft(action1));
        Assert.Equal(new Offset(728, 130), tester.GetTopLeft(action2));
        tester.Tap(dismissTarget);
        tester.PumpAndSettle();

        tester.PumpWidget(BuildFrame(3, TextDirection.Rtl));
        tester.Tap(tapTarget);
        tester.PumpAndSettle();
        Assert.Equal(new Offset(152, 130), tester.GetTopLeft(action0));
        Assert.Equal(new Offset(80, 130), tester.GetTopLeft(action1));
        Assert.Equal(new Offset(8, 130), tester.GetTopLeft(action2));
        tester.Tap(dismissTarget);
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Action widgets layout with overflow")]
    public void ActionWidgetsLayoutWithOverflow()
    {
        using FrameworkDartTester tester = CreateTester();
        // This regression test ensures that the action widgets layout matches what
        // it was, before ButtonBar was replaced by OverflowBar.
        int actionCount = 4;
        Widget BuildFrame(TextDirection textDirection)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: textDirection,
                child: new MaterialBanner(
                    content: new SizedBox(width: 100, height: 100),
                    actions: Enumerable.Range(0, actionCount)
                        .Select<int, Widget>(index =>
                        {
                            return new SizedBox(width: 200, height: 10, key: new ValueKey<int>(index));
                        })
                        .ToList())));
        }

        // The action coordinates that follow were obtained by running
        // the test code, before ButtonBar was replaced by OverflowBar.
        tester.PumpWidget(BuildFrame(TextDirection.Ltr));
        for (int index = 0; index < actionCount; index += 1)
        {
            Assert.Equal(
                new Offset(592, 134.0 + index * 10),
                tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index))));
        }

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));
        for (int index = 0; index < actionCount; index += 1)
        {
            Assert.Equal(new Offset(8, 134.0 + index * 10), tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index))));
        }
    }

    [Fact(DisplayName = "Action widgets layout with overflow when presented by ScaffoldMessenger")]
    public void ActionWidgetsLayoutWithOverflowWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        // This regression test ensures that the action widgets layout matches what
        // it was, before ButtonBar was replaced by OverflowBar.
        int actionCount = 4;
        Widget BuildFrame(TextDirection textDirection)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: textDirection,
                child: new Scaffold(body: new Builder(builder: context =>
                {
                    return new GestureDetector(
                        key: new ValueKey<string>("tap-target"),
                        onTap: () =>
                        {
                            ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                                content: new SizedBox(width: 100, height: 100),
                                actions: Enumerable.Range(0, actionCount)
                                    .Select<int, Widget>(index =>
                                    {
                                        if (index == 0)
                                        {
                                            return new SizedBox(
                                                width: 200,
                                                height: 10,
                                                key: new ValueKey<int>(index),
                                                child: new GestureDetector(
                                                    key: new ValueKey<string>("dismiss-target"),
                                                    onTap: () =>
                                                        ScaffoldMessenger.Of(context).HideCurrentMaterialBanner()));
                                        }

                                        return new SizedBox(width: 200, height: 10, key: new ValueKey<int>(index));
                                    })
                                    .ToList()));
                        });
                }))));
        }

        // The action coordinates that follow were obtained by running
        // the test code, before ButtonBar was replaced by OverflowBar.
        Finder tapTarget = Find.ByKey(new ValueKey<string>("tap-target"));
        Finder dismissTarget = Find.ByKey(new ValueKey<string>("dismiss-target"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr));
        tester.Tap(tapTarget);
        tester.PumpAndSettle();
        for (int index = 0; index < actionCount; index += 1)
        {
            Assert.Equal(
                new Offset(592, 134.0 + index * 10),
                tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index))));
        }
        tester.Tap(dismissTarget);
        tester.PumpAndSettle();

        tester.PumpWidget(BuildFrame(TextDirection.Rtl));
        tester.Tap(tapTarget);
        tester.PumpAndSettle();
        for (int index = 0; index < actionCount; index += 1)
        {
            Assert.Equal(new Offset(8, 134.0 + index * 10), tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index))));
        }
        tester.Tap(dismissTarget);
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "[overflowAlignment] test")]
    public void OverflowAlignmentTest()
    {
        using FrameworkDartTester tester = CreateTester();
        int actionCount = 4;
        Widget BuildFrame(TextDirection textDirection, OverflowBarAlignment overflowAlignment)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: textDirection,
                child: new MaterialBanner(
                    overflowAlignment: overflowAlignment,
                    content: new SizedBox(width: 100, height: 100),
                    actions: Enumerable.Range(0, actionCount)
                        .Select<int, Widget>(index =>
                        {
                            return new SizedBox(width: 200, height: 10, key: new ValueKey<int>(index));
                        })
                        .ToList())));
        }

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, OverflowBarAlignment.Start));
        for (int index = 0; index < actionCount; index += 1)
        {
            Assert.Equal(new Offset(8, 134.0 + index * 10), tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index))));
        }

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, OverflowBarAlignment.Center));
        for (int index = 0; index < actionCount; index += 1)
        {
            Assert.Equal(
                new Offset(300, 134.0 + index * 10),
                tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index))));
        }

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, OverflowBarAlignment.End));
        for (int index = 0; index < actionCount; index += 1)
        {
            Assert.Equal(
                new Offset(592, 134.0 + index * 10),
                tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index))));
        }
    }

    [Fact(DisplayName = "[overflowAlignment] test when presented by ScaffoldMessenger")]
    public void OverflowAlignmentTestWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        int actionCount = 4;
        Widget BuildFrame(TextDirection textDirection, OverflowBarAlignment overflowAlignment)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: textDirection,
                child: new Scaffold(body: new Builder(builder: context =>
                {
                    return new GestureDetector(
                        key: new ValueKey<string>("tap-target"),
                        onTap: () =>
                        {
                            ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                                overflowAlignment: overflowAlignment,
                                content: new SizedBox(width: 100, height: 100),
                                actions: Enumerable.Range(0, actionCount)
                                    .Select<int, Widget>(index =>
                                    {
                                        if (index == 0)
                                        {
                                            return new SizedBox(
                                                width: 200,
                                                height: 10,
                                                key: new ValueKey<int>(index),
                                                child: new GestureDetector(
                                                    key: new ValueKey<string>("dismiss-target"),
                                                    onTap: () =>
                                                        ScaffoldMessenger.Of(context).HideCurrentMaterialBanner()));
                                        }

                                        return new SizedBox(width: 200, height: 10, key: new ValueKey<int>(index));
                                    })
                                    .ToList()));
                        });
                }))));
        }

        Finder tapTarget = Find.ByKey(new ValueKey<string>("tap-target"));
        Finder dismissTarget = Find.ByKey(new ValueKey<string>("dismiss-target"));

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, OverflowBarAlignment.Start));
        tester.Tap(tapTarget);
        tester.PumpAndSettle();
        for (int index = 0; index < actionCount; index += 1)
        {
            Assert.Equal(new Offset(8, 134.0 + index * 10), tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index))));
        }
        tester.Tap(dismissTarget);
        tester.PumpAndSettle();

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, OverflowBarAlignment.Center));
        tester.Tap(tapTarget);
        tester.PumpAndSettle();
        for (int index = 0; index < actionCount; index += 1)
        {
            Assert.Equal(
                new Offset(300, 134.0 + index * 10),
                tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index))));
        }
        tester.Tap(dismissTarget);
        tester.PumpAndSettle();

        tester.PumpWidget(BuildFrame(TextDirection.Ltr, OverflowBarAlignment.End));
        tester.Tap(tapTarget);
        tester.PumpAndSettle();
        for (int index = 0; index < actionCount; index += 1)
        {
            Assert.Equal(
                new Offset(592, 134.0 + index * 10),
                tester.GetTopLeft(Find.ByKey(new ValueKey<int>(index))));
        }
        tester.Tap(dismissTarget);
        tester.PumpAndSettle();
    }

    [DebugOnlyFact(DisplayName = "ScaffoldMessenger will alert for MaterialBanners that cannot be presented")]
    public void ScaffoldMessengerWillAlertForMaterialBannersThatCannotBePresented()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/103004
        tester.PumpWidget(new MaterialApp(home: new Center()));

        ScaffoldMessengerState scaffoldMessengerState = tester.State<ScaffoldMessengerState>(
            Find.ByType<ScaffoldMessenger>());
        AssertionError error1 = Assert.ThrowsAny<AssertionError>(() =>
        {
            scaffoldMessengerState.ShowMaterialBanner(new MaterialBanner(content: new Text("Banner"), actions: []));
        });
        Assert.Contains(
            "ScaffoldMessenger.showMaterialBanner was called, but there are currently "
                + "no descendant Scaffolds to present to.",
            error1.ToString());
    }

    [Fact(DisplayName = "Custom Margin respected")]
    public void CustomMarginRespected()
    {
        using FrameworkDartTester tester = CreateTester();
        var margin = EdgeInsets.All(30);
        tester.PumpWidget(new MaterialApp(home: new MaterialBanner(
            margin: margin,
            content: new Text("I am a banner"),
            actions: [new TextButton(child: new Text("Action"), onPressed: () => { })])));

        Offset topLeft = tester.GetTopLeft(Find.Descendant(
            of: Find.ByType<MaterialBanner>(),
            matching: Find.ByType<Material.Material>()).First);

        /// Compare the offset of banner from top left
        Assert.Equal(margin.Left, topLeft.Dx);
    }

    [Fact(DisplayName = "minActionBarHeight is respected")]
    public void MinActionBarHeightIsRespected()
    {
        using FrameworkDartTester tester = CreateTester();
        double minActionBarHeight = 20.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            appBar: new AppBar(),
            body: new MaterialBanner(
                minActionBarHeight: minActionBarHeight,
                padding: EdgeInsets.Zero,
                margin: EdgeInsets.Zero,
                content: SizedBox.Shrink(),
                actions: [SizedBox.Shrink()]))));

        Size size = tester.GetSize(Find.ByType<MaterialBanner>());
        Assert.Equal(minActionBarHeight, size.Height);
    }

    [Fact(DisplayName = "minimumActionBarHeight is respected when presented by ScaffoldMessenger")]
    public void MinimumActionBarHeightIsRespectedWhenPresentedByScaffoldMessenger()
    {
        using FrameworkDartTester tester = CreateTester();
        var tapTarget = new ValueKey<string>("tap-target");
        double minActionBarHeight = 20.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            return new GestureDetector(
                key: tapTarget,
                onTap: () =>
                {
                    ScaffoldMessenger.Of(context).ShowMaterialBanner(new MaterialBanner(
                        content: SizedBox.Shrink(),
                        padding: EdgeInsets.Zero,
                        margin: EdgeInsets.Zero,
                        minActionBarHeight: minActionBarHeight,
                        actions: [SizedBox.Shrink()]));
                },
                behavior: HitTestBehavior.Opaque,
                child: new SizedBox(height: 100.0, width: 100.0));
        }))));
        tester.Tap(Find.ByKey(tapTarget));
        tester.PumpAndSettle();

        Size materialBarSize = tester.GetSize(Find.ByType<MaterialBanner>());
        Assert.Equal(minActionBarHeight, materialBarSize.Height);
    }

    [Fact(DisplayName = "MaterialBanner renders at zero size")]
    public void MaterialBannerRendersAtZeroSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new MaterialBanner(
            content: new Text("X"),
            actions: [SizedBox.Shrink()])))));
        Finder content = Find.Text("X");
        Assert.True(tester.GetSize(content).IsEmpty);
    }

    private static Material.Material GetMaterialFromBanner(FrameworkDartTester tester)
    {
        return tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<MaterialBanner>(),
            matching: Find.ByType<Material.Material>()).First);
    }

    private static Material.Material GetMaterialFromText(FrameworkDartTester tester, string text)
    {
        return tester.Widget<Material.Material>(Find.WidgetWithText<Material.Material>(text).First);
    }

    private static RenderParagraph GetTextRenderObjectFromDialog(FrameworkDartTester tester, string text)
    {
        return ((RenderParagraph)tester.Element(Find.Descendant(
            of: Find.ByType<MaterialBanner>(),
            matching: Find.Text(text))).RenderObject!);
    }

    private static bool SizeAlmostEqual(Size a, Size b, double maxDiff = 0.05)
    {
        return Math.Abs((a.Width - b.Width)) <= maxDiff && Math.Abs((a.Height - b.Height)) <= maxDiff;
    }
}
