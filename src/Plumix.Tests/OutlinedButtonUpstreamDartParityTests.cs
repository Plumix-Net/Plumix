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

// Dart parity source: material_ui/test/outlined_button_test.dart (material_ui 1.14.0)
// The Material 3 Expressive tests are ported in OutlinedButtonM3EDartParityTests.
// Tests whose body is the same as in elevated_button_test.dart are ported once, in
// ElevatedButtonUpstreamDartParityTests:
// the code under test is the shared ButtonStyleButton.

[Collection(SchedulerTestCollection.Name)]
public sealed class OutlinedButtonUpstreamDartParityTests : UpstreamDartTestBase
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

    [Fact(DisplayName = "OutlinedButton, OutlinedButton.icon defaults")]
    public void OutlinedButtonOutlinedButtonIconDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);
        bool material3 = theme.UseMaterial3;

        // Enabled OutlinedButton
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new OutlinedButton(onPressed: () => { }, child: new Text("button")))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<OutlinedButton>(),
            matching: Find.ByType<Material.Material>());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(material3 ? MaterialColors.Transparent : new Color(0xff000000), material.ShadowColor);

        Assert.Equal(
            material3
                ? new StadiumBorder(side: new BorderSide(color: colorScheme.Outline))
                : new RoundedRectangleBorder(
                    side: new BorderSide(color: colorScheme.OnSurface.WithOpacity(0.12)),
                    borderRadius: BorderRadius.All(Radius.Circular(4))),
            material.Shape);

        Assert.Equal(colorScheme.Primary, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.Text("button"),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);

        Offset center = tester.GetCenter(Find.ByType<OutlinedButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start the splash animation
        tester.Pump(Ms(100)); // splash is underway

        // Material 3 uses the InkSparkle which uses a shader, so we can't capture
        // the effect with paint methods.
        if (!material3)
        {
            RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
            PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Circle(color: colorScheme.Primary.WithOpacity(0.12)));
        }

        gesture.Up();
        tester.PumpAndSettle();
        // No change vs enabled and not pressed.
        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(material3 ? MaterialColors.Transparent : new Color(0xff000000), material.ShadowColor);

        Assert.Equal(
            material3
                ? new StadiumBorder(side: new BorderSide(color: colorScheme.Outline))
                : new RoundedRectangleBorder(
                    side: new BorderSide(color: colorScheme.OnSurface.WithOpacity(0.12)),
                    borderRadius: BorderRadius.All(Radius.Circular(4))),
            material.Shape);

        Assert.Equal(colorScheme.Primary, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        // Enabled OutlinedButton.icon
        Key iconButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: OutlinedButton.Icon(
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
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(material3 ? MaterialColors.Transparent : new Color(0xff000000), material.ShadowColor);

        Assert.Equal(
            material3
                ? new StadiumBorder(side: new BorderSide(color: colorScheme.Outline))
                : new RoundedRectangleBorder(
                    side: new BorderSide(color: colorScheme.OnSurface.WithOpacity(0.12)),
                    borderRadius: BorderRadius.All(Radius.Circular(4))),
            material.Shape);

        Assert.Equal(colorScheme.Primary, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        // Disabled OutlinedButton
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new OutlinedButton(onPressed: null, child: new Text("button")))));

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(material3 ? MaterialColors.Transparent : new Color(0xff000000), material.ShadowColor);

        Assert.Equal(
            material3
                ? new StadiumBorder(side: new BorderSide(color: colorScheme.OnSurface.WithOpacity(0.12)))
                : new RoundedRectangleBorder(
                    side: new BorderSide(color: colorScheme.OnSurface.WithOpacity(0.12)),
                    borderRadius: BorderRadius.All(Radius.Circular(4))),
            material.Shape);

        Assert.Equal(colorScheme.OnSurface.WithOpacity(0.38), material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);
    }

    [Fact(DisplayName = "OutlinedButton default overlayColor resolves pressed state")]
    public void OutlinedButtonDefaultOverlayColorResolvesPressedState()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new Builder(builder: _ =>
            {
                return new OutlinedButton(
                    onPressed: () => { },
                    focusNode: focusNode,
                    child: new Text("OutlinedButton"));
            })))));

        RenderObject OverlayColor()
        {
            return tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        }

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<OutlinedButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.Primary.WithOpacity(0.08)));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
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
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.Primary.WithOpacity(0.1)));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Does OutlinedButton work with hover")]
    public void DoesOutlinedButtonWorkWithHover()
    {
        using FrameworkDartTester tester = CreateTester();
        var hoverColor = new Color(0xff001122);

        Color? GetOverlayColor(IReadOnlySet<WidgetState> states)
        {
            return states.Contains(WidgetState.Hovered) ? hoverColor : null;
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new OutlinedButton(
                style: new ButtonStyle(OverlayColor: WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor)),
                onPressed: () => { },
                child: new Text("button"))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<OutlinedButton>()));
        tester.PumpAndSettle();
        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: hoverColor));
    }

    [Fact(DisplayName = "Does OutlinedButton work with focus")]
    public void DoesOutlinedButtonWorkWithFocus()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        ColorScheme colors = theme.ColorScheme;
        var focusColor = new Color(0xff001122);

        Color? GetOverlayColor(IReadOnlySet<WidgetState> states)
        {
            return states.Contains(WidgetState.Focused) ? focusColor : null;
        }

        var focusNode = new FocusNode(debugLabel: "OutlinedButton Node");
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new OutlinedButton(
                style: new ButtonStyle(OverlayColor: WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor)),
                focusNode: focusNode,
                onPressed: () => { },
                child: new Text("button"))));

        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        focusNode.RequestFocus();
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: focusColor));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<OutlinedButton>(),
            matching: Find.ByType<Material.Material>());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);

        Assert.Equal(new StadiumBorder(side: new BorderSide(color: colors.Primary)), material.Shape);

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Does OutlinedButton work with autofocus")]
    public void DoesOutlinedButtonWorkWithAutofocus()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        ColorScheme colors = theme.ColorScheme;
        var focusColor = new Color(0xff001122);

        Color? GetOverlayColor(IReadOnlySet<WidgetState> states)
        {
            return states.Contains(WidgetState.Focused) ? focusColor : null;
        }

        var focusNode = new FocusNode(debugLabel: "OutlinedButton Node");
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new OutlinedButton(
                autofocus: true,
                style: new ButtonStyle(OverlayColor: WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor)),
                focusNode: focusNode,
                onPressed: () => { },
                child: new Text("button"))));

        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: focusColor));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<OutlinedButton>(),
            matching: Find.ByType<Material.Material>());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);

        Assert.Equal(new StadiumBorder(side: new BorderSide(color: colors.Primary)), material.Shape);
        focusNode.Dispose();
    }

    [Fact(DisplayName = "Default OutlinedButton meets a11y contrast guidelines")]
    public void DefaultOutlinedButtonMeetsA11yContrastGuidelines()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();

        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: new OutlinedButton(
                onPressed: () => { },
                focusNode: focusNode,
                child: new Text("OutlinedButton"))))));

        // Default, not disabled.
        // textContrastGuideline: needs rasterized text, not checked here.

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<OutlinedButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        // textContrastGuideline: needs rasterized text, not checked here.

        // Highlighted (pressed).
        gesture.Down(center);
        tester.Pump(); // Start the splash and highlight animations.
        tester.Pump(Ms(800)); // Wait for splash and highlight to be well under way.
        // textContrastGuideline: needs rasterized text, not checked here.
        gesture.Up();
        tester.PumpAndSettle();

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        // textContrastGuideline: needs rasterized text, not checked here.

        focusNode.Dispose();
    }

    [Fact(DisplayName = "OutlinedButton with colored theme meets a11y contrast guidelines")]
    public void OutlinedButtonWithColoredThemeMeetsA11yContrastGuidelines()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();

        Color GetTextColor(IReadOnlySet<WidgetState> states)
        {
            var interactiveStates = new HashSet<WidgetState>
            {
                WidgetState.Pressed,
                WidgetState.Hovered,
                WidgetState.Focused
            };
            if (states.Any(interactiveStates.Contains))
            {
                return MaterialColors.Blue[900]!;
            }
            return MaterialColors.Blue[800]!;
        }

        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.FromSwatch()),
            home: new Scaffold(
                backgroundColor: MaterialColors.White,
                body: new Center(child: new OutlinedButtonTheme(
                    data: new OutlinedButtonThemeData(
                        style: new ButtonStyle(ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(GetTextColor))),
                    child: new Builder(builder: _ =>
                    {
                        return new OutlinedButton(
                            onPressed: () => { },
                            focusNode: focusNode,
                            child: new Text("OutlinedButton"));
                    }))))));

        // Default, not disabled.
        // textContrastGuideline: needs rasterized text, not checked here.

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        // textContrastGuideline: needs rasterized text, not checked here.

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<OutlinedButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        // textContrastGuideline: needs rasterized text, not checked here.

        // Highlighted (pressed).
        gesture.Down(center);
        tester.Pump(); // Start the splash and highlight animations.
        tester.Pump(Ms(800)); // Wait for splash and highlight to be well under way.
        // textContrastGuideline: needs rasterized text, not checked here.

        focusNode.Dispose();
    }

    [Fact(DisplayName = "OutlinedButton uses stateful color for text color in different states")]
    public void OutlinedButtonUsesStatefulColorForTextColorInDifferentStates()
    {
        using FrameworkDartTester tester = CreateTester();
        string buttonText = "OutlinedButton";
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

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new OutlinedButton(
            style: new ButtonStyle(ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(GetTextColor)),
            onPressed: () => { },
            focusNode: focusNode,
            child: new Text(buttonText))))));

        // Default, not disabled.
        Assert.Equal(defaultColor, TextColor(tester, buttonText));

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(focusedColor, TextColor(tester, buttonText));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<OutlinedButton>());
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

    [Fact(DisplayName = "OutlinedButton uses stateful color for icon color in different states")]
    public void OutlinedButtonUsesStatefulColorForIconColorInDifferentStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        Key buttonKey = new UniqueKey();

        var pressedColor = new Color(0x00000001);
        var hoverColor = new Color(0x00000002);
        var focusedColor = new Color(0x00000003);
        var defaultColor = new Color(0x00000004);

        Color GetIconColor(IReadOnlySet<WidgetState> states)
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

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: OutlinedButton.Icon(
            key: buttonKey,
            style: new ButtonStyle(IconColor: WidgetStateProperty<Color?>.ResolveWith(GetIconColor)),
            icon: new Icon(Icons.Add),
            label: new Text("OutlinedButton"),
            onPressed: () => { },
            focusNode: focusNode)))));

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

    [Fact(DisplayName = "OutlinedButton uses stateful color for border color in different states")]
    public void OutlinedButtonUsesStatefulColorForBorderColorInDifferentStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();

        var pressedColor = new Color(0x00000001);
        var hoverColor = new Color(0x00000002);
        var focusedColor = new Color(0x00000003);
        var defaultColor = new Color(0x00000004);

        BorderSide? GetBorderSide(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return new BorderSide(color: pressedColor);
            }
            if (states.Contains(WidgetState.Hovered))
            {
                return new BorderSide(color: hoverColor);
            }
            if (states.Contains(WidgetState.Focused))
            {
                return new BorderSide(color: focusedColor);
            }
            return new BorderSide(color: defaultColor);
        }

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new OutlinedButton(
            style: new ButtonStyle(
                Side: WidgetStateProperty<BorderSide?>.ResolveWith(GetBorderSide),
                Shape: ButtonStyleButton.AllOrNull<OutlinedBorder>(
                    new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4))))),
            onPressed: () => { },
            focusNode: focusNode,
            child: new Text("OutlinedButton"))))));

        Finder outlinedButton = Find.ByType<OutlinedButton>();

        // Default, not disabled.
        PaintAssert.Paints(outlinedButton, PaintPattern.Paints.DRRect(color: defaultColor));

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        PaintAssert.Paints(outlinedButton, PaintPattern.Paints.DRRect(color: focusedColor));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<OutlinedButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(outlinedButton, PaintPattern.Paints.DRRect(color: hoverColor));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(outlinedButton, PaintPattern.Paints.DRRect(color: pressedColor));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Outline button doesn't crash if disabled during a gesture")]
    public void OutlineButtonDoesnTCrashIfDisabledDuringAGesture()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(Action? onPressed)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Theme(
                    data: new ThemeData(),
                    child: new Center(child: new OutlinedButton(onPressed: onPressed, child: new Text("button")))));
        }

        tester.PumpWidget(BuildFrame(() => { }));
        tester.StartGesture(tester.GetCenter(Find.ByType<OutlinedButton>()), PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        tester.PumpWidget(BuildFrame(null));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "OutlinedButton shape and border component overrides")]
    public void OutlinedButtonShapeAndBorderComponentOverrides()
    {
        using FrameworkDartTester tester = CreateTester();
        var fillColor = new Color(0xFF00FF00);
        var disabledBorderSide = new BorderSide(color: new Color(0xFFFF0000), width: 3);
        var enabledBorderSide = new BorderSide(color: new Color(0xFFFF00FF), width: 4);
        var pressedBorderSide = new BorderSide(color: new Color(0xFF0000FF), width: 5);

        Widget BuildFrame(Action? onPressed = null)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Theme(
                    data: new ThemeData(
                        materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap,
                        textTheme: Typography.EnglishLike2014),
                    child: new Container(
                        alignment: Alignment.TopLeft,
                        child: new OutlinedButton(
                            style: OutlinedButton.StyleFrom(
                                shape: new RoundedRectangleBorder(),
                                backgroundColor: fillColor,
                                minimumSize: new Size(
                                    64,
                                    36)).CopyWith(side: WidgetStateProperty<BorderSide?>.ResolveWith(states =>
                            {
                                if (states.Contains(WidgetState.Disabled))
                                {
                                    return disabledBorderSide;
                                }
                                if (states.Contains(WidgetState.Pressed))
                                {
                                    return pressedBorderSide;
                                }
                                return enabledBorderSide;
                            })),
                            clipBehavior: Clip.AntiAlias,
                            onPressed: onPressed,
                            child: new Text("button")))));
        }

        Finder outlinedButton = Find.ByType<OutlinedButton>();

        BorderSide GetBorderSide()
        {
            var border = ((OutlinedBorder)tester.Widget<Material.Material>(Find.Descendant(
                of: outlinedButton,
                matching: Find.ByType<Material.Material>())).Shape!);
            return border.Side;
        }

        // Pump a button with a null onPressed callback to make it disabled.
        tester.PumpWidget(BuildFrame());

        // Expect that the button is disabled and painted with the disabled border color.
        Assert.False(tester.Widget<OutlinedButton>(outlinedButton).Enabled);
        Assert.Equal(disabledBorderSide, GetBorderSide());

        // Pump a new button with a no-op onPressed callback to make it enabled.
        tester.PumpWidget(BuildFrame(onPressed: () => { }));

        // Wait for the border color to change from disabled to enabled.
        tester.PumpAndSettle();
        Assert.Equal(enabledBorderSide, GetBorderSide());

        Offset center = tester.GetCenter(outlinedButton);
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start gesture

        // Wait for the border's color to change to pressed
        tester.Pump(Ms(200));
        Assert.Equal(pressedBorderSide, GetBorderSide());

        // Tap gesture completes, button returns to its initial configuration.
        gesture.Up();
        tester.PumpAndSettle();
        Assert.Equal(enabledBorderSide, GetBorderSide());
    }

    [Fact(DisplayName = "OutlinedButton scales textScaleFactor")]
    public void OutlinedButtonScalesTextScaleFactor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Center(child: new OutlinedButton(
                        style: new ButtonStyle(MinimumSize: new WidgetStatePropertyAll<Size?>(new Size(88, 36))),
                        onPressed: () => { },
                        child: new Text("ABC")))))));

        Assert.Equal(new Size(88.0, 48.0), tester.GetSize(Find.ByType<OutlinedButton>()));
        Assert.Equal(new Size(42.0, 14.0), tester.GetSize(Find.ByType<Text>()));

        // textScaleFactor expands text, but not button.
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: MediaQuery.WithClampedTextScaling(
                    minScaleFactor: 1.25,
                    maxScaleFactor: 1.25,
                    child: new Center(child: new OutlinedButton(
                        style: new ButtonStyle(MinimumSize: new WidgetStatePropertyAll<Size?>(new Size(88, 36))),
                        onPressed: () => { },
                        child: new Text("ABC")))))));

        Assert.Equal(new Size(88.0, 48.0), tester.GetSize(Find.ByType<OutlinedButton>()));
        Assert.Equal(new Size(52.5, 18.0), tester.GetSize(Find.ByType<Text>()));

        // Set text scale large enough to expand text and button.
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: MediaQuery.WithClampedTextScaling(
                    minScaleFactor: 3.0,
                    maxScaleFactor: 3.0,
                    child: new Center(child: new OutlinedButton(onPressed: () => { }, child: new Text("ABC")))))));

        Assert.Equal(new Size(134.0, 48.0), tester.GetSize(Find.ByType<OutlinedButton>()));
        Assert.Equal(new Size(126.0, 42.0), tester.GetSize(Find.ByType<Text>()));
    }

    private static readonly ValueKey<string> ButtonKey = new("button");

    private static readonly ValueKey<string> LabelKey = new("label");

    private static readonly ValueKey<string> IconKey = new("icon");

    private static readonly List<double> TextScaleFactorOptions = [0.5, 1.0, 1.25, 1.5, 2.0, 2.5, 3.0, 4.0];

    private static readonly List<TextDirection> TextDirectionOptions = [TextDirection.Ltr, TextDirection.Rtl];

    private static readonly List<Widget?> IconOptions = [null, new Icon(Icons.Add, size: 18, key: IconKey)];

    private static readonly Dictionary<double, double> PaddingVertical = new Dictionary<double, double>
    {
        [0.5] = 0,
        [1.0] = 0,
        [1.25] = 0,
        [1.5] = 0,
        [2.0] = 0,
        [2.5] = 0,
        [3.0] = 0,
        [4.0] = 0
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

    private static readonly Dictionary<double, double> PaddingHorizontal = new Dictionary<double, double>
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

    [Fact(DisplayName = "OutlinedButton padding for every text scale, with and without an icon, in LTR and RTL")]
    public void OutlinedButtonPaddingForEveryTextScaleWithAndWithoutAnIconInLtrAndRtl()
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
                            outlinedButtonTheme: new OutlinedButtonThemeData(style: OutlinedButton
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
                                        ? new OutlinedButton(
                                            key: ButtonKey,
                                            onPressed: () => { },
                                            child: new Text("button", key: LabelKey))
                                        : OutlinedButton.Icon(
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
                    double expectedPaddingTop = PaddingVertical[textScaleFactor];
                    double expectedPaddingBottom = PaddingVertical[textScaleFactor];
                    double expectedPaddingStart = PaddingHorizontal[textScaleFactor];
                    double expectedPaddingEnd = expectedPaddingStart;

                    EdgeInsets expectedPadding = EdgeInsetsDirectional.FromSTEB(
                        expectedPaddingStart,
                        expectedPaddingTop,
                        expectedPaddingEnd,
                        expectedPaddingBottom).Resolve(textDirection);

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

    [Fact(DisplayName = "Override OutlinedButton default padding")]
    public void OverrideOutlinedButtonDefaultPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Builder(builder: _ =>
            {
                return MediaQuery.WithClampedTextScaling(
                    minScaleFactor: 2,
                    maxScaleFactor: 2,
                    child: new Scaffold(body: new Center(child: new OutlinedButton(
                        style: OutlinedButton.StyleFrom(padding: EdgeInsets.All(22)),
                        onPressed: () => { },
                        child: new Text("OutlinedButton")))));
            })));

        Padding paddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByType<OutlinedButton>(),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.All(22), paddingWidget.Insets);
    }

    [Theory(DisplayName = "OutlinedButton uses InkSparkle only for Android non-web when useMaterial3 is true")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void OutlinedButtonUsesInkSparkleOnlyForAndroidNonWebWhenUseMaterial3IsTrue(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new OutlinedButton(onPressed: () => { }, child: new Text("button")))));

        InkWell buttonInkWell = tester.Widget<InkWell>(Find.Descendant(
            of: Find.ByType<OutlinedButton>(),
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

    [Theory(DisplayName = "OutlinedButton uses InkRipple when useMaterial3 is false")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void OutlinedButtonUsesInkRippleWhenUseMaterial3IsFalse(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new OutlinedButton(onPressed: () => { }, child: new Text("button")))));

        InkWell buttonInkWell = tester.Widget<InkWell>(Find.Descendant(
            of: Find.ByType<OutlinedButton>(),
            matching: Find.ByType<InkWell>()));
        Assert.Equal(InkRipple.SplashFactory, buttonInkWell.SplashFactory);
    }

    [Fact(DisplayName = "OutlinedButton maximumSize")]
    public void OutlinedButtonMaximumSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key0 = new UniqueKey();
        Key key1 = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Center(child: new Column(
                mainAxisSize: MainAxisSize.Min,
                children: [
                    new OutlinedButton(
                        key: key0,
                        style: OutlinedButton.StyleFrom(
                            minimumSize: new Size(24, 36),
                            maximumSize: Size.FromWidth(64)),
                        onPressed: () => { },
                        child: new Text("A B C D E F G H I J K L M N O P")),
                    OutlinedButton.Icon(
                        key: key1,
                        style: OutlinedButton.StyleFrom(
                            minimumSize: new Size(24, 36),
                            maximumSize: Size.FromWidth(104)),
                        onPressed: () => { },
                        icon: new Container(color: MaterialColors.Red, width: 32, height: 32),
                        label: new Text("A B C D E F G H I J K L M N O P"))
                ])))));

        Assert.Equal(new Size(64.0, 224.0), tester.GetSize(Find.ByKey(key0)));
        Assert.Equal(new Size(104.0, 224.0), tester.GetSize(Find.ByKey(key1)));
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
            ? new OutlinedButton(statesController: controller, onPressed: () => { }, child: new Text("button"))
            : OutlinedButton.Icon(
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
            ? new OutlinedButton(statesController: controller, onPressed: null, child: new Text("button"))
            : OutlinedButton.Icon(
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

    [Fact(DisplayName = "OutlinedButton statesController")]
    public void OutlinedButtonStatesController()
    {
        using FrameworkDartTester tester = CreateTester();
        TestStatesController(null, tester);
    }

    [Fact(DisplayName = "OutlinedButton.styleFrom doesn't throw exception on passing only one cursor")]
    public void OutlinedButtonStyleFromDoesnTThrowExceptionOnPassingOnlyOneCursor()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/118071.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new OutlinedButton(
                style: OutlinedButton.StyleFrom(enabledMouseCursor: SystemMouseCursors.Text),
                onPressed: () => { },
                child: new Text("button"))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "OutlinedButton styleFrom backgroundColor special case")]
    public void OutlinedButtonStyleFromBackgroundColorSpecialCase()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for an internal Google issue: b/323399158
        var backgroundColor = new Color(0xFF000022);

        Widget BuildFrame(Action? onPressed = null)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new OutlinedButton(
                    style: OutlinedButton.StyleFrom(backgroundColor: backgroundColor),
                    onPressed: () => { },
                    child: new Text("button")));
        }

        tester.PumpWidget(BuildFrame(onPressed: () => { })); // enabled
        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<OutlinedButton>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(backgroundColor, material.Color);

        tester.PumpWidget(BuildFrame()); // onPressed: null - disabled
        Assert.Equal(backgroundColor, material.Color);
    }

    [Fact(DisplayName = "OutlinedButton.icon response doesn't hover when disabled")]
    public void OutlinedButtonIconResponseDoesnTHoverWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTouch;
        var focusNode = new FocusNode(debugLabel: "OutlinedButton.icon Focus");
        var childKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        bool hovering = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: SizedBox.Square(
                dimension: 100,
                child: OutlinedButton.Icon(
                    autofocus: true,
                    onPressed: () => { },
                    onLongPress: () => { },
                    onHover: value =>
                    {
                        hovering = value;
                    },
                    focusNode: focusNode,
                    label: new SizedBox(key: childKey),
                    icon: new Icon(Icons.Add)))));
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
                child: OutlinedButton.Icon(
                    focusNode: focusNode,
                    onHover: value =>
                    {
                        hovering = value;
                    },
                    onPressed: null,
                    label: new SizedBox(key: childKey),
                    icon: new Icon(Icons.Add)))));

        tester.PumpAndSettle();
        Assert.False(focusNode.HasPrimaryFocus);
        focusNode.Dispose();
    }

    [Fact(DisplayName = "Disabled and hovered OutlinedButton.icon responds to mouse-exit")]
    public void DisabledAndHoveredOutlinedButtonIconRespondsToMouseExit()
    {
        using FrameworkDartTester tester = CreateTester();
        int onHoverCount = 0;
        bool hover = default;
        var key = new ValueKey<string>("OutlinedButton.icon");
        Widget BuildFrame(bool enabled)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: SizedBox.Square(
                    dimension: 100.0,
                    child: OutlinedButton.Icon(
                        key: key,
                        onPressed: enabled ? () => { } : null,
                        onHover: value =>
                        {
                            onHoverCount += 1;
                            hover = value;
                        },
                        label: new Text("OutlinedButton"),
                        icon: new Icon(Icons.Add)))));
        }

        tester.PumpWidget(BuildFrame(enabled: true));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();

        gesture.MoveTo(tester.GetCenter(Find.ByKey(key)));
        tester.PumpAndSettle();
        Assert.Equal(1, onHoverCount);
        Assert.True(hover);

        tester.PumpWidget(BuildFrame(enabled: false));
        tester.PumpAndSettle();
        gesture.MoveTo(Offset.Zero);
        // Even though the OutlinedButton has been disabled, the mouse-exit still
        // causes onHover(false) to be called.
        Assert.Equal(2, onHoverCount);
        Assert.False(hover);

        gesture.MoveTo(tester.GetCenter(Find.ByKey(key)));
        tester.PumpAndSettle();
        // We no longer see hover events because the OutlinedButton is disabled
        // and it's no longer in the "hovering" state.
        Assert.Equal(2, onHoverCount);
        Assert.False(hover);

        tester.PumpWidget(BuildFrame(enabled: true));
        tester.PumpAndSettle();
        // The OutlinedButton was enabled while it contained the mouse, however
        // we do not call onHover() because it may call setState().
        Assert.Equal(2, onHoverCount);
        Assert.False(hover);

        gesture.MoveTo(tester.GetCenter(Find.ByKey(key)) - new Offset(1, 1));
        tester.PumpAndSettle();
        // Moving the mouse a little within the OutlinedButton doesn't change anything.
        Assert.Equal(2, onHoverCount);
        Assert.False(hover);
    }

    [Fact(DisplayName = "OutlinedButton.icon can be focused/unfocused")]
    public void OutlinedButtonIconCanBeFocusedUnfocused()
    {
        using FrameworkDartTester tester = CreateTester();
        var node = new FocusNode(debugLabel: "OutlinedButton.icon Focus");
        bool gotFocus = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: OutlinedButton.Icon(
                focusNode: node,
                onFocusChange: focused => gotFocus = focused,
                onPressed: () => { },
                label: new SizedBox(),
                icon: new Icon(Icons.Add))));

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

    [Fact(DisplayName = "Disabled OutlinedButton.icon cannot receive focus")]
    public void DisabledOutlinedButtonIconCannotReceiveFocus()
    {
        using FrameworkDartTester tester = CreateTester();
        var node = new FocusNode(debugLabel: "OutlinedButton.icon Focus");
        bool gotFocus = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: OutlinedButton.Icon(
                focusNode: node,
                onFocusChange: focused => gotFocus = focused,
                onPressed: null,
                label: new SizedBox(),
                icon: new Icon(Icons.Add))));

        node.RequestFocus();
        tester.Pump();
        Assert.False(gotFocus);
        Assert.False(node.HasFocus);
        node.Dispose();
    }

    [Fact(DisplayName = "OutlinedButton's outline should be behind its child")]
    public void OutlinedButtonSOutlineShouldBeBehindItsChild()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/167431
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new RepaintBoundary(
            child: new OutlinedButton(
            style: OutlinedButton.StyleFrom(backgroundColor: MaterialColors.Transparent),
            onPressed: () => { },
            child: new Badge(
                backgroundColor: MaterialColors.Green,
                label: new Text("Ad", style: new TextStyle(FontSize: 18, Color: MaterialColors.Red)),
                child: new Icon(Icons.LightbulbRounded))))))));

        // golden: matchesGoldenFile('outlined_button.badge.outline.png')
    }

    [Fact(DisplayName = "OutlinedButton.defaultStyle produces a ButtonStyle with appropriate non-null values")]
    public void OutlinedButtonDefaultStyleProducesAButtonStyleWithAppropriateNonNullValues()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);

        var button = new OutlinedButton(onPressed: () => { }, child: new Text("button"));
        BuildContext? capturedContext = null;
        // Enabled OutlinedButton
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
        Assert.NotNull(style.Side);

        // Properties that are expected to be null.
        Assert.Null(style.FixedSize);
        Assert.Null(style.BackgroundBuilder);
        Assert.Null(style.ForegroundBuilder);
    }

    [Fact(DisplayName =
        "OutlinedButton.defaultStyle with an icon produces a ButtonStyle with appropriate non-null values")]
    public void OutlinedButtonDefaultStyleWithAnIconProducesAButtonStyleWithAppropriateNonNullValues()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);

        var button = OutlinedButton.Icon(onPressed: () => { }, icon: new SizedBox(), label: new Text("button"));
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
        Assert.NotNull(style.Side);

        // Properties that are expected to be null.
        Assert.Null(style.FixedSize);
        Assert.Null(style.BackgroundBuilder);
        Assert.Null(style.ForegroundBuilder);
    }

    [Fact(DisplayName = "OutlinedButton.icon produces the correct widgets if icon is null")]
    public void OutlinedButtonIconProducesTheCorrectWidgetsIfIconIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);
        Key iconButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: OutlinedButton.Icon(
                key: iconButtonKey,
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("label")))));

        Finds.OneWidget(Find.ByIcon(Icons.Add));
        Finds.OneWidget(Find.Text("label"));

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: OutlinedButton.Icon(
                key: iconButtonKey,
                onPressed: () => { },
                label: new Text("label")))));

        Finds.Nothing(Find.ByIcon(Icons.Add));
        Finds.OneWidget(Find.Text("label"));
    }

    [Fact(DisplayName = "OutlinedButton onPressed and onLongPress callbacks are correctly called when non-null")]
    public void OutlinedButtonOnPressedAndOnLongPressCallbacksAreCorrectlyCalledWhenNonNull()
    {
        using FrameworkDartTester tester = CreateTester();
        bool wasPressed = default;
        Finder outlinedButton = null!;

        Widget BuildFrame(Action? onPressed = null, Action? onLongPress = null)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new OutlinedButton(onPressed: onPressed, onLongPress: onLongPress, child: new Text("button")));
        }

        // onPressed not null, onLongPress null.
        wasPressed = false;
        tester.PumpWidget(BuildFrame(onPressed: () =>
        {
            wasPressed = true;
        }));
        outlinedButton = Find.ByType<OutlinedButton>();
        Assert.True(tester.Widget<OutlinedButton>(outlinedButton).Enabled);
        tester.Tap(outlinedButton);
        Assert.True(wasPressed);

        // onPressed null, onLongPress not null.
        wasPressed = false;
        tester.PumpWidget(BuildFrame(onLongPress: () =>
        {
            wasPressed = true;
        }));
        outlinedButton = Find.ByType<OutlinedButton>();
        Assert.True(tester.Widget<OutlinedButton>(outlinedButton).Enabled);
        tester.LongPress(outlinedButton);
        Assert.True(wasPressed);

        // onPressed null, onLongPress null.
        tester.PumpWidget(BuildFrame());
        outlinedButton = Find.ByType<OutlinedButton>();
        Assert.False(tester.Widget<OutlinedButton>(outlinedButton).Enabled);
    }

    [Fact(DisplayName = "OutlinedButton contributes semantics")]
    public void OutlinedButtonContributesSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new OutlinedButton(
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

    [Fact(DisplayName = "When an OutlinedButton gains an icon, preserves the same SemanticsNode id")]
    public void WhenAnOutlinedButtonGainsAnIconPreservesTheSameSemanticsNodeId()
    {
        using FrameworkDartTester tester = CreateTester();
        bool toggled = false;

        var key = new ValueKey<string>("button");

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Row(children: [
                OutlinedButton.Icon(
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

        // Find the original OutlinedButton with no icon and get its SemanticsNode.
        Finder outlinedButton = Find.BySemanticsLabel("Button");
        Finds.OneWidget(outlinedButton);

        SemanticsNode origSemanticsNode = tester.GetSemantics(outlinedButton);

        // Tap the button. It should receive an icon now.
        tester.Tap(outlinedButton);
        tester.Pump();

        // Now one icon should be present.
        Finds.OneWidget(Find.ByIcon(Icons.Favorite));

        // Check if the semantics has change.
        SemanticsNode semanticsNodeWithIcon = tester.GetSemantics(outlinedButton);

        Assert.Equal(origSemanticsNode, semanticsNodeWithIcon);
    }

    [Fact(DisplayName = "OutlinedButton onPressed and onLongPress callbacks are distinctly recognized")]
    public void OutlinedButtonOnPressedAndOnLongPressCallbacksAreDistinctlyRecognized()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didPressButton = false;
        bool didLongPressButton = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new OutlinedButton(
                onPressed: () =>
                {
                    didPressButton = true;
                },
                onLongPress: () =>
                {
                    didLongPressButton = true;
                },
                child: new Text("button"))));

        Finder outlinedButton = Find.ByType<OutlinedButton>();
        Assert.True(tester.Widget<OutlinedButton>(outlinedButton).Enabled);

        Assert.False(didPressButton);
        tester.Tap(outlinedButton);
        Assert.True(didPressButton);

        Assert.False(didLongPressButton);
        tester.LongPress(outlinedButton);
        Assert.True(didLongPressButton);
    }

    [Fact(DisplayName = "OutlinedButton responds to density changes.")]
    public void OutlinedButtonRespondsToDensityChanges()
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
                    child: new Center(child: new OutlinedButton(
                        style: new ButtonStyle(
                            VisualDensity: visualDensity,
                            MinimumSize: ButtonStyleButton.AllOrNullValue<Size>(new Size(64, 36))),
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
                        $"OutlinedButton, text scale {textScaleFactor}",
                        ..(icon is not null ? (IEnumerable<string>)["with icon"] : []),
                        ..(textDirection == TextDirection.Rtl ? (IEnumerable<string>)["RTL"] : [])
                    ]));
                    using FrameworkDartTester tester = CreateTester();
                    tester.PumpWidget(new MaterialApp(
                        theme: new ThemeData(
                            useMaterial3: false,
                            outlinedButtonTheme: new OutlinedButtonThemeData(style: OutlinedButton.StyleFrom(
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
                                        ? new OutlinedButton(
                                            key: ButtonKey,
                                            onPressed: () => { },
                                            child: new Text("button", key: LabelKey))
                                        : OutlinedButton.Icon(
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
                    double expectedPaddingTop = PaddingVertical[textScaleFactor];
                    double expectedPaddingBottom = PaddingVertical[textScaleFactor];
                    double expectedPaddingStart = PaddingHorizontal[textScaleFactor];
                    double expectedPaddingEnd = expectedPaddingStart;

                    EdgeInsets expectedPadding = EdgeInsetsDirectional.FromSTEB(
                        expectedPaddingStart,
                        expectedPaddingTop,
                        expectedPaddingEnd,
                        expectedPaddingBottom).Resolve(textDirection);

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
                return new Scaffold(body: new Center(child: new OutlinedButton(
                    onPressed: () => { },
                    child: new Text("text"))));
            })));

        Padding paddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByType<OutlinedButton>(),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 12), paddingWidget.Insets);
    }

    [Fact(DisplayName = "M3 OutlinedButton has correct padding")]
    public void M3OutlinedButtonHasCorrectPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: new OutlinedButton(
                key: key,
                onPressed: () => { },
                child: new Text("OutlinedButton"))))));

        Padding paddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByKey(key),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 24), paddingWidget.Insets);
    }

    [Fact(DisplayName = "M3 OutlinedButton.icon has correct padding")]
    public void M3OutlinedButtonIconHasCorrectPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: OutlinedButton.Icon(
                key: key,
                icon: new Icon(Icons.Favorite),
                onPressed: () => { },
                label: new Text("OutlinedButton"))))));

        Padding paddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByKey(key),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsetsDirectional.FromSTEB(16.0, 0.0, 24.0, 0.0), paddingWidget.Insets);
    }

    [Fact(DisplayName = "OutlinedButton with NoSplash splashFactory paints nothing")]
    public void OutlinedButtonWithNoSplashSplashFactoryPaintsNothing()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(InteractiveInkFeatureFactory? splashFactory = null)
        {
            return new MaterialApp(home: new Scaffold(body: new Center(child: new OutlinedButton(
                style: OutlinedButton.StyleFrom(splashFactory: splashFactory),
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

    [DebugOnlyFact(DisplayName = "OutlinedButton changes mouse cursor when hovered")]
    public void OutlinedButtonChangesMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new OutlinedButton(
                    style: OutlinedButton.StyleFrom(
                        enabledMouseCursor: SystemMouseCursors.Text,
                        disabledMouseCursor: SystemMouseCursors.Grab),
                    onPressed: () => { },
                    child: new Text("button")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);

        tester.Pump();

        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));

        // Test cursor when disabled
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new OutlinedButton(
                    style: OutlinedButton.StyleFrom(
                        enabledMouseCursor: SystemMouseCursors.Text,
                        disabledMouseCursor: SystemMouseCursors.Grab),
                    onPressed: null,
                    child: new Text("button")))));

        Assert.Equal(SystemMouseCursors.Grab, ActiveCursor(gesture));

        // Test default cursor
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new OutlinedButton(onPressed: () => { }, child: new Text("button")))));

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));

        // Test default cursor when disabled
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new OutlinedButton(onPressed: null, child: new Text("button")))));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "OutlinedButton in SelectionArea changes mouse cursor when hovered")]
    public void OutlinedButtonInSelectionAreaChangesMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/104595.
        tester.PumpWidget(new MaterialApp(home: new SelectionArea(child: new OutlinedButton(
            style: OutlinedButton.StyleFrom(
                enabledMouseCursor: SystemMouseCursors.Click,
                disabledMouseCursor: SystemMouseCursors.Grab),
            onPressed: () => { },
            child: new Text("button")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<Text>()));

        tester.Pump();

        Assert.Equal(SystemMouseCursors.Click, ActiveCursor(gesture));
    }

    [Fact(DisplayName = "OutlinedButton backgroundBuilder and foregroundBuilder")]
    public void OutlinedButtonBackgroundBuilderAndForegroundBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0xFF000011);
        var foregroundColor = new Color(0xFF000022);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new OutlinedButton(
                style: OutlinedButton.StyleFrom(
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
            of: Find.ByType<OutlinedButton>(),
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

    [Fact(DisplayName = "OutlinedButton backgroundBuilder drops button child and foregroundBuilder return value")]
    public void OutlinedButtonBackgroundBuilderDropsButtonChildAndForegroundBuilderReturnValue()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0xFF000011);
        var foregroundColor = new Color(0xFF000022);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new OutlinedButton(
                style: OutlinedButton.StyleFrom(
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

        Finder background = Find.Descendant(of: Find.ByType<OutlinedButton>(), matching: Find.ByType<DecoratedBox>());

        Finds.OneWidget(background);
        Finds.Nothing(Find.Text("button"));
    }

    [Fact(DisplayName = "OutlinedButton foregroundBuilder drops button child")]
    public void OutlinedButtonForegroundBuilderDropsButtonChild()
    {
        using FrameworkDartTester tester = CreateTester();
        var foregroundColor = new Color(0xFF000022);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new OutlinedButton(
                style: OutlinedButton.StyleFrom(foregroundBuilder: (_, _, _) =>
                {
                    return new DecoratedBox(decoration: new BoxDecoration(Color: foregroundColor));
                }),
                onPressed: () => { },
                child: new Text("button"))));

        Finder foreground = Find.Descendant(of: Find.ByType<OutlinedButton>(), matching: Find.ByType<DecoratedBox>());

        Finds.OneWidget(foreground);
        Finds.Nothing(Find.Text("button"));
    }

    [Fact(DisplayName = "OutlinedButton foreground and background builders are applied to the correct states")]
    public void OutlinedButtonForegroundAndBackgroundBuildersAreAppliedToTheCorrectStates()
    {
        using FrameworkDartTester tester = CreateTester();
        IReadOnlySet<WidgetState> foregroundStates = new HashSet<WidgetState>();
        IReadOnlySet<WidgetState> backgroundStates = new HashSet<WidgetState>();
        var focusNode = new FocusNode();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new OutlinedButton(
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
        Offset center = tester.GetCenter(Find.ByType<OutlinedButton>());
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

    [Fact(DisplayName = "OutlinedButton icon alignment respects ButtonStyle.iconAlignment")]
    public void OutlinedButtonIconAlignmentRespectsButtonStyleIconAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildButton(IconAlignment? iconAlignment = null)
        {
            return new MaterialApp(home: new Center(child: OutlinedButton.Icon(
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

    // Regression test for https://github.com/flutter/flutter/issues/162839.
    [Fact(DisplayName = "OutlinedButton icon uses provided foregroundColor over default icon color")]
    public void OutlinedButtonIconUsesProvidedForegroundColorOverDefaultIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var foregroundColor = new Color(0xFFFF1234);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: OutlinedButton.Icon(
            style: OutlinedButton.StyleFrom(foregroundColor: foregroundColor),
            onPressed: () => { },
            icon: new Icon(Icons.Add),
            label: new Text("Button"))))));
        Assert.Equal(foregroundColor, IconStyle(tester, Icons.Add).Color);
    }

    [Fact(DisplayName = "OutlinedButton text and icon respect animation duration")]
    public void OutlinedButtonTextAndIconRespectAnimationDuration()
    {
        using FrameworkDartTester tester = CreateTester();
        string buttonText = "Button";
        IconData buttonIcon = Icons.Add;
        var hoveredColor = new Color(0xFFFF0000);
        var idleColor = new Color(0xFF000000);

        Widget BuildButton(TimeSpan? animationDuration = null)
        {
            return new MaterialApp(home: new Material.Material(child: new Center(child: OutlinedButton.Icon(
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

    [Fact(DisplayName = "OutlinedButton.icon does not lose focus when icon is nullified")]
    public void OutlinedButtonIconDoesNotLoseFocusWhenIconIsNullified()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildButton(Widget? icon)
        {
            return new MaterialApp(home: new Center(child: OutlinedButton.Icon(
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

    [Fact(DisplayName = "OutlinedButton does not crash at zero area")]
    public void OutlinedButtonDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new OutlinedButton(
            onPressed: () => { },
            child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<OutlinedButton>()));
    }
}
