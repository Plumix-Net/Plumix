using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/user_accounts_drawer_header_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class UserAccountsDrawerHeaderUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Finder FindTransform = Find.Descendant(
        of: Find.ByType<UserAccountsDrawerHeader>(),
        matching: Find.ByType<Transform>());

    [Fact(DisplayName = "UserAccountsDrawerHeader inherits ColorScheme.primary")]
    public void UserAccountsDrawerHeaderInheritsColorSchemePrimary()
    {
        using FrameworkDartTester tester = CreateTester();
        var primaryColor = new Color(0xff00ff00);
        var colorSchemePrimary = new Color(0xff0000ff);

        PumpTestWidget(tester, primaryColor: primaryColor, colorSchemePrimary: colorSchemePrimary);

        BoxDecoration? boxDecoration = (
            (BoxDecoration?)tester.Widget<DrawerHeader>(Find.ByType<DrawerHeader>()).Decoration);
        Assert.False(Equals(boxDecoration?.Color, primaryColor));
        Assert.True(Equals(boxDecoration?.Color, colorSchemePrimary));
    }

    [Fact(DisplayName = "UserAccountsDrawerHeader test")]
    public void UserAccountsDrawerHeaderTest()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpTestWidget(tester);

        Finds.OneWidget(Find.Text("A"));
        Finds.OneWidget(Find.Text("B"));
        Finds.OneWidget(Find.Text("C"));
        Finds.OneWidget(Find.Text("D"));
        Finds.Nothing(Find.Text("E"));

        Finds.OneWidget(Find.Text("name"));
        Finds.OneWidget(Find.Text("email"));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(AvatarA));
        Assert.Equal(72.0, box.Size.Width);
        Assert.Equal(72.0, box.Size.Height);

        box = tester.RenderObject<RenderBox>(Find.ByKey(AvatarC));
        Assert.Equal(40.0, box.Size.Width);
        Assert.Equal(40.0, box.Size.Height);

        // Verify height = height + top padding + bottom margin + bottom edge)
        box = tester.RenderObject<RenderBox>(Find.ByType<UserAccountsDrawerHeader>());
        Assert.Equal(160.0 + 20.0 + 8.0 + 1.0, box.Size.Height);

        Offset topLeft = tester.GetTopLeft(Find.ByType<UserAccountsDrawerHeader>());
        Offset topRight = tester.GetTopRight(Find.ByType<UserAccountsDrawerHeader>());

        Offset avatarATopLeft = tester.GetTopLeft(Find.ByKey(AvatarA));
        Offset avatarDTopRight = tester.GetTopRight(Find.ByKey(AvatarD));
        Offset avatarCTopRight = tester.GetTopRight(Find.ByKey(AvatarC));

        Assert.Equal(16.0 + 10.0, avatarATopLeft.Dx - topLeft.Dx); // left padding
        Assert.Equal(16.0 + 20.0, avatarATopLeft.Dy - topLeft.Dy); // add top padding
        Assert.Equal(16.0 + 30.0, topRight.Dx - avatarDTopRight.Dx); // right padding
        Assert.Equal(16.0 + 20.0, avatarDTopRight.Dy - topRight.Dy); // add top padding
        Assert.Equal(40.0 + 16.0, avatarDTopRight.Dx - avatarCTopRight.Dx); // size + space between
    }

    [Fact(DisplayName = "UserAccountsDrawerHeader change default size test")]
    public void UserAccountsDrawerHeaderChangeDefaultSizeTest()
    {
        using FrameworkDartTester tester = CreateTester();
        var currentAccountPictureSize = Size.Square(60.0);
        var otherAccountsPictureSize = Size.Square(30.0);

        PumpTestWidget(
            tester,
            currentAccountPictureSize: currentAccountPictureSize,
            otherAccountsPictureSize: otherAccountsPictureSize);

        RenderBox currentAccountRenderBox = tester.RenderObject<RenderBox>(Find.ByKey(AvatarA));
        RenderBox otherAccountRenderBox = tester.RenderObject<RenderBox>(Find.ByKey(AvatarC));

        Assert.Equal(currentAccountPictureSize, currentAccountRenderBox.Size);
        Assert.Equal(otherAccountsPictureSize, otherAccountRenderBox.Size);
    }

    [Fact(DisplayName = "UserAccountsDrawerHeader icon rotation test")]
    public void UserAccountsDrawerHeaderIconRotationTest()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpTestWidget(tester);
        Transform transformWidget = tester.FirstWidget<Transform>(FindTransform);

        // Icon is right side up.
        Assert.Equal(1.0, transformWidget.Matrix[0]);
        Assert.Equal(1.0, transformWidget.Matrix[5]);

        tester.Tap(Find.ByType<Icon>());
        tester.Pump();
        tester.Pump(Ms(10));
        Assert.True(tester.HasRunningAnimations);

        tester.PumpAndSettle();
        tester.Pump();
        transformWidget = tester.FirstWidget<Transform>(FindTransform);

        // Icon has rotated 180 degrees.
        Assert.Equal(-1.0, transformWidget.Matrix[0]);
        Assert.Equal(-1.0, transformWidget.Matrix[5]);

        tester.Tap(Find.ByType<Icon>());
        tester.Pump();
        tester.Pump(Ms(10));
        Assert.True(tester.HasRunningAnimations);

        tester.PumpAndSettle();
        tester.Pump();
        transformWidget = tester.FirstWidget<Transform>(FindTransform);

        // Icon has rotated 180 degrees back to the original position.
        Assert.Equal(1.0, transformWidget.Matrix[0]);
        Assert.Equal(1.0, transformWidget.Matrix[5]);
    }

    // Regression test for https://github.com/flutter/flutter/issues/25801.
    [Fact(DisplayName = "UserAccountsDrawerHeader icon does not rotate after setState")]
    public void UserAccountsDrawerHeaderIconDoesNotRotateAfterSetState()
    {
        using FrameworkDartTester tester = CreateTester();
        StateSetter testSetState = null!;
        tester.PumpWidget(new MaterialApp(home: new Material
            .Material(child: new StatefulBuilder(builder: (_, setState) =>
        {
            testSetState = setState;
            return new UserAccountsDrawerHeader(
                onDetailsPressed: () => { },
                accountName: new Text("name"),
                accountEmail: new Text("email"));
        }))));

        Transform transformWidget = tester.FirstWidget<Transform>(FindTransform);

        // Icon is right side up.
        Assert.Equal(1.0, transformWidget.Matrix[0]);
        Assert.Equal(1.0, transformWidget.Matrix[5]);

        testSetState(() => { });
        tester.Pump(Ms(10));
        Assert.False(tester.HasRunningAnimations);

        Assert.Equal(1, tester.PumpAndSettle());
        transformWidget = tester.FirstWidget<Transform>(FindTransform);

        // Icon has not rotated.
        Assert.Equal(1.0, transformWidget.Matrix[0]);
        Assert.Equal(1.0, transformWidget.Matrix[5]);
    }

    [Fact(DisplayName = "UserAccountsDrawerHeader icon rotation test speeeeeedy")]
    public void UserAccountsDrawerHeaderIconRotationTestSpeeeeeedy()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpTestWidget(tester);
        Transform transformWidget = tester.FirstWidget<Transform>(FindTransform);

        // Icon is right side up.
        Assert.Equal(1.0, transformWidget.Matrix[0]);
        Assert.Equal(1.0, transformWidget.Matrix[5]);

        // Icon starts to rotate down.
        tester.Tap(Find.ByType<Icon>());
        tester.Pump();
        tester.Pump(Ms(100));
        Assert.True(tester.HasRunningAnimations);

        // Icon starts to rotate up mid animation.
        tester.Tap(Find.ByType<Icon>());
        tester.Pump();
        tester.Pump(Ms(100));
        Assert.True(tester.HasRunningAnimations);

        // Icon starts to rotate down again still mid animation.
        tester.Tap(Find.ByType<Icon>());
        tester.Pump();
        tester.Pump(Ms(100));
        Assert.True(tester.HasRunningAnimations);

        // Icon starts to rotate up to its original position mid animation.
        tester.Tap(Find.ByType<Icon>());
        tester.Pump();
        tester.Pump(Ms(100));
        Assert.True(tester.HasRunningAnimations);

        tester.PumpAndSettle();
        tester.Pump();
        transformWidget = tester.FirstWidget<Transform>(FindTransform);

        // Icon has rotated 180 degrees back to the original position.
        Assert.Equal(1.0, transformWidget.Matrix[0]);
        Assert.Equal(1.0, transformWidget.Matrix[5]);
    }

    [Fact(DisplayName = "UserAccountsDrawerHeader icon color changes")]
    public void UserAccountsDrawerHeaderIconColorChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new UserAccountsDrawerHeader(
            onDetailsPressed: () => { },
            accountName: new Text("name"),
            accountEmail: new Text("email")))));

        Icon iconWidget = tester.FirstWidget<Icon>(Find.ByType<Icon>());
        // Default icon color is white.
        Assert.Equal(MaterialColors.White, iconWidget.Color);

        Color arrowColor = MaterialColors.Red;
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new UserAccountsDrawerHeader(
            onDetailsPressed: () => { },
            accountName: new Text("name"),
            accountEmail: new Text("email"),
            arrowColor: arrowColor))));

        iconWidget = tester.FirstWidget<Icon>(Find.ByType<Icon>());
        Assert.Equal(arrowColor, iconWidget.Color);
    }

    [Fact(DisplayName = "UserAccountsDrawerHeader null parameters LTR")]
    public void UserAccountsDrawerHeaderNullParametersLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            Widget? currentAccountPicture = null,
            List<Widget>? otherAccountsPictures = null,
            Widget? accountName = null,
            Widget? accountEmail = null,
            Action? onDetailsPressed = null,
            EdgeInsets? margin = null)
        {
            // Dart passes an explicit null here, which is "no margin"; in C# null is the default margin.
            return new MaterialApp(home: new Material.Material(child: new Center(child: new UserAccountsDrawerHeader(
                currentAccountPicture: currentAccountPicture,
                otherAccountsPictures: otherAccountsPictures,
                accountName: accountName,
                accountEmail: accountEmail,
                onDetailsPressed: onDetailsPressed,
                margin: margin ?? EdgeInsets.Zero))));
        }

        tester.PumpWidget(BuildFrame());
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<UserAccountsDrawerHeader>());
        Assert.Equal(160.0 + 1.0, box.Size.Height); // height + bottom edge)
        Finds.Nothing(Find.ByType<Icon>());

        tester.PumpWidget(BuildFrame(onDetailsPressed: () => { }));
        Finds.OneWidget(Find.ByType<Icon>());

        tester.PumpWidget(BuildFrame(accountName: new Text("accountName"), onDetailsPressed: () => { }));
        Assert.Equal(tester.GetCenter(Find.ByType<Icon>()).Dy, tester.GetCenter(Find.Text("accountName")).Dy);
        Assert.True(tester.GetCenter(Find.Text("accountName")).Dx < tester.GetCenter(Find.ByType<Icon>()).Dx);

        tester.PumpWidget(BuildFrame(accountEmail: new Text("accountEmail"), onDetailsPressed: () => { }));
        Assert.Equal(tester.GetCenter(Find.ByType<Icon>()).Dy, tester.GetCenter(Find.Text("accountEmail")).Dy);
        Assert.True(tester.GetCenter(Find.Text("accountEmail")).Dx < tester.GetCenter(Find.ByType<Icon>()).Dx);

        tester.PumpWidget(BuildFrame(
            accountName: new Text("accountName"),
            accountEmail: new Text("accountEmail"),
            onDetailsPressed: () => { }));
        Assert.Equal(tester.GetCenter(Find.ByType<Icon>()).Dy, tester.GetCenter(Find.Text("accountEmail")).Dy);
        Assert.True(tester.GetCenter(Find.Text("accountEmail")).Dx < tester.GetCenter(Find.ByType<Icon>()).Dx);
        Assert.True(
            tester.GetBottomLeft(Find.Text("accountEmail")).Dy > tester.GetBottomLeft(Find.Text("accountName")).Dy);
        Assert.Equal(
            tester.GetBottomLeft(Find.Text("accountName")).Dx,
            tester.GetBottomLeft(Find.Text("accountEmail")).Dx);

        tester.PumpWidget(BuildFrame(currentAccountPicture: new CircleAvatar(child: new Text("A"))));
        Finds.OneWidget(Find.Text("A"));

        tester.PumpWidget(BuildFrame(otherAccountsPictures: [new CircleAvatar(child: new Text("A"))]));
        Finds.OneWidget(Find.Text("A"));

        var avatarA = new ValueKey<string>("A");
        tester.PumpWidget(BuildFrame(
            currentAccountPicture: new CircleAvatar(key: avatarA, child: new Text("A")),
            accountName: new Text("accountName")));
        Assert.Equal(tester.GetBottomLeft(Find.Text("accountName")).Dx, tester.GetBottomLeft(Find.ByKey(avatarA)).Dx);
        Assert.True(tester.GetBottomLeft(Find.Text("accountName")).Dy > tester.GetBottomLeft(Find.ByKey(avatarA)).Dy);
    }

    [Fact(DisplayName = "UserAccountsDrawerHeader null parameters RTL")]
    public void UserAccountsDrawerHeaderNullParametersRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            Widget? currentAccountPicture = null,
            List<Widget>? otherAccountsPictures = null,
            Widget? accountName = null,
            Widget? accountEmail = null,
            Action? onDetailsPressed = null,
            EdgeInsets? margin = null)
        {
            // Dart passes an explicit null here, which is "no margin"; in C# null is the default margin.
            return new MaterialApp(home: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Material.Material(child: new Center(child: new UserAccountsDrawerHeader(
                    currentAccountPicture: currentAccountPicture,
                    otherAccountsPictures: otherAccountsPictures,
                    accountName: accountName,
                    accountEmail: accountEmail,
                    onDetailsPressed: onDetailsPressed,
                    margin: margin ?? EdgeInsets.Zero)))));
        }

        tester.PumpWidget(BuildFrame());
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<UserAccountsDrawerHeader>());
        Assert.Equal(160.0 + 1.0, box.Size.Height); // height + bottom edge)
        Finds.Nothing(Find.ByType<Icon>());

        tester.PumpWidget(BuildFrame(onDetailsPressed: () => { }));
        Finds.OneWidget(Find.ByType<Icon>());

        tester.PumpWidget(BuildFrame(accountName: new Text("accountName"), onDetailsPressed: () => { }));
        Assert.Equal(tester.GetCenter(Find.ByType<Icon>()).Dy, tester.GetCenter(Find.Text("accountName")).Dy);
        Assert.True(tester.GetCenter(Find.Text("accountName")).Dx > tester.GetCenter(Find.ByType<Icon>()).Dx);

        tester.PumpWidget(BuildFrame(accountEmail: new Text("accountEmail"), onDetailsPressed: () => { }));
        Assert.Equal(tester.GetCenter(Find.ByType<Icon>()).Dy, tester.GetCenter(Find.Text("accountEmail")).Dy);
        Assert.True(tester.GetCenter(Find.Text("accountEmail")).Dx > tester.GetCenter(Find.ByType<Icon>()).Dx);

        tester.PumpWidget(BuildFrame(
            accountName: new Text("accountName"),
            accountEmail: new Text("accountEmail"),
            onDetailsPressed: () => { }));
        Assert.Equal(tester.GetCenter(Find.ByType<Icon>()).Dy, tester.GetCenter(Find.Text("accountEmail")).Dy);
        Assert.True(tester.GetCenter(Find.Text("accountEmail")).Dx > tester.GetCenter(Find.ByType<Icon>()).Dx);
        Assert.True(
            tester.GetBottomLeft(Find.Text("accountEmail")).Dy > tester.GetBottomLeft(Find.Text("accountName")).Dy);
        Assert.Equal(
            tester.GetBottomRight(Find.Text("accountName")).Dx,
            tester.GetBottomRight(Find.Text("accountEmail")).Dx);

        tester.PumpWidget(BuildFrame(currentAccountPicture: new CircleAvatar(child: new Text("A"))));
        Finds.OneWidget(Find.Text("A"));

        tester.PumpWidget(BuildFrame(otherAccountsPictures: [new CircleAvatar(child: new Text("A"))]));
        Finds.OneWidget(Find.Text("A"));

        var avatarA = new ValueKey<string>("A");
        tester.PumpWidget(BuildFrame(
            currentAccountPicture: new CircleAvatar(key: avatarA, child: new Text("A")),
            accountName: new Text("accountName")));
        Assert.Equal(
            tester.GetBottomRight(Find.Text("accountName")).Dx,
            tester.GetBottomRight(Find.ByKey(avatarA)).Dx);
        Assert.True(tester.GetBottomLeft(Find.Text("accountName")).Dy > tester.GetBottomLeft(Find.ByKey(avatarA)).Dy);
    }

    [Fact(DisplayName = "UserAccountsDrawerHeader provides semantics")]
    public void UserAccountsDrawerHeaderProvidesSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        PumpTestWidget(tester);

        ExpectSemantics(
            tester.Semantics.Find(Find.ByType<UserAccountsDrawerHeader>()),
            MatchesSemantics(
                isHeader: true,
                isFocusable: true,
                hasFocusAction: true,
                label: "Signed in\nname\nemail",
                textDirection: TextDirection.Ltr,
                children: [
                    MatchesSemantics(label: "B", textDirection: TextDirection.Ltr),
                    MatchesSemantics(label: "C", textDirection: TextDirection.Ltr),
                    MatchesSemantics(label: "D", textDirection: TextDirection.Ltr),
                    MatchesSemantics(
                        isButton: true,
                        hasTapAction: true,
                        label: "Show accounts",
                        textDirection: TextDirection.Ltr)
                ]));
        AssertHasRouteScope(tester, "Signed in\nname\nemail");

        handle.Dispose();
    }

    [Fact(DisplayName = "alternative account selectors have sufficient tap targets")]
    public void AlternativeAccountSelectorsHaveSufficientTapTargets()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        PumpTestWidget(tester);

        ExpectSemantics(
            tester.GetSemantics(Find.Text("B")),
            MatchesSemantics(label: "B", size: new Size(48.0, 48.0)));

        ExpectSemantics(
            tester.GetSemantics(Find.Text("C")),
            MatchesSemantics(label: "C", size: new Size(48.0, 48.0)));

        ExpectSemantics(
            tester.GetSemantics(Find.Text("D")),
            MatchesSemantics(label: "D", size: new Size(48.0, 48.0)));
        handle.Dispose();
    }

    [Fact(DisplayName = "UserAccountsDrawerHeader provides semantics with missing properties")]
    public void UserAccountsDrawerHeaderProvidesSemanticsWithMissingProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        PumpTestWidget(tester, withEmail: false, withName: false, withOnDetailsPressedHandler: false);

        ExpectSemantics(
            tester.Semantics.Find(Find.ByType<UserAccountsDrawerHeader>()),
            MatchesSemantics(
                isHeader: true,
                label: "Signed in",
                textDirection: TextDirection.Ltr,
                children: [
                    MatchesSemantics(label: "B", textDirection: TextDirection.Ltr),
                    MatchesSemantics(label: "C", textDirection: TextDirection.Ltr),
                    MatchesSemantics(label: "D", textDirection: TextDirection.Ltr)
                ]));
        AssertHasRouteScope(tester, "Signed in");

        handle.Dispose();
    }

    [Fact(DisplayName = "UserAccountsDrawerHeader does not crash at zero area")]
    public void UserAccountsDrawerHeaderDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: SizedBox.Shrink(
            child: new UserAccountsDrawerHeader(
            accountName: new Text("X"),
            accountEmail: new Text("Y")))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<UserAccountsDrawerHeader>()));
    }

    private static readonly Key AvatarA = new ValueKey<string>("A");

    private static readonly Key AvatarC = new ValueKey<string>("C");

    private static readonly Key AvatarD = new ValueKey<string>("D");

    private static void PumpTestWidget(
        FrameworkDartTester tester,
        bool withName = true,
        bool withEmail = true,
        bool withOnDetailsPressedHandler = true,
        Size? otherAccountsPictureSize = null,
        Size? currentAccountPictureSize = null,
        Color? primaryColor = null,
        Color? colorSchemePrimary = null)
    {
        Size otherAccountsPictureSizeValue = otherAccountsPictureSize ?? Size.Square(40.0);
        Size currentAccountPictureSizeValue = currentAccountPictureSize ?? Size.Square(72.0);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                primaryColor: primaryColor,
                colorScheme: ColorScheme.Light().CopyWith(primary: colorSchemePrimary)),
            home: new MediaQuery(
                data: new MediaQueryData(Padding: EdgeInsets.Only(left: 10.0, top: 20.0, right: 30.0, bottom: 40.0)),
                child: new Material.Material(child: new Center(child: new UserAccountsDrawerHeader(
                    onDetailsPressed: withOnDetailsPressedHandler ? () => { } : null,
                    currentAccountPictureSize: currentAccountPictureSizeValue,
                    otherAccountsPicturesSize: otherAccountsPictureSizeValue,
                    currentAccountPicture: new ExcludeSemantics(child: new CircleAvatar(
                        key: AvatarA,
                        child: new Text("A"))),
                    otherAccountsPictures: [
                        new CircleAvatar(child: new Text("B")),
                        new CircleAvatar(key: AvatarC, child: new Text("C")),
                        new CircleAvatar(key: AvatarD, child: new Text("D")),
                        new CircleAvatar(child: new Text("E"))
                    ],
                    accountName: withName ? new Text("name") : null,
                    accountEmail: withEmail ? new Text("email") : null))))));
    }

    // Dart: `find.semantics.ancestor(of: byLabel(label), matching: byFlag(scopesRoute))` finds one node.
    private static void AssertHasRouteScope(FrameworkDartTester tester, string label)
    {
        int scopes = 0;
        SemanticsNode? node = tester.GetSemantics(Find.ByType<UserAccountsDrawerHeader>());
        Assert.Equal(label, node.Label);
        while ((node = node!.Parent) is not null)
        {
            scopes += node.Flags.HasFlag(SemanticsFlags.ScopesRoute) ? 1 : 0;
        }

        Assert.Equal(1, scopes);
    }
}
