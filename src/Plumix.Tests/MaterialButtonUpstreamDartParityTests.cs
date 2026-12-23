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

// Dart parity source: material_ui/test/material_button_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class MaterialButtonUpstreamDartParityTests : UpstreamDartTestBase
{
    private void SetUp1()
    {
        SemanticsNode.DebugResetSemanticsIdCounter();
    }

    [Fact(DisplayName = "MaterialButton defaults")]
    public void MaterialButtonDefaults()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Finder rawButtonMaterial = Find.Descendant(
            of: Find.ByType<MaterialButton>(),
            matching: Find.ByType<Material.Material>());

        // Enabled MaterialButton
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MaterialButton(onPressed: () => { }, child: new Text("button")))));
        Material.Material material = tester.Widget<Material.Material>(rawButtonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.True(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Null(material.Color);
        Assert.Equal(2.0, material.Elevation);
        Assert.Null(material.ShadowColor);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(2.0))),
            material.Shape);
        Assert.Equal(new Color(0xdd000000), material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Transparency, material.Type);

        Offset center = tester.GetCenter(Find.ByType<MaterialButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        // Only elevation changes when enabled and pressed.
        material = tester.Widget<Material.Material>(rawButtonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.True(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Null(material.Color);
        Assert.Equal(8.0, material.Elevation);
        Assert.Null(material.ShadowColor);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(2.0))),
            material.Shape);
        Assert.Equal(new Color(0xdd000000), material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Transparency, material.Type);

        // Disabled MaterialButton
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MaterialButton(onPressed: null, child: new Text("button")))));
        material = tester.Widget<Material.Material>(rawButtonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.True(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Null(material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Null(material.ShadowColor);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(2.0))),
            material.Shape);
        Assert.Equal(new Color(0x61000000), material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Transparency, material.Type);

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Does MaterialButton work with hover")]
    public void DoesMaterialButtonWorkWithHover()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var hoverColor = new Color(0xff001122);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MaterialButton(hoverColor: hoverColor, onPressed: () => { }, child: new Text("button"))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<MaterialButton>()));
        tester.PumpAndSettle();

        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: hoverColor));
    }

    [Fact(DisplayName = "Does MaterialButton work with focus")]
    public void DoesMaterialButtonWorkWithFocus()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusColor = new Color(0xff001122);

        var focusNode = new FocusNode(debugLabel: "MaterialButton Node");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MaterialButton(
                focusColor: focusColor,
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

    [Fact(DisplayName = "MaterialButton elevation and colors have proper precedence")]
    public void MaterialButtonElevationAndColorsHaveProperPrecedence()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        double elevation = 10.0;
        double focusElevation = 11.0;
        double hoverElevation = 12.0;
        double highlightElevation = 13.0;
        var focusColor = new Color(0xff001122);
        var hoverColor = new Color(0xff112233);
        var highlightColor = new Color(0xff223344);

        Finder rawButtonMaterial = Find.Descendant(
            of: Find.ByType<MaterialButton>(),
            matching: Find.ByType<Material.Material>());

        var focusNode = new FocusNode(debugLabel: "MaterialButton Node");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MaterialButton(
                focusColor: focusColor,
                hoverColor: hoverColor,
                highlightColor: highlightColor,
                elevation: elevation,
                focusElevation: focusElevation,
                hoverElevation: hoverElevation,
                highlightElevation: highlightElevation,
                focusNode: focusNode,
                onPressed: () => { },
                child: new Text("button"))));
        tester.PumpAndSettle();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        // Base elevation
        Material.Material material = tester.Widget<Material.Material>(rawButtonMaterial);
        Assert.Equal(elevation, material.Elevation);

        // Focus elevation overrides base
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        material = tester.Widget<Material.Material>(rawButtonMaterial);
        RenderObject inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: focusColor));
        Assert.True(focusNode.HasPrimaryFocus);
        Assert.Equal(focusElevation, material.Elevation);

        // Hover elevation overrides focus
        TestGesture? gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<MaterialButton>()));
        tester.PumpAndSettle();
        material = tester.Widget<Material.Material>(rawButtonMaterial);
        inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints
                .Rect(color: focusColor)
                .Rect(color: hoverColor));
        Assert.Equal(hoverElevation, material.Elevation);
        gesture.RemovePointer();
        gesture = null;

        // Highlight elevation overrides hover
        TestGesture gesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByType<MaterialButton>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        material = tester.Widget<Material.Material>(rawButtonMaterial);
        inkFeatures = tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        PaintAssert.Paints(
            inkFeatures,
            PaintPattern.Paints
                .Rect(color: focusColor)
                .Rect(color: highlightColor));
        Assert.Equal(highlightElevation, material.Elevation);
        gesture2.Up();

        focusNode.Dispose();
    }

    [Fact(DisplayName = "MaterialButton's disabledColor takes precedence over its default disabled color.")]
    public void MaterialButtonSDisabledColorTakesPrecedenceOverItsDefaultDisabledColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/30012.
        Finder rawButtonMaterial = Find.Descendant(
            of: Find.ByType<MaterialButton>(),
            matching: Find.ByType<Material.Material>());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MaterialButton(
                disabledColor: new Color(0xff00ff00),
                onPressed: null,
                child: new Text("button"))));

        Material.Material material = tester.Widget<Material.Material>(rawButtonMaterial);
        Assert.Equal(new Color(0xff00ff00), material.Color);
    }

    [Fact(DisplayName = "Default MaterialButton meets a11y contrast guidelines")]
    public void DefaultMaterialButtonMeetsA11yContrastGuidelines()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new MaterialButton(
            child: new Text("MaterialButton"),
            onPressed: () => { })))));

        // Default, not disabled.
        // textContrastGuideline: needs rasterized text, not checked here.

        // Highlighted (pressed).
        Offset center = tester.GetCenter(Find.ByType<MaterialButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // Start the splash and highlight animations.
        tester.Pump(Ms(800)); // Wait for splash and highlight to be well under way.
        // textContrastGuideline: needs rasterized text, not checked here.

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "MaterialButton gets focus when autofocus is set.")]
    public void MaterialButtonGetsFocusWhenAutofocusIsSet()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "MaterialButton");
        tester.PumpWidget(new MaterialApp(home: new Center(child: new MaterialButton(
            focusNode: focusNode,
            onPressed: () => { },
            child: new Container(width: 100, height: 100, color: new Color(0xffff0000))))));

        tester.Pump();
        Assert.False(focusNode.HasPrimaryFocus);

        tester.PumpWidget(new MaterialApp(home: new Center(child: new MaterialButton(
            autofocus: true,
            focusNode: focusNode,
            onPressed: () => { },
            child: new Container(width: 100, height: 100, color: new Color(0xffff0000))))));

        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        focusNode.Dispose();
    }

    [Fact(DisplayName = "MaterialButton onPressed and onLongPress callbacks are correctly called when non-null")]
    public void MaterialButtonOnPressedAndOnLongPressCallbacksAreCorrectlyCalledWhenNonNull()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool wasPressed = default;
        Finder materialButton = null!;

        Widget BuildFrame(Action? onPressed = null, Action? onLongPress = null)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MaterialButton(onPressed: onPressed, onLongPress: onLongPress, child: new Text("button")));
        }

        // onPressed not null, onLongPress null.
        wasPressed = false;
        tester.PumpWidget(BuildFrame(onPressed: () =>
        {
            wasPressed = true;
        }));
        materialButton = Find.ByType<MaterialButton>();
        Assert.True(tester.Widget<MaterialButton>(materialButton).Enabled);
        tester.Tap(materialButton);
        Assert.True(wasPressed);

        // onPressed null, onLongPress not null.
        wasPressed = false;
        tester.PumpWidget(BuildFrame(onLongPress: () =>
        {
            wasPressed = true;
        }));
        materialButton = Find.ByType<MaterialButton>();
        Assert.True(tester.Widget<MaterialButton>(materialButton).Enabled);
        tester.LongPress(materialButton);
        Assert.True(wasPressed);

        // onPressed null, onLongPress null.
        tester.PumpWidget(BuildFrame());
        materialButton = Find.ByType<MaterialButton>();
        Assert.False(tester.Widget<MaterialButton>(materialButton).Enabled);
    }

    [Fact(DisplayName = "MaterialButton onPressed and onLongPress callbacks are distinctly recognized")]
    public void MaterialButtonOnPressedAndOnLongPressCallbacksAreDistinctlyRecognized()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool didPressButton = false;
        bool didLongPressButton = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MaterialButton(
                onPressed: () =>
                {
                    didPressButton = true;
                },
                onLongPress: () =>
                {
                    didLongPressButton = true;
                },
                child: new Text("button"))));

        Finder materialButton = Find.ByType<MaterialButton>();
        Assert.True(tester.Widget<MaterialButton>(materialButton).Enabled);

        Assert.False(didPressButton);
        tester.Tap(materialButton);
        Assert.True(didPressButton);

        Assert.False(didLongPressButton);
        tester.LongPress(materialButton);
        Assert.True(didLongPressButton);
    }

    [DebugOnlyFact(DisplayName = "MaterialButton changes mouse cursor when hovered")]
    public void MaterialButtonChangesMouseCursorWhenHovered()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new MaterialButton(onPressed: () => { }, mouseCursor: SystemMouseCursors.Text))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);

        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test default cursor
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new MaterialButton(onPressed: () => { }))));

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test default cursor when disabled
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new MaterialButton(onPressed: null))));

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    // This test is very similar to the '...explicit splashColor and highlightColor' test
    // in icon_button_test.dart. If you change this one, you may want to also change that one.
    [Fact(DisplayName = "MaterialButton with explicit splashColor and highlightColor")]
    public void MaterialButtonWithExplicitSplashColorAndHighlightColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var directSplashColor = new Color(0xFF000011);
        var directHighlightColor = new Color(0xFF000011);

        Widget buttonWidget = new Center(child: new MaterialButton(
            splashColor: directSplashColor,
            highlightColor: directHighlightColor,
            onPressed: () => { },
            clipBehavior: Clip.AntiAlias));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Theme(
                data: new ThemeData(useMaterial3: false, materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap),
                child: buttonWidget)));

        Offset center = tester.GetCenter(Find.ByType<MaterialButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start gesture
        tester.Pump(Ms(200)); // wait for splash to be well under way

        // Painter is translated to the center by the Center widget and not
        // the Material widget.
        var expectedClipRect = Rect.FromLTRB(0.0, 0.0, 88.0, 36.0);
        var expectedClipPath = new Plumix.UI.Path();
        expectedClipPath.AddRRect(RRect.FromRectAndRadius(expectedClipRect, Radius.Circular(2.0)));
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<InkWell>())),
            PaintPattern.Paints
                .ClipPath(coversSameAreaAs: expectedClipPath, areaToCompare: expectedClipRect.Inflate(10.0))
                .Circle(color: directSplashColor)
                .Rect(color: directHighlightColor));

        var themeSplashColor1 = new Color(0xFF001100);
        var themeHighlightColor1 = new Color(0xFF001100);

        buttonWidget = new Center(child: new MaterialButton(onPressed: () => { }, clipBehavior: Clip.AntiAlias));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Theme(
                data: new ThemeData(
                    useMaterial3: false,
                    highlightColor: themeHighlightColor1,
                    splashColor: themeSplashColor1,
                    materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap),
                child: buttonWidget)));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<InkWell>())),
            PaintPattern.Paints
                .ClipPath(coversSameAreaAs: expectedClipPath, areaToCompare: expectedClipRect.Inflate(10.0))
                .Circle(color: themeSplashColor1)
                .Rect(color: themeHighlightColor1));

        var themeSplashColor2 = new Color(0xFF002200);
        var themeHighlightColor2 = new Color(0xFF002200);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Theme(
                data: new ThemeData(
                    useMaterial3: false,
                    highlightColor: themeHighlightColor2,
                    splashColor: themeSplashColor2,
                    materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap),
                child: buttonWidget)));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<InkWell>())),
            PaintPattern.Paints
                .Circle(color: themeSplashColor2)
                .Rect(color: themeHighlightColor2));

        gesture.Up();
    }

    [Fact(DisplayName = "MaterialButton has no clip by default")]
    public void MaterialButtonHasNoClipByDefault()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var buttonKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        Widget buttonWidget = new Center(child: new MaterialButton(key: buttonKey, onPressed: () => { }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Theme(
                data: new ThemeData(materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap),
                child: buttonWidget)));

        Assert.Equal(
            0,
            PaintRecording.Record(tester.RenderObject<RenderObject>(Find.ByKey(buttonKey))).CountCalls("clipPath"));
    }

    [Fact(DisplayName = "Disabled MaterialButton has same semantic size as enabled and exposes disabled semantics")]
    public void DisabledMaterialButtonHasSameSemanticSizeAsEnabledAndExposesDisabledSemantics()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var expectedButtonSize = new Size(116.0, 48.0);
        // Button is in center of the 800x600 test screen.
        var expectedButtonTransform = Matrix4.Diagonal3Values(
            tester.View.DevicePixelRatio,
            tester.View.DevicePixelRatio,
            1.0);
        expectedButtonTransform.TranslateByDouble(
            400.0 - expectedButtonSize.Width / 2,
            300.0 - expectedButtonSize.Height / 2,
            0,
            1);

        // enabled button
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new MaterialButton(child: new Text("Button"), onPressed: () => { })))));

        SemanticsNode enabledSemantics = tester.GetSemantics(Find.ByType<MaterialButton>());
        ExpectSemantics(
            enabledSemantics,
            MatchesSemantics(
                label: "Button",
                hasTapAction: true,
                hasFocusAction: true,
                hasEnabledState: true,
                isButton: true,
                isEnabled: true,
                isFocusable: true,
                size: expectedButtonSize));
        Assert.Equal(expectedButtonTransform, enabledSemantics.Transform);

        // disabled button
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new MaterialButton(onPressed: null, child: new Text("Button"))))));

        SemanticsNode disabledSemantics = tester.GetSemantics(Find.ByType<MaterialButton>());
        ExpectSemantics(
            disabledSemantics,
            MatchesSemantics(
                label: "Button",
                hasFocusAction: true,
                hasEnabledState: true,
                isButton: true,
                isFocusable: true,
                size: expectedButtonSize));
        Assert.Equal(expectedButtonTransform, disabledSemantics.Transform);
        SemanticsData semanticsData = disabledSemantics.GetSemanticsData();
        Assert.False(semanticsData.HasFlag(SemanticsFlags.IsEnabled));
        Assert.False(semanticsData.HasAction(SemanticsActions.Tap));
    }

    [Fact(DisplayName = "MaterialButton minWidth and height parameters")]
    public void MaterialButtonMinWidthAndHeightParameters()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(
            double? minWidth = null,
            double? height = null,
            EdgeInsets? padding = null,
            Widget? child = null)
        {
            EdgeInsets paddingValue = padding ?? EdgeInsets.Zero;
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new MaterialButton(
                    padding: paddingValue,
                    minWidth: minWidth,
                    height: height,
                    onPressed: null,
                    materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap,
                    child: child)));
        }

        tester.PumpWidget(BuildFrame(minWidth: 8.0, height: 24.0));
        Assert.Equal(new Size(8.0, 24.0), tester.GetSize(Find.ByType<MaterialButton>()));

        tester.PumpWidget(BuildFrame(minWidth: 8.0));
        // Default minHeight constraint is 36, see RawMaterialButton.
        Assert.Equal(new Size(8.0, 36.0), tester.GetSize(Find.ByType<MaterialButton>()));

        tester.PumpWidget(BuildFrame(height: 8.0));
        // Default minWidth constraint is 88, see RawMaterialButton.
        Assert.Equal(new Size(88.0, 8.0), tester.GetSize(Find.ByType<MaterialButton>()));

        tester.PumpWidget(BuildFrame());
        Assert.Equal(new Size(88.0, 36.0), tester.GetSize(Find.ByType<MaterialButton>()));

        tester.PumpWidget(BuildFrame(padding: EdgeInsets.All(4.0)));
        Assert.Equal(new Size(88.0, 36.0), tester.GetSize(Find.ByType<MaterialButton>()));

        // Size is defined by the padding.
        tester.PumpWidget(BuildFrame(minWidth: 0.0, height: 0.0, padding: EdgeInsets.All(4.0)));
        Assert.Equal(new Size(8.0, 8.0), tester.GetSize(Find.ByType<MaterialButton>()));

        // Size is defined by the padded child.
        tester.PumpWidget(BuildFrame(
            minWidth: 0.0,
            height: 0.0,
            padding: EdgeInsets.All(4.0),
            child: new SizedBox(width: 8.0, height: 8.0)));
        Assert.Equal(new Size(16.0, 16.0), tester.GetSize(Find.ByType<MaterialButton>()));

        // Size is defined by the minWidth, height constraints.
        tester.PumpWidget(BuildFrame(
            minWidth: 18.0,
            height: 18.0,
            padding: EdgeInsets.All(4.0),
            child: new SizedBox(width: 8.0, height: 8.0)));
        Assert.Equal(new Size(18.0, 18.0), tester.GetSize(Find.ByType<MaterialButton>()));
    }

    [Fact(DisplayName = "MaterialButton size is configurable by ThemeData.materialTapTargetSize")]
    public void MaterialButtonSizeIsConfigurableByThemeDataMaterialTapTargetSize()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Key key1 = new UniqueKey();
        tester.PumpWidget(new Theme(
            data: new ThemeData(materialTapTargetSize: MaterialTapTargetSize.Padded),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new MaterialButton(
                    key: key1,
                    child: new SizedBox(width: 50.0, height: 8.0),
                    onPressed: () => { })))));

        Assert.Equal(new Size(88.0, 48.0), tester.GetSize(Find.ByKey(key1)));

        Key key2 = new UniqueKey();
        tester.PumpWidget(new Theme(
            data: new ThemeData(materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new MaterialButton(
                    key: key2,
                    child: new SizedBox(width: 50.0, height: 8.0),
                    onPressed: () => { })))));

        Assert.Equal(new Size(88.0, 36.0), tester.GetSize(Find.ByKey(key2)));
    }

    [Fact(DisplayName = "MaterialButton shape overrides ButtonTheme shape")]
    public void MaterialButtonShapeOverridesButtonThemeShape()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/29146
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MaterialButton(onPressed: () => { }, shape: new StadiumBorder(), child: new Text("button"))));

        Finder rawButtonMaterial = Find.Descendant(
            of: Find.ByType<MaterialButton>(),
            matching: Find.ByType<Material.Material>());
        Assert.Equal(new StadiumBorder(), tester.Widget<Material.Material>(rawButtonMaterial).Shape);
    }

    [Fact(DisplayName = "MaterialButton responds to density changes.")]
    public void MaterialButtonRespondsToDensityChanges()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        var childKey = new ValueKey<string>("test child");

        void BuildTest(VisualDensity visualDensity, bool useText = false)
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Directionality(
                    textDirection: TextDirection.Rtl,
                    child: new Center(child: new MaterialButton(
                        visualDensity: visualDensity,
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
        Assert.Equal(new Size(108, 100), box.Size);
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
        Assert.Equal(new Size(76, 36), box.Size);
        Assert.Equal(Rect.FromLTRB(372.0, 293.0, 428.0, 307.0), childRect);
    }

    [Fact(DisplayName = "disabledElevation is passed to RawMaterialButton")]
    public void DisabledElevationIsPassedToRawMaterialButton()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        double disabledElevation = 16;

        Finder rawMaterialButtonFinder = Find.Descendant(
            of: Find.ByType<MaterialButton>(),
            matching: Find.ByType<RawMaterialButton>());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MaterialButton(
                disabledElevation: disabledElevation,
                onPressed: null,
                child: new Text("button"))));

        RawMaterialButton rawMaterialButton = tester.Widget<RawMaterialButton>(rawMaterialButtonFinder);
        Assert.Equal(disabledElevation, rawMaterialButton.DisabledElevation);
    }

    [Fact(DisplayName = "MaterialButton.disabledElevation defaults to 0.0 when not provided")]
    public void MaterialButtonDisabledElevationDefaultsTo00WhenNotProvided()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Finder rawMaterialButtonFinder = Find.Descendant(
            of: Find.ByType<MaterialButton>(),
            matching: Find.ByType<RawMaterialButton>());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MaterialButton(onPressed: null, child: new Text("button"))));

        RawMaterialButton rawMaterialButton = tester.Widget<RawMaterialButton>(rawMaterialButtonFinder);
        Assert.Equal(0.0, rawMaterialButton.DisabledElevation);
    }

    [Fact(DisplayName = "MaterialButton does not crash at zero area")]
    public void MaterialButtonDoesNotCrashAtZeroArea()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new MaterialButton(
            onPressed: () => { },
            child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<MaterialButton>()));
    }
}
