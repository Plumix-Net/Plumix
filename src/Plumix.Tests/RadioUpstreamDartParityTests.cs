using Plumix.Cupertino;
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

// Dart parity source: material_ui/test/radio_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class RadioUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly ThemeData Theme = new();

    [Fact(DisplayName = "Material2 - Radio is focusable and has correct focus color")]
    public void Material2RadioIsFocusableAndHasCorrectFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Radio");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        int? groupValue = 0;
        var radioKey = new ValueKey<string>("radio");
        Widget BuildApp(bool enabled = true)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Material.Material(child: new Center(child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Container(
                        width: 100,
                        height: 100,
                        color: MaterialColors.White,
                        child: new Radio<int?>(
                            key: radioKey,
                            value: 0,
                            onChanged: enabled
                                ? newValue =>
                                {
                                    setState(() =>
                                    {
                                        groupValue = newValue;
                                    });
                                }
                                : null,
                            focusColor: MaterialColors.Orange[500],
                            autofocus: true,
                            focusNode: focusNode,
                            groupValue: groupValue));
                }))));
        }

        tester.PumpWidget(BuildApp());

        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Orange[500])
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: new Color(0xff2196f3))
                .Circle(color: new Color(0xff2196f3)));

        // Check when the radio isn't selected.
        groupValue = 1;
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Orange[500])
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: new Color(0x8a000000), style: PaintingStyle.Stroke, strokeWidth: 2.0));

        // Check when the radio is selected, but disabled.
        groupValue = 0;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        Assert.False(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: new Color(0x61000000))
                .Circle(color: new Color(0x61000000)));
        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material3 - Radio is focusable and has correct focus color")]
    public void Material3RadioIsFocusableAndHasCorrectFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Radio");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        int? groupValue = 0;
        var radioKey = new ValueKey<string>("radio");
        var theme = new ThemeData();
        Widget BuildApp(bool enabled = true)
        {
            return new MaterialApp(
                theme: theme,
                home: new Material.Material(child: new Center(child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Container(
                        width: 100,
                        height: 100,
                        color: MaterialColors.White,
                        child: new Radio<int?>(
                            key: radioKey,
                            value: 0,
                            onChanged: enabled
                                ? newValue =>
                                {
                                    setState(() =>
                                    {
                                        groupValue = newValue;
                                    });
                                }
                                : null,
                            focusColor: MaterialColors.Orange[500],
                            autofocus: true,
                            focusNode: focusNode,
                            groupValue: groupValue));
                }))));
        }

        tester.PumpWidget(BuildApp());

        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Orange[500])
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Primary)
                .Circle(color: theme.ColorScheme.Primary));

        // Check when the radio isn't selected.
        groupValue = 1;
        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect()
                .Circle(color: MaterialColors.Orange[500])
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.OnSurface));

        // Check when the radio is selected, but disabled.
        groupValue = 0;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        Assert.False(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.OnSurface.WithOpacity(0.38))
                .Circle(color: theme.ColorScheme.OnSurface.WithOpacity(0.38)));
        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material2 - Radio can be hovered and has correct hover color")]
    public void Material2RadioCanBeHoveredAndHasCorrectHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        int? groupValue = 0;
        var radioKey = new ValueKey<string>("radio");
        Widget BuildApp(bool enabled = true)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Material.Material(child: new Center(child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Container(
                        width: 100,
                        height: 100,
                        color: MaterialColors.White,
                        child: new Radio<int?>(
                            key: radioKey,
                            value: 0,
                            onChanged: enabled
                                ? newValue =>
                                {
                                    setState(() =>
                                    {
                                        groupValue = newValue;
                                    });
                                }
                                : null,
                            hoverColor: MaterialColors.Orange[500],
                            groupValue: groupValue));
                }))));
        }

        tester.PumpWidget(BuildApp());

        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: new Color(0xff2196f3))
                .Circle(color: new Color(0xff2196f3)));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByKey(radioKey)));

        // Check when the radio isn't selected.
        groupValue = 1;
        tester.PumpWidget(BuildApp());
        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Orange[500])
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: new Color(0x8a000000), style: PaintingStyle.Stroke, strokeWidth: 2.0));

        // Check when the radio is selected, but disabled.
        groupValue = 0;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: new Color(0x61000000))
                .Circle(color: new Color(0x61000000)));
    }

    [Fact(DisplayName = "Material3 - Radio can be hovered and has correct hover color")]
    public void Material3RadioCanBeHoveredAndHasCorrectHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        int? groupValue = 0;
        var radioKey = new ValueKey<string>("radio");
        var theme = new ThemeData();
        Widget BuildApp(bool enabled = true)
        {
            return new MaterialApp(
                theme: theme,
                home: new Material.Material(child: new Center(child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Container(
                        width: 100,
                        height: 100,
                        color: MaterialColors.White,
                        child: new Radio<int?>(
                            key: radioKey,
                            value: 0,
                            onChanged: enabled
                                ? newValue =>
                                {
                                    setState(() =>
                                    {
                                        groupValue = newValue;
                                    });
                                }
                                : null,
                            hoverColor: MaterialColors.Orange[500],
                            groupValue: groupValue));
                }))));
        }

        tester.PumpWidget(BuildApp());

        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Primary)
                .Circle(color: theme.ColorScheme.Primary));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByKey(radioKey)));

        // Check when the radio isn't selected.
        groupValue = 1;
        tester.PumpWidget(BuildApp());
        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Orange[500])
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.OnSurface, style: PaintingStyle.Stroke, strokeWidth: 2.0));

        // Check when the radio is selected, but disabled.
        groupValue = 0;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.Pump();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.OnSurface.WithOpacity(0.38))
                .Circle(color: theme.ColorScheme.OnSurface.WithOpacity(0.38)));
    }

    [Fact(DisplayName = "Radio responds to density changes.")]
    public void RadioRespondsToDensityChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        void BuildTest(VisualDensity visualDensity)
        {
            tester.PumpWidget(new MaterialApp(
                theme: Theme,
                home: new Material.Material(child: new Center(child: new Radio<int?>(
                    visualDensity: visualDensity,
                    key: key,
                    onChanged: _ => { },
                    value: 0,
                    groupValue: 0)))));
        }

        BuildTest(VisualDensity.Standard);
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(key));
        tester.PumpAndSettle();
        Assert.Equal(new Size(48, 48), box.Size);

        BuildTest(new VisualDensity(horizontal: 3.0, vertical: 3.0));
        tester.PumpAndSettle();
        Assert.Equal(new Size(60, 60), box.Size);

        BuildTest(new VisualDensity(horizontal: -3.0, vertical: -3.0));
        tester.PumpAndSettle();
        Assert.Equal(new Size(36, 36), box.Size);

        BuildTest(new VisualDensity(horizontal: 3.0, vertical: -3.0));
        tester.PumpAndSettle();
        Assert.Equal(new Size(60, 36), box.Size);
    }

    [Fact(DisplayName = "Radio button fill color resolves in enabled/disabled states")]
    public void RadioButtonFillColorResolvesInEnabledDisabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeEnabledFillColor = new Color(0xFF000001);
        var activeDisabledFillColor = new Color(0xFF000002);
        var inactiveEnabledFillColor = new Color(0xFF000003);
        var inactiveDisabledFillColor = new Color(0xFF000004);

        Color GetFillColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activeDisabledFillColor;
                }
                return inactiveDisabledFillColor;
            }
            if (states.Contains(WidgetState.Selected))
            {
                return activeEnabledFillColor;
            }
            return inactiveEnabledFillColor;
        }

        WidgetStateColor fillColor = WidgetStateColor.ResolveWith(GetFillColor);

        int? groupValue = 0;
        var radioKey = new ValueKey<string>("radio");
        Widget BuildApp(bool enabled)
        {
            return new MaterialApp(
                theme: Theme,
                home: new Material.Material(child: new Center(child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Container(
                        width: 100,
                        height: 100,
                        color: MaterialColors.White,
                        child: new Radio<int?>(
                            key: radioKey,
                            value: 0,
                            fillColor: fillColor,
                            onChanged: enabled
                                ? newValue =>
                                {
                                    setState(() =>
                                    {
                                        groupValue = newValue;
                                    });
                                }
                                : null,
                            groupValue: groupValue));
                }))));
        }

        tester.PumpWidget(BuildApp(enabled: true));

        // Selected and enabled.
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: activeEnabledFillColor)
                .Circle(color: activeEnabledFillColor));

        // Check when the radio isn't selected.
        groupValue = 1;
        tester.PumpWidget(BuildApp(enabled: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: inactiveEnabledFillColor, style: PaintingStyle.Stroke, strokeWidth: 2.0));

        // Check when the radio is selected, but disabled.
        groupValue = 0;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: activeDisabledFillColor)
                .Circle(color: activeDisabledFillColor));

        // Check when the radio is unselected and disabled.
        groupValue = 1;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: inactiveDisabledFillColor, style: PaintingStyle.Stroke, strokeWidth: 2.0));
    }

    [Fact(DisplayName = "Material2 - Radio fill color resolves in hovered/focused states")]
    public void Material2RadioFillColorResolvesInHoveredFocusedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "radio");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredFillColor = new Color(0xFF000001);
        var focusedFillColor = new Color(0xFF000002);

        Color GetFillColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredFillColor;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusedFillColor;
            }
            return MaterialColors.Transparent;
        }

        WidgetStateColor fillColor = WidgetStateColor.ResolveWith(GetFillColor);

        int? groupValue = 0;
        var radioKey = new ValueKey<string>("radio");
        var theme = new ThemeData(useMaterial3: false);
        Widget BuildApp()
        {
            return new MaterialApp(
                theme: theme,
                home: new Material.Material(child: new Center(child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Container(
                        width: 100,
                        height: 100,
                        color: MaterialColors.White,
                        child: new Radio<int?>(
                            autofocus: true,
                            focusNode: focusNode,
                            key: radioKey,
                            value: 0,
                            fillColor: fillColor,
                            onChanged: newValue =>
                            {
                                setState(() =>
                                {
                                    groupValue = newValue;
                                });
                            },
                            groupValue: groupValue));
                }))));
        }

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Black12)
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: focusedFillColor));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(radioKey)));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: theme.HoverColor)
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: hoveredFillColor));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material3 - Radio fill color resolves in hovered/focused states")]
    public void Material3RadioFillColorResolvesInHoveredFocusedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "radio");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredFillColor = new Color(0xFF000001);
        var focusedFillColor = new Color(0xFF000002);

        Color GetFillColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredFillColor;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusedFillColor;
            }
            return MaterialColors.Transparent;
        }

        WidgetStateColor fillColor = WidgetStateColor.ResolveWith(GetFillColor);

        int? groupValue = 0;
        var radioKey = new ValueKey<string>("radio");
        var theme = new ThemeData();
        Widget BuildApp()
        {
            return new MaterialApp(
                theme: theme,
                home: new Material.Material(child: new Center(child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Container(
                        width: 100,
                        height: 100,
                        color: MaterialColors.White,
                        child: new Radio<int?>(
                            autofocus: true,
                            focusNode: focusNode,
                            key: radioKey,
                            value: 0,
                            fillColor: fillColor,
                            onChanged: newValue =>
                            {
                                setState(() =>
                                {
                                    groupValue = newValue;
                                });
                            },
                            groupValue: groupValue));
                }))));
        }

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect()
                .Circle(color: theme.ColorScheme.Primary.WithOpacity(0.1))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: focusedFillColor));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(radioKey)));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: theme.ColorScheme.Primary.WithOpacity(0.08))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: hoveredFillColor));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Radio overlay color resolves in active/pressed/focused/hovered states")]
    public void RadioOverlayColorResolvesInActivePressedFocusedHoveredStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Radio");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;

        var fillColor = new Color(0xFF000000);
        var activePressedOverlayColor = new Color(0xFF000001);
        var inactivePressedOverlayColor = new Color(0xFF000002);
        var hoverOverlayColor = new Color(0xFF000003);
        var focusOverlayColor = new Color(0xFF000004);
        var hoverColor = new Color(0xFF000005);
        var focusColor = new Color(0xFF000006);

        Color? GetOverlayColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activePressedOverlayColor;
                }
                return inactivePressedOverlayColor;
            }
            if (states.Contains(WidgetState.Hovered))
            {
                return hoverOverlayColor;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusOverlayColor;
            }
            return null;
        }

        double splashRadius = 24.0;

        Finder FindRadio()
        {
            return Find.ByWidgetPredicate(widget => widget is Radio<bool>);
        }

        MaterialInkController? GetRadioMaterial(FrameworkDartTester tester)
        {
            return Material.Material.Of(tester.Element(FindRadio()));
        }

        Widget BuildRadio(bool active = false, bool focused = false, bool useOverlay = true)
        {
            return new MaterialApp(
                theme: Theme,
                home: new Scaffold(body: new Radio<bool>(
                    focusNode: focusNode,
                    autofocus: focused,
                    value: active,
                    groupValue: true,
                    onChanged: _ => { },
                    fillColor: new WidgetStatePropertyAll<Color?>(fillColor),
                    overlayColor: useOverlay ? WidgetStateProperty<Color?>.ResolveWith(GetOverlayColor) : null,
                    hoverColor: hoverColor,
                    focusColor: focusColor,
                    splashRadius: splashRadius)));
        }

        tester.PumpWidget(BuildRadio(useOverlay: false));
        tester.StartGesture(tester.GetCenter(FindRadio()), PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)GetRadioMaterial(tester)!,
            PaintPattern.Paints
                .Circle(color: fillColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha), radius: splashRadius));

        tester.PumpWidget(BuildRadio(active: true, useOverlay: false));
        tester.StartGesture(tester.GetCenter(FindRadio()), PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)GetRadioMaterial(tester)!,
            PaintPattern.Paints
                .Circle(color: fillColor.WithAlpha(MaterialSwitchState.RadialReactionAlpha), radius: splashRadius));

        tester.PumpWidget(BuildRadio());
        tester.StartGesture(tester.GetCenter(FindRadio()), PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)GetRadioMaterial(tester)!,
            PaintPattern.Paints
                .Circle(color: inactivePressedOverlayColor, radius: splashRadius));

        tester.PumpWidget(BuildRadio(active: true));
        tester.StartGesture(tester.GetCenter(FindRadio()), PointerDeviceKind.Touch);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)GetRadioMaterial(tester)!,
            PaintPattern.Paints
                .Circle(color: activePressedOverlayColor, radius: splashRadius));

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildRadio(focused: true));
        tester.PumpAndSettle();

        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)GetRadioMaterial(tester)!,
            PaintPattern.Paints
                .Circle(color: focusOverlayColor, radius: splashRadius));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(FindRadio()));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)GetRadioMaterial(tester)!,
            PaintPattern.Paints
                .Circle(color: hoverOverlayColor, radius: splashRadius));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material2 - Radio button default colors")]
    public void Material2RadioButtonDefaultColors()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildRadio(bool enabled = true, bool selected = true)
        {
            return new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Scaffold(body: new Radio<bool>(
                    value: true,
                    groupValue: true,
                    onChanged: enabled ? _ => { } : null)));
        }

        tester.PumpWidget(BuildRadio());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: new Color(0xFF2196F3))
                .Circle(color: new Color(0xFF2196F3))
                .Restore());

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildRadio(selected: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Save()
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: new Color(0xFF2196F3))
                .Restore());

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildRadio(enabled: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: MaterialColors.Black38));
    }

    [Fact(DisplayName = "Material3 - Radio button default colors")]
    public void Material3RadioButtonDefaultColors()
    {
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();
        Widget BuildRadio(bool enabled = true, bool selected = true)
        {
            return new MaterialApp(
                theme: theme,
                home: new Scaffold(body: new Radio<bool>(
                    value: true,
                    groupValue: true,
                    onChanged: enabled ? _ => { } : null)));
        }

        tester.PumpWidget(BuildRadio());
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Primary)
                .Circle(color: theme.ColorScheme.Primary)
                .Restore());

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildRadio(selected: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Save()
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Primary)
                .Restore());

        tester.PumpWidget(new Container());
        tester.PumpWidget(BuildRadio(enabled: false));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Radio<bool>>())),
            PaintPattern.Paints
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.OnSurface.WithOpacity(0.38)));
    }

    [Fact(DisplayName = "Material2 - Radio default overlayColor and fillColor resolves pressed state")]
    public void Material2RadioDefaultOverlayColorAndFillColorResolvesPressedState()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Radio");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var theme = new ThemeData(useMaterial3: false);

        Finder FindRadio()
        {
            return Find.ByWidgetPredicate(widget => widget is Radio<bool>);
        }

        MaterialInkController? GetRadioMaterial(FrameworkDartTester tester)
        {
            return Material.Material.Of(tester.Element(FindRadio()));
        }

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Radio<bool>(
                focusNode: focusNode,
                value: true,
                groupValue: true,
                onChanged: _ => { }))));

        // Hover
        Offset center = tester.GetCenter(Find.ByType<Radio<bool>>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)GetRadioMaterial(tester)!,
            PaintPattern.Paints
                .Circle(color: theme.HoverColor)
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Secondary));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)GetRadioMaterial(tester)!,
            PaintPattern.Paints
                .Circle(color: theme.ColorScheme.Secondary.WithAlpha(MaterialSwitchState.RadialReactionAlpha))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Secondary));
        // Remove pressed and hovered states
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)GetRadioMaterial(tester)!,
            PaintPattern.Paints
                .Circle(color: theme.FocusColor)
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Secondary));
        focusNode.Dispose();
    }

    [Fact(DisplayName = "Material3 - Radio default overlayColor and fillColor resolves pressed state")]
    public void Material3RadioDefaultOverlayColorAndFillColorResolvesPressedState()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Radio");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var theme = new ThemeData();

        Finder FindRadio()
        {
            return Find.ByWidgetPredicate(widget => widget is Radio<bool>);
        }

        MaterialInkController? GetRadioMaterial(FrameworkDartTester tester)
        {
            return Material.Material.Of(tester.Element(FindRadio()));
        }

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Radio<bool>(
                focusNode: focusNode,
                value: true,
                groupValue: true,
                onChanged: _ => { }))));

        // Hover
        Offset center = tester.GetCenter(Find.ByType<Radio<bool>>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)GetRadioMaterial(tester)!,
            PaintPattern.Paints
                .Circle(color: theme.ColorScheme.Primary.WithOpacity(0.08))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Primary));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)GetRadioMaterial(tester)!,
            PaintPattern.Paints
                .Circle(color: theme.ColorScheme.OnSurface.WithOpacity(0.1))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Primary));
        // Remove pressed and hovered states
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)GetRadioMaterial(tester)!,
            PaintPattern.Paints
                .Circle(color: theme.ColorScheme.Primary.WithOpacity(0.1))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Primary));
        focusNode.Dispose();
    }

    [Fact(DisplayName = "Radio button background color resolves in enabled/disabled states")]
    public void RadioButtonBackgroundColorResolvesInEnabledDisabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeEnabledBackgroundColor = new Color(0xFF000001);
        var activeDisabledBackgroundColor = new Color(0xFF000002);
        var inactiveEnabledBackgroundColor = new Color(0xFF000003);
        var inactiveDisabledBackgroundColor = new Color(0xFF000004);

        Color GetBackgroundColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activeDisabledBackgroundColor;
                }
                return inactiveDisabledBackgroundColor;
            }
            if (states.Contains(WidgetState.Selected))
            {
                return activeEnabledBackgroundColor;
            }
            return inactiveEnabledBackgroundColor;
        }

        WidgetStateColor backgroundColor = WidgetStateColor.ResolveWith(GetBackgroundColor);

        int? groupValue = 0;
        var radioKey = new ValueKey<string>("radio");
        Widget BuildApp(bool enabled)
        {
            return new MaterialApp(
                theme: Theme,
                home: new Material.Material(child: new Center(child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Container(
                        width: 100,
                        height: 100,
                        color: MaterialColors.White,
                        child: new RadioGroup<int?>(
                            groupValue: groupValue,
                            onChanged: newValue =>
                            {
                                setState(() =>
                                {
                                    groupValue = newValue;
                                });
                            },
                            child: new Radio<int?>(
                                key: radioKey,
                                value: 0,
                                backgroundColor: backgroundColor,
                                enabled: enabled)));
                }))));
        }

        tester.PumpWidget(BuildApp(enabled: true));

        // Selected and enabled.
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: activeEnabledBackgroundColor));

        // Check when the radio isn't selected.
        groupValue = 1;
        tester.PumpWidget(BuildApp(enabled: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: inactiveEnabledBackgroundColor));

        // Check when the radio is selected, but disabled.
        groupValue = 0;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: activeDisabledBackgroundColor));

        // Check when the radio is unselected and disabled.
        groupValue = 1;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: inactiveDisabledBackgroundColor));
    }

    [Fact(DisplayName = "Radio background color resolves in hovered/focused states")]
    public void RadioBackgroundColorResolvesInHoveredFocusedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "radio");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredBackgroundColor = new Color(0xFF000001);
        var focusedBackgroundColor = new Color(0xFF000002);

        Color GetBackgroundColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredBackgroundColor;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusedBackgroundColor;
            }
            return MaterialColors.Transparent;
        }

        WidgetStateColor backgroundColor = WidgetStateColor.ResolveWith(GetBackgroundColor);

        int? groupValue = 0;
        var radioKey = new ValueKey<string>("radio");
        var theme = new ThemeData();
        Widget BuildApp()
        {
            return new MaterialApp(
                theme: theme,
                home: new Material.Material(child: new Center(child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Container(
                        width: 100,
                        height: 100,
                        color: MaterialColors.White,
                        child: new RadioGroup<int?>(
                            groupValue: groupValue,
                            onChanged: newValue =>
                            {
                                setState(() =>
                                {
                                    groupValue = newValue;
                                });
                            },
                            child: new Radio<int?>(
                                autofocus: true,
                                focusNode: focusNode,
                                key: radioKey,
                                value: 0,
                                backgroundColor: backgroundColor)));
                }))));
        }

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect()
                .Circle(color: theme.ColorScheme.Primary.WithValues(alpha: 0.1))
                .Circle(color: focusedBackgroundColor));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(radioKey)));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: theme.ColorScheme.Primary.WithValues(alpha: 0.08))
                .Circle(color: hoveredBackgroundColor));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Radio button side resolves in enabled/disabled states")]
    public void RadioButtonSideResolvesInEnabledDisabledStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var activeEnabledSide = new BorderSide(color: new Color(0xFF000001));
        var activeDisabledSide = new BorderSide(color: new Color(0xFF000002), width: 2);
        var inactiveEnabledSide = new BorderSide(color: new Color(0xFF000003), width: 3);
        var inactiveDisabledSide = new BorderSide(color: new Color(0xFF000004), width: 4);

        BorderSide? GetSide(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                if (states.Contains(WidgetState.Selected))
                {
                    return activeDisabledSide;
                }
                return inactiveDisabledSide;
            }
            if (states.Contains(WidgetState.Selected))
            {
                return activeEnabledSide;
            }
            return inactiveEnabledSide;
        }

        var side = WidgetStateBorderSide.ResolveWith(GetSide);

        int? groupValue = 0;
        var radioKey = new ValueKey<string>("radio");
        Widget BuildApp(bool enabled)
        {
            return new MaterialApp(
                theme: Theme,
                home: new Material.Material(child: new Center(child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Container(
                        width: 100,
                        height: 100,
                        color: MaterialColors.White,
                        child: new RadioGroup<int?>(
                            groupValue: groupValue,
                            onChanged: newValue =>
                            {
                                setState(() =>
                                {
                                    groupValue = newValue;
                                });
                            },
                            child: new Radio<int?>(key: radioKey, value: 0, side: side, enabled: enabled)));
                }))));
        }

        tester.PumpWidget(BuildApp(enabled: true));

        // Selected and enabled.
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: activeEnabledSide.Color, strokeWidth: activeEnabledSide.Width));

        // Check when the radio isn't selected.
        groupValue = 1;
        tester.PumpWidget(BuildApp(enabled: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: inactiveEnabledSide.Color, strokeWidth: inactiveEnabledSide.Width));

        // Check when the radio is selected, but disabled.
        groupValue = 0;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: activeDisabledSide.Color, strokeWidth: activeDisabledSide.Width));

        // Check when the radio is unselected and disabled.
        groupValue = 1;
        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: inactiveDisabledSide.Color, strokeWidth: inactiveDisabledSide.Width));
    }

    [Fact(DisplayName = "Radio background color resolves in hovered/focused states")]
    public void RadioBackgroundColorResolvesInHoveredFocusedStates2()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "radio");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var hoveredSide = new BorderSide(color: new Color(0xFF000001));
        var focusedSide = new BorderSide(color: new Color(0xFF000002), width: 2);

        BorderSide? GetSide(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredSide;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusedSide;
            }
            return null;
        }

        var side = WidgetStateBorderSide.ResolveWith(GetSide);

        int? groupValue = 0;
        var radioKey = new ValueKey<string>("radio");
        var theme = new ThemeData();
        Widget BuildApp()
        {
            return new MaterialApp(
                theme: theme,
                home: new Material.Material(child: new Center(child: new StatefulBuilder(builder: (_, setState) =>
                {
                    return new Container(
                        width: 100,
                        height: 100,
                        color: MaterialColors.White,
                        child: new RadioGroup<int?>(
                            groupValue: groupValue,
                            onChanged: newValue =>
                            {
                                setState(() =>
                                {
                                    groupValue = newValue;
                                });
                            },
                            child: new Radio<int?>(
                                autofocus: true,
                                focusNode: focusNode,
                                key: radioKey,
                                value: 0,
                                side: side)));
                }))));
        }

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect()
                .Circle(color: theme.ColorScheme.Primary.WithValues(alpha: 0.1))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: focusedSide.Color, strokeWidth: focusedSide.Width));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(radioKey)));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: theme.ColorScheme.Primary.WithValues(alpha: 0.08))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: hoveredSide.Color, strokeWidth: hoveredSide.Width));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Radio inner radius resolves in hovered/focused states")]
    public void RadioInnerRadiusResolvesInHoveredFocusedStates()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "radio");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        double hoveredInnerRadius = 1;
        double focusedInnerRadius = 2;
        double? GetInnerRadius(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Hovered))
            {
                return hoveredInnerRadius;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusedInnerRadius;
            }
            return null;
        }

        WidgetStateProperty<double?> innerRadius = WidgetStateProperty<double?>.ResolveWith(GetInnerRadius);

        int value = 0;
        var radioKey = new ValueKey<string>("radio");
        var theme = new ThemeData();
        Widget BuildApp()
        {
            return new MaterialApp(
                theme: theme,
                home: new Material.Material(child: new Center(child: new StatefulBuilder(builder: (_, _) =>
                {
                    return new Container(
                        width: 100,
                        height: 100,
                        color: MaterialColors.White,
                        child: new RadioGroup<int?>(
                            groupValue: value,
                            onChanged: _ => { },
                            child: new Radio<int?>(
                                autofocus: true,
                                focusNode: focusNode,
                                key: radioKey,
                                value: value,
                                innerRadius: innerRadius)));
                }))));
        }

        tester.PumpWidget(BuildApp());
        tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect()
                .Circle(color: theme.ColorScheme.Primary.WithValues(alpha: 0.1))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Primary)
                .Circle(radius: focusedInnerRadius, color: theme.ColorScheme.Primary));

        // Start hovering
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByKey(radioKey)));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByKey(radioKey))),
            PaintPattern.Paints
                .Rect(color: new Color(0xffffffff), rect: Rect.FromLTRB(350.0, 250.0, 450.0, 350.0))
                .Circle(color: theme.ColorScheme.Primary.WithValues(alpha: 0.08))
                .Circle(color: MaterialColors.Transparent)
                .Circle(color: theme.ColorScheme.Primary)
                .Circle(radius: hoveredInnerRadius, color: theme.ColorScheme.Primary));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Unselected radio should be vocalized via hint on iOS/macOS platform")]
    public void UnselectedRadioShouldBeVocalizedViaHintOnIOSMacOSPlatform()
    {
        using FrameworkDartTester tester = CreateTester();
        WidgetsLocalizations localizations = new DefaultWidgetsLocalizations();
        tester.PumpWidget(new MaterialApp(
            theme: Theme,
            home: new Material.Material(child: new RadioGroup<int?>(
                groupValue: 2,
                onChanged: _ => { },
                child: new Radio<int?>(value: 1)))));
        SemanticsNode semanticNode = tester.GetSemantics(Find.ByType<Focus>().Last);
        if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS
            || PlatformDefaults.TargetPlatform == TargetPlatform.MacOS)
        {
            Assert.Equal(localizations.RadioButtonUnselectedLabel, semanticNode.Hint);
        }
        else
        {
            Assert.True(string.IsNullOrEmpty(semanticNode.Hint));
        }
    }

    [Fact(DisplayName = "Selected radio should be vocalized via the selected flag on all platforms")]
    public void SelectedRadioShouldBeVocalizedViaTheSelectedFlagOnAllPlatforms()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: Theme,
            home: new Material.Material(child: new RadioGroup<int?>(
                groupValue: 1,
                onChanged: _ => { },
                child: new Radio<int?>(value: 1)))));

        SemanticsNode semanticNode = tester.GetSemantics(Find.ByType<Focus>().Last);
        // Radio semantics should not have hint.
        Assert.True(string.IsNullOrEmpty(semanticNode.Hint));
    }
}
