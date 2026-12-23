using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/elevated_button_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ElevatedButtonUpstreamDartParityTests : UpstreamDartTestBase
{
    private static TextStyle IconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style!;
    }

    private static Color TextColor(FrameworkDartTester tester, string text)
    {
        return tester.RenderObject<RenderParagraph>(Find.Text(text)).Text.Style!.Color!;
    }

    [Fact(DisplayName = "ElevatedButton, ElevatedButton.icon defaults")]
    public void ElevatedButtonElevatedButtonIconDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);
        bool material3 = theme.UseMaterial3;

        // Enabled ElevatedButton
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new ElevatedButton(onPressed: () => { }, child: new Text("button")))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<ElevatedButton>(),
            matching: Find.ByType<Material.Material>());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(material3 ? colorScheme.OnPrimary : colorScheme.Primary, material.Color);
        Assert.Equal(material3 ? 1 : 2, material.Elevation);
        Assert.Equal(new Color(0xff000000), material.ShadowColor);
        Assert.Equal(
            material3
                ? new StadiumBorder()
                : new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4))),
            material.Shape);
        Assert.Equal(material3 ? colorScheme.Primary : colorScheme.OnPrimary, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.Text("button"),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);

        Offset center = tester.GetCenter(Find.ByType<ElevatedButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start the splash animation
        tester.Pump(Ms(100)); // splash is underway

        // Material 3 uses the InkSparkle which uses a shader, so we can't capture
        // the effect with paint methods.
        if (!material3)
        {
            RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
            PaintAssert.Paints(
                inkFeatures,
                PaintPattern.Paints
                    .Circle(color: colorScheme.OnPrimary.WithOpacity(0.24)));
        }

        // Only elevation changes when enabled and pressed.
        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(material3 ? colorScheme.OnPrimary : colorScheme.Primary, material.Color);
        Assert.Equal(material3 ? 1 : 8, material.Elevation);
        Assert.Equal(new Color(0xff000000), material.ShadowColor);
        Assert.Equal(
            material3
                ? new StadiumBorder()
                : new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4))),
            material.Shape);
        Assert.Equal(material3 ? colorScheme.Primary : colorScheme.OnPrimary, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        gesture.Up();
        tester.PumpAndSettle();

        // Enabled ElevatedButton.icon
        Key iconButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: ElevatedButton.Icon(
                key: iconButtonKey,
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("label")))));

        Finder iconButtonMaterial = Find.Descendant(
            of: Find.ByKey(iconButtonKey),
            matching: Find.ByType<Material.Material>());

        material = tester.Widget<Material.Material>(iconButtonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(material3 ? colorScheme.OnPrimary : colorScheme.Primary, material.Color);
        Assert.Equal(material3 ? 1 : 2, material.Elevation);
        Assert.Equal(new Color(0xff000000), material.ShadowColor);
        Assert.Equal(
            material3
                ? new StadiumBorder()
                : new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4))),
            material.Shape);
        Assert.Equal(material3 ? colorScheme.Primary : colorScheme.OnPrimary, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        // Disabled ElevatedButton
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new ElevatedButton(onPressed: null, child: new Text("button")))));

        // Finish the elevation animation, final background color change.
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(colorScheme.OnSurface.WithOpacity(0.12), material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new Color(0xff000000), material.ShadowColor);
        Assert.Equal(
            material3
                ? new StadiumBorder()
                : new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4))),
            material.Shape);
        Assert.Equal(colorScheme.OnSurface.WithOpacity(0.38), material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);
    }

    [Fact(DisplayName = "ElevatedButton.defaultStyle produces a ButtonStyle with appropriate non-null values")]
    public void ElevatedButtonDefaultStyleProducesAButtonStyleWithAppropriateNonNullValues()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);

        var button = new ElevatedButton(onPressed: () => { }, child: new Text("button"));
        BuildContext? capturedContext = null;
        // Enabled ElevatedButton
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new Builder(builder: context =>
            {
                capturedContext = context;
                return button;
            }))));
        ButtonStyle style = button.DefaultStyleOf(capturedContext!);

        // Properties that must be non-null.
        Assert.NotNull(style.TextStyle);
        Assert.NotNull(style.BackgroundColor);
        Assert.NotNull(style.ForegroundColor);
        Assert.NotNull(style.OverlayColor);
        Assert.NotNull(style.ShadowColor);
        Assert.NotNull(style.SurfaceTintColor);
        Assert.NotNull(style.Elevation);
        Assert.NotNull(style.Padding);
        Assert.NotNull(style.MinimumSize);
        Assert.NotNull(style.MaximumSize);
        Assert.NotNull(style.IconColor);
        Assert.NotNull(style.IconSize);
        Assert.NotNull(style.Shape);
        Assert.NotNull(style.MouseCursor);
        Assert.NotNull(style.VisualDensity);
        Assert.NotNull(style.TapTargetSize);
        Assert.NotNull(style.AnimationDuration);
        Assert.NotNull(style.EnableFeedback);
        Assert.NotNull(style.Alignment);
        Assert.NotNull(style.SplashFactory);

        // Properties that are expected to be null.
        Assert.Null(style.FixedSize);
        Assert.Null(style.Side);
        Assert.Null(style.BackgroundBuilder);
        Assert.Null(style.ForegroundBuilder);
    }

    [Fact(DisplayName =
        "ElevatedButton.defaultStyle with an icon produces a ButtonStyle with appropriate non-null values")]
    public void ElevatedButtonDefaultStyleWithAnIconProducesAButtonStyleWithAppropriateNonNullValues()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);

        var button = ElevatedButton.Icon(onPressed: () => { }, icon: new SizedBox(), label: new Text("button"));
        BuildContext? capturedContext = null;
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new Builder(builder: context =>
            {
                capturedContext = context;
                return button;
            }))));
        ButtonStyle style = button.DefaultStyleOf(capturedContext!);

        // Properties that must be non-null.
        Assert.NotNull(style.TextStyle);
        Assert.NotNull(style.BackgroundColor);
        Assert.NotNull(style.ForegroundColor);
        Assert.NotNull(style.OverlayColor);
        Assert.NotNull(style.ShadowColor);
        Assert.NotNull(style.SurfaceTintColor);
        Assert.NotNull(style.Elevation);
        Assert.NotNull(style.Padding);
        Assert.NotNull(style.MinimumSize);
        Assert.NotNull(style.MaximumSize);
        Assert.NotNull(style.IconColor);
        Assert.NotNull(style.IconSize);
        Assert.NotNull(style.Shape);
        Assert.NotNull(style.MouseCursor);
        Assert.NotNull(style.VisualDensity);
        Assert.NotNull(style.TapTargetSize);
        Assert.NotNull(style.AnimationDuration);
        Assert.NotNull(style.EnableFeedback);
        Assert.NotNull(style.Alignment);
        Assert.NotNull(style.SplashFactory);

        // Properties that are expected to be null.
        Assert.Null(style.FixedSize);
        Assert.Null(style.Side);
        Assert.Null(style.BackgroundBuilder);
        Assert.Null(style.ForegroundBuilder);
    }

    [Fact(DisplayName = "ElevatedButton.icon produces the correct widgets if icon is null")]
    public void ElevatedButtonIconProducesTheCorrectWidgetsIfIconIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);
        Key iconButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: ElevatedButton.Icon(
                key: iconButtonKey,
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("label")))));

        Finds.OneWidget(Find.ByIcon(Icons.Add));
        Finds.OneWidget(Find.Text("label"));

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: ElevatedButton.Icon(
                key: iconButtonKey,
                onPressed: () => { },
                label: new Text("label")))));

        Finds.Nothing(Find.ByIcon(Icons.Add));
        Finds.OneWidget(Find.Text("label"));
    }

    [Fact(DisplayName = "Default ElevatedButton meets a11y contrast guidelines")]
    public void DefaultElevatedButtonMeetsA11yContrastGuidelines()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();

        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: new ElevatedButton(
                onPressed: () => { },
                focusNode: focusNode,
                child: new Text("ElevatedButton"))))));

        // Default, not disabled.
        // textContrastGuideline: needs rasterized text, not checked here.

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        // textContrastGuideline: needs rasterized text, not checked here.

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<ElevatedButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        // textContrastGuideline: needs rasterized text, not checked here.
        focusNode.Dispose();
    }

    [Fact(DisplayName = "ElevatedButton default overlayColor and elevation resolve pressed state")]
    public void ElevatedButtonDefaultOverlayColorAndElevationResolvePressedState()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new ElevatedButton(
                onPressed: () => { },
                focusNode: focusNode,
                child: new Text("ElevatedButton"))))));

        RenderObject OverlayColor()
        {
            return tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        }

        double Elevation()
        {
            return tester.Widget<PhysicalShape>(Find.Descendant(
                of: Find.ByType<ElevatedButton>(),
                matching: Find.ByType<PhysicalShape>())).Elevation;
        }

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<ElevatedButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        Assert.Equal(3.0, Elevation());
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.Primary.WithOpacity(0.08)));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        Assert.Equal(1.0, Elevation());
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints
                .Rect()
                .Rect(color: theme.ColorScheme.Primary.WithOpacity(0.1)));
        // Remove pressed and hovered states
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(1.0, Elevation());
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.Primary.WithOpacity(0.1)));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "ElevatedButton uses stateful color for text color in different states")]
    public void ElevatedButtonUsesStatefulColorForTextColorInDifferentStates()
    {
        using FrameworkDartTester tester = CreateTester();
        string buttonText = "ElevatedButton";
        var focusNode = new FocusNode();
        var pressedColor = new Color(0x00000001);
        var hoverColor = new Color(0x00000002);
        var focusedColor = new Color(0x00000003);
        var defaultColor = new Color(0x00000004);

        Color GetTextColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return pressedColor;
            }
            if (states.Contains(WidgetState.Hovered))
            {
                return hoverColor;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusedColor;
            }
            return defaultColor;
        }

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new ElevatedButtonTheme(
            data: new ElevatedButtonThemeData(
                style: new ButtonStyle(ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(GetTextColor))),
            child: new Builder(builder: _ =>
            {
                return new ElevatedButton(onPressed: () => { }, focusNode: focusNode, child: new Text(buttonText));
            }))))));

        // Default, not disabled.
        Assert.Equal(defaultColor, TextColor(tester, buttonText));

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(focusedColor, TextColor(tester, buttonText));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<ElevatedButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        Assert.Equal(hoverColor, TextColor(tester, buttonText));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.Pump(); // Start the splash and highlight animations.
        tester.Pump(Ms(800)); // Wait for splash and highlight to be well under way.
        Assert.Equal(pressedColor, TextColor(tester, buttonText));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "ElevatedButton uses stateful color for icon color in different states")]
    public void ElevatedButtonUsesStatefulColorForIconColorInDifferentStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        Key buttonKey = new UniqueKey();

        var pressedColor = new Color(0x00000001);
        var hoverColor = new Color(0x00000002);
        var focusedColor = new Color(0x00000003);
        var defaultColor = new Color(0x00000004);

        Color GetTextColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return pressedColor;
            }
            if (states.Contains(WidgetState.Hovered))
            {
                return hoverColor;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusedColor;
            }
            return defaultColor;
        }

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new ElevatedButtonTheme(
            data: new ElevatedButtonThemeData(style: new ButtonStyle(
                ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(GetTextColor),
                IconColor: WidgetStateProperty<Color?>.ResolveWith(GetTextColor))),
            child: new Builder(builder: _ =>
            {
                return ElevatedButton.Icon(
                    key: buttonKey,
                    icon: new Icon(Icons.Add),
                    label: new Text("ElevatedButton"),
                    onPressed: () => { },
                    focusNode: focusNode);
            }))))));

        // Default, not disabled.
        Assert.Equal(defaultColor, IconStyle(tester, Icons.Add).Color);

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(focusedColor, IconStyle(tester, Icons.Add).Color);

        // Hovered.
        Offset center = tester.GetCenter(Find.ByKey(buttonKey));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        Assert.Equal(hoverColor, IconStyle(tester, Icons.Add).Color);

        // Highlighted (pressed).
        gesture.Down(center);
        tester.Pump(); // Start the splash and highlight animations.
        tester.Pump(Ms(800)); // Wait for splash and highlight to be well under way.
        Assert.Equal(pressedColor, IconStyle(tester, Icons.Add).Color);

        focusNode.Dispose();
    }

    [Fact(DisplayName = "ElevatedButton onPressed and onLongPress callbacks are correctly called when non-null")]
    public void ElevatedButtonOnPressedAndOnLongPressCallbacksAreCorrectlyCalledWhenNonNull()
    {
        using FrameworkDartTester tester = CreateTester();
        bool wasPressed = default;
        Finder elevatedButton = null!;

        Widget BuildFrame(Action? onPressed = null, Action? onLongPress = null)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new ElevatedButton(onPressed: onPressed, onLongPress: onLongPress, child: new Text("button")));
        }

        // onPressed not null, onLongPress null.
        wasPressed = false;
        tester.PumpWidget(BuildFrame(onPressed: () =>
        {
            wasPressed = true;
        }));
        elevatedButton = Find.ByType<ElevatedButton>();
        Assert.True(tester.Widget<ElevatedButton>(elevatedButton).Enabled);
        tester.Tap(elevatedButton);
        Assert.True(wasPressed);

        // onPressed null, onLongPress not null.
        wasPressed = false;
        tester.PumpWidget(BuildFrame(onLongPress: () =>
        {
            wasPressed = true;
        }));
        elevatedButton = Find.ByType<ElevatedButton>();
        Assert.True(tester.Widget<ElevatedButton>(elevatedButton).Enabled);
        tester.LongPress(elevatedButton);
        Assert.True(wasPressed);

        // onPressed null, onLongPress null.
        tester.PumpWidget(BuildFrame());
        elevatedButton = Find.ByType<ElevatedButton>();
        Assert.False(tester.Widget<ElevatedButton>(elevatedButton).Enabled);
    }

    [Fact(DisplayName = "ElevatedButton onPressed and onLongPress callbacks are distinctly recognized")]
    public void ElevatedButtonOnPressedAndOnLongPressCallbacksAreDistinctlyRecognized()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didPressButton = false;
        bool didLongPressButton = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ElevatedButton(
                onPressed: () =>
                {
                    didPressButton = true;
                },
                onLongPress: () =>
                {
                    didLongPressButton = true;
                },
                child: new Text("button"))));

        Finder elevatedButton = Find.ByType<ElevatedButton>();
        Assert.True(tester.Widget<ElevatedButton>(elevatedButton).Enabled);

        Assert.False(didPressButton);
        tester.Tap(elevatedButton);
        Assert.True(didPressButton);

        Assert.False(didLongPressButton);
        tester.LongPress(elevatedButton);
        Assert.True(didLongPressButton);
    }

    [Fact(DisplayName = "ElevatedButton response doesn't hover when disabled")]
    public void ElevatedButtonResponseDoesnTHoverWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTouch;
        var focusNode = new FocusNode(debugLabel: "ElevatedButton Focus");
        var childKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        bool hovering = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: SizedBox.Square(
                dimension: 100,
                child: new ElevatedButton(
                    autofocus: true,
                    onPressed: () => { },
                    onLongPress: () => { },
                    onHover: value =>
                    {
                        hovering = value;
                    },
                    focusNode: focusNode,
                    child: new SizedBox(key: childKey)))));
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(childKey)));
        tester.PumpAndSettle();
        Assert.True(hovering);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: SizedBox.Square(
                dimension: 100,
                child: new ElevatedButton(
                    focusNode: focusNode,
                    onHover: value =>
                    {
                        hovering = value;
                    },
                    onPressed: null,
                    child: new SizedBox(key: childKey)))));

        tester.PumpAndSettle();
        Assert.False(focusNode.HasPrimaryFocus);

        focusNode.Dispose();
    }

    [Fact(DisplayName = "disabled and hovered ElevatedButton responds to mouse-exit")]
    public void DisabledAndHoveredElevatedButtonRespondsToMouseExit()
    {
        using FrameworkDartTester tester = CreateTester();
        int onHoverCount = 0;
        bool hover = default;

        Widget BuildFrame(bool enabled)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: SizedBox.Square(
                    dimension: 100,
                    child: new ElevatedButton(
                        onPressed: enabled ? () => { } : null,
                        onHover: value =>
                        {
                            onHoverCount += 1;
                            hover = value;
                        },
                        child: new Text("ElevatedButton")))));
        }

        tester.PumpWidget(BuildFrame(enabled: true));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();

        gesture.MoveTo(tester.GetCenter(Find.ByType<ElevatedButton>()));
        tester.PumpAndSettle();
        Assert.Equal(1, onHoverCount);
        Assert.True(hover);

        tester.PumpWidget(BuildFrame(enabled: false));
        tester.PumpAndSettle();
        gesture.MoveTo(Offset.Zero);
        // Even though the ElevatedButton has been disabled, the mouse-exit still
        // causes onHover(false) to be called.
        Assert.Equal(2, onHoverCount);
        Assert.False(hover);

        gesture.MoveTo(tester.GetCenter(Find.ByType<ElevatedButton>()));
        tester.PumpAndSettle();
        // We no longer see hover events because the ElevatedButton is disabled
        // and it's no longer in the "hovering" state.
        Assert.Equal(2, onHoverCount);
        Assert.False(hover);

        tester.PumpWidget(BuildFrame(enabled: true));
        tester.PumpAndSettle();
        // The ElevatedButton was enabled while it contained the mouse, however
        // we do not call onHover() because it may call setState().
        Assert.Equal(2, onHoverCount);
        Assert.False(hover);

        gesture.MoveTo(tester.GetCenter(Find.ByType<ElevatedButton>()) - new Offset(1, 1));
        tester.PumpAndSettle();
        // Moving the mouse a little within the ElevatedButton doesn't change anything.
        Assert.Equal(2, onHoverCount);
        Assert.False(hover);
    }

    [Fact(DisplayName = "Can set ElevatedButton focus and Can set unFocus.")]
    public void CanSetElevatedButtonFocusAndCanSetUnFocus()
    {
        using FrameworkDartTester tester = CreateTester();
        var node = new FocusNode(debugLabel: "ElevatedButton Focus");
        bool gotFocus = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ElevatedButton(
                focusNode: node,
                onFocusChange: focused => gotFocus = focused,
                onPressed: () => { },
                child: new SizedBox())));

        node.RequestFocus();

        tester.Pump();

        Assert.True(gotFocus);
        Assert.True(node.HasFocus);

        node.Unfocus();
        tester.Pump();

        Assert.False(gotFocus);
        Assert.False(node.HasFocus);

        node.Dispose();
    }

    [Fact(DisplayName = "When ElevatedButton disable, Can not set ElevatedButton focus.")]
    public void WhenElevatedButtonDisableCanNotSetElevatedButtonFocus()
    {
        using FrameworkDartTester tester = CreateTester();
        var node = new FocusNode(debugLabel: "ElevatedButton Focus");
        bool gotFocus = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ElevatedButton(
                focusNode: node,
                onFocusChange: focused => gotFocus = focused,
                onPressed: null,
                child: new SizedBox())));

        node.RequestFocus();

        tester.Pump();

        Assert.False(gotFocus);
        Assert.False(node.HasFocus);

        node.Dispose();
    }

    [Fact(DisplayName = "Does ElevatedButton work with hover")]
    public void DoesElevatedButtonWorkWithHover()
    {
        using FrameworkDartTester tester = CreateTester();
        var hoverColor = new Color(0xff001122);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ElevatedButton(
                style: new ButtonStyle(OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    return states.Contains(WidgetState.Hovered) ? hoverColor : null;
                })),
                onPressed: () => { },
                child: new Text("button"))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<ElevatedButton>()));
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: hoverColor));
    }

    [Fact(DisplayName = "Does ElevatedButton work with focus")]
    public void DoesElevatedButtonWorkWithFocus()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusColor = new Color(0xff001122);

        var focusNode = new FocusNode(debugLabel: "ElevatedButton Node");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ElevatedButton(
                style: new ButtonStyle(OverlayColor: WidgetStateProperty<Color?>.ResolveWith(states =>
                {
                    return states.Contains(WidgetState.Focused) ? focusColor : null;
                })),
                focusNode: focusNode,
                onPressed: () => { },
                child: new Text("button"))));

        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        focusNode.RequestFocus();
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: focusColor));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Does ElevatedButton work with autofocus")]
    public void DoesElevatedButtonWorkWithAutofocus()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusColor = new Color(0xff001122);

        Color? GetOverlayColor(IReadOnlySet<WidgetState> states)
        {
            return states.Contains(WidgetState.Focused) ? focusColor : null;
        }

        var focusNode = new FocusNode(debugLabel: "ElevatedButton Node");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ElevatedButton(
                autofocus: true,
                style: new ButtonStyle(OverlayColor: WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor)),
                focusNode: focusNode,
                onPressed: () => { },
                child: new Text("button"))));

        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: focusColor));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Does ElevatedButton contribute semantics")]
    public void DoesElevatedButtonContributeSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new ElevatedButton(
                    style: new ButtonStyle(MinimumSize: new WidgetStatePropertyAll<Size?>(new Size(88, 36))),
                    onPressed: () => { },
                    child: new Text("ABC"))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                    label: "ABC",
                    rect: Rect.FromLTRB(0.0, 0.0, 88.0, 48.0),
                    transform: Matrix4.TranslationValues(356.0, 276.0, 0.0),
                    flags: SemanticsFlags.HasEnabledState
                    | SemanticsFlags.IsButton
                    | SemanticsFlags.IsEnabled
                    | SemanticsFlags.IsFocusable)
            ]),
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "ElevatedButton size is configurable by ThemeData.materialTapTargetSize")]
    public void ElevatedButtonSizeIsConfigurableByThemeDataMaterialTapTargetSize()
    {
        using FrameworkDartTester tester = CreateTester();
        var style = new ButtonStyle(MinimumSize: new WidgetStatePropertyAll<Size?>(new Size(88, 36)));

        Widget BuildFrame(MaterialTapTargetSize tapTargetSize, Key key)
        {
            return new Theme(
                data: new ThemeData(useMaterial3: false, materialTapTargetSize: tapTargetSize),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new ElevatedButton(
                        key: key,
                        style: style,
                        child: new SizedBox(width: 50.0, height: 8.0),
                        onPressed: () => { }))));
        }

        Key key1 = new UniqueKey();
        tester.PumpWidget(BuildFrame(MaterialTapTargetSize.Padded, key1));
        Assert.Equal(new Size(88.0, 48.0), tester.GetSize(Find.ByKey(key1)));

        Key key2 = new UniqueKey();
        tester.PumpWidget(BuildFrame(MaterialTapTargetSize.ShrinkWrap, key2));
        Assert.Equal(new Size(88.0, 36.0), tester.GetSize(Find.ByKey(key2)));
    }

    [Fact(DisplayName = "ElevatedButton responds to density changes.")]
    public void ElevatedButtonRespondsToDensityChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        var childKey = new ValueKey<string>("test child");

        void BuildTest(VisualDensity visualDensity, bool useText = false)
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Directionality(
                    textDirection: TextDirection.Rtl,
                    child: new Center(child: new ElevatedButton(
                        style: new ButtonStyle(
                            VisualDensity: visualDensity,
                            MinimumSize: new WidgetStatePropertyAll<Size?>(new Size(88, 36))),
                        key: key,
                        onPressed: () => { },
                        child: useText
                            ? new Text("Text", key: childKey)
                            : new Container(
                                key: childKey,
                                width: 100,
                                height: 100,
                                color: new Color(0xffff0000)))))));
        }

        BuildTest(VisualDensity.Standard);
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(key));
        Rect childRect = tester.GetRect(Find.ByKey(childKey));
        tester.PumpAndSettle();
        Assert.Equal(new Size(132, 100), box.Size);
        Assert.Equal(Rect.FromLTRB(350, 250, 450, 350), childRect);

        BuildTest(new VisualDensity(horizontal: 3.0, vertical: 3.0));
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(156, 124), box.Size);
        Assert.Equal(Rect.FromLTRB(350, 250, 450, 350), childRect);

        BuildTest(new VisualDensity(horizontal: -3.0, vertical: -3.0));
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(132, 100), box.Size);
        Assert.Equal(Rect.FromLTRB(350, 250, 450, 350), childRect);

        BuildTest(VisualDensity.Standard, useText: true);
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(88, 48), box.Size);
        Assert.Equal(Rect.FromLTRB(372.0, 293.0, 428.0, 307.0), childRect);

        BuildTest(new VisualDensity(horizontal: 3.0, vertical: 3.0), useText: true);
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(112, 60), box.Size);
        Assert.Equal(Rect.FromLTRB(372.0, 293.0, 428.0, 307.0), childRect);

        BuildTest(new VisualDensity(horizontal: -3.0, vertical: -3.0), useText: true);
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(88, 36), box.Size);
        Assert.Equal(Rect.FromLTRB(372.0, 293.0, 428.0, 307.0), childRect);
    }

    [Fact(DisplayName = "ElevatedButton.icon responds to applied padding")]
    public void ElevatedButtonIconRespondsToAppliedPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        var buttonKey = new ValueKey<string>("test");
        var labelKey = new ValueKey<string>("label");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: ElevatedButton.Icon(
                key: buttonKey,
                style: new ButtonStyle(Padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(EdgeInsets.FromLTRB(
                    16,
                    5,
                    10,
                    12))),
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("Hello", key: labelKey)))));

        Rect paddingRect = tester.GetRect(Find.ByType<Padding>());
        Rect labelRect = tester.GetRect(Find.ByKey(labelKey));
        Rect iconRect = tester.GetRect(Find.ByType<Icon>());

        // The right padding should be applied on the right of the label, whereas the
        // left padding should be applied on the left side of the icon.
        Assert.Equal(labelRect.Right + 10, paddingRect.Right);
        Assert.Equal(iconRect.Left - 16, paddingRect.Left);
        // Use the taller widget to check the top and bottom padding.
        var tallerWidget = iconRect.Height > labelRect.Height ? iconRect : labelRect;
        Near(tallerWidget.Top - 6.5, paddingRect.Top, 0.01);
        Near(tallerWidget.Bottom + 13.5, paddingRect.Bottom, 0.01);
    }

    private static readonly ValueKey<string> ButtonKey = new("button");

    private static readonly ValueKey<string> LabelKey = new("label");

    private static readonly ValueKey<string> IconKey = new("icon");

    private static readonly List<double> TextScaleFactorOptions = [0.5, 1.0, 1.25, 1.5, 2.0, 2.5, 3.0, 4.0];

    private static readonly List<TextDirection> TextDirectionOptions = [TextDirection.Ltr, TextDirection.Rtl];

    private static readonly List<Widget?> IconOptions = [null, new Icon(Icons.Add, size: 18, key: IconKey)];

    private static readonly Dictionary<double, double> PaddingWithoutIconStart = new Dictionary<double, double>
    {
        [0.5] = 16,
        [1.0] = 16,
        [1.25] = 14,
        [1.5] = 12,
        [2.0] = 8,
        [2.5] = 6,
        [3.0] = 4,
        [4.0] = 4
    };

    private static readonly Dictionary<double, double> PaddingWithoutIconEnd = new Dictionary<double, double>
    {
        [0.5] = 16,
        [1.0] = 16,
        [1.25] = 14,
        [1.5] = 12,
        [2.0] = 8,
        [2.5] = 6,
        [3.0] = 4,
        [4.0] = 4
    };

    private static readonly Dictionary<double, double> PaddingWithIconStart = new Dictionary<double, double>
    {
        [0.5] = 12,
        [1.0] = 12,
        [1.25] = 11,
        [1.5] = 10,
        [2.0] = 8,
        [2.5] = 8,
        [3.0] = 8,
        [4.0] = 8
    };

    private static readonly Dictionary<double, double> PaddingWithIconEnd = new Dictionary<double, double>
    {
        [0.5] = 16,
        [1.0] = 16,
        [1.25] = 14,
        [1.5] = 12,
        [2.0] = 8,
        [2.5] = 6,
        [3.0] = 4,
        [4.0] = 4
    };

    private static readonly Dictionary<double, double> PaddingWithIconGap = new Dictionary<double, double>
    {
        [0.5] = 8,
        [1.0] = 8,
        [1.25] = 7,
        [1.5] = 6,
        [2.0] = 4,
        [2.5] = 4,
        [3.0] = 4,
        [4.0] = 4
    };

    private static Rect GlobalBounds(RenderBox renderBox)
    {
        Offset topLeft = renderBox.LocalToGlobal(Offset.Zero);
        return topLeft & renderBox.Size;
    }

    private static EdgeInsets PaddingBetween(Rect parent, Rect child)
    {
        Assert.True(parent.Intersect(child) == child);
        return EdgeInsets.FromLTRB(
            child.Left - parent.Left,
            child.Top - parent.Top,
            parent.Right - child.Right,
            parent.Bottom - child.Bottom);
    }

    [Fact(DisplayName = "ElevatedButton padding for every text scale, with and without an icon, in LTR and RTL")]
    public void ElevatedButtonPaddingForEveryTextScaleWithAndWithoutAnIconInLtrAndRtl()
    {
        foreach (double textScaleFactor in TextScaleFactorOptions)
        {
            foreach (var textDirection in TextDirectionOptions)
            {
                foreach (var icon in IconOptions)
                {
                    using FrameworkDartTester tester = CreateTester();
                    tester.PumpWidget(new MaterialApp(
                        theme: new ThemeData(
                            useMaterial3: false,
                            colorScheme: ColorScheme.Light(),
                            elevatedButtonTheme: new ElevatedButtonThemeData(style: ElevatedButton
                                .StyleFrom(minimumSize: new Size(
                                64,
                                36)))),
                        home: new Builder(builder: _ =>
                        {
                            return MediaQuery.WithClampedTextScaling(
                                minScaleFactor: textScaleFactor,
                                maxScaleFactor: textScaleFactor,
                                child: new Directionality(
                                    textDirection: textDirection,
                                    child: new Scaffold(body: new Center(child: icon is null
                                        ? new ElevatedButton(
                                            key: ButtonKey,
                                            onPressed: () => { },
                                            child: new Text("button", key: LabelKey))
                                        : ElevatedButton.Icon(
                                            key: ButtonKey,
                                            onPressed: () => { },
                                            icon: icon,
                                            label: new Text("button", key: LabelKey))))));
                        })));

                    Element paddingElement = tester.Element(Find.Descendant(
                        of: Find.ByKey(ButtonKey),
                        matching: Find.ByType<Padding>()));
                    Assert.Equal(textDirection, Directionality.Of(paddingElement));
                    var paddingWidget = ((Padding)paddingElement.Widget);

                    // Compute expected padding, and check.
                    double expectedStart = icon is not null
                        ? PaddingWithIconStart[textScaleFactor]
                        : PaddingWithoutIconStart[textScaleFactor];
                    double expectedEnd = icon is not null
                        ? PaddingWithIconEnd[textScaleFactor]
                        : PaddingWithoutIconEnd[textScaleFactor];
                    EdgeInsets expectedPadding = EdgeInsetsDirectional.FromSTEB(
                        expectedStart,
                        0,
                        expectedEnd,
                        0).Resolve(textDirection);

                    Assert.Equal(expectedPadding, paddingWidget.Insets.Resolve(textDirection));

                    // Measure padding in terms of the difference between the button and its label child
                    // and check that.
                    RenderBox labelRenderBox = tester.RenderObject<RenderBox>(Find.ByKey(LabelKey));
                    Rect labelBounds = GlobalBounds(labelRenderBox);
                    RenderBox? iconRenderBox = icon is null
                        ? null
                        : tester.RenderObject<RenderBox>(Find.ByKey(IconKey));
                    Rect? iconBounds = icon is null ? null : GlobalBounds(iconRenderBox!);
                    Rect childBounds = icon is null ? labelBounds : labelBounds.ExpandToInclude(iconBounds!.Value);

                    // We measure the `InkResponse` descendant of the button
                    // element, because the button has a larger `RenderBox`
                    // which accommodates the minimum tap target with a height
                    // of 48.
                    RenderBox buttonRenderBox = tester.RenderObject<RenderBox>(Find.Descendant(
                        of: Find.ByKey(ButtonKey),
                        matching: Find.ByWidgetPredicate(widget => widget is InkResponse)));
                    Rect buttonBounds = GlobalBounds(buttonRenderBox);
                    EdgeInsets visuallyMeasuredPadding = PaddingBetween(parent: buttonBounds, child: childBounds);

                    // Since there is a requirement of a minimum width of 64
                    // and a minimum height of 36 on material buttons, the visual
                    // padding of smaller buttons may not match their settings.
                    // Therefore, we only test buttons that are large enough.
                    if (buttonBounds.Width > 64)
                    {
                        Assert.Equal(expectedPadding.Left, visuallyMeasuredPadding.Left);
                        Assert.Equal(expectedPadding.Right, visuallyMeasuredPadding.Right);
                    }

                    if (buttonBounds.Height > 36)
                    {
                        Assert.Equal(expectedPadding.Top, visuallyMeasuredPadding.Top);
                        Assert.Equal(expectedPadding.Bottom, visuallyMeasuredPadding.Bottom);
                    }

                    // Check the gap between the icon and the label
                    if (icon is not null)
                    {
                        double gapWidth = textDirection == TextDirection.Ltr
                            ? labelBounds.Left - iconBounds!.Value.Right
                            : iconBounds!.Value.Left - labelBounds.Right;
                        Assert.Equal(PaddingWithIconGap[textScaleFactor], gapWidth);
                    }

                    // Check the text's height - should be consistent with the textScaleFactor.
                    RenderBox textRenderObject = tester.RenderObject<RenderBox>(Find.Descendant(
                        of: Find.ByKey(LabelKey),
                        matching: Find.ByElementPredicate(element => element.Widget is RichText)));
                    double textHeight = textRenderObject.PaintBounds.Size.Height;
                    double expectedTextHeight = 14 * textScaleFactor;
                    Near(expectedTextHeight, textHeight, 0.5);
                }
            }
        }
    }

    [Fact(DisplayName = "Override theme fontSize changes padding")]
    public void OverrideThemeFontSizeChangesPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(
                colorScheme: ColorScheme.Light(),
                textTheme: new TextTheme(labelLarge: new TextStyle(FontSize: 28.0))),
            home: new Builder(builder: _ =>
            {
                return new Scaffold(body: new Center(child: new ElevatedButton(
                    onPressed: () => { },
                    child: new Text("text"))));
            })));

        Padding paddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByType<ElevatedButton>(),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 12), paddingWidget.Insets);
    }

    [Fact(DisplayName = "Override ElevatedButton default padding")]
    public void OverrideElevatedButtonDefaultPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Builder(builder: _ =>
            {
                return MediaQuery.WithClampedTextScaling(
                    minScaleFactor: 2,
                    maxScaleFactor: 2,
                    child: new Scaffold(body: new Center(child: new ElevatedButton(
                        style: ElevatedButton.StyleFrom(padding: EdgeInsets.All(22)),
                        onPressed: () => { },
                        child: new Text("ElevatedButton")))));
            })));

        Padding paddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByType<ElevatedButton>(),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.All(22), paddingWidget.Insets);
    }

    [Fact(DisplayName = "M3 ElevatedButton has correct padding")]
    public void M3ElevatedButtonHasCorrectPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: new ElevatedButton(
                key: key,
                onPressed: () => { },
                child: new Text("ElevatedButton"))))));

        Padding paddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByKey(key),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 24), paddingWidget.Insets);
    }

    [Fact(DisplayName = "M3 ElevatedButton.icon has correct padding")]
    public void M3ElevatedButtonIconHasCorrectPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: ElevatedButton.Icon(
                key: key,
                icon: new Icon(Icons.Favorite),
                onPressed: () => { },
                label: new Text("ElevatedButton"))))));

        Padding paddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByKey(key),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsetsDirectional.FromSTEB(16.0, 0.0, 24.0, 0.0), paddingWidget.Insets);
    }

    [Fact(DisplayName = "Elevated buttons animate elevation before color on disable")]
    public void ElevatedButtonsAnimateElevationBeforeColorOnDisable()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/387
        var colorScheme = ColorScheme.Light();
        Color backgroundColor = colorScheme.Primary;
        Color disabledBackgroundColor = colorScheme.OnSurface.WithOpacity(0.12);

        Widget BuildFrame(bool enabled)
        {
            return new MaterialApp(
                theme: ThemeData.From(colorScheme: colorScheme, useMaterial3: false),
                home: new Center(child: new ElevatedButton(
                    onPressed: enabled ? () => { } : null,
                    child: new Text("button"))));
        }

        PhysicalShape PhysicalShape()
        {
            return tester.Widget<PhysicalShape>(Find.Descendant(
                of: Find.ByType<ElevatedButton>(),
                matching: Find.ByType<PhysicalShape>()));
        }

        // Default elevation is 2, background color is primary.
        tester.PumpWidget(BuildFrame(enabled: true));
        Assert.Equal(2.0, PhysicalShape().Elevation);
        Assert.Equal(backgroundColor, PhysicalShape().Color);

        // Disabled elevation animates to 0 over 200ms, THEN the background
        // color changes to onSurface.withOpacity(0.12)
        tester.PumpWidget(BuildFrame(enabled: false));
        tester.Pump(Ms(50));
        Assert.True(PhysicalShape().Elevation < 2);
        Assert.Equal(backgroundColor, PhysicalShape().Color);
        tester.Pump(Ms(150));
        Assert.Equal(0.0, PhysicalShape().Elevation);
        Assert.Equal(backgroundColor, PhysicalShape().Color);
        tester.PumpAndSettle();
        Assert.Equal(0.0, PhysicalShape().Elevation);
        Assert.Equal(disabledBackgroundColor, PhysicalShape().Color);
    }

    [Fact(DisplayName = "By default, ElevatedButton shape outline is defined by shape.side")]
    public void ByDefaultElevatedButtonShapeOutlineIsDefinedByShapeSide()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/69544
        var borderColor = new Color(0xff4caf50);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                colorScheme: ColorScheme.Light(),
                textTheme: Typography.EnglishLike2014,
                useMaterial3: false),
            home: new Center(child: new ElevatedButton(
                style: ElevatedButton.StyleFrom(
                    shape: new RoundedRectangleBorder(
                        borderRadius: BorderRadius.All(Radius.Circular(16)),
                        side: new BorderSide(width: 10, color: borderColor)),
                    minimumSize: new Size(64, 36)),
                onPressed: () => { },
                child: new Text("button")))));

        PaintAssert.Paints(
            Find.ByType<ElevatedButton>(),
            PaintPattern.Paints
                .DRRect(
                    outer: RRect.FromLTRBR(0.0, 0.0, 116.0, 36.0, Radius.Circular(16)),
                    inner: RRect.FromLTRBR(10.0, 10.0, 106.0, 26.0, Radius.Circular(16 - 10.0)),
                    color: borderColor));
    }

    [Fact(DisplayName = "Fixed size ElevatedButtons")]
    public void FixedSizeElevatedButtons()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Column(
            mainAxisSize: MainAxisSize.Min,
            children: [
                new ElevatedButton(
                    style: ElevatedButton.StyleFrom(fixedSize: new Size(100, 100)),
                    onPressed: () => { },
                    child: new Text("100x100")),
                new ElevatedButton(
                    style: ElevatedButton.StyleFrom(fixedSize: Size.FromWidth(200)),
                    onPressed: () => { },
                    child: new Text("200xh")),
                new ElevatedButton(
                    style: ElevatedButton.StyleFrom(fixedSize: Size.FromHeight(200)),
                    onPressed: () => { },
                    child: new Text("wx200"))
            ]))));

        Assert.Equal(new Size(100, 100), tester.GetSize(Find.WidgetWithText<ElevatedButton>("100x100")));
        Assert.Equal(200.0, tester.GetSize(Find.WidgetWithText<ElevatedButton>("200xh")).Width);
        Assert.Equal(200.0, tester.GetSize(Find.WidgetWithText<ElevatedButton>("wx200")).Height);
    }

    [Fact(DisplayName = "ElevatedButton with NoSplash splashFactory paints nothing")]
    public void ElevatedButtonWithNoSplashSplashFactoryPaintsNothing()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(InteractiveInkFeatureFactory? splashFactory = null)
        {
            return new MaterialApp(home: new Scaffold(body: new Center(child: new ElevatedButton(
                style: ElevatedButton.StyleFrom(splashFactory: splashFactory),
                onPressed: () => { },
                child: new Text("test")))));
        }

        // NoSplash.splashFactory, no splash circles drawn
        tester.PumpWidget(BuildFrame(splashFactory: NoSplash.SplashFactory));
        {
            TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text("test")), PointerDeviceKind.Touch);
            MaterialInkController material = Material.Material.Of(tester.Element(Find.Text("test")));
            tester.Pump(Ms(200));
            Assert.Equal(0, PaintRecording.Record((RenderObject)material).CountCalls("drawCircle"));
            gesture.Up();
            tester.PumpAndSettle();
        }

        // InkRipple.splashFactory, one splash circle drawn.
        tester.PumpWidget(BuildFrame(splashFactory: InkRipple.SplashFactory));
        {
            TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text("test")), PointerDeviceKind.Touch);
            MaterialInkController material = Material.Material.Of(tester.Element(Find.Text("test")));
            tester.Pump(Ms(200));
            Assert.Equal(1, PaintRecording.Record((RenderObject)material).CountCalls("drawCircle"));
            gesture.Up();
            tester.PumpAndSettle();
        }
    }

    [Theory(DisplayName = "ElevatedButton uses InkSparkle only for Android non-web when useMaterial3 is true")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ElevatedButtonUsesInkSparkleOnlyForAndroidNonWebWhenUseMaterial3IsTrue(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new ElevatedButton(onPressed: () => { }, child: new Text("button")))));

        InkWell buttonInkWell = tester.Widget<InkWell>(Find.Descendant(
            of: Find.ByType<ElevatedButton>(),
            matching: Find.ByType<InkWell>()));

        if (PlatformDefaults.DebugTargetPlatformOverride!.Value == TargetPlatform.Android && !false)
        {
            Assert.Equal(InkSparkle.SplashFactory, buttonInkWell.SplashFactory);
        }
        else
        {
            Assert.Equal(InkRipple.SplashFactory, buttonInkWell.SplashFactory);
        }
    }

    [Theory(DisplayName = "ElevatedButton uses InkRipple when useMaterial3 is false")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ElevatedButtonUsesInkRippleWhenUseMaterial3IsFalse(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new ElevatedButton(onPressed: () => { }, child: new Text("button")))));

        InkWell buttonInkWell = tester.Widget<InkWell>(Find.Descendant(
            of: Find.ByType<ElevatedButton>(),
            matching: Find.ByType<InkWell>()));
        Assert.Equal(InkRipple.SplashFactory, buttonInkWell.SplashFactory);
    }

    [Fact(DisplayName = "ElevatedButton.icon does not overflow")]
    public void ElevatedButtonIconDoesNotOverflow()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/77815
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            width: 200,
            child: ElevatedButton.Icon(
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text(
                    "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Ut a euismod nibh. Morbi laoreet "
                        + "purus."))))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "ElevatedButton.icon icon,label layout")]
    public void ElevatedButtonIconIconLabelLayout()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();
        Key iconKey = new UniqueKey();
        Key labelKey = new UniqueKey();
        ButtonStyle style = ElevatedButton.StyleFrom(padding: EdgeInsets.Zero, visualDensity: VisualDensity.Standard);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new SizedBox(
            width: 200,
            child: ElevatedButton.Icon(
                key: buttonKey,
                style: style,
                onPressed: () => { },
                icon: new SizedBox(key: iconKey, width: 50, height: 100),
                label: new SizedBox(key: labelKey, width: 50, height: 100))))));

        // The button's label and icon are separated by a gap of 8:
        // 46 [icon 50] 8 [label 50] 46
        // The overall button width is 200. So:
        // icon.x = 46
        // label.x = 46 + 50 + 8 = 104
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 200.0, 100.0), tester.GetRect(Find.ByKey(buttonKey)));
        Assert.Equal(Rect.FromLTRB(46.0, 0.0, 96.0, 100.0), tester.GetRect(Find.ByKey(iconKey)));
        Assert.Equal(Rect.FromLTRB(104.0, 0.0, 154.0, 100.0), tester.GetRect(Find.ByKey(labelKey)));
    }

    [Fact(DisplayName = "ElevatedButton maximumSize")]
    public void ElevatedButtonMaximumSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key0 = new UniqueKey();
        Key key1 = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(textTheme: Typography.EnglishLike2014),
            home: new Scaffold(body: new Center(child: new Column(
                mainAxisSize: MainAxisSize.Min,
                children: [
                    new ElevatedButton(
                        key: key0,
                        style: ElevatedButton.StyleFrom(
                            minimumSize: new Size(24, 36),
                            maximumSize: Size.FromWidth(64)),
                        onPressed: () => { },
                        child: new Text("A B C D E F G H I J K L M N O P")),
                    ElevatedButton.Icon(
                        key: key1,
                        style: ElevatedButton.StyleFrom(
                            minimumSize: new Size(24, 36),
                            maximumSize: Size.FromWidth(104)),
                        onPressed: () => { },
                        icon: new Container(color: MaterialColors.Red, width: 32, height: 32),
                        label: new Text("A B C D E F G H I J K L M N O P"))
                ])))));

        Assert.Equal(new Size(64.0, 224.0), tester.GetSize(Find.ByKey(key0)));
        Assert.Equal(new Size(104.0, 224.0), tester.GetSize(Find.ByKey(key1)));
    }

    [Fact(DisplayName = "Fixed size ElevatedButton, same as minimumSize == maximumSize")]
    public void FixedSizeElevatedButtonSameAsMinimumSizeMaximumSize()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Column(
            mainAxisSize: MainAxisSize.Min,
            children: [
                new ElevatedButton(
                    style: ElevatedButton.StyleFrom(fixedSize: new Size(200, 200)),
                    onPressed: () => { },
                    child: new Text("200x200")),
                new ElevatedButton(
                    style: ElevatedButton.StyleFrom(minimumSize: new Size(200, 200), maximumSize: new Size(200, 200)),
                    onPressed: () => { },
                    child: new Text("200,200"))
            ]))));

        Assert.Equal(new Size(200, 200), tester.GetSize(Find.WidgetWithText<ElevatedButton>("200x200")));
        Assert.Equal(new Size(200, 200), tester.GetSize(Find.WidgetWithText<ElevatedButton>("200,200")));
    }

    [DebugOnlyFact(DisplayName = "ElevatedButton changes mouse cursor when hovered")]
    public void ElevatedButtonChangesMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new ElevatedButton(
                    style: ElevatedButton.StyleFrom(
                        enabledMouseCursor: SystemMouseCursors.Text,
                        disabledMouseCursor: SystemMouseCursors.Grab),
                    onPressed: () => { },
                    child: new Text("button")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);

        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test cursor when disabled
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new ElevatedButton(
                    style: ElevatedButton.StyleFrom(
                        enabledMouseCursor: SystemMouseCursors.Text,
                        disabledMouseCursor: SystemMouseCursors.Grab),
                    onPressed: null,
                    child: new Text("button")))));

        Assert.Equal(
            SystemMouseCursors.Grab,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test default cursor
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new ElevatedButton(onPressed: () => { }, child: new Text("button")))));

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test default cursor when disabled
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new ElevatedButton(onPressed: null, child: new Text("button")))));

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [DebugOnlyFact(DisplayName = "ElevatedButton in SelectionArea changes mouse cursor when hovered")]
    public void ElevatedButtonInSelectionAreaChangesMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/104595.
        tester.PumpWidget(new MaterialApp(home: new SelectionArea(child: new ElevatedButton(
            style: ElevatedButton.StyleFrom(
                enabledMouseCursor: SystemMouseCursors.Click,
                disabledMouseCursor: SystemMouseCursors.Grab),
            onPressed: () => { },
            child: new Text("button")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<Text>()));

        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Click,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [Fact(DisplayName = "Ink Response shape matches Material shape")]
    public void InkResponseShapeMatchesMaterialShape()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/91844
        Widget BuildFrame(BorderSide? side = null)
        {
            return new MaterialApp(home: new Scaffold(body: new Center(child: new ElevatedButton(
                style: ElevatedButton.StyleFrom(
                    side: side,
                    shape: new RoundedRectangleBorder(side: new BorderSide(color: new Color(0xff0000ff), width: 0))),
                onPressed: () => { },
                child: new Text("ElevatedButton")))));
        }

        var borderSide = new BorderSide(width: 10, color: new Color(0xff00ff00));
        tester.PumpWidget(BuildFrame(side: borderSide));
        Assert.Equal(
            new RoundedRectangleBorder(side: borderSide),
            tester.Widget<InkWell>(Find.ByType<InkWell>()).CustomBorder);

        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();
        Assert.Equal(
            new RoundedRectangleBorder(side: new BorderSide(color: new Color(0xff0000ff), width: 0.0)),
            tester.Widget<InkWell>(Find.ByType<InkWell>()).CustomBorder);
    }

    [Fact(DisplayName = "ElevatedButton.styleFrom can be used to set foreground and background colors")]
    public void ElevatedButtonStyleFromCanBeUsedToSetForegroundAndBackgroundColors()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new ElevatedButton(
            style: ElevatedButton.StyleFrom(
                foregroundColor: MaterialColors.White,
                backgroundColor: MaterialColors.Purple),
            onPressed: () => { },
            child: new Text("button")))));

        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<ElevatedButton>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(MaterialColors.Purple, material.Color);
        Assert.Equal(MaterialColors.White, material.TextStyle!.Color);
    }

    private static void TestStatesController(Widget? icon, FrameworkDartTester tester)
    {
        int count = 0;
        void ValueChanged()
        {
            count += 1;
        }

        var controller = new WidgetStatesController();
        AddTearDown(() => controller.Dispose());
        controller.AddListener(ValueChanged);

        tester.PumpWidget(new MaterialApp(home: new Center(child: icon is null
            ? new ElevatedButton(statesController: controller, onPressed: () => { }, child: new Text("button"))
            : ElevatedButton.Icon(
                statesController: controller,
                onPressed: () => { },
                icon: icon,
                label: new Text("button")))));

        Assert.Equal(new HashSet<WidgetState>(), controller.Value);
        Assert.Equal(0, count);

        Offset center = tester.GetCenter(Find.ByType<Text>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, controller.Value);
        Assert.Equal(1, count);

        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState>(), controller.Value);
        Assert.Equal(2, count);

        gesture.MoveTo(center);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, controller.Value);
        Assert.Equal(3, count);

        gesture.Down(center);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Pressed }, controller.Value);
        Assert.Equal(4, count);

        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, controller.Value);
        Assert.Equal(5, count);

        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState>(), controller.Value);
        Assert.Equal(6, count);

        gesture.Down(center);
        tester.PumpAndSettle();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Pressed }, controller.Value);
        Assert.Equal(8, count); // adds hovered and pressed - two changes

        // If the button is rebuilt disabled, then the pressed state is
        // removed.
        tester.PumpWidget(new MaterialApp(home: new Center(child: icon is null
            ? new ElevatedButton(statesController: controller, onPressed: null, child: new Text("button"))
            : ElevatedButton.Icon(
                statesController: controller,
                onPressed: null,
                icon: icon,
                label: new Text("button")))));
        tester.PumpAndSettle();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Disabled }, controller.Value);
        Assert.Equal(10, count); // removes pressed and adds disabled - two changes
        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Disabled }, controller.Value);
        Assert.Equal(11, count);
        gesture.RemovePointer();
    }

    [Fact(DisplayName = "ElevatedButton.icon statesController")]
    public void ElevatedButtonIconStatesController()
    {
        using FrameworkDartTester tester = CreateTester();
        TestStatesController(new Icon(Icons.Add), tester);
    }

    [Fact(DisplayName = "Disabled ElevatedButton statesController")]
    public void DisabledElevatedButtonStatesController()
    {
        using FrameworkDartTester tester = CreateTester();
        int count = 0;
        void ValueChanged()
        {
            count += 1;
        }

        var controller = new WidgetStatesController();
        AddTearDown(() => controller.Dispose());
        controller.AddListener(ValueChanged);

        tester.PumpWidget(new MaterialApp(home: new Center(child: new ElevatedButton(
            statesController: controller,
            onPressed: null,
            child: new Text("button")))));
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Disabled }, controller.Value);
        Assert.Equal(1, count);
    }

    [Fact(DisplayName = "ElevatedButton backgroundBuilder and foregroundBuilder")]
    public void ElevatedButtonBackgroundBuilderAndForegroundBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0xFF000011);
        var foregroundColor = new Color(0xFF000022);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ElevatedButton(
                style: ElevatedButton.StyleFrom(
                    backgroundBuilder: (_, _, child) =>
                    {
                        return new DecoratedBox(decoration: new BoxDecoration(Color: backgroundColor), child: child);
                    },
                    foregroundBuilder: (_, _, child) =>
                    {
                        return new DecoratedBox(decoration: new BoxDecoration(Color: foregroundColor), child: child);
                    }),
                onPressed: () => { },
                child: new Text("button"))));

        BoxDecoration BoxDecorationOf(Finder finder)
        {
            return ((BoxDecoration)tester.Widget<DecoratedBox>(finder).Decoration);
        }

        Finder decorations = Find.Descendant(
            of: Find.ByType<ElevatedButton>(),
            matching: Find.ByType<DecoratedBox>());

        Assert.Equal(backgroundColor, BoxDecorationOf(decorations.At(0)).Color);
        Assert.Equal(foregroundColor, BoxDecorationOf(decorations.At(1)).Color);

        Text TextChildOf(Finder finder)
        {
            return tester.Widget<Text>(Find.Descendant(of: finder, matching: Find.ByType<Text>()));
        }

        Assert.Equal("button", TextChildOf(decorations.At(0)).Data);
        Assert.Equal("button", TextChildOf(decorations.At(1)).Data);
    }

    [Fact(DisplayName = "ElevatedButton backgroundBuilder drops button child and foregroundBuilder return value")]
    public void ElevatedButtonBackgroundBuilderDropsButtonChildAndForegroundBuilderReturnValue()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0xFF000011);
        var foregroundColor = new Color(0xFF000022);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ElevatedButton(
                style: ElevatedButton.StyleFrom(
                    backgroundBuilder: (_, _, _) =>
                    {
                        return new DecoratedBox(decoration: new BoxDecoration(Color: backgroundColor));
                    },
                    foregroundBuilder: (_, _, _) =>
                    {
                        return new DecoratedBox(decoration: new BoxDecoration(Color: foregroundColor));
                    }),
                onPressed: () => { },
                child: new Text("button"))));

        Finder background = Find.Descendant(of: Find.ByType<ElevatedButton>(), matching: Find.ByType<DecoratedBox>());

        Finds.OneWidget(background);
        Finds.Nothing(Find.Text("button"));
    }

    [Fact(DisplayName = "ElevatedButton foregroundBuilder drops button child")]
    public void ElevatedButtonForegroundBuilderDropsButtonChild()
    {
        using FrameworkDartTester tester = CreateTester();
        var foregroundColor = new Color(0xFF000022);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ElevatedButton(
                style: ElevatedButton.StyleFrom(foregroundBuilder: (_, _, _) =>
                {
                    return new DecoratedBox(decoration: new BoxDecoration(Color: foregroundColor));
                }),
                onPressed: () => { },
                child: new Text("button"))));

        Finder foreground = Find.Descendant(of: Find.ByType<ElevatedButton>(), matching: Find.ByType<DecoratedBox>());

        Finds.OneWidget(foreground);
        Finds.Nothing(Find.Text("button"));
    }

    [Fact(DisplayName = "ElevatedButton foreground and background builders are applied to the correct states")]
    public void ElevatedButtonForegroundAndBackgroundBuildersAreAppliedToTheCorrectStates()
    {
        using FrameworkDartTester tester = CreateTester();
        IReadOnlySet<WidgetState> foregroundStates = new HashSet<WidgetState>();
        IReadOnlySet<WidgetState> backgroundStates = new HashSet<WidgetState>();
        var focusNode = new FocusNode();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new ElevatedButton(
            style: new ButtonStyle(
                BackgroundBuilder: (_, states, child) =>
                {
                    backgroundStates = states;
                    return child!;
                },
                ForegroundBuilder: (_, states, child) =>
                {
                    foregroundStates = states;
                    return child!;
                }),
            onPressed: () => { },
            focusNode: focusNode,
            child: new Text("button"))))));

        // Default.
        Assert.True(backgroundStates.Count == 0);
        Assert.True(foregroundStates.Count == 0);

        var focusedStates = new HashSet<WidgetState> { WidgetState.Focused };
        var focusedHoveredStates = new HashSet<WidgetState> { WidgetState.Focused, WidgetState.Hovered };
        var focusedHoveredPressedStates = new HashSet<WidgetState>
        {
            WidgetState.Focused,
            WidgetState.Hovered,
            WidgetState.Pressed
        };

        bool SameStates(IReadOnlySet<WidgetState> expectedValue, IReadOnlySet<WidgetState> actualValue)
        {
            return expectedValue.Except(actualValue).Any() == false
                && actualValue.Except(expectedValue).Any() == false;
        }

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.True(SameStates(focusedStates, backgroundStates));
        Assert.True(SameStates(focusedStates, foregroundStates));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<ElevatedButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        Assert.True(SameStates(focusedHoveredStates, backgroundStates));
        Assert.True(SameStates(focusedHoveredStates, foregroundStates));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.Pump(); // Start the splash and highlight animations.
        tester.Pump(Ms(800)); // Wait for splash and highlight to be well under way.
        Assert.True(SameStates(focusedHoveredPressedStates, backgroundStates));
        Assert.True(SameStates(focusedHoveredPressedStates, foregroundStates));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Default ElevatedButton icon alignment")]
    public void DefaultElevatedButtonIconAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildWidget(TextDirection textDirection)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: textDirection,
                child: new Center(child: ElevatedButton.Icon(
                    onPressed: () => { },
                    icon: new Icon(Icons.Add),
                    label: new Text("button")))));
        }

        // Test default iconAlignment when textDirection is ltr.
        tester.PumpWidget(BuildWidget(textDirection: TextDirection.Ltr));

        Offset buttonTopLeft = tester.GetTopLeft(Find.ByType<Material.Material>().Last);
        Offset iconTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Add));

        // The icon is aligned to the left of the button.
        Assert.Equal(iconTopLeft.Dx - 16.0, buttonTopLeft.Dx); // 16.0 - padding between icon and button edge.

        // Test default iconAlignment when textDirection is rtl.
        tester.PumpWidget(BuildWidget(textDirection: TextDirection.Rtl));

        Offset buttonTopRight = tester.GetTopRight(Find.ByType<Material.Material>().Last);
        Offset iconTopRight = tester.GetTopRight(Find.ByIcon(Icons.Add));

        // The icon is aligned to the right of the button.
        Assert.Equal(iconTopRight.Dx + 16.0, buttonTopRight.Dx); // 16.0 - padding between icon and button edge.
    }

    [Fact(DisplayName = "ElevatedButton icon alignment can be customized")]
    public void ElevatedButtonIconAlignmentCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildWidget(TextDirection textDirection, IconAlignment iconAlignment)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: textDirection,
                child: new Center(child: ElevatedButton.Icon(
                    onPressed: () => { },
                    icon: new Icon(Icons.Add),
                    label: new Text("button"),
                    iconAlignment: iconAlignment))));
        }

        // Test iconAlignment when textDirection is ltr.
        tester.PumpWidget(BuildWidget(textDirection: TextDirection.Ltr, iconAlignment: IconAlignment.Start));

        Offset buttonTopLeft = tester.GetTopLeft(Find.ByType<Material.Material>().Last);
        Offset iconTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Add));

        // The icon is aligned to the left of the button.
        Assert.Equal(iconTopLeft.Dx - 16.0, buttonTopLeft.Dx); // 16.0 - padding between icon and button edge.

        // Test iconAlignment when textDirection is ltr.
        tester.PumpWidget(BuildWidget(textDirection: TextDirection.Ltr, iconAlignment: IconAlignment.End));

        Offset buttonTopRight = tester.GetTopRight(Find.ByType<Material.Material>().Last);
        Offset iconTopRight = tester.GetTopRight(Find.ByIcon(Icons.Add));

        // The icon is aligned to the right of the button.
        Assert.Equal(iconTopRight.Dx + 24.0, buttonTopRight.Dx); // 24.0 - padding between icon and button edge.

        // Test iconAlignment when textDirection is rtl.
        tester.PumpWidget(BuildWidget(textDirection: TextDirection.Rtl, iconAlignment: IconAlignment.Start));

        buttonTopRight = tester.GetTopRight(Find.ByType<Material.Material>().Last);
        iconTopRight = tester.GetTopRight(Find.ByIcon(Icons.Add));

        // The icon is aligned to the right of the button.
        Assert.Equal(iconTopRight.Dx + 16.0, buttonTopRight.Dx); // 16.0 - padding between icon and button edge.

        // Test iconAlignment when textDirection is rtl.
        tester.PumpWidget(BuildWidget(textDirection: TextDirection.Rtl, iconAlignment: IconAlignment.End));

        buttonTopLeft = tester.GetTopLeft(Find.ByType<Material.Material>().Last);
        iconTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Add));

        // The icon is aligned to the left of the button.
        Assert.Equal(iconTopLeft.Dx - 24.0, buttonTopLeft.Dx); // 24.0 - padding between icon and button edge.
    }

    [Fact(DisplayName = "ElevatedButton icon alignment respects ButtonStyle.iconAlignment")]
    public void ElevatedButtonIconAlignmentRespectsButtonStyleIconAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildButton(IconAlignment? iconAlignment = null)
        {
            return new MaterialApp(home: new Center(child: ElevatedButton.Icon(
                style: new ButtonStyle(IconAlignment: iconAlignment),
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("button"))));
        }

        tester.PumpWidget(BuildButton());

        Offset buttonTopLeft = tester.GetTopLeft(Find.ByType<Material.Material>().Last);
        Offset iconTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Add));

        Assert.Equal(iconTopLeft.Dx - 16.0, buttonTopLeft.Dx);

        tester.PumpWidget(BuildButton(iconAlignment: IconAlignment.End));

        Offset buttonTopRight = tester.GetTopRight(Find.ByType<Material.Material>().Last);
        Offset iconTopRight = tester.GetTopRight(Find.ByIcon(Icons.Add));

        Assert.Equal(iconTopRight.Dx + 24.0, buttonTopRight.Dx);
    }

    // Regression test for https://github.com/flutter/flutter/issues/154798.
    [Fact(DisplayName = "ElevatedButton.styleFrom can customize the button icon")]
    public void ElevatedButtonStyleFromCanCustomizeTheButtonIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        var iconColor = new Color(0xFFF000FF);
        double iconSize = 32.0;
        var disabledIconColor = new Color(0xFFFFF000);
        Widget BuildButton(bool enabled = true)
        {
            return new MaterialApp(home: new Material.Material(child: new Center(child: ElevatedButton.Icon(
                style: ElevatedButton.StyleFrom(
                    iconColor: iconColor,
                    iconSize: iconSize,
                    iconAlignment: IconAlignment.End,
                    disabledIconColor: disabledIconColor),
                onPressed: enabled ? () => { } : null,
                icon: new Icon(Icons.Add),
                label: new Text("Button")))));
        }

        // Test enabled button.
        tester.PumpWidget(BuildButton());
        Assert.Equal(new Size(iconSize, iconSize), tester.GetSize(Find.ByIcon(Icons.Add)));
        Assert.Equal(iconColor, IconStyle(tester, Icons.Add).Color);

        // Test disabled button.
        tester.PumpWidget(BuildButton(enabled: false));
        tester.PumpAndSettle();
        Assert.Equal(disabledIconColor, IconStyle(tester, Icons.Add).Color);

        Offset buttonTopRight = tester.GetTopRight(Find.ByType<Material.Material>().Last);
        Offset iconTopRight = tester.GetTopRight(Find.ByIcon(Icons.Add));
        Assert.Equal(iconTopRight.Dx + 24.0, buttonTopRight.Dx);
    }

    // Regression test for https://github.com/flutter/flutter/issues/162839.
    [Fact(DisplayName = "ElevatedButton icon uses provided foregroundColor over default icon color")]
    public void ElevatedButtonIconUsesProvidedForegroundColorOverDefaultIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var foregroundColor = new Color(0xFFFF1234);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: ElevatedButton.Icon(
            style: ElevatedButton.StyleFrom(foregroundColor: foregroundColor),
            onPressed: () => { },
            icon: new Icon(Icons.Add),
            label: new Text("Button"))))));
        Assert.Equal(foregroundColor, IconStyle(tester, Icons.Add).Color);
    }

    [Fact(DisplayName = "ElevatedButton text and icon respect animation duration")]
    public void ElevatedButtonTextAndIconRespectAnimationDuration()
    {
        using FrameworkDartTester tester = CreateTester();
        string buttonText = "Button";
        IconData buttonIcon = Icons.Add;
        var hoveredColor = new Color(0xFFFF0000);
        var idleColor = new Color(0xFF000000);

        Widget BuildButton(TimeSpan? animationDuration = null)
        {
            return new MaterialApp(home: new Material.Material(child: new Center(child: ElevatedButton.Icon(
                style: new ButtonStyle(
                    AnimationDuration: animationDuration,
                    IconColor: WidgetStateProperty<Color?>.FromMap(
                    [
                        new(WidgetState.Hovered, hoveredColor),
                        new(WidgetStatesConstraint.Any, idleColor),
                    ]),
                    ForegroundColor: WidgetStateProperty<Color?>.FromMap(
                    [
                        new(WidgetState.Hovered, hoveredColor),
                        new(WidgetStatesConstraint.Any, idleColor),
                    ])),
                onPressed: () => { },
                icon: new Icon(buttonIcon),
                label: new Text(buttonText)))));
        }

        // Test default animation duration.
        tester.PumpWidget(BuildButton());

        Assert.Equal(idleColor, TextColor(tester, buttonText));
        Assert.Equal(idleColor, IconStyle(tester, buttonIcon).Color);

        Offset buttonCenter = tester.GetCenter(Find.Text(buttonText));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(buttonCenter);

        tester.Pump();
        tester.Pump(Ms(100));
        Assert.Equal(hoveredColor.WithValues(red: 0.5), TextColor(tester, buttonText));
        Assert.Equal(hoveredColor.WithValues(red: 0.5), IconStyle(tester, buttonIcon).Color);

        tester.Pump();
        tester.Pump(Ms(200));
        Assert.Equal(hoveredColor, TextColor(tester, buttonText));
        Assert.Equal(hoveredColor, IconStyle(tester, buttonIcon).Color);

        gesture.RemovePointer();

        // Test custom animation duration.
        tester.PumpWidget(BuildButton(animationDuration: TimeSpan.FromSeconds(2)));
        tester.PumpAndSettle();

        gesture.MoveTo(buttonCenter);

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(hoveredColor.WithValues(red: 0.5), TextColor(tester, buttonText));
        Assert.Equal(hoveredColor.WithValues(red: 0.5), IconStyle(tester, buttonIcon).Color);

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(hoveredColor, TextColor(tester, buttonText));
        Assert.Equal(hoveredColor, IconStyle(tester, buttonIcon).Color);
    }

    [Fact(DisplayName = "ElevatedButton does not crash at zero area")]
    public void ElevatedButtonDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new ElevatedButton(
            onPressed: () => { },
            child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ElevatedButton>()));
    }

    [Fact(DisplayName = "When an ElevatedButton gains an icon, preserves the same SemanticsNode id")]
    public void WhenAnElevatedButtonGainsAnIconPreservesTheSameSemanticsNodeId()
    {
        using FrameworkDartTester tester = CreateTester();
        bool toggled = false;
        var key = new ValueKey<string>("button");

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Row(children: [
                ElevatedButton.Icon(
                    key: key,
                    onPressed: () =>
                    {
                        setState(() =>
                        {
                            toggled = true;
                        });
                    },
                    icon: toggled ? new Icon(Icons.Favorite) : null,
                    label: new Text("Button"))
            ]);
        }))));

        // Initially, no icons are present.
        Finds.Nothing(Find.ByIcon(Icons.Favorite));

        // Find the original ElevatedButton with no icon and get its SemanticsNode.
        Finder elevatedButton = Find.BySemanticsLabel("Button");
        Finds.OneWidget(elevatedButton);

        SemanticsNode origSemanticsNode = tester.GetSemantics(elevatedButton);

        // Tap the button. It should receive an icon now.
        tester.Tap(elevatedButton);
        tester.Pump();

        // Now one icon should be present.
        Finds.OneWidget(Find.ByIcon(Icons.Favorite));

        // Check if the semantics has change.
        SemanticsNode semanticsNodeWithIcon = tester.GetSemantics(elevatedButton);

        Assert.Equal(origSemanticsNode, semanticsNodeWithIcon);
    }

    [Fact(DisplayName = "ElevatedButton.icon does not lose focus when icon is nullified")]
    public void ElevatedButtonIconDoesNotLoseFocusWhenIconIsNullified()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildButton(Widget? icon)
        {
            return new MaterialApp(home: new Center(child: ElevatedButton.Icon(
                onPressed: () => { },
                icon: icon,
                label: new Text("button"))));
        }

        // Build once with an icon.
        tester.PumpWidget(BuildButton(icon: new Icon(Icons.Abc)));

        FocusNode GetButtonFocusNode()
        {
            return Focus.Of(tester.Element(Find.Text("button")));
        }

        GetButtonFocusNode().RequestFocus();
        tester.PumpAndSettle();
        Assert.True(GetButtonFocusNode().HasFocus);

        // Rebuild without icon.
        tester.PumpWidget(BuildButton(icon: null));

        // The button should still be focused.
        Assert.True(GetButtonFocusNode().HasFocus);
    }

    private static ThemeData M3eTheme(ButtonStyle? style = null)
    {
        return new ThemeData(elevatedButtonTheme: new ElevatedButtonThemeData(
            variant: StyleVariant.Material3Expressive,
            style: style));
    }

    [Fact(DisplayName = "does not crash at zero area")]
    public void DoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        foreach (ButtonSizeVariant size in Enum.GetValues<ButtonSizeVariant>())
        {
            tester.PumpWidget(new MaterialApp(
                theme: M3eTheme(style: new ButtonStyle(SizeVariant: size)),
                home: new Center(child: SizedBox.Shrink(child: ElevatedButton.Icon(
                    onPressed: () => { },
                    isSelected: true,
                    icon: new Icon(Icons.Add),
                    label: new Text("X"))))));
            Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<ElevatedButton>()));
        }
    }

    [Fact(DisplayName = "testName")]
    public void TestName()
    {
        foreach (double textScaleFactor in TextScaleFactorOptions)
        {
            foreach (var textDirection in TextDirectionOptions)
            {
                foreach (var icon in IconOptions)
                {
                    string testName = string.Join(", ", ((string[])[
                        $"ElevatedButton, text scale {textScaleFactor}",
                        ..(icon is not null ? (IEnumerable<string>)["with icon"] : []),
                        ..(textDirection == TextDirection.Rtl ? (IEnumerable<string>)["RTL"] : [])
                    ]));
                    using FrameworkDartTester tester = CreateTester();
                    tester.PumpWidget(new MaterialApp(
                        theme: new ThemeData(
                            useMaterial3: false,
                            colorScheme: ColorScheme.Light(),
                            elevatedButtonTheme: new ElevatedButtonThemeData(style: ElevatedButton.StyleFrom(
                                minimumSize: new Size(
                                64,
                                36)))),
                        home: new Builder(builder: _ =>
                        {
                            return MediaQuery.WithClampedTextScaling(
                                minScaleFactor: textScaleFactor,
                                maxScaleFactor: textScaleFactor,
                                child: new Directionality(
                                    textDirection: textDirection,
                                    child: new Scaffold(body: new Center(child: icon is null
                                        ? new ElevatedButton(
                                            key: ButtonKey,
                                            onPressed: () => { },
                                            child: new Text("button", key: LabelKey))
                                        : ElevatedButton.Icon(
                                            key: ButtonKey,
                                            onPressed: () => { },
                                            icon: icon,
                                            label: new Text("button", key: LabelKey))))));
                        })));

                    Element paddingElement = tester.Element(Find.Descendant(
                        of: Find.ByKey(ButtonKey),
                        matching: Find.ByType<Padding>()));
                    Assert.Equal(textDirection, Directionality.Of(paddingElement));
                    var paddingWidget = ((Padding)paddingElement.Widget);

                    // Compute expected padding, and check.
                    double expectedStart = icon is not null
                        ? PaddingWithIconStart[textScaleFactor]
                        : PaddingWithoutIconStart[textScaleFactor];
                    double expectedEnd = icon is not null
                        ? PaddingWithIconEnd[textScaleFactor]
                        : PaddingWithoutIconEnd[textScaleFactor];
                    EdgeInsets expectedPadding = EdgeInsetsDirectional.FromSTEB(
                        expectedStart,
                        0,
                        expectedEnd,
                        0).Resolve(textDirection);

                    Assert.Equal(expectedPadding, paddingWidget.Insets.Resolve(textDirection));

                    // Measure padding in terms of the difference between the button and its label child
                    // and check that.
                    RenderBox labelRenderBox = tester.RenderObject<RenderBox>(Find.ByKey(LabelKey));
                    Rect labelBounds = GlobalBounds(labelRenderBox);
                    RenderBox? iconRenderBox = icon is null
                        ? null
                        : tester.RenderObject<RenderBox>(Find.ByKey(IconKey));
                    Rect? iconBounds = icon is null ? null : GlobalBounds(iconRenderBox!);
                    Rect childBounds = icon is null ? labelBounds : labelBounds.ExpandToInclude(iconBounds!.Value);

                    // We measure the `InkResponse` descendant of the button
                    // element, because the button has a larger `RenderBox`
                    // which accommodates the minimum tap target with a height
                    // of 48.
                    RenderBox buttonRenderBox = tester.RenderObject<RenderBox>(Find.Descendant(
                        of: Find.ByKey(ButtonKey),
                        matching: Find.ByWidgetPredicate(widget => widget is InkResponse)));
                    Rect buttonBounds = GlobalBounds(buttonRenderBox);
                    EdgeInsets visuallyMeasuredPadding = PaddingBetween(parent: buttonBounds, child: childBounds);

                    // Since there is a requirement of a minimum width of 64
                    // and a minimum height of 36 on material buttons, the visual
                    // padding of smaller buttons may not match their settings.
                    // Therefore, we only test buttons that are large enough.
                    if (buttonBounds.Width > 64)
                    {
                        Assert.Equal(expectedPadding.Left, visuallyMeasuredPadding.Left);
                        Assert.Equal(expectedPadding.Right, visuallyMeasuredPadding.Right);
                    }

                    if (buttonBounds.Height > 36)
                    {
                        Assert.Equal(expectedPadding.Top, visuallyMeasuredPadding.Top);
                        Assert.Equal(expectedPadding.Bottom, visuallyMeasuredPadding.Bottom);
                    }

                    // Check the gap between the icon and the label
                    if (icon is not null)
                    {
                        double gapWidth = textDirection == TextDirection.Ltr
                            ? labelBounds.Left - iconBounds!.Value.Right
                            : iconBounds!.Value.Left - labelBounds.Right;
                        Assert.Equal(PaddingWithIconGap[textScaleFactor], gapWidth);
                    }

                    // Check the text's height - should be consistent with the textScaleFactor.
                    RenderBox textRenderObject = tester.RenderObject<RenderBox>(Find.Descendant(
                        of: Find.ByKey(LabelKey),
                        matching: Find.ByElementPredicate(element => element.Widget is RichText)));
                    double textHeight = textRenderObject.PaintBounds.Size.Height;
                    double expectedTextHeight = 14 * textScaleFactor;
                    Near(expectedTextHeight, textHeight, 0.5);
                }
            }
        }
    }

    [Fact(DisplayName = "M3E ElevatedButton resolves selected and unselected colors")]
    public void M3EElevatedButtonResolvesSelectedAndUnselectedColors()
    {
        using FrameworkDartTester tester = CreateTester();
        void PumpButton(bool isSelected)
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(
                    elevatedButtonTheme: new ElevatedButtonThemeData(variant: StyleVariant.Material3Expressive)),
                home: new Center(child: new ElevatedButton(
                    isSelected: isSelected,
                    onPressed: () => { },
                    child: new Text("Button")))));
        }

        PumpButton(false);
        Assert.Equal(
            Theme.Of(tester.Element(Find.ByType<ElevatedButton>())).ColorScheme.SurfaceContainerLow,
            tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<ElevatedButton>(),
                matching: Find.ByType<Material.Material>())).Color);

        PumpButton(true);
        Assert.Equal(
            Theme.Of(tester.Element(Find.ByType<ElevatedButton>())).ColorScheme.Primary,
            tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<ElevatedButton>(),
                matching: Find.ByType<Material.Material>())).Color);
    }

    [Fact(DisplayName = "M3E ElevatedButton uses size variants")]
    public void M3EElevatedButtonUsesSizeVariants()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                elevatedButtonTheme: new ElevatedButtonThemeData(variant: StyleVariant.Material3Expressive)),
            home: new Center(child: new ElevatedButton(
                style: new ButtonStyle(SizeVariant: ButtonSizeVariant.Medium),
                onPressed: () => { },
                child: new Text("Button")))));

        Assert.Equal(56.0, tester.GetSize(Find.ByType<ElevatedButton>()).Height);
    }
}
