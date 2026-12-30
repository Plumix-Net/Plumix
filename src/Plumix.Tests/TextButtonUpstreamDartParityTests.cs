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

// Dart parity source: material_ui/test/text_button_test.dart (material_ui 1.14.0)
// The Material 3 Expressive tests are ported in TextButtonM3EDartParityTests.
// Tests whose body is the same as in elevated_button_test.dart are ported once, in
// ElevatedButtonUpstreamDartParityTests:
// the code under test is the shared ButtonStyleButton.

[Collection(SchedulerTestCollection.Name)]
public sealed class TextButtonUpstreamDartParityTests : UpstreamDartTestBase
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

    [Fact(DisplayName = "TextButton, TextButton.icon defaults")]
    public void TextButtonTextButtonIconDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);
        bool material3 = theme.UseMaterial3;

        // Enabled TextButton
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new TextButton(onPressed: () => { }, child: new Text("button")))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<TextButton>(),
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
                ? new StadiumBorder()
                : new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4))),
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

        Offset center = tester.GetCenter(Find.ByType<TextButton>());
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
        material = tester.Widget<Material.Material>(buttonMaterial);
        // No change vs enabled and not pressed.
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(material3 ? MaterialColors.Transparent : new Color(0xff000000), material.ShadowColor);
        Assert.Equal(
            material3
                ? new StadiumBorder()
                : new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4))),
            material.Shape);
        Assert.Equal(colorScheme.Primary, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        // Enabled TextButton.icon
        Key iconButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: TextButton.Icon(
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
                ? new StadiumBorder()
                : new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4))),
            material.Shape);
        Assert.Equal(colorScheme.Primary, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        // Disabled TextButton
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new TextButton(onPressed: null, child: new Text("button")))));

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
                ? new StadiumBorder()
                : new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4))),
            material.Shape);
        Assert.Equal(colorScheme.OnSurface.WithOpacity(0.38), material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);
    }

    [Fact(DisplayName = "Default TextButton meets a11y contrast guidelines")]
    public void DefaultTextButtonMeetsA11yContrastGuidelines()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();

        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: new TextButton(
                onPressed: () => { },
                focusNode: focusNode,
                child: new Text("TextButton"))))));

        // Default, not disabled.
        // textContrastGuideline: needs rasterized text, not checked here.

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<TextButton>());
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
        gesture.RemovePointer();

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        // textContrastGuideline: needs rasterized text, not checked here.

        focusNode.Dispose();
    }

    [Fact(DisplayName = "TextButton with colored theme meets a11y contrast guidelines")]
    public void TextButtonWithColoredThemeMeetsA11yContrastGuidelines()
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

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new TextButtonTheme(
            data: new TextButtonThemeData(
                style: new ButtonStyle(ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(GetTextColor))),
            child: new Builder(builder: _ =>
            {
                return new TextButton(onPressed: () => { }, focusNode: focusNode, child: new Text("TextButton"));
            }))))));

        // Default, not disabled.
        // textContrastGuideline: needs rasterized text, not checked here.

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        // textContrastGuideline: needs rasterized text, not checked here.

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<TextButton>());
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

    [Fact(DisplayName = "TextButton default overlayColor resolves pressed state")]
    public void TextButtonDefaultOverlayColorResolvesPressedState()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new Builder(builder: _ =>
            {
                return new TextButton(onPressed: () => { }, focusNode: focusNode, child: new Text("TextButton"));
            })))));

        RenderObject OverlayColor()
        {
            return tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        }

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<TextButton>());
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

    [Fact(DisplayName = "TextButton uses stateful color for text color in different states")]
    public void TextButtonUsesStatefulColorForTextColorInDifferentStates()
    {
        using FrameworkDartTester tester = CreateTester();
        string buttonText = "TextButton";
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

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new TextButton(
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
        Offset center = tester.GetCenter(Find.ByType<TextButton>());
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

    [Fact(DisplayName = "TextButton uses stateful color for icon color in different states")]
    public void TextButtonUsesStatefulColorForIconColorInDifferentStates()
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

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: TextButton.Icon(
            style: new ButtonStyle(
                ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(GetTextColor),
                IconColor: WidgetStateProperty<Color?>.ResolveWith(GetTextColor)),
            key: buttonKey,
            icon: new Icon(Icons.Add),
            label: new Text("TextButton"),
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

    [Fact(DisplayName = "Does TextButton work with hover")]
    public void DoesTextButtonWorkWithHover()
    {
        using FrameworkDartTester tester = CreateTester();
        var hoverColor = new Color(0xff001122);

        Color? GetOverlayColor(IReadOnlySet<WidgetState> states)
        {
            return states.Contains(WidgetState.Hovered) ? hoverColor : null;
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TextButton(
                style: new ButtonStyle(OverlayColor: WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor)),
                child: new Container(),
                onPressed: () => { })));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<TextButton>()));
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: hoverColor));
    }

    [Fact(DisplayName = "Does TextButton work with focus")]
    public void DoesTextButtonWorkWithFocus()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusColor = new Color(0xff001122);

        Color? GetOverlayColor(IReadOnlySet<WidgetState> states)
        {
            return states.Contains(WidgetState.Focused) ? focusColor : null;
        }

        var focusNode = new FocusNode(debugLabel: "TextButton Node");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TextButton(
                style: new ButtonStyle(OverlayColor: WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor)),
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

    [Fact(DisplayName = "Does TextButton contribute semantics")]
    public void DoesTextButtonContributeSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new TextButton(
                style: new ButtonStyle(MinimumSize: new WidgetStatePropertyAll<Size?>(new Size(88, 36))),
                onPressed: () => { },
                child: new Text("ABC")))));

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

    [Fact(DisplayName = "Does TextButton scale with font scale changes")]
    public void DoesTextButtonScaleWithFontScaleChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Center(child: new TextButton(onPressed: () => { }, child: new Text("ABC")))))));

        Assert.Equal(new Size(64.0, 48.0), tester.GetSize(Find.ByType<TextButton>()));
        Assert.Equal(new Size(42.0, 14.0), tester.GetSize(Find.ByType<Text>()));

        // textScaleFactor expands text, but not button.
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: MediaQuery.WithClampedTextScaling(
                    minScaleFactor: 1.25,
                    maxScaleFactor: 1.25,
                    child: new Center(child: new TextButton(onPressed: () => { }, child: new Text("ABC")))))));

        var textButtonSize = new Size(68.5, 48.0);
        var textSize = new Size(52.5, 18.0);
        Assert.Equal(textButtonSize, tester.GetSize(Find.ByType<TextButton>()));
        Assert.Equal(textSize, tester.GetSize(Find.ByType<Text>()));

        // Set text scale large enough to expand text and button.
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: MediaQuery.WithClampedTextScaling(
                    minScaleFactor: 3.0,
                    maxScaleFactor: 3.0,
                    child: new Center(child: new TextButton(onPressed: () => { }, child: new Text("ABC")))))));

        Assert.Equal(new Size(134.0, 48.0), tester.GetSize(Find.ByType<TextButton>()));
        Assert.Equal(new Size(126.0, 42.0), tester.GetSize(Find.ByType<Text>()));
    }

    [Fact(DisplayName = "TextButton size is configurable by ThemeData.materialTapTargetSize")]
    public void TextButtonSizeIsConfigurableByThemeDataMaterialTapTargetSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(MaterialTapTargetSize tapTargetSize, Key key)
        {
            return new Theme(
                data: new ThemeData(useMaterial3: false, materialTapTargetSize: tapTargetSize),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new TextButton(
                        key: key,
                        style: TextButton.StyleFrom(minimumSize: new Size(64, 36)),
                        child: new SizedBox(width: 50.0, height: 8.0),
                        onPressed: () => { }))));
        }

        Key key1 = new UniqueKey();
        tester.PumpWidget(BuildFrame(MaterialTapTargetSize.Padded, key1));
        Assert.Equal(new Size(66.0, 48.0), tester.GetSize(Find.ByKey(key1)));

        Key key2 = new UniqueKey();
        tester.PumpWidget(BuildFrame(MaterialTapTargetSize.ShrinkWrap, key2));
        Assert.Equal(new Size(66.0, 36.0), tester.GetSize(Find.ByKey(key2)));
    }

    [Fact(DisplayName = "TextButton response doesn't hover when disabled")]
    public void TextButtonResponseDoesnTHoverWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTouch;
        var focusNode = new FocusNode(debugLabel: "TextButton Focus");
        var childKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        bool hovering = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: SizedBox.Square(
                dimension: 100.0,
                child: new TextButton(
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
                dimension: 100.0,
                child: new TextButton(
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

    [Fact(DisplayName = "TextButton responds to density changes.")]
    public void TextButtonRespondsToDensityChanges()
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
                    child: new Center(child: new TextButton(
                        style: new ButtonStyle(VisualDensity: visualDensity),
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
        Assert.Equal(new Size(116, 116), box.Size);
        Assert.Equal(Rect.FromLTRB(350, 250, 450, 350), childRect);

        BuildTest(new VisualDensity(horizontal: 3.0, vertical: 3.0));
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(140, 140), box.Size);
        Assert.Equal(Rect.FromLTRB(350, 250, 450, 350), childRect);

        BuildTest(new VisualDensity(horizontal: -3.0, vertical: -3.0));
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(116, 100), box.Size);
        Assert.Equal(Rect.FromLTRB(350, 250, 450, 350), childRect);

        BuildTest(VisualDensity.Standard, useText: true);
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(72, 48), box.Size);
        Assert.Equal(Rect.FromLTRB(372.0, 293.0, 428.0, 307.0), childRect);

        BuildTest(new VisualDensity(horizontal: 3.0, vertical: 3.0), useText: true);
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(96, 60), box.Size);
        Assert.Equal(Rect.FromLTRB(372.0, 293.0, 428.0, 307.0), childRect);

        BuildTest(new VisualDensity(horizontal: -3.0, vertical: -3.0), useText: true);
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(72, 36), box.Size);
        Assert.Equal(Rect.FromLTRB(372.0, 293.0, 428.0, 307.0), childRect);
    }

    private static readonly ValueKey<string> ButtonKey = new("button");

    private static readonly ValueKey<string> LabelKey = new("label");

    private static readonly ValueKey<string> IconKey = new("icon");

    private static readonly List<double> TextScaleFactorOptions = [0.5, 1.0, 1.25, 1.5, 2.0, 2.5, 3.0, 4.0];

    private static readonly List<TextDirection> TextDirectionOptions = [TextDirection.Ltr, TextDirection.Rtl];

    private static readonly List<Widget?> IconOptions = [null, new Icon(Icons.Add, size: 18, key: IconKey)];

    private static readonly Dictionary<double, double> PaddingVertical = new Dictionary<double, double>
    {
        [0.5] = 8,
        [1.0] = 8,
        [1.25] = 6,
        [1.5] = 4,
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

    private static readonly Dictionary<double, double> TextPaddingWithoutIconHorizontal = new Dictionary<double, double>
    {
        [0.5] = 8,
        [1.0] = 8,
        [1.25] = 8,
        [1.5] = 8,
        [2.0] = 8,
        [2.5] = 6,
        [3.0] = 4,
        [4.0] = 4
    };

    private static readonly Dictionary<double, double> TextPaddingWithIconHorizontal = new Dictionary<double, double>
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

    [Fact(DisplayName = "TextButton padding for every text scale, with and without an icon, in LTR and RTL")]
    public void TextButtonPaddingForEveryTextScaleWithAndWithoutAnIconInLtrAndRtl()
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
                            textButtonTheme: new TextButtonThemeData(style: TextButton.StyleFrom(minimumSize: new Size(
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
                                        ? new TextButton(
                                            key: ButtonKey,
                                            onPressed: () => { },
                                            child: new Text("button", key: LabelKey))
                                        : TextButton.Icon(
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

                    double expectedPaddingStart = icon is not null
                        ? TextPaddingWithIconHorizontal[textScaleFactor]
                        : TextPaddingWithoutIconHorizontal[textScaleFactor];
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
                return new Scaffold(body: new Center(child: new TextButton(
                    onPressed: () => { },
                    child: new Text("text"))));
            })));

        Padding paddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByType<TextButton>(),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 8), paddingWidget.Insets);
    }

    [Fact(DisplayName = "M3 TextButton has correct default padding")]
    public void M3TextButtonHasCorrectDefaultPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: new TextButton(
                key: key,
                onPressed: () => { },
                child: new Text("TextButton"))))));

        Padding paddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByKey(key),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.Symmetric(horizontal: 12, vertical: 8), paddingWidget.Insets);
    }

    [Fact(DisplayName = "M3 TextButton.icon has correct default padding")]
    public void M3TextButtonIconHasCorrectDefaultPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: TextButton.Icon(
                key: key,
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("TextButton"))))));

        Padding paddingWidget = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByKey(key),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsetsDirectional.FromSTEB(12, 8, 16, 8), paddingWidget.Insets);
    }

    [Theory(DisplayName = "TextButton uses InkSparkle only for Android non-web when useMaterial3 is true")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TextButtonUsesInkSparkleOnlyForAndroidNonWebWhenUseMaterial3IsTrue(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new TextButton(onPressed: () => { }, child: new Text("button")))));

        InkWell buttonInkWell = tester.Widget<InkWell>(Find.Descendant(
            of: Find.ByType<TextButton>(),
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

    [Theory(DisplayName = "TextButton uses InkRipple when useMaterial3 is false")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void TextButtonUsesInkRippleWhenUseMaterial3IsFalse(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData(useMaterial3: false);

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new TextButton(onPressed: () => { }, child: new Text("button")))));

        InkWell buttonInkWell = tester.Widget<InkWell>(Find.Descendant(
            of: Find.ByType<TextButton>(),
            matching: Find.ByType<InkWell>()));
        Assert.Equal(InkRipple.SplashFactory, buttonInkWell.SplashFactory);
    }

    [Fact(DisplayName = "TextButton maximumSize")]
    public void TextButtonMaximumSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key0 = new UniqueKey();
        Key key1 = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Center(child: new Column(
                mainAxisSize: MainAxisSize.Min,
                children: [
                    new TextButton(
                        key: key0,
                        style: TextButton.StyleFrom(minimumSize: new Size(24, 36), maximumSize: Size.FromWidth(64)),
                        onPressed: () => { },
                        child: new Text("A B C D E F G H I J K L M N O P")),
                    TextButton.Icon(
                        key: key1,
                        style: TextButton.StyleFrom(minimumSize: new Size(24, 36), maximumSize: Size.FromWidth(104)),
                        onPressed: () => { },
                        icon: new Container(color: MaterialColors.Red, width: 32, height: 32),
                        label: new Text("A B C D E F G H I J K L M N O P"))
                ])))));

        Assert.Equal(new Size(64.0, 128.0), tester.GetSize(Find.ByKey(key0)));
        Assert.Equal(new Size(104.0, 128.0), tester.GetSize(Find.ByKey(key1)));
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
            ? new TextButton(statesController: controller, onPressed: () => { }, child: new Text("button"))
            : TextButton.Icon(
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
            ? new TextButton(statesController: controller, onPressed: null, child: new Text("button"))
            : TextButton.Icon(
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

    [Fact(DisplayName = "TextButton statesController")]
    public void TextButtonStatesController()
    {
        using FrameworkDartTester tester = CreateTester();
        TestStatesController(null, tester);
    }

    [Fact(DisplayName = "icon color can be different from the text color")]
    public void IconColorCanBeDifferentFromTheTextColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Key iconButtonKey = new UniqueKey();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: TextButton.Icon(
                key: iconButtonKey,
                style: TextButton.StyleFrom(iconColor: MaterialColors.Red),
                icon: new Icon(Icons.Add),
                onPressed: () => { },
                label: new Text("button")))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByKey(iconButtonKey),
            matching: Find.ByType<Material.Material>());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(colorScheme.Primary, material.TextStyle!.Color);

        Assert.Equal(MaterialColors.Red, IconStyle(tester, Icons.Add).Color);

        // disabled button
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: TextButton.Icon(
                key: iconButtonKey,
                style: TextButton.StyleFrom(iconColor: MaterialColors.Red, disabledIconColor: MaterialColors.Blue),
                icon: new Icon(Icons.Add),
                onPressed: null,
                label: new Text("button")))));
        tester.PumpAndSettle();

        buttonMaterial = Find.Descendant(of: Find.ByKey(iconButtonKey), matching: Find.ByType<Material.Material>());

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(colorScheme.OnSurface.WithOpacity(0.38), material.TextStyle!.Color);
        Assert.Equal(MaterialColors.Blue, IconStyle(tester, Icons.Add).Color);
    }

    [Fact(DisplayName = "TextButton.styleFrom doesn't throw exception on passing only one cursor")]
    public void TextButtonStyleFromDoesnTThrowExceptionOnPassingOnlyOneCursor()
    {
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/118071.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TextButton(
                style: TextButton.StyleFrom(enabledMouseCursor: SystemMouseCursors.Text),
                onPressed: () => { },
                child: new Text("button"))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "TextButton backgroundBuilder and foregroundBuilder")]
    public void TextButtonBackgroundBuilderAndForegroundBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0xFF000011);
        var foregroundColor = new Color(0xFF000022);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TextButton(
                style: TextButton.StyleFrom(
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

        Finder decorations = Find.Descendant(of: Find.ByType<TextButton>(), matching: Find.ByType<DecoratedBox>());

        Assert.Equal(backgroundColor, BoxDecorationOf(decorations.At(0)).Color);
        Assert.Equal(foregroundColor, BoxDecorationOf(decorations.At(1)).Color);

        Text TextChildOf(Finder finder)
        {
            return tester.Widget<Text>(Find.Descendant(of: finder, matching: Find.ByType<Text>()));
        }

        Assert.Equal("button", TextChildOf(decorations.At(0)).Data);
        Assert.Equal("button", TextChildOf(decorations.At(1)).Data);
    }

    [Fact(DisplayName = "TextButton styleFrom backgroundColor special case")]
    public void TextButtonStyleFromBackgroundColorSpecialCase()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for an internal Google issue: b/323399158
        var backgroundColor = new Color(0xFF000022);

        Widget BuildFrame(Action? onPressed = null)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new TextButton(
                    style: TextButton.StyleFrom(backgroundColor: backgroundColor),
                    onPressed: () => { },
                    child: new Text("button")));
        }

        tester.PumpWidget(BuildFrame(onPressed: () => { })); // enabled
        Material.Material material = tester.Widget<Material.Material>(Find.Descendant(
            of: Find.ByType<TextButton>(),
            matching: Find.ByType<Material.Material>()));
        Assert.Equal(backgroundColor, material.Color);

        tester.PumpWidget(BuildFrame()); // onPressed: null - disabled
        Assert.Equal(backgroundColor, material.Color);
    }

    [Fact(DisplayName = "Default TextButton icon alignment")]
    public void DefaultTextButtonIconAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildWidget(TextDirection textDirection)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: textDirection,
                child: new Center(child: TextButton.Icon(
                    onPressed: () => { },
                    icon: new Icon(Icons.Add),
                    label: new Text("button")))));
        }

        // Test default iconAlignment when textDirection is ltr.
        tester.PumpWidget(BuildWidget(textDirection: TextDirection.Ltr));

        Offset buttonTopLeft = tester.GetTopLeft(Find.ByType<Material.Material>().Last);
        Offset iconTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Add));

        // The icon is aligned to the left of the button.
        Assert.Equal(iconTopLeft.Dx - 12.0, buttonTopLeft.Dx); // 12.0 - padding between icon and button edge.

        // Test default iconAlignment when textDirection is rtl.
        tester.PumpWidget(BuildWidget(textDirection: TextDirection.Rtl));

        Offset buttonTopRight = tester.GetTopRight(Find.ByType<Material.Material>().Last);
        Offset iconTopRight = tester.GetTopRight(Find.ByIcon(Icons.Add));

        // The icon is aligned to the right of the button.
        Assert.Equal(iconTopRight.Dx + 12.0, buttonTopRight.Dx); // 12.0 - padding between icon and button edge.
    }

    [Fact(DisplayName = "TextButton icon alignment can be customized")]
    public void TextButtonIconAlignmentCanBeCustomized()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildWidget(TextDirection textDirection, IconAlignment iconAlignment)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: textDirection,
                child: new Center(child: TextButton.Icon(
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
        Assert.Equal(iconTopLeft.Dx - 12.0, buttonTopLeft.Dx); // 12.0 - padding between icon and button edge.

        // Test iconAlignment when textDirection is ltr.
        tester.PumpWidget(BuildWidget(textDirection: TextDirection.Ltr, iconAlignment: IconAlignment.End));

        Offset buttonTopRight = tester.GetTopRight(Find.ByType<Material.Material>().Last);
        Offset iconTopRight = tester.GetTopRight(Find.ByIcon(Icons.Add));

        // The icon is aligned to the right of the button.
        Assert.Equal(iconTopRight.Dx + 16.0, buttonTopRight.Dx); // 16.0 - padding between icon and button edge.

        // Test iconAlignment when textDirection is rtl.
        tester.PumpWidget(BuildWidget(textDirection: TextDirection.Rtl, iconAlignment: IconAlignment.Start));

        buttonTopRight = tester.GetTopRight(Find.ByType<Material.Material>().Last);
        iconTopRight = tester.GetTopRight(Find.ByIcon(Icons.Add));

        // The icon is aligned to the right of the button.
        Assert.Equal(iconTopRight.Dx + 12.0, buttonTopRight.Dx); // 12.0 - padding between icon and button edge.

        // Test iconAlignment when textDirection is rtl.
        tester.PumpWidget(BuildWidget(textDirection: TextDirection.Rtl, iconAlignment: IconAlignment.End));

        buttonTopLeft = tester.GetTopLeft(Find.ByType<Material.Material>().Last);
        iconTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Add));

        // The icon is aligned to the left of the button.
        Assert.Equal(iconTopLeft.Dx - 16.0, buttonTopLeft.Dx); // 16.0 - padding between icon and button edge.
    }

    [Fact(DisplayName = "TextButton icon alignment respects ButtonStyle.iconAlignment")]
    public void TextButtonIconAlignmentRespectsButtonStyleIconAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildButton(IconAlignment? iconAlignment = null)
        {
            return new MaterialApp(home: new Center(child: TextButton.Icon(
                style: new ButtonStyle(IconAlignment: iconAlignment),
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("button"))));
        }

        tester.PumpWidget(BuildButton());

        Offset buttonTopLeft = tester.GetTopLeft(Find.ByType<Material.Material>().Last);
        Offset iconTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Add));

        Assert.Equal(iconTopLeft.Dx - 12.0, buttonTopLeft.Dx);

        tester.PumpWidget(BuildButton(iconAlignment: IconAlignment.End));

        Offset buttonTopRight = tester.GetTopRight(Find.ByType<Material.Material>().Last);
        Offset iconTopRight = tester.GetTopRight(Find.ByIcon(Icons.Add));

        Assert.Equal(iconTopRight.Dx + 16.0, buttonTopRight.Dx);
    }

    [Fact(DisplayName = "treats a hovering stylus like a mouse")]
    public void TreatsAHoveringStylusLikeAMouse()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var theme = new ThemeData();
        bool hasBeenHovered = false;

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new Builder(builder: _ =>
            {
                return new TextButton(
                    onPressed: () => { },
                    onHover: _ =>
                    {
                        hasBeenHovered = true;
                    },
                    focusNode: focusNode,
                    child: new Text("TextButton"));
            })))));

        RenderObject OverlayColor()
        {
            return tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        }

        Offset center = tester.GetCenter(Find.ByType<TextButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Stylus);
        gesture.AddPointer();
        tester.PumpAndSettle();

        Assert.False(hasBeenHovered);

        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.Primary.WithOpacity(0.08)));
        Assert.True(hasBeenHovered);
    }

    // Regression test for https://github.com/flutter/flutter/issues/173944.
    [Fact(DisplayName = "TextButton.icon does not lose focus when icon is nullified")]
    public void TextButtonIconDoesNotLoseFocusWhenIconIsNullified()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildTextButton(Widget? icon)
        {
            return new MaterialApp(home: new Center(child: TextButton.Icon(
                onPressed: () => { },
                icon: icon,
                label: new Text("button"))));
        }

        // Build once with an icon.
        tester.PumpWidget(BuildTextButton(icon: new Icon(Icons.Abc)));

        FocusNode GetButtonFocusNode()
        {
            return Focus.Of(tester.Element(Find.Text("button")));
        }

        GetButtonFocusNode().RequestFocus();
        tester.PumpAndSettle();
        Assert.True(GetButtonFocusNode().HasFocus);

        // Rebuild without icon.
        tester.PumpWidget(BuildTextButton(icon: null));

        // The button should still be focused.
        Assert.True(GetButtonFocusNode().HasFocus);
    }

    [Fact(DisplayName = "TextButton.defaultStyle produces a ButtonStyle with appropriate non-null values")]
    public void TextButtonDefaultStyleProducesAButtonStyleWithAppropriateNonNullValues()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);

        var button = new TextButton(onPressed: () => { }, child: new Text("button"));
        BuildContext? capturedContext = null;
        // Enabled TextButton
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

    [Fact(DisplayName = "TextButton.defaultStyle with an icon produces a ButtonStyle with appropriate non-null values")]
    public void TextButtonDefaultStyleWithAnIconProducesAButtonStyleWithAppropriateNonNullValues()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);

        var button = TextButton.Icon(onPressed: () => { }, icon: new SizedBox(), label: new Text("button"));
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

    [Fact(DisplayName = "TextButton.icon produces the correct widgets when icon is null")]
    public void TextButtonIconProducesTheCorrectWidgetsWhenIconIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);
        Key iconButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: TextButton.Icon(
                key: iconButtonKey,
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("label")))));

        Finds.OneWidget(Find.ByIcon(Icons.Add));
        Finds.OneWidget(Find.Text("label"));

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: TextButton.Icon(
                key: iconButtonKey,
                onPressed: () => { },
                label: new Text("label")))));

        Finds.Nothing(Find.ByIcon(Icons.Add));
        Finds.OneWidget(Find.Text("label"));
    }

    [Fact(DisplayName = "TextButton onPressed and onLongPress callbacks are correctly called when non-null")]
    public void TextButtonOnPressedAndOnLongPressCallbacksAreCorrectlyCalledWhenNonNull()
    {
        using FrameworkDartTester tester = CreateTester();
        bool wasPressed = default;
        Finder textButton = null!;

        Widget BuildFrame(Action? onPressed = null, Action? onLongPress = null)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new TextButton(onPressed: onPressed, onLongPress: onLongPress, child: new Text("button")));
        }

        // onPressed not null, onLongPress null.
        wasPressed = false;
        tester.PumpWidget(BuildFrame(onPressed: () =>
        {
            wasPressed = true;
        }));
        textButton = Find.ByType<TextButton>();
        Assert.True(tester.Widget<TextButton>(textButton).Enabled);
        tester.Tap(textButton);
        Assert.True(wasPressed);

        // onPressed null, onLongPress not null.
        wasPressed = false;
        tester.PumpWidget(BuildFrame(onLongPress: () =>
        {
            wasPressed = true;
        }));
        textButton = Find.ByType<TextButton>();
        Assert.True(tester.Widget<TextButton>(textButton).Enabled);
        tester.LongPress(textButton);
        Assert.True(wasPressed);

        // onPressed null, onLongPress null.
        tester.PumpWidget(BuildFrame());
        textButton = Find.ByType<TextButton>();
        Assert.False(tester.Widget<TextButton>(textButton).Enabled);
    }

    [Fact(DisplayName = "TextButton onPressed and onLongPress callbacks are distinctly recognized")]
    public void TextButtonOnPressedAndOnLongPressCallbacksAreDistinctlyRecognized()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didPressButton = false;
        bool didLongPressButton = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TextButton(
                onPressed: () =>
                {
                    didPressButton = true;
                },
                onLongPress: () =>
                {
                    didLongPressButton = true;
                },
                child: new Text("button"))));

        Finder textButton = Find.ByType<TextButton>();
        Assert.True(tester.Widget<TextButton>(textButton).Enabled);

        Assert.False(didPressButton);
        tester.Tap(textButton);
        Assert.True(didPressButton);

        Assert.False(didLongPressButton);
        tester.LongPress(textButton);
        Assert.True(didLongPressButton);
    }

    [Fact(DisplayName = "disabled and hovered TextButton responds to mouse-exit")]
    public void DisabledAndHoveredTextButtonRespondsToMouseExit()
    {
        using FrameworkDartTester tester = CreateTester();
        int onHoverCount = 0;
        bool hover = default;

        Widget BuildFrame(bool enabled)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: SizedBox.Square(
                    dimension: 100.0,
                    child: new TextButton(
                        onPressed: enabled ? () => { } : null,
                        onHover: value =>
                        {
                            onHoverCount += 1;
                            hover = value;
                        },
                        child: new Text("TextButton")))));
        }

        tester.PumpWidget(BuildFrame(enabled: true));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();

        gesture.MoveTo(tester.GetCenter(Find.ByType<TextButton>()));
        tester.PumpAndSettle();
        Assert.Equal(1, onHoverCount);
        Assert.True(hover);

        tester.PumpWidget(BuildFrame(enabled: false));
        tester.PumpAndSettle();
        gesture.MoveTo(Offset.Zero);
        // Even though the TextButton has been disabled, the mouse-exit still
        // causes onHover(false) to be called.
        Assert.Equal(2, onHoverCount);
        Assert.False(hover);

        gesture.MoveTo(tester.GetCenter(Find.ByType<TextButton>()));
        tester.PumpAndSettle();
        // We no longer see hover events because the TextButton is disabled
        // and it's no longer in the "hovering" state.
        Assert.Equal(2, onHoverCount);
        Assert.False(hover);

        tester.PumpWidget(BuildFrame(enabled: true));
        tester.PumpAndSettle();
        // The TextButton was enabled while it contained the mouse, however
        // we do not call onHover() because it may call setState().
        Assert.Equal(2, onHoverCount);
        Assert.False(hover);

        gesture.MoveTo(tester.GetCenter(Find.ByType<TextButton>()) - new Offset(1, 1));
        tester.PumpAndSettle();
        // Moving the mouse a little within the TextButton doesn't change anything.
        Assert.Equal(2, onHoverCount);
        Assert.False(hover);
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
                        $"TextButton, text scale {textScaleFactor}",
                        ..(icon is not null ? (IEnumerable<string>)["with icon"] : []),
                        ..(textDirection == TextDirection.Rtl ? (IEnumerable<string>)["RTL"] : [])
                    ]));
                    using FrameworkDartTester tester = CreateTester();
                    tester.PumpWidget(new MaterialApp(
                        theme: new ThemeData(
                            useMaterial3: false,
                            colorScheme: ColorScheme.Light(),
                            textButtonTheme: new TextButtonThemeData(style: TextButton.StyleFrom(minimumSize: new Size(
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
                                        ? new TextButton(
                                            key: ButtonKey,
                                            onPressed: () => { },
                                            child: new Text("button", key: LabelKey))
                                        : TextButton.Icon(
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

                    double expectedPaddingStart = icon is not null
                        ? TextPaddingWithIconHorizontal[textScaleFactor]
                        : TextPaddingWithoutIconHorizontal[textScaleFactor];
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

    [Fact(DisplayName = "TextButton with NoSplash splashFactory paints nothing")]
    public void TextButtonWithNoSplashSplashFactoryPaintsNothing()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(InteractiveInkFeatureFactory? splashFactory = null)
        {
            return new MaterialApp(home: new Scaffold(body: new Center(child: new TextButton(
                style: TextButton.StyleFrom(splashFactory: splashFactory),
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

    [DebugOnlyFact(DisplayName = "TextButton changes mouse cursor when hovered")]
    public void TextButtonChangesMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new TextButton(
                    style: TextButton.StyleFrom(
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
                child: new TextButton(
                    style: TextButton.StyleFrom(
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
                child: new TextButton(onPressed: () => { }, child: new Text("button")))));

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            ActiveCursor(gesture));

        // Test default cursor when disabled
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new TextButton(onPressed: null, child: new Text("button")))));

        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "TextButton in SelectionArea changes mouse cursor when hovered")]
    public void TextButtonInSelectionAreaChangesMouseCursorWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/104595.
        tester.PumpWidget(new MaterialApp(home: new SelectionArea(child: new TextButton(
            style: TextButton.StyleFrom(
                enabledMouseCursor: SystemMouseCursors.Click,
                disabledMouseCursor: SystemMouseCursors.Grab),
            onPressed: () => { },
            child: new Text("button")))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<Text>()));

        tester.Pump();

        Assert.Equal(SystemMouseCursors.Click, ActiveCursor(gesture));
    }

    // Regression test for https://github.com/flutter/flutter/issues/162839.
    [Fact(DisplayName = "TextButton icon uses provided foregroundColor over default icon color")]
    public void TextButtonIconUsesProvidedForegroundColorOverDefaultIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var foregroundColor = new Color(0xFFFF1234);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: TextButton.Icon(
            style: TextButton.StyleFrom(foregroundColor: foregroundColor),
            onPressed: () => { },
            icon: new Icon(Icons.Add),
            label: new Text("Button"))))));
        Assert.Equal(foregroundColor, IconStyle(tester, Icons.Add).Color);
    }

    [Fact(DisplayName = "TextButton does not crash at zero area")]
    public void TextButtonDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new TextButton(
            onPressed: () => { },
            child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<TextButton>()));
    }
}
