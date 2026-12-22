using Plumix.Foundation;
using System.Linq;
using Plumix;
using Plumix.Cupertino;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MaterialSwitchTests
{    // ---- Defaults: Material 3 ----

    [Fact]
    public void Switch_DefaultM3_Selected_UsesPrimaryTrackAndOnPrimaryThumb()
    {
        ThemeData baseTheme = ThemeData.Light;
        ThemeData theme = baseTheme with
        {
            ColorScheme = baseTheme.ColorScheme with
            {
                Primary = Colors.Coral,
                OnPrimary = Colors.WhiteSmoke
            }
        };

        SwitchPainter painter = MountAndFindPainter(theme, new Switch(true, _ => { }));

        Assert.Equal(Colors.Coral, painter.ActiveTrackColor);
        Assert.Equal(Colors.WhiteSmoke, painter.ActiveColor);
        Assert.Equal(Plumix.Material.Colors.Transparent, painter.ActiveTrackOutlineColor);
    }

    [Fact]
    public void Switch_DefaultM3_Unselected_UsesSurfaceContainerHighestTrackAndOutlineThumb()
    {
        ThemeData baseTheme = ThemeData.Light;
        ThemeData theme = baseTheme with
        {
            ColorScheme = baseTheme.ColorScheme with
            {
                SurfaceContainerHighest = Colors.PowderBlue,
                Outline = Colors.CadetBlue
            }
        };

        SwitchPainter painter = MountAndFindPainter(theme, new Switch(false, _ => { }));

        Assert.Equal(Colors.PowderBlue, painter.InactiveTrackColor);
        Assert.Equal(Colors.CadetBlue, painter.InactiveTrackOutlineColor);
        Assert.Equal(2.0, painter.InactiveTrackOutlineWidth);
        Assert.Equal(Colors.CadetBlue, painter.InactiveColor);
    }

    [Fact]
    public void Switch_DefaultM3_DisabledSelected_UsesOnSurfaceOpacityTrackAndSurfaceThumb()
    {
        ThemeData baseTheme = ThemeData.Light;
        ThemeData theme = baseTheme with
        {
            ColorScheme = baseTheme.ColorScheme with { OnSurface = Colors.Brown }
        };

        SwitchPainter painter = MountAndFindPainter(theme, new Switch(true, onChanged: null));

        Assert.Equal(ApplyOpacity(Colors.Brown, 0.12), painter.ActiveTrackColor);
        Assert.Equal(ApplyOpacity(theme.ColorScheme.Surface, 1.0), painter.ActiveColor);
    }

    [Fact]
    public void Switch_DefaultM3_DisabledInactive_AlphaBlendsThumbAgainstSurface()
    {
        ThemeData baseTheme = ThemeData.Light;
        ThemeData theme = baseTheme with
        {
            ColorScheme = baseTheme.ColorScheme with
            {
                OnSurface = Colors.Brown,
                SurfaceContainerHighest = Colors.PowderBlue,
                Surface = Colors.Ivory
            }
        };

        SwitchPainter painter = MountAndFindPainter(theme, new Switch(false, onChanged: null));

        Assert.Equal(ApplyOpacity(Colors.PowderBlue, 0.12), painter.InactiveTrackColor);
        Assert.Equal(ApplyOpacity(Colors.Brown, 0.12), painter.InactiveTrackOutlineColor);
        Assert.Equal(ApplyOpacity(Colors.Brown, 0.38), painter.InactiveColor);
        Assert.Equal(Colors.Ivory, painter.SurfaceColor);
    }

    // ---- Defaults: Material 2 ----

    [Fact]
    public void Switch_DefaultM2_UsesSecondaryAndLegacyGreyPalette()
    {
        var baseTheme = new ThemeData(useMaterial3: false);
        ThemeData theme = baseTheme with
        {
            ColorScheme = baseTheme.ColorScheme with { Secondary = Colors.DarkOrange }
        };

        SwitchPainter painter = MountAndFindPainter(theme, new Switch(true, _ => { }));

        Assert.Equal(Colors.DarkOrange, painter.ActiveColor);
        Assert.Equal(
            Color.FromARGB(0x80, Colors.DarkOrange.Red, Colors.DarkOrange.Green, Colors.DarkOrange.Blue),
            painter.ActiveTrackColor);
        Assert.Equal(Plumix.Material.Colors.Grey.Shade50, painter.InactiveColor);
        Assert.Equal(Color.FromARGB(0x52, 0x00, 0x00, 0x00), painter.InactiveTrackColor);
        Assert.Equal(Plumix.Material.Colors.Transparent, painter.InactiveTrackOutlineColor);
        Assert.Null(painter.InactiveTrackOutlineWidth);
        Assert.Equal(10.0, painter.ActiveThumbRadius);
        Assert.Equal(10.0, painter.InactiveThumbRadius);
        Assert.Equal(33.0, painter.TrackWidth);
        Assert.Equal(14.0, painter.TrackHeight);
    }

    [Fact]
    public void Switch_DefaultM2_Disabled_UsesBlack12TrackAndGrey400Thumb()
    {
        var theme = new ThemeData(useMaterial3: false);

        SwitchPainter selected = MountAndFindPainter(theme, new Switch(true, onChanged: null));
        SwitchPainter unselected = MountAndFindPainter(theme, new Switch(false, onChanged: null));

        Assert.Equal(Color.FromARGB(0x1F, 0x00, 0x00, 0x00), selected.ActiveTrackColor);
        Assert.Equal(Plumix.Material.Colors.Grey.Shade400, selected.ActiveColor);
        Assert.Equal(Color.FromARGB(0x1F, 0x00, 0x00, 0x00), unselected.InactiveTrackColor);
        Assert.Equal(Plumix.Material.Colors.Grey.Shade400, unselected.InactiveColor);
    }

    // ---- Geometry ----

    [Fact]
    public void Switch_Size_TracksTapTargetSizeForBothDesigns()
    {
        Assert.Equal(
            new Size(60.0, 48.0),
            MountAndFindCustomPaint(ThemeData.Light, new Switch(false, _ => { })).Size);
        Assert.Equal(
            new Size(60.0, 40.0),
            MountAndFindCustomPaint(
                ThemeData.Light with { MaterialTapTargetSize = MaterialTapTargetSize.ShrinkWrap },
                new Switch(false, _ => { })).Size);

        var m2 = new ThemeData(useMaterial3: false);
        Assert.Equal(
            new Size(59.0, 48.0),
            MountAndFindCustomPaint(m2, new Switch(false, _ => { })).Size);
        Assert.Equal(
            new Size(59.0, 40.0),
            MountAndFindCustomPaint(
                m2 with { MaterialTapTargetSize = MaterialTapTargetSize.ShrinkWrap },
                new Switch(false, _ => { })).Size);
    }

    [Fact]
    public void Switch_Padding_IsRespectedFromWidgetAndTheme()
    {
        Assert.Equal(
            new Size(52.0, 48.0),
            MountAndFindCustomPaint(
                ThemeData.Light,
                new Switch(false, _ => { }, padding: EdgeInsets.Zero)).Size);
        Assert.Equal(
            new Size(60.0, 56.0),
            MountAndFindCustomPaint(
                ThemeData.Light,
                new Switch(false, _ => { }, padding: EdgeInsets.All(4.0))).Size);
        Assert.Equal(
            new Size(52.0, 48.0),
            MountAndFindCustomPaint(
                ThemeData.Light,
                new SwitchTheme(
                    data: new SwitchThemeData(Padding: EdgeInsets.Zero),
                    child: new Switch(false, _ => { }))).Size);
    }

    [Fact]
    public void Switch_M3Geometry_UsesTokenTrackAndThumbRadii()
    {
        SwitchPainter painter = MountAndFindPainter(ThemeData.Light, new Switch(false, _ => { }));

        Assert.Equal(52.0, painter.TrackWidth);
        Assert.Equal(32.0, painter.TrackHeight);
        Assert.Equal(12.0, painter.ActiveThumbRadius);
        Assert.Equal(8.0, painter.InactiveThumbRadius);
        Assert.Equal(14.0, painter.PressedThumbRadius);
        Assert.False(painter.IsCupertino);
        Assert.Empty(painter.ThumbShadow!);
    }

    // ---- Property precedence ----

    [Fact]
    public void Switch_WidgetThumbColor_PrecedesActiveThumbColorAndThemeThumbColor()
    {
        SwitchPainter painter = MountAndFindPainter(
            ThemeData.Light,
            new SwitchTheme(
                data: new SwitchThemeData(
                    ThumbColor: WidgetStateProperty<Color?>.All(Colors.Olive)),
                child: new Switch(
                    value: true,
                    onChanged: _ => { },
                    activeThumbColor: Colors.Teal,
                    thumbColor: WidgetStateProperty<Color?>.All(Colors.Crimson))));

        Assert.Equal(Colors.Crimson, painter.ActiveColor);
    }

    [Fact]
    public void Switch_ThemeThumbColor_Applies_WhenWidgetThumbColorIsMissing()
    {
        SwitchPainter painter = MountAndFindPainter(
            ThemeData.Light,
            new SwitchTheme(
                data: new SwitchThemeData(
                    ThumbColor: WidgetStateProperty<Color?>.All(Colors.Olive)),
                child: new Switch(true, _ => { })));

        Assert.Equal(Colors.Olive, painter.ActiveColor);
    }

    [Fact]
    public void Switch_WidgetTrackColor_PrecedesSwitchThemeTrackColor()
    {
        SwitchPainter painter = MountAndFindPainter(
            ThemeData.Light,
            new SwitchTheme(
                data: new SwitchThemeData(
                    TrackColor: WidgetStateProperty<Color?>.All(Colors.Olive)),
                child: new Switch(
                    value: true,
                    onChanged: _ => { },
                    trackColor: WidgetStateProperty<Color?>.All(Colors.Crimson))));

        Assert.Equal(Colors.Crimson, painter.ActiveTrackColor);
    }

    [Fact]
    public void Switch_ActiveThumbColor_SuppliesFallbackActiveTrackAtHalfAlpha()
    {
        SwitchPainter painter = MountAndFindPainter(
            ThemeData.Light,
            new Switch(value: true, onChanged: _ => { }, activeThumbColor: Colors.Crimson));

        Assert.Equal(Colors.Crimson, painter.ActiveColor);
        Assert.Equal(
            Color.FromARGB(0x80, Colors.Crimson.Red, Colors.Crimson.Green, Colors.Crimson.Blue),
            painter.ActiveTrackColor);
    }

    [Fact]
    public void Switch_TrackOutline_ResolvesColorAndWidthFromThemeAndWidget()
    {
        SwitchPainter themed = MountAndFindPainter(
            ThemeData.Light,
            new SwitchTheme(
                data: new SwitchThemeData(
                    TrackOutlineColor: WidgetStateProperty<Color?>.ResolveWith(
                        states => states.Contains(WidgetState.Selected)
                            ? Colors.Indigo
                            : Colors.Maroon),
                    TrackOutlineWidth: WidgetStateProperty<double?>.ResolveWith(
                        states => states.Contains(WidgetState.Selected) ? 1.0 : 3.0)),
                child: new Switch(false, _ => { })));

        Assert.Equal(Colors.Maroon, themed.InactiveTrackOutlineColor);
        Assert.Equal(3.0, themed.InactiveTrackOutlineWidth);
        Assert.Equal(Colors.Indigo, themed.ActiveTrackOutlineColor);
        Assert.Equal(1.0, themed.ActiveTrackOutlineWidth);

        SwitchPainter overridden = MountAndFindPainter(
            ThemeData.Light,
            new SwitchTheme(
                data: new SwitchThemeData(
                    TrackOutlineColor: WidgetStateProperty<Color?>.All(Colors.Maroon),
                    TrackOutlineWidth: WidgetStateProperty<double?>.All(3.0)),
                child: new Switch(
                    value: false,
                    onChanged: _ => { },
                    trackOutlineColor: WidgetStateProperty<Color?>.All(Colors.Lime),
                    trackOutlineWidth: WidgetStateProperty<double?>.All(6.0))));

        Assert.Equal(Colors.Lime, overridden.InactiveTrackOutlineColor);
        Assert.Equal(6.0, overridden.InactiveTrackOutlineWidth);
    }

    [Fact]
    public void Switch_PressedOverlay_DefaultsToThumbColorAtRadialReactionAlpha()
    {
        SwitchPainter painter = MountAndFindPainter(
            ThemeData.Light,
            new Switch(
                value: true,
                onChanged: _ => { },
                activeThumbColor: Colors.Crimson,
                inactiveThumbColor: Colors.Teal));

        Assert.Equal(
            Color.FromARGB(0x1F, Colors.Crimson.Red, Colors.Crimson.Green, Colors.Crimson.Blue),
            painter.ReactionColor);
        Assert.Equal(
            Color.FromARGB(0x1F, Colors.Teal.Red, Colors.Teal.Green, Colors.Teal.Blue),
            painter.InactiveReactionColor);
    }

    [Fact]
    public void Switch_M3PressedColors_UsePrimaryContainerAndTwentyEightPixelThumb()
    {
        ThemeData baseTheme = ThemeData.Light;
        ThemeData theme = baseTheme with
        {
            ColorScheme = baseTheme.ColorScheme with
            {
                PrimaryContainer = Colors.MediumPurple,
                OnSurfaceVariant = Colors.SlateGray
            }
        };

        SwitchPainter painter = MountAndFindPainter(theme, new Switch(true, _ => { }));

        Assert.Equal(Colors.MediumPurple, painter.ActivePressedColor);
        Assert.Equal(Colors.SlateGray, painter.InactivePressedColor);
        Assert.Equal(14.0, painter.PressedThumbRadius);
    }

    [Fact]
    public void Switch_OverlayColor_ResolvesFocusAndHoverForBothDesigns()
    {
        ThemeData baseTheme = ThemeData.Light;
        ThemeData m3 = baseTheme with
        {
            ColorScheme = baseTheme.ColorScheme with { Primary = Colors.Coral }
        };
        SwitchPainter m3Painter = MountAndFindPainter(m3, new Switch(true, _ => { }));
        Assert.Equal(ApplyOpacity(Colors.Coral, 0.1), m3Painter.FocusColor);
        Assert.Equal(ApplyOpacity(Colors.Coral, 0.08), m3Painter.HoverColor);
        Assert.Equal(20.0, m3Painter.SplashRadius);

        var m2 = new ThemeData(useMaterial3: false);
        SwitchPainter m2Painter = MountAndFindPainter(m2, new Switch(false, _ => { }));
        Assert.Equal(m2.FocusColor, m2Painter.FocusColor);
        Assert.Equal(m2.HoverColor, m2Painter.HoverColor);

        SwitchPainter overridden = MountAndFindPainter(
            ThemeData.Light,
            new Switch(
                value: false,
                onChanged: _ => { },
                focusColor: Colors.Fuchsia,
                hoverColor: Colors.Aquamarine,
                splashRadius: 30.0));
        Assert.Equal(Colors.Fuchsia, overridden.FocusColor);
        Assert.Equal(Colors.Aquamarine, overridden.HoverColor);
        Assert.Equal(30.0, overridden.SplashRadius);
    }

    [Fact]
    public void Switch_ThumbIcon_ResolvesPerStateWithConfigIconColor()
    {
        var activeIcon = new Icon(Icons.Check);
        var inactiveIcon = new Icon(Icons.Close);
        ThemeData baseTheme = ThemeData.Light;
        ThemeData theme = baseTheme with
        {
            ColorScheme = baseTheme.ColorScheme with
            {
                OnPrimaryContainer = Colors.DarkGreen,
                SurfaceContainerHighest = Colors.PowderBlue
            }
        };

        SwitchPainter painter = MountAndFindPainter(
            theme,
            new Switch(
                value: true,
                onChanged: _ => { },
                thumbIcon: WidgetStateProperty<Icon?>.ResolveWith(
                    states => states.Contains(WidgetState.Selected) ? activeIcon : inactiveIcon)));

        Assert.Same(activeIcon, painter.ActiveIcon);
        Assert.Same(inactiveIcon, painter.InactiveIcon);
        Assert.Equal(Colors.DarkGreen, painter.ActiveIconColor);
        Assert.Equal(Colors.PowderBlue, painter.InactiveIconColor);
        // An icon forces the thumb to the with-icon radius on both sides.
        Assert.Equal(12.0, painter.ActiveThumbRadius);
        Assert.Equal(12.0, painter.InactiveThumbRadius);
    }

    [Fact]
    public void Switch_ThumbImage_IsHandedToThePainterWithItsErrorListener()
    {
        var activeImage = new MemoryImage([1]);
        var inactiveImage = new MemoryImage([2]);

        SwitchPainter painter = MountAndFindPainter(
            ThemeData.Light,
            new Switch(
                value: true,
                onChanged: _ => { },
                activeThumbImage: activeImage,
                onActiveThumbImageError: (_, _) => { },
                inactiveThumbImage: inactiveImage,
                onInactiveThumbImageError: (_, _) => { }));

        Assert.Same(activeImage, painter.ActiveThumbImage);
        Assert.Same(inactiveImage, painter.InactiveThumbImage);
        // An inactive thumb image also forces the with-icon radius, exactly like an icon does.
        Assert.Equal(12.0, painter.InactiveThumbRadius);
    }

    [DebugOnlyFact]
    public void Switch_PublicApi_ExposesSourceImageCursorDragAndAdaptiveFields()
    {
        var activeImage = new MemoryImage([1]);
        var inactiveImage = new MemoryImage([2]);
        ImageErrorListener activeError = (_, _) => { };
        ImageErrorListener inactiveError = (_, _) => { };
        var cursor = new SystemMouseCursor("switch");

        var materialSwitch = new Switch(
            value: true,
            onChanged: _ => { },
            activeThumbImage: activeImage,
            onActiveThumbImageError: activeError,
            inactiveThumbImage: inactiveImage,
            onInactiveThumbImageError: inactiveError,
            dragStartBehavior: DragStartBehavior.Down,
            mouseCursor: cursor);
        Switch adaptiveSwitch = Switch.Adaptive(
            value: false,
            onChanged: _ => { },
            applyCupertinoTheme: true);

        Assert.Same(activeImage, materialSwitch.ActiveThumbImage);
        Assert.Same(activeError, materialSwitch.OnActiveThumbImageError);
        Assert.Same(inactiveImage, materialSwitch.InactiveThumbImage);
        Assert.Same(inactiveError, materialSwitch.OnInactiveThumbImageError);
        Assert.Equal(DragStartBehavior.Down, materialSwitch.DragStartBehavior);
        Assert.Equal(cursor, materialSwitch.MouseCursor);
        Assert.True(adaptiveSwitch.ApplyCupertinoTheme);
        Assert.Null(typeof(Switch).GetProperty("SemanticLabel"));
        Assert.DoesNotContain(
            typeof(Switch).GetConstructors().SelectMany(constructor => constructor.GetParameters()),
            parameter => parameter.Name == "semanticLabel");
        Assert.DoesNotContain(
            typeof(Switch).GetMethod(nameof(Switch.Adaptive))!.GetParameters(),
            parameter => parameter.Name == "semanticLabel");
        Assert.Throws<AssertionError>(() => new Switch(
            value: false,
            onChanged: _ => { },
            onActiveThumbImageError: activeError));
        Assert.Throws<AssertionError>(() => Switch.Adaptive(
            value: false,
            onChanged: _ => { },
            onInactiveThumbImageError: inactiveError));
    }

    // ---- Switch.adaptive ----

    [Fact]
    public void Switch_AdaptiveApple_UsesCupertinoConfigWithoutBuildingACupertinoSwitch()
    {
        var theme = new ThemeData(platform: TargetPlatform.IOS);
        TestRootElement root = Mount(theme, Switch.Adaptive(false, _ => { }));

        Assert.Null(FindWidget<CupertinoSwitch>(root.ChildElement));
        SwitchPainter painter = FindSwitchPainter(root.ChildElement);
        Assert.True(painter.IsCupertino);
        Assert.Equal(51.0, painter.TrackWidth);
        Assert.Equal(31.0, painter.TrackHeight);
        Assert.Equal(14.0, painter.ActiveThumbRadius);
        Assert.Equal(14.0, painter.InactiveThumbRadius);
        Assert.Equal(Colors.White, painter.ActiveColor);
        Assert.Equal(Colors.White, painter.InactiveColor);
        ColorMatchers.AssertSameColorAs(Color.FromARGB(255, 52, 199, 89), painter.ActiveTrackColor);
        ColorMatchers.AssertSameColorAs(Color.FromARGB(40, 120, 120, 128), painter.InactiveTrackColor);
        Assert.Equal(Plumix.Material.Colors.Transparent, painter.InactiveTrackOutlineColor);
        Assert.Equal(0.0, painter.SplashRadius);
        // The widget is still sized by the Material config, not the Cupertino one.
        Assert.Equal(new Size(60.0, 48.0), FindSwitchPaint(root.ChildElement)!.Size);
    }

    [Fact]
    public void Switch_AdaptiveApple_IgnoresAmbientSwitchThemeButNonAppleDoesNot()
    {
        var themeData = new SwitchThemeData(
            ThumbColor: WidgetStateProperty<Color?>.All(Colors.Brown),
            TrackColor: WidgetStateProperty<Color?>.All(Colors.Yellow));

        SwitchPainter apple = MountAndFindPainter(
            new ThemeData(platform: TargetPlatform.IOS),
            new SwitchTheme(data: themeData, child: Switch.Adaptive(true, _ => { })));
        Assert.Equal(Colors.White, apple.ActiveColor);
        ColorMatchers.AssertSameColorAs(Color.FromARGB(255, 52, 199, 89), apple.ActiveTrackColor);

        SwitchPainter android = MountAndFindPainter(
            new ThemeData(platform: TargetPlatform.Android),
            new SwitchTheme(data: themeData, child: Switch.Adaptive(true, _ => { })));
        Assert.Equal(Colors.Brown, android.ActiveColor);
        Assert.Equal(Colors.Yellow, android.ActiveTrackColor);
    }

    [Fact]
    public void Switch_AdaptiveApple_HonorsACustomSwitchThemeDataAdaptation()
    {
        var localTheme = new SwitchThemeData(
            ThumbColor: WidgetStateProperty<Color?>.All(Colors.Brown),
            TrackColor: WidgetStateProperty<Color?>.All(Colors.Yellow));

        SwitchPainter apple = MountAndFindPainter(
            new ThemeData(
                platform: TargetPlatform.IOS,
                adaptations: [new PurpleSwitchAdaptation()]),
            new SwitchTheme(data: localTheme, child: Switch.Adaptive(true, _ => { })));
        Assert.Equal(Plumix.Material.Colors.LightGreen.Shade500, apple.ActiveColor);
        Assert.Equal(Plumix.Material.Colors.DeepPurple.Shade500, apple.ActiveTrackColor);

        SwitchPainter android = MountAndFindPainter(
            new ThemeData(
                platform: TargetPlatform.Android,
                adaptations: [new PurpleSwitchAdaptation()]),
            new SwitchTheme(data: localTheme, child: Switch.Adaptive(true, _ => { })));
        Assert.Equal(Colors.Brown, android.ActiveColor);
        Assert.Equal(Colors.Yellow, android.ActiveTrackColor);
    }

    [Fact]
    public void Switch_AdaptiveApple_MapsDeprecatedActiveColorToTheTrack()
    {
#pragma warning disable CS0618
        SwitchPainter apple = MountAndFindPainter(
            new ThemeData(platform: TargetPlatform.IOS),
            Switch.Adaptive(value: true, onChanged: _ => { }, activeColor: Colors.Crimson));
        Assert.Equal(Colors.Crimson, apple.ActiveTrackColor);
        Assert.Equal(Colors.White, apple.ActiveColor);

        SwitchPainter android = MountAndFindPainter(
            new ThemeData(platform: TargetPlatform.Android),
            Switch.Adaptive(value: true, onChanged: _ => { }, activeColor: Colors.Crimson));
        Assert.Equal(Colors.Crimson, android.ActiveColor);
#pragma warning restore CS0618
    }

    [Fact]
    public void Switch_AdaptiveApple_FocusUsesTheCupertinoGreenDerivedRing()
    {
        SwitchPainter painter = MountAndFindPainter(
            new ThemeData(platform: TargetPlatform.MacOS),
            Switch.Adaptive(true, _ => { }));

        Assert.Equal(new Color(0xCC6EF28F), painter.FocusColor);
    }

    [Fact]
    public void Switch_AdaptiveApple_Disabled_HalvesOpacity()
    {
        TestRootElement enabled = Mount(
            new ThemeData(platform: TargetPlatform.IOS),
            Switch.Adaptive(true, _ => { }));
        TestRootElement disabled = Mount(
            new ThemeData(platform: TargetPlatform.IOS),
            Switch.Adaptive(true, onChanged: null));

        Assert.Equal(1.0, FindWidget<Opacity>(enabled.ChildElement)!.Value);
        Assert.Equal(0.5, FindWidget<Opacity>(disabled.ChildElement)!.Value);

        TestRootElement material = Mount(ThemeData.Light, new Switch(true, onChanged: null));
        Assert.Equal(1.0, FindWidget<Opacity>(material.ChildElement)!.Value);
    }

    [Fact]
    public void Switch_AdaptiveApple_ApplyCupertinoTheme_UsesThePrimaryColorForTheTrack()
    {
        ThemeData baseTheme = new ThemeData(platform: TargetPlatform.IOS);
        ThemeData theme = baseTheme with
        {
            ColorScheme = baseTheme.ColorScheme with { Primary = Colors.Coral }
        };

        SwitchPainter painter = MountAndFindPainter(
            theme,
            Switch.Adaptive(value: true, onChanged: _ => { }, applyCupertinoTheme: true));

        Assert.Equal(Colors.Coral, painter.ActiveTrackColor);
    }

    [Fact]
    public void Switch_AdaptiveApple_ApplyCupertinoTheme_ReadsTheOverridePrimaryUnresolved()
    {
        // switch.dart: `theme.cupertinoOverrideTheme?.primaryColor ?? theme.colorScheme.primary` is
        // never resolved against the context, so a dynamic override paints its default variant.
        CupertinoDynamicColor primary = CupertinoDynamicColor.WithBrightness(
            color: new Color(0xFFFF7F50),
            darkColor: new Color(0xFF000080));
        var theme = new ThemeData(
            platform: TargetPlatform.IOS,
            brightness: Brightness.Dark,
            cupertinoOverrideTheme: new NoDefaultCupertinoThemeData(primaryColor: primary));

        SwitchPainter painter = MountAndFindPainter(
            theme,
            Switch.Adaptive(value: true, onChanged: _ => { }, applyCupertinoTheme: true));

        Assert.Equal(0xFFFF7F50u, painter.ActiveTrackColor!.Value);
    }

    // ---- Interaction ----

    [Fact]
    public void Switch_Tap_TogglesTheValue()
    {
        bool? next = null;
        using var harness = new WidgetRenderHarness(
            MaterialTheme(data: ThemeData.Light, child: new Switch(false, value => next = value)));
        harness.Pump(new Size(200.0, 200.0));

        GestureBinding binding = GestureBinding.Instance;
        DispatchPointerDown(binding, harness.RenderView, 900, new Offset(30.0, 24.0));
        DispatchPointerUp(binding, harness.RenderView, 900, new Offset(30.0, 24.0));
        harness.Pump(new Size(200.0, 200.0));

        Assert.True(next);
    }

    [Fact]
    public void Switch_KeyboardActivation_TogglesFalseToTrue()
    {
        try
        {
            var owner = TestBuildOwner.Create();
            var focusNode = new FocusNode();
            bool nextValue = false;
            var root = new TestRootElement(
                KeyboardShortcuts(MaterialTheme(
                    data: ThemeData.Light,
                    child: new Switch(
                        value: false,
                        focusNode: focusNode,
                        onChanged: value => nextValue = value))));

            root.Attach(owner);
            owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
            owner.PumpFrame();

            focusNode.RequestFocus();
            owner.PumpFrame();

            bool handled = FocusManager.Instance.HandleKeyEvent(KeySim.Down(LogicalKeyboardKey.Space));
            Assert.True(handled);
            owner.PumpFrame();

            Assert.True(nextValue);
        }
        finally
        {
            FocusManager.Instance.ResetForTests();
        }
    }

    [Fact]
    public void Switch_Drag_CommitsOnlyWhenItCrossesTheMidpoint()
    {
        bool? reported = null;
        using var harness = new WidgetRenderHarness(
            MaterialTheme(
                data: ThemeData.Light,
                child: new Switch(false, next => reported = next)));
        harness.Pump(new Size(200.0, 200.0));

        GestureBinding binding = GestureBinding.Instance;
        // Dragging an "off" switch further left never crosses the midpoint, so nothing is reported.
        DispatchPointerDown(binding, harness.RenderView, 910, new Offset(60.0, 24.0));
        // The first move only carries the drag past the mouse hit slop and wins the arena; with
        // `DragStartBehavior.Start` the drag starts there and updates begin with the next move.
        DispatchPointerMove(binding, harness.RenderView, 910, new Offset(56.0, 24.0));
        DispatchPointerMove(binding, harness.RenderView, 910, new Offset(20.0, 24.0));
        DispatchPointerUp(binding, harness.RenderView, 910, new Offset(20.0, 24.0));
        harness.Pump(new Size(200.0, 200.0));
        Assert.Null(reported);

        // Dragging right past the midpoint reports the flipped value.
        DispatchPointerDown(binding, harness.RenderView, 911, new Offset(20.0, 24.0));
        DispatchPointerMove(binding, harness.RenderView, 911, new Offset(24.0, 24.0));
        DispatchPointerMove(binding, harness.RenderView, 911, new Offset(60.0, 24.0));
        DispatchPointerUp(binding, harness.RenderView, 911, new Offset(60.0, 24.0));
        harness.Pump(new Size(200.0, 200.0));
        Assert.True(reported);
    }

    [Fact]
    public void Switch_Semantics_ExposesToggledStateTapActionAndExternalLabel()
    {
        using var harness = new WidgetRenderHarness(
            MaterialTheme(
                data: ThemeData.Light,
                child: new Semantics(
                    label: "Wi-Fi",
                    child: new Switch(value: true, onChanged: _ => { }))));
        SemanticsNode? rootNode = harness.PumpAndGetSemantics(new Size(200.0, 200.0));

        Assert.NotNull(rootNode);
        SemanticsNode? toggled = FindFirstSemanticsNode(
            rootNode!,
            node => node.Flags.HasFlag(SemanticsFlags.HasToggledState));
        Assert.NotNull(toggled);
        Assert.True(toggled!.Flags.HasFlag(SemanticsFlags.IsToggled));

        SemanticsNode? tappable = FindFirstSemanticsNode(
            rootNode!,
            node => node.Actions.HasFlag(SemanticsActions.Tap));
        Assert.NotNull(tappable);

        SemanticsNode? labelled = FindFirstSemanticsNode(
            rootNode!,
            node => node.Label == "Wi-Fi");
        Assert.NotNull(labelled);
    }

    [Fact]
    public void Switch_MergeSemantics_EmitsTapEventFromTheLabelledParent()
    {
        SemanticsEvent? received = null;
        void HandleEvent(SemanticsEvent semanticsEvent) => received = semanticsEvent;
        SemanticsService.SemanticsEventRequested += HandleEvent;
        try
        {
            using var harness = new WidgetRenderHarness(
                MaterialTheme(
                    data: ThemeData.Light,
                    child: new MergeSemantics(
                        child: new Semantics(
                            label: "Wi-Fi",
                            child: new Switch(value: false, onChanged: _ => { })))));
            SemanticsNode? rootNode = harness.PumpAndGetSemantics(new Size(200.0, 200.0));
            SemanticsNode? merged = FindFirstSemanticsNode(rootNode!, node => node.Label == "Wi-Fi");

            Assert.NotNull(merged);
            Assert.True(merged!.Actions.HasFlag(SemanticsActions.Tap));

            GestureBinding binding = GestureBinding.Instance;
            DispatchPointerDown(binding, harness.RenderView, 912, new Offset(30.0, 24.0));
            DispatchPointerUp(binding, harness.RenderView, 912, new Offset(30.0, 24.0));

            TapSemanticEvent tapEvent = Assert.IsType<TapSemanticEvent>(received);
            Assert.Equal(merged.Id, tapEvent.NodeId);
        }
        finally
        {
            SemanticsService.SemanticsEventRequested -= HandleEvent;
        }
    }

    [Fact]
    public void Switch_Disabled_HasNoTapSemanticsAction()
    {
        using var harness = new WidgetRenderHarness(
            MaterialTheme(data: ThemeData.Light, child: new Switch(true, onChanged: null)));
        SemanticsNode? rootNode = harness.PumpAndGetSemantics(new Size(200.0, 200.0));

        Assert.NotNull(rootNode);
        Assert.Null(FindFirstSemanticsNode(
            rootNode!,
            node => node.Actions.HasFlag(SemanticsActions.Tap)));
    }

    [Fact]
    public void Switch_ToggleDuration_MatchesTheDesignConfig()
    {
        Assert.Equal(
            TimeSpan.FromMilliseconds(300),
            MountAndFindPainter(ThemeData.Light, new Switch(false, _ => { }))
                .PositionController.Duration);
        Assert.Equal(
            TimeSpan.FromMilliseconds(200),
            MountAndFindPainter(new ThemeData(useMaterial3: false), new Switch(false, _ => { }))
                .PositionController.Duration);
        Assert.Equal(
            TimeSpan.FromMilliseconds(140),
            MountAndFindPainter(
                    new ThemeData(platform: TargetPlatform.IOS),
                    Switch.Adaptive(false, _ => { }))
                .PositionController.Duration);
    }

    [Fact]
    public void Switch_PositionController_StartsAtTheCurrentValue()
    {
        Assert.Equal(
            0.0,
            MountAndFindPainter(ThemeData.Light, new Switch(false, _ => { }))
                .PositionController.Value);
        Assert.Equal(
            1.0,
            MountAndFindPainter(ThemeData.Light, new Switch(true, _ => { }))
                .PositionController.Value);
    }

    [Fact]
    public void Switch_Paint_RunsForEveryDesignAndPlatformFlavour()
    {
        Widget[] cases =
        [
            MaterialTheme(data: ThemeData.Light, child: new Switch(true, _ => { })),
            MaterialTheme(
                data: new ThemeData(useMaterial3: false),
                child: new Switch(false, _ => { })),
            MaterialTheme(
                data: new ThemeData(platform: TargetPlatform.IOS),
                child: Switch.Adaptive(true, _ => { })),
            MaterialTheme(
                data: ThemeData.Light,
                child: new Switch(
                    value: true,
                    onChanged: _ => { },
                    thumbIcon: WidgetStateProperty<Icon?>.All(new Icon(Icons.Check)),
                    trackOutlineColor: WidgetStateProperty<Color?>.All(Colors.Indigo),
                    trackOutlineWidth: WidgetStateProperty<double?>.All(3.0))),
        ];

        foreach (Widget widget in cases)
        {
            using var harness = new WidgetRenderHarness(widget);
            harness.Pump(new Size(200.0, 200.0));
            Assert.NotNull(FindDescendant<RenderCustomPaint>(harness.RenderView));
        }
    }

    /// The controls ask for a Material ancestor, as in Flutter.
    private static Theme MaterialTheme(ThemeData data, Widget child) => new(
        data: data,
        child: new Material.Material(type: MaterialType.Transparency, child: child));

    /// WidgetsApp's shortcuts turn the keys into the ActivateIntent that the controls answer.
    private static Widget KeyboardShortcuts(Widget child) => new Shortcuts(
        shortcuts: WidgetsApp.DefaultShortcuts,
        child: child);

    /// The switch's own paint: Material has a CustomPaint too.
    private static CustomPaint? FindSwitchPaint(Element? root)
    {
        if (root?.Widget is CustomPaint { Painter: ToggleablePainter } paint)
        {
            return paint;
        }

        CustomPaint? found = null;
        root?.VisitChildren(child => found ??= FindSwitchPaint(child));
        return found;
    }

    private static SwitchPainter MountAndFindPainter(ThemeData theme, Widget child)
    {
        return FindSwitchPainter(Mount(theme, child).ChildElement);
    }

    private static CustomPaint MountAndFindCustomPaint(ThemeData theme, Widget child)
    {
        CustomPaint? paint = FindSwitchPaint(Mount(theme, child).ChildElement);
        Assert.NotNull(paint);
        return paint!;
    }

    private static TestRootElement Mount(ThemeData theme, Widget child)
    {
        var root = new TestRootElement(MaterialTheme(data: theme, child: child));
        var owner = TestBuildOwner.Create();
        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();
        return root;
    }

    private static SwitchPainter FindSwitchPainter(Element? root)
    {
        CustomPaint? customPaint = FindSwitchPaint(root);
        return Assert.IsType<SwitchPainter>(customPaint?.Painter);
    }

    private sealed class PurpleSwitchAdaptation : Adaptation<SwitchThemeData>
    {
        public override SwitchThemeData Adapt(ThemeData theme, SwitchThemeData defaultValue)
        {
            return theme.Platform switch
            {
                TargetPlatform.IOS or TargetPlatform.MacOS => new SwitchThemeData(
                    ThumbColor: WidgetStateProperty<Color?>.All(Plumix.Material.Colors.LightGreen.Shade500),
                    TrackColor: WidgetStateProperty<Color?>.All(Plumix.Material.Colors.DeepPurple.Shade500)),
                _ => defaultValue,
            };
        }
    }

    private static T RequireRenderObject<T>(Element? element) where T : RenderObject
    {
        Assert.NotNull(element);
        Assert.NotNull(element!.RenderObject);
        return Assert.IsAssignableFrom<T>(element.RenderObject);
    }

    private static TestRootElement MountSwitch(
        ThemeData theme,
        bool value,
        Action<bool>? onChanged,
        Color? activeThumbColor = null,
        ImageProvider? activeThumbImage = null,
        ImageErrorListener? onActiveThumbImageError = null,
        ImageProvider? inactiveThumbImage = null,
        ImageErrorListener? onInactiveThumbImageError = null,
        bool adaptive = false)
    {
        Widget child = adaptive
            ? Switch.Adaptive(
                value: value,
                onChanged: onChanged,
                activeThumbColor: activeThumbColor,
                activeThumbImage: activeThumbImage,
                onActiveThumbImageError: onActiveThumbImageError,
                inactiveThumbImage: inactiveThumbImage,
                onInactiveThumbImageError: onInactiveThumbImageError)
            : new Switch(
                value: value,
                onChanged: onChanged,
                activeThumbColor: activeThumbColor,
                activeThumbImage: activeThumbImage,
                onActiveThumbImageError: onActiveThumbImageError,
                inactiveThumbImage: inactiveThumbImage,
                onInactiveThumbImageError: onInactiveThumbImageError);
        var root = new TestRootElement(MaterialTheme(data: theme, child: child));
        var owner = TestBuildOwner.Create();
        root.Attach(owner);
        owner.BuildScope(root, () => root.Mount(parent: null, newSlot: null));
        owner.PumpFrame();
        return root;
    }

    private static T? FindDescendant<T>(RenderObject? root) where T : RenderObject
    {
        if (root is null)
        {
            return null;
        }

        if (root is T match)
        {
            return match;
        }

        T? result = null;
        root.VisitChildren(child =>
        {
            if (result is not null)
            {
                return;
            }

            result = FindDescendant<T>(child);
        });

        return result;
    }

    private static CupertinoSwitchPainter FindCupertinoPainter(Element? root)
    {
        CustomPaint? customPaint = FindSwitchPaint(root);
        return Assert.IsType<CupertinoSwitchPainter>(customPaint?.Painter);
    }

    private static T? FindWidget<T>(Element? root) where T : Widget
    {
        if (root is null)
        {
            return null;
        }
        if (root.Widget is T match)
        {
            return match;
        }

        T? result = null;
        root.VisitChildren(child => result ??= FindWidget<T>(child));
        return result;
    }

    private static List<T> FindDescendants<T>(RenderObject? root) where T : RenderObject
    {
        var results = new List<T>();
        CollectDescendants(root, results);
        return results;
    }

    private static void CollectDescendants<T>(RenderObject? root, List<T> results) where T : RenderObject
    {
        if (root is null)
        {
            return;
        }

        if (root is T typed)
        {
            results.Add(typed);
        }

        root.VisitChildren(child => CollectDescendants(child, results));
    }

    private static RenderDecoratedBox? FindTrackDecoration(RenderObject root)
    {
        var boxes = FindDescendants<RenderDecoratedBox>(root);
        return boxes.FirstOrDefault(box => box.AsBoxDecoration.Border is not null)
               ?? boxes.FirstOrDefault(box =>
                   box.AsBoxDecoration.Color != null
                   && box.AsBoxDecoration.Color!.Alpha > 0);
    }

    private static RenderDecoratedBox? FindThumbDecoration(RenderObject root)
    {
        return FindDescendants<RenderDecoratedBox>(root)
            .LastOrDefault(box =>
                box.AsBoxDecoration.Color != null
                && box.AsBoxDecoration.Color!.Alpha > 0
                && box.AsBoxDecoration.Border is null);
    }

    private static RenderDecoratedBox? FindDecoratedBoxBySize(
        RenderObject root,
        double width,
        double height,
        double tolerance = 0.01)
    {
        return FindDescendants<RenderDecoratedBox>(root)
            .FirstOrDefault(box =>
                Math.Abs(box.Size.Width - width) <= tolerance
                && Math.Abs(box.Size.Height - height) <= tolerance);
    }

    private static bool IsSize(Size actual, double width, double height, double tolerance = 0.01)
    {
        return Math.Abs(actual.Width - width) <= tolerance
               && Math.Abs(actual.Height - height) <= tolerance;
    }

    private static void DispatchPointerDown(GestureBinding binding, RenderView renderView, int pointer, Offset position)
    {
        binding.HandlePointerEvent(
            renderView,
            new PointerDownEvent(
                pointer: pointer,
                kind: PointerDeviceKind.Mouse,
                position: position,
                buttons: PointerButtons.Primary,
                timestampUtc: DateTime.UtcNow));
    }

    private static void DispatchPointerMove(GestureBinding binding, RenderView renderView, int pointer, Offset position)
    {
        binding.HandlePointerEvent(
            renderView,
            new PointerMoveEvent(
                pointer: pointer,
                kind: PointerDeviceKind.Mouse,
                position: position,
                buttons: PointerButtons.Primary,
                timestampUtc: DateTime.UtcNow));
    }

    private static void DispatchPointerUp(GestureBinding binding, RenderView renderView, int pointer, Offset position)
    {
        binding.HandlePointerEvent(
            renderView,
            new PointerUpEvent(
                pointer: pointer,
                kind: PointerDeviceKind.Mouse,
                position: position,
                buttons: PointerButtons.None,
                timestampUtc: DateTime.UtcNow));
    }

    private static SemanticsNode? FindFirstSemanticsNode(SemanticsNode node, Func<SemanticsNode, bool> predicate)
    {
        if (predicate(node))
        {
            return node;
        }

        foreach (var child in node.Children)
        {
            var found = FindFirstSemanticsNode(child, predicate);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }

    private static Color ApplyOpacity(Color color, double opacity)
    {
        byte alpha = (byte)Math.Clamp((int)Math.Round(255 * opacity), 0, 255);
        return Color.FromARGB(alpha, color.Red, color.Green, color.Blue);
    }

    private static Color AlphaBlend(Color foreground, Color background)
    {
        double foregroundAlpha = foreground.Alpha / 255.0;
        double backgroundAlpha = background.Alpha / 255.0;
        double outputAlpha = foregroundAlpha + (backgroundAlpha * (1.0 - foregroundAlpha));
        byte BlendChannel(int foregroundChannel, int backgroundChannel)
        {
            double numerator = (foregroundChannel * foregroundAlpha)
                               + (backgroundChannel * backgroundAlpha * (1.0 - foregroundAlpha));
            return (byte)Math.Round(numerator / outputAlpha);
        }

        return Color.FromARGB(
            (byte)Math.Round(outputAlpha * 255.0),
            BlendChannel(foreground.Red, background.Red),
            BlendChannel(foreground.Green, background.Green),
            BlendChannel(foreground.Blue, background.Blue));
    }

    private sealed class WidgetRenderHarness : IDisposable
    {
        private readonly BuildOwner _owner = TestBuildOwner.Create();
        private readonly HarnessRootElement _rootElement;
        private readonly PipelineOwner _pipeline;

        public WidgetRenderHarness(Widget rootWidget)
        {
            // Flutter's own widget tests always run under a Directionality; a semantic
            // string without a reading direction is not a legal annotation.
            rootWidget = new Directionality(TextDirection.Ltr, rootWidget);

            RenderView = new RenderView(new FlutterView(new Size(800, 600)));
            _pipeline = new PipelineOwner(RenderView);
            _pipeline.Attach(RenderView);

            _rootElement = new HarnessRootElement(RenderView, rootWidget);
            _rootElement.Attach(_owner);
            _owner.BuildScope(_rootElement, () => _rootElement.Mount(parent: null, newSlot: null));
            _owner.PumpFrame();
        }

        public RenderView RenderView { get; }

        public IReadOnlyList<T> FindWidgets<T>() where T : Widget
        {
            var result = new List<T>();
            Visit(_rootElement, result);
            return result;
        }

        public void Update(Widget widget)
        {
            widget = new Directionality(TextDirection.Ltr, widget);
            _rootElement.Update(widget);
        }

        public void Pump(Size size)
        {
            _owner.PumpFrame(_pipeline, size);
        }

        public SemanticsNode? PumpAndGetSemantics(Size size)
        {
            _owner.PumpFrame(_pipeline, size, semantics: true);
            return _pipeline.SemanticsOwner!.RootNode;
        }

        public void Dispose()
        {
            _rootElement.UnmountRoot();
        }

        private static void Visit<T>(Element element, List<T> result) where T : Widget
        {
            if (element.Widget is T widget)
            {
                result.Add(widget);
            }
            element.VisitChildren(child => Visit(child, result));
        }

        private sealed class HarnessRootElement : Element, IRenderObjectHost
        {
            private readonly RenderView _renderView;
            private Element? _child;

            public HarnessRootElement(RenderView renderView, Widget widget) : base(widget)
            {
                _renderView = renderView;
            }

            public override RenderObject? RenderObject => _child?.RenderObject;

            public override Element? RenderObjectAttachingChild => _child;

            protected override void OnMount()
            {
                base.OnMount();
                Rebuild();
            }

            protected override void PerformRebuild()
            {
                base.PerformRebuild();
                _child = UpdateChild(_child, new Directionality(Plumix.UI.TextDirection.Ltr, Widget), Slot);
            }

            public override void Update(Widget newWidget)
            {
                base.Update(newWidget);
                Owner!.BuildScope(this, () => Rebuild(force: true));
            }

            public override void ForgetChild(Element child)
            {
                if (ReferenceEquals(_child, child))
                {
                    _child = null;
                }
            }

            public override void VisitChildren(Action<Element> visitor)
            {
                if (_child != null)
                {
                    visitor(_child);
                }
            }

            public void InsertRenderObjectChild(RenderObject child, object? slot)
            {
                if (slot != null)
                {
                    throw new InvalidOperationException("HarnessRootElement expects null slot.");
                }

                if (child is not RenderBox renderBox)
                {
                    throw new InvalidOperationException("HarnessRootElement can host only RenderBox.");
                }

                _renderView.Child = renderBox;
            }

            public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot)
            {
                if (!Equals(oldSlot, newSlot))
                {
                    throw new InvalidOperationException("HarnessRootElement does not support non-null slot moves.");
                }
            }

            public void RemoveRenderObjectChild(RenderObject child, object? slot)
            {
                if (slot != null)
                {
                    throw new InvalidOperationException("HarnessRootElement expects null slot.");
                }

                if (ReferenceEquals(_renderView.Child, child))
                {
                    _renderView.Child = null;
                }
            }

        }
    }

    private sealed class TestRootElement : Element, IRenderObjectHost
    {
        private Element? _child;

        public TestRootElement(Widget widget) : base(widget)
        {
        }

        public Element? ChildElement => _child;

        protected override void OnMount()
        {
            base.OnMount();
            Rebuild();
        }

        protected override void PerformRebuild()
        {
            base.PerformRebuild();
            _child = UpdateChild(_child, new Directionality(Plumix.UI.TextDirection.Ltr, Widget), Slot);
        }

        public override void Update(Widget newWidget)
        {
            base.Update(newWidget);
            Owner!.BuildScope(this, () => Rebuild(force: true));
        }

        public override void VisitChildren(Action<Element> visitor)
        {
            if (_child != null)
            {
                visitor(_child);
            }
        }

        public override void ForgetChild(Element child)
        {
            if (ReferenceEquals(_child, child))
            {
                _child = null;
            }
        }


        public void InsertRenderObjectChild(RenderObject child, object? slot)
        {
            if (slot != null)
            {
                throw new InvalidOperationException("TestRootElement expects null slot.");
            }
        }

        public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot)
        {
            if (!Equals(oldSlot, newSlot))
            {
                throw new InvalidOperationException("TestRootElement does not support slot moves.");
            }
        }

        public void RemoveRenderObjectChild(RenderObject child, object? slot)
        {
            if (slot != null)
            {
                throw new InvalidOperationException("TestRootElement expects null slot.");
            }
        }
    }
}
