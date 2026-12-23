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

// Dart parity source: material_ui/test/back_button_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class BackButtonUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "BackButton control test")]
    public void BackButtonControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(child: new Text("Home")),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/next"] = _ =>
                {
                    return new Material.Material(child: new Center(child: new BackButton()));
                }
            }));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("/next");

        tester.PumpAndSettle();

        tester.Tap(Find.ByType<BackButton>());

        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Home"));
    }

    [Fact(DisplayName = "BackButton onPressed overrides default pop behavior")]
    public void BackButtonOnPressedOverridesDefaultPopBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        bool customCallbackWasCalled = false;
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(child: new Text("Home")),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/next"] = _ =>
                {
                    return new Material.Material(
                        child: new Center(child: new BackButton(onPressed: () => customCallbackWasCalled = true)));
                }
            }));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("/next");

        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Home")); // Start off on the second page.
        Assert.False(customCallbackWasCalled); // customCallbackWasCalled should still be false.
        tester.Tap(Find.ByType<BackButton>());

        tester.PumpAndSettle();

        // We're still on the second page.
        Finds.Nothing(Find.Text("Home"));
        // But the custom callback is called.
        Assert.True(customCallbackWasCalled);
    }

    [Fact(DisplayName = "BackButton color with ButtonStyle")]
    public void BackButtonColorWithButtonStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Material.Material(
                    child: new BackButton(
                        style: new ButtonStyle(IconColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red))))));

        RichText iconText = tester.FirstWidget<RichText>(Find.Descendant(
            of: Find.ByType<BackButton>(),
            matching: Find.ByType<RichText>()));
        Assert.Equal(MaterialColors.Red, iconText.Text.Style!.Color);
    }

    [Fact(DisplayName = "BackButton.style.iconColor parameter overrides BackButton.color")]
    public void BackButtonStyleIconColorParameterOverridesBackButtonColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new BackButton(
            color: MaterialColors.Green,
            style: new ButtonStyle(IconColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red))))));

        RichText iconText = tester.FirstWidget<RichText>(Find.Descendant(
            of: Find.ByType<BackButton>(),
            matching: Find.ByType<RichText>()));

        Assert.Equal(MaterialColors.Red, iconText.Text.Style!.Color);
    }

    [Theory(DisplayName = "BackButton semantics")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void BackButtonSemantics(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(child: new Text("Home")),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/next"] = _ =>
                {
                    return new Material.Material(child: new Center(child: new BackButton()));
                }
            }));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("/next");

        tester.PumpAndSettle();
        string? expectedLabel = null;
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
                expectedLabel = "Back";
                break;
            case TargetPlatform.Fuchsia:
            case TargetPlatform.IOS:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                expectedLabel = null;
                break;
        }
        ExpectSemantics(
            tester.GetSemantics(Find.ByType<BackButton>()),
            MatchesSemantics(
                tooltip: "Back",
                label: expectedLabel,
                isButton: true,
                hasEnabledState: true,
                isEnabled: true,
                hasTapAction: true,
                hasFocusAction: PlatformDefaults.TargetPlatform != TargetPlatform.IOS,
                isFocusable: true));
        handle.Dispose();
    }

    [Theory(DisplayName = "CloseButton semantics")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void CloseButtonSemantics(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(child: new Text("Home")),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/next"] = _ =>
                {
                    return new Material.Material(child: new Center(child: new CloseButton()));
                }
            }));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("/next");

        tester.PumpAndSettle();
        string? expectedLabel = null;
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
                expectedLabel = "Close";
                break;
            case TargetPlatform.Fuchsia:
            case TargetPlatform.IOS:
            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                expectedLabel = null;
                break;
        }
        ExpectSemantics(
            tester.GetSemantics(Find.ByType<CloseButton>()),
            MatchesSemantics(
                tooltip: "Close",
                label: expectedLabel,
                isButton: true,
                hasEnabledState: true,
                isEnabled: true,
                hasTapAction: true,
                hasFocusAction: PlatformDefaults.TargetPlatform != TargetPlatform.IOS,
                isFocusable: true));
        handle.Dispose();
    }

    [Fact(DisplayName = "CloseButton color")]
    public void CloseButtonColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Material.Material(child: new CloseButton(color: MaterialColors.Red))));

        RichText iconText = tester.FirstWidget<RichText>(Find.Descendant(
            of: Find.ByType<CloseButton>(),
            matching: Find.ByType<RichText>()));
        Assert.Equal(MaterialColors.Red, iconText.Text.Style!.Color);
    }

    [Fact(DisplayName = "CloseButton color with ButtonStyle")]
    public void CloseButtonColorWithButtonStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Material.Material(
                    child: new CloseButton(
                        style: new ButtonStyle(IconColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red))))));

        RichText iconText = tester.FirstWidget<RichText>(Find.Descendant(
            of: Find.ByType<CloseButton>(),
            matching: Find.ByType<RichText>()));
        Assert.Equal(MaterialColors.Red, iconText.Text.Style!.Color);
    }

    [Fact(DisplayName = "CloseButton.style.iconColor parameter overrides CloseButton.color")]
    public void CloseButtonStyleIconColorParameterOverridesCloseButtonColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new CloseButton(
            color: MaterialColors.Green,
            style: new ButtonStyle(IconColor: new WidgetStatePropertyAll<Color?>(MaterialColors.Red))))));

        RichText iconText = tester.FirstWidget<RichText>(Find.Descendant(
            of: Find.ByType<CloseButton>(),
            matching: Find.ByType<RichText>()));

        Assert.Equal(MaterialColors.Red, iconText.Text.Style!.Color);
    }

    [Fact(DisplayName = "CloseButton onPressed overrides default pop behavior")]
    public void CloseButtonOnPressedOverridesDefaultPopBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        bool customCallbackWasCalled = false;
        tester.PumpWidget(new MaterialApp(
            home: new Material.Material(child: new Text("Home")),
            routes: new Dictionary<string, WidgetBuilder>
            {
                ["/next"] = _ =>
                {
                    return new Material.Material(
                        child: new Center(child: new CloseButton(onPressed: () => customCallbackWasCalled = true)));
                }
            }));

        tester.State<NavigatorState>(Find.ByType<Navigator>()).PushNamed("/next");

        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Home")); // Start off on the second page.
        Assert.False(customCallbackWasCalled); // customCallbackWasCalled should still be false.
        tester.Tap(Find.ByType<CloseButton>());

        tester.PumpAndSettle();

        // We're still on the second page.
        Finds.Nothing(Find.Text("Home"));
        // The custom callback is called, setting customCallbackWasCalled to true.
        Assert.True(customCallbackWasCalled);
    }

    [Fact(DisplayName = "EndDrawerButton does not crash at zero area")]
    public void EndDrawerButtonDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Center(child: SizedBox.Shrink(child: new Scaffold(body: new EndDrawerButton())))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<EndDrawerButton>()));
    }

    [Fact(DisplayName = "CloseButton does not crash at zero area")]
    public void CloseButtonDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new Scaffold(body: new CloseButton())))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CloseButton>()));
    }

    [Fact(DisplayName = "BackButton renders at zero area")]
    public void BackButtonRendersAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new Scaffold(body: new BackButton())))));
        Finder backButtonIcon = Find.ByType<BackButtonIcon>();
        Assert.True(tester.GetSize(backButtonIcon).IsEmpty);
    }

    [DebugOnlyFact(DisplayName = "BackButton has expected default mouse cursor on hover")]
    public void BackButtonHasExpectedDefaultMouseCursorOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new BackButton())));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(1000, 1000));

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        gesture.MoveTo(tester.GetCenter(Find.ByType<BackButton>()));
        tester.Pump();

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [DebugOnlyFact(DisplayName = "CloseButton has expected default mouse cursor on hover")]
    public void CloseButtonHasExpectedDefaultMouseCursorOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new CloseButton())));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(1000, 1000));

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        gesture.MoveTo(tester.GetCenter(Find.ByType<CloseButton>()));
        tester.Pump();

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [DebugOnlyFact(DisplayName = "BackButton has expected mouse cursor when explicitly configured")]
    public void BackButtonHasExpectedMouseCursorWhenExplicitlyConfigured()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Material.Material(
                    child: new BackButton(
                        style: new ButtonStyle(
                            MouseCursor: WidgetStateProperty<MouseCursor?>.All(SystemMouseCursors.Cell))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<BackButton>()));

        Assert.Equal(
            SystemMouseCursors.Cell,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [DebugOnlyFact(DisplayName = "CloseButton has expected mouse cursor when explicitly configured")]
    public void CloseButtonHasExpectedMouseCursorWhenExplicitlyConfigured()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Material.Material(
                    child: new CloseButton(
                        style: new ButtonStyle(
                            MouseCursor: WidgetStateProperty<MouseCursor?>.All(SystemMouseCursors.Cell))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<CloseButton>()));

        Assert.Equal(
            SystemMouseCursors.Cell,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }
}
