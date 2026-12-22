// These tests read Dart-deprecated members (`ignoringSemantics`, `filter`) on purpose.
#pragma warning disable CS0618

using Avalonia.Media;
using Plumix.Foundation;
using Plumix.Cupertino;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MaterialDesktopTextSelectionToolbarTests : IDisposable
{
    public MaterialDesktopTextSelectionToolbarTests()
    {
        SchedulerBinding.ResetForTests();
        PlatformDefaults.DebugTargetPlatformOverride = null;
    }

    public void Dispose()
    {
        PlatformDefaults.DebugTargetPlatformOverride = null;
        SchedulerBinding.ResetForTests();
    }

    [Fact]
    public void DesktopToolbar_ValidatesChildrenAndExposesFlutterConstants()
    {
        Assert.Throws<ArgumentException>(() => new DesktopTextSelectionToolbar(default, []));
        Assert.Equal(8.0, DesktopTextSelectionToolbar.ToolbarScreenPadding);
        Assert.Equal(222.0, DesktopTextSelectionToolbar.ToolbarWidth);
    }

    [Fact]
    public void LayoutDelegate_LoosensChildAndClampsOnlyPositiveViewportOverhang()
    {
        var constraints = new BoxConstraints(MinWidth: 80, MaxWidth: 300, MinHeight: 60, MaxHeight: 200);
        var layoutDelegate = new DesktopTextSelectionToolbarLayoutDelegate(new Offset(260, 180));

        Assert.Equal(new BoxConstraints(MaxWidth: 300, MaxHeight: 200),
            layoutDelegate.GetConstraintsForChild(constraints));
        Assert.Equal(new Offset(180, 150),
            layoutDelegate.GetPositionForChild(new Size(300, 200), new Size(120, 50)));

        var negativeAnchor = new DesktopTextSelectionToolbarLayoutDelegate(new Offset(-12, -7));
        Assert.Equal(new Offset(-12, -7),
            negativeAnchor.GetPositionForChild(new Size(300, 200), new Size(120, 50)));
        Assert.True(layoutDelegate.ShouldRelayout(
            new DesktopTextSelectionToolbarLayoutDelegate(new Offset(20, 30))));
        Assert.False(layoutDelegate.ShouldRelayout(
            new DesktopTextSelectionToolbarLayoutDelegate(new Offset(260, 180))));
    }

    [Fact]
    public void DesktopToolbar_AppliesSafePaddingCardSurfaceWidthAndBottomRightClamping()
    {
        using var harness = CreateHarness(
            ThemeData.Light,
            new DesktopTextSelectionToolbar(
                anchor: new Offset(380, 280),
                children:
                [
                    new DesktopTextSelectionToolbarButton(() => { }, new Text("Copy")),
                    new DesktopTextSelectionToolbarButton(() => { }, new Text("Paste")),
                ]),
            padding: EdgeInsets.FromLTRB(0, 12, 0, 0));

        harness.Pump(new Size(400, 300));

        var padding = Assert.Single(FindDescendants<RenderPadding>(harness.RenderView), value =>
            value.Padding == EdgeInsets.FromLTRB(8, 20, 8, 8));
        Assert.Equal(new Size(400, 300), padding.Size);

        var customLayout = Assert.Single(FindDescendants<RenderCustomSingleChildLayoutBox>(harness.RenderView));
        Assert.Equal(new Size(384, 272), customLayout.Size);
        Assert.Equal(new Offset(162, 176), ((BoxParentData)customLayout.Child!.parentData!).offset);

        Assert.Contains(FindDescendants<RenderConstrainedBox>(harness.RenderView), box =>
            box.AdditionalConstraints == BoxConstraints.TightFor(width: 222));
        // Dart's Material clips through its physical shape (RenderPhysicalShape with a ShapeBorderClipper).
        Assert.Contains(FindDescendants<RenderPhysicalShape>(harness.RenderView), clip =>
            clip.Clipper is ShapeBorderClipper { Shape: RoundedRectangleBorder rounded }
            && rounded.BorderRadius.Resolve(TextDirection.Ltr) == BorderRadius.Circular(7));
        Assert.Contains(MaterialSurfaceProbe.FindAll(harness.RenderView), box =>
            box.Color == ThemeData.Light.CardColor
            && box.BorderRadius == BorderRadius.Circular(7));
    }

    [Fact]
    public void DesktopToolbarButton_UsesFlutterGeometryTypographyCursorAndTapSemantics()
    {
        int taps = 0;
        using var harness = CreateHarness(
            ThemeData.Light,
            new Builder(context => DesktopTextSelectionToolbarButton.Text(
                context,
                () => taps++,
                "Copy a very long selection")));

        SemanticsNode? semantics = harness.PumpAndGetSemantics(new Size(222, 60));

        Assert.Contains(FindDescendants<RenderConstrainedBox>(harness.RenderView), box =>
            box.AdditionalConstraints == BoxConstraints.TightFor(width: double.PositiveInfinity));
        Assert.Contains(FindDescendants<RenderConstrainedBox>(harness.RenderView), box =>
            box.AdditionalConstraints.MinWidth == 48
            && box.AdditionalConstraints.MinHeight == 36);
        Assert.Contains(FindDescendants<RenderPadding>(harness.RenderView), value =>
            value.Padding == EdgeInsets.FromLTRB(20, 0, 20, 3));
        Assert.Contains(FindDescendants<RenderPositionedBox>(harness.RenderView), align =>
            align.Alignment == Alignment.CenterLeft);

        RenderParagraph paragraph = Assert.Single(FindDescendants<RenderParagraph>(harness.RenderView), value =>
            value.PlainText == "Copy a very long selection");
        Assert.Equal(14.0, paragraph.FontSize);
        Assert.Equal(-0.15, paragraph.LetterSpacing);
        Assert.Equal(FontWeight.Normal, paragraph.FontWeight);
        Assert.Equal(TextOverflow.Ellipsis, paragraph.Overflow);
        // Colors.black87 (0xDD000000) on a light color scheme, whatever its onSurface.
        Assert.Equal(
            Plumix.Material.Colors.Black87,
            Assert.IsType<SolidColorBrush>(paragraph.Foreground).Color.ToPlumix());

        SemanticsNode actionNode = Assert.IsType<SemanticsNode>(FindSemantics(
            semantics,
            node => node.Actions.HasFlag(SemanticsActions.Tap)));
        Assert.True(actionNode.PerformAction(SemanticsActions.Tap));
        Assert.Equal(1, taps);

        // The button's `ButtonStyle.mouseCursor` is the basic cursor, so its mouse region carries
        // it rather than the ink response's `clickable` default.
        RenderMouseRegion listener = Assert.Single(
            FindDescendants<RenderMouseRegion>(harness.RenderView),
            value => value.OnEnter is not null && value.OnExit is not null);
        Assert.Equal(SystemMouseCursors.Basic, listener.Cursor);
    }

    [Fact]
    public void DesktopToolbarButton_DarkThemeUsesWhiteTextAndNullCallbackIsDisabled()
    {
        using var harness = CreateHarness(
            ThemeData.Dark,
            new Builder(context => DesktopTextSelectionToolbarButton.Text(context, null, "Paste")));

        SemanticsNode? semantics = harness.PumpAndGetSemantics(new Size(222, 60));
        RenderParagraph paragraph = Assert.Single(FindDescendants<RenderParagraph>(harness.RenderView), value =>
            value.PlainText == "Paste");

        Assert.Equal(Colors.White, Assert.IsType<SolidColorBrush>(paragraph.Foreground).Color.ToPlumix());
        Assert.Null(FindSemantics(semantics, node => node.Actions.HasFlag(SemanticsActions.Tap)));
    }

    [Fact]
    public void DesktopToolbarButton_IgnoresCustomOnSurfaceLikeDart()
    {
        using var harness = CreateHarness(
            ThemeData.Light with
            {
                ColorScheme = ThemeData.Light.ColorScheme.CopyWith(onSurface: Plumix.Material.Colors.DeepOrange),
            },
            new Builder(context => DesktopTextSelectionToolbarButton.Text(context, () => { }, "Custom")));

        harness.Pump(new Size(222, 60));
        RenderParagraph paragraph = Assert.Single(FindDescendants<RenderParagraph>(harness.RenderView), value =>
            value.PlainText == "Custom");

        // TODO(hansmuller) in Dart: the color follows the brightness only, not onSurface.
        Assert.Equal(
            Plumix.Material.Colors.Black87,
            Assert.IsType<SolidColorBrush>(paragraph.Foreground).Color.ToPlumix());
    }

    [Fact]
    public void TextSelectionToolbar_ValidatesChildrenAndExposesFlutterConstants()
    {
        Assert.Throws<ArgumentException>(() => new TextSelectionToolbar(default, default, []));
        Assert.Equal(22.0, TextSelectionToolbar.HandleSize);
        Assert.Equal(20.0, TextSelectionToolbar.ToolbarContentDistanceBelow);
    }

    [Fact]
    public void TextSelectionToolbarLayoutDelegate_CentersClampsAndChoosesAnchor()
    {
        Assert.Equal(0.0, TextSelectionToolbarLayoutDelegate.CenterOn(10, 80, 200));
        Assert.Equal(120.0, TextSelectionToolbarLayoutDelegate.CenterOn(190, 80, 200));
        Assert.Equal(60.0, TextSelectionToolbarLayoutDelegate.CenterOn(100, 80, 200));

        var above = new TextSelectionToolbarLayoutDelegate(
            anchorAbove: new Offset(100, 90),
            anchorBelow: new Offset(100, 120),
            fitsAbove: true);
        var below = new TextSelectionToolbarLayoutDelegate(
            anchorAbove: new Offset(100, 20),
            anchorBelow: new Offset(100, 55));

        Assert.Equal(new Offset(60, 50), above.GetPositionForChild(new Size(200, 160), new Size(80, 40)));
        Assert.Equal(new Offset(60, 55), below.GetPositionForChild(new Size(200, 160), new Size(80, 40)));
        Assert.False(above.ShouldRelayout(new TextSelectionToolbarLayoutDelegate(
            new Offset(100, 90),
            new Offset(100, 120),
            true)));
        Assert.True(above.ShouldRelayout(below));
    }

    [Fact]
    public void TextSelectionToolbarTextButton_UsesPositionPaddingAndAndroidStyle()
    {
        Assert.Equal(
            EdgeInsetsGeometry.DirectionalOnly(start: 14.5, end: 14.5),
            TextSelectionToolbarTextButton.GetPadding(0, 1));
        Assert.Equal(
            EdgeInsetsGeometry.DirectionalOnly(start: 14.5, end: 9.5),
            TextSelectionToolbarTextButton.GetPadding(0, 3));
        Assert.Equal(
            EdgeInsets.FromLTRB(9.5, 0, 14.5, 0),
            TextSelectionToolbarTextButton.GetPadding(2, 3).Resolve(TextDirection.Ltr));
        Assert.Equal(
            EdgeInsets.FromLTRB(9.5, 0, 14.5, 0),
            TextSelectionToolbarTextButton.GetPadding(0, 3).Resolve(TextDirection.Rtl));
        Assert.Throws<ArgumentOutOfRangeException>(() => TextSelectionToolbarTextButton.GetPadding(1, 1));

        using var harness = CreateHarness(
            ThemeData.Light,
            new TextSelectionToolbarTextButton(
                child: new Text("Copy"),
                padding: TextSelectionToolbarTextButton.GetPadding(0, 2),
                onPressed: () => { }));

        harness.Pump(new Size(180, 60));

        Assert.Contains(FindDescendants<RenderPadding>(harness.RenderView), value =>
            value.Padding == EdgeInsetsGeometry.DirectionalOnly(start: 14.5, end: 9.5));
        Assert.Contains(FindDescendants<RenderConstrainedBox>(harness.RenderView), box =>
            box.AdditionalConstraints.MinWidth == 48
            && box.AdditionalConstraints.MinHeight == 48);
        RenderParagraph paragraph = Assert.Single(FindDescendants<RenderParagraph>(harness.RenderView), value =>
            value.PlainText == "Copy");
        Assert.Equal(Colors.Black, Assert.IsType<SolidColorBrush>(paragraph.Foreground).Color.ToPlumix());
        Assert.Equal(FontWeight.Normal, paragraph.FontWeight);
    }

    [Fact]
    public void TextSelectionToolbar_DefaultSurfaceUsesSafePaddingAndFlutterAnchors()
    {
        using var harness = CreateHarness(
            ThemeData.Light,
            new TextSelectionToolbar(
                anchorAbove: new Offset(160, 100),
                anchorBelow: new Offset(160, 120),
                children:
                [
                    new TextSelectionToolbarTextButton(
                        new Text("Copy"),
                        TextSelectionToolbarTextButton.GetPadding(0, 2),
                        () => { }),
                    new TextSelectionToolbarTextButton(
                        new Text("Paste"),
                        TextSelectionToolbarTextButton.GetPadding(1, 2),
                        () => { }),
                ]),
            padding: EdgeInsets.FromLTRB(0, 12, 0, 0));

        harness.Pump(new Size(320, 200));

        Assert.Contains(FindDescendants<RenderPadding>(harness.RenderView), value =>
            value.Padding == EdgeInsets.FromLTRB(8, 20, 8, 8));
        var customLayout = Assert.Single(FindDescendants<RenderCustomSingleChildLayoutBox>(harness.RenderView));
        var layoutDelegate = Assert.IsType<TextSelectionToolbarLayoutDelegate>(customLayout.LayoutDelegate);
        Assert.Equal(new Offset(152, 72), layoutDelegate.AnchorAbove);
        Assert.Equal(new Offset(152, 120), layoutDelegate.AnchorBelow);
        Assert.True(layoutDelegate.FitsAbove);
        // Dart's Material clips through its physical shape (RenderPhysicalShape with a ShapeBorderClipper).
        Assert.Contains(FindDescendants<RenderPhysicalShape>(harness.RenderView), clip =>
            clip.Clipper is ShapeBorderClipper { Shape: RoundedRectangleBorder rounded }
            && rounded.BorderRadius.Resolve(TextDirection.Ltr) == BorderRadius.Circular(22));
        Assert.Contains(MaterialSurfaceProbe.FindAll(harness.RenderView), box =>
            box.Color == Colors.White
            && box.BorderRadius == BorderRadius.Circular(22));
    }

    [Fact]
    public void TextSelectionToolbarItemsLayout_SplitsClosedAndOpenOverflowPages()
    {
        var layout = new RenderTextSelectionToolbarItemsLayout(
            isAbove: false,
            overflowOpen: false,
            textDirection: TextDirection.Ltr);
        var navigation = FixedRenderBox(48, 44);
        var first = FixedRenderBox(70, 44);
        var second = FixedRenderBox(70, 44);
        var third = FixedRenderBox(70, 44);
        layout.AddAll([navigation, first, second, third]);

        layout.Layout(BoxConstraints.Loose(new Size(180, 300)));

        Assert.Equal(new Size(118, 44), layout.Size);
        Assert.True(((ToolbarItemsParentData)navigation.parentData!).ShouldPaint);
        Assert.True(((ToolbarItemsParentData)first.parentData!).ShouldPaint);
        Assert.False(((ToolbarItemsParentData)second.parentData!).ShouldPaint);
        Assert.False(((ToolbarItemsParentData)third.parentData!).ShouldPaint);
        Assert.Equal(new Offset(70, 0), ((ToolbarItemsParentData)navigation.parentData!).offset);

        layout.TextDirection = TextDirection.Rtl;
        layout.Layout(BoxConstraints.Loose(new Size(180, 300)));
        Assert.Equal(new Offset(0, 0), ((ToolbarItemsParentData)navigation.parentData!).offset);
        Assert.Equal(new Offset(48, 0), ((ToolbarItemsParentData)first.parentData!).offset);

        layout.TextDirection = TextDirection.Ltr;
        layout.OverflowOpen = true;
        layout.Layout(BoxConstraints.Loose(new Size(180, 300)));

        Assert.Equal(new Size(70, 132), layout.Size);
        Assert.True(((ToolbarItemsParentData)navigation.parentData!).ShouldPaint);
        Assert.False(((ToolbarItemsParentData)first.parentData!).ShouldPaint);
        Assert.True(((ToolbarItemsParentData)second.parentData!).ShouldPaint);
        Assert.True(((ToolbarItemsParentData)third.parentData!).ShouldPaint);
        Assert.Equal(new Offset(0, 0), ((ToolbarItemsParentData)navigation.parentData!).offset);
        Assert.Equal(new Offset(0, 44), ((ToolbarItemsParentData)second.parentData!).offset);
        Assert.Equal(new Offset(0, 88), ((ToolbarItemsParentData)third.parentData!).offset);

        layout.IsAbove = true;
        layout.Layout(BoxConstraints.Loose(new Size(180, 300)));
        Assert.Equal(new Offset(0, 88), ((ToolbarItemsParentData)navigation.parentData!).offset);
        Assert.Equal(new Offset(0, 0), ((ToolbarItemsParentData)second.parentData!).offset);
    }

    [Fact]
    public void TextSelectionToolbar_OverflowButtonOpensVerticalPageAndUpdatesTooltip()
    {
        using var harness = CreateHarness(
            ThemeData.Light,
            new TextSelectionToolbarOverflowable(
                isAbove: false,
                toolbarBuilder: (_, child) => child,
                children:
                [
                    new SizedBox(width: 70, height: 44),
                    new SizedBox(width: 70, height: 44),
                    new SizedBox(width: 70, height: 44),
                ]));

        SemanticsNode? semantics = harness.PumpAndGetSemantics(new Size(180, 300));
        RenderTextSelectionToolbarItemsLayout layout = Assert.Single(
            FindDescendants<RenderTextSelectionToolbarItemsLayout>(harness.RenderView));
        Assert.False(layout.OverflowOpen);

        Assert.NotNull(FindSemantics(semantics, node => node.Tooltip == "More"));
        SemanticsNode moreButton = Assert.IsType<SemanticsNode>(FindSemantics(
            semantics,
            node => node.Actions.HasFlag(SemanticsActions.Tap)));
        Assert.True(moreButton.PerformAction(SemanticsActions.Tap));

        semantics = harness.PumpAndGetSemantics(new Size(180, 300));
        layout = Assert.Single(FindDescendants<RenderTextSelectionToolbarItemsLayout>(harness.RenderView));
        Assert.True(layout.OverflowOpen);
        Assert.NotNull(FindSemantics(semantics, node => node.Tooltip == "Back"));
    }

    [Fact]
    public void AdaptiveToolbar_MapsButtonItemsLabelsAndPlatformComposition()
    {
        var items = new ContextMenuButtonItem[]
        {
            new(() => { }, ContextMenuButtonType.Copy),
            new(() => { }, ContextMenuButtonType.Delete),
            new(null, label: "Custom action"),
        };
        var anchors = new TextSelectionToolbarAnchors(
            PrimaryAnchor: new Offset(120, 80),
            SecondaryAnchor: new Offset(120, 104));

        using var androidHarness = CreateHarness(
            ThemeData.Light with { Platform = TargetPlatform.Android },
            AdaptiveTextSelectionToolbar.FromButtonItems(items, anchors));
        androidHarness.Pump(new Size(300, 220));

        Assert.Single(FindDescendants<RenderTextSelectionToolbarItemsLayout>(androidHarness.RenderView));
        Assert.Contains(
            FindDescendants<RenderParagraph>(androidHarness.RenderView),
            value => value.PlainText == "Copy");
        Assert.Contains(
            FindDescendants<RenderParagraph>(androidHarness.RenderView),
            value => value.PlainText == "DELETE");
        Assert.Contains(
            FindDescendants<RenderParagraph>(androidHarness.RenderView),
            value => value.PlainText == "Custom action");

        using var desktopHarness = CreateHarness(
            ThemeData.Light with { Platform = TargetPlatform.Windows },
            AdaptiveTextSelectionToolbar.FromButtonItems(items, anchors));
        desktopHarness.Pump(new Size(300, 220));

        Assert.DoesNotContain(
            FindDescendants<RenderTextSelectionToolbarItemsLayout>(desktopHarness.RenderView),
            _ => true);
        Assert.Contains(FindDescendants<RenderConstrainedBox>(desktopHarness.RenderView), value =>
            value.AdditionalConstraints == BoxConstraints.TightFor(width: DesktopTextSelectionToolbar.ToolbarWidth));
    }

    [Fact]
    public void AdaptiveToolbar_EditableOmitsUnavailableActionsAndEmptyShrinks()
    {
        var anchors = new TextSelectionToolbarAnchors(new Offset(50, 50));
        AdaptiveTextSelectionToolbar toolbar = AdaptiveTextSelectionToolbar.Editable(
            clipboardStatus: ClipboardStatus.NotPasteable,
            onCopy: () => { },
            onCut: null,
            onPaste: null,
            onSelectAll: () => { },
            onLookUp: null,
            onSearchWeb: null,
            onShare: null,
            onLiveTextInput: null,
            anchors: anchors);

        Assert.Equal(2, toolbar.ButtonItems!.Count);
        Assert.Equal(ContextMenuButtonType.Copy, toolbar.ButtonItems[0].Type);
        Assert.Equal(ContextMenuButtonType.SelectAll, toolbar.ButtonItems[1].Type);

        using var harness = CreateHarness(
            ThemeData.Light,
            AdaptiveTextSelectionToolbar.FromButtonItems([], anchors));
        harness.Pump(new Size(200, 120));

        RenderConstrainedBox box = Assert.Single(FindDescendants<RenderConstrainedBox>(harness.RenderView));
        Assert.Equal(BoxConstraints.Tight(new Size(0, 0)), box.AdditionalConstraints);
    }

    [Fact]
    public void AdaptiveToolbar_UsesCupertinoControlsOnApplePlatforms()
    {
        var items = new ContextMenuButtonItem[]
        {
            new(() => { }, label: "Copy"),
        };
        var anchors = new TextSelectionToolbarAnchors(new Offset(120, 80), new Offset(120, 104));

        using var iosHarness = CreateHarness(
            ThemeData.Light with { Platform = TargetPlatform.IOS },
            AdaptiveTextSelectionToolbar.FromButtonItems(items, anchors));
        iosHarness.Pump(new Size(300, 220));
        Assert.Single(FindDescendants<RenderCupertinoTextSelectionToolbarItems>(iosHarness.RenderView));

        using var macHarness = CreateHarness(
            ThemeData.Light with { Platform = TargetPlatform.MacOS },
            AdaptiveTextSelectionToolbar.FromButtonItems(items, anchors));
        macHarness.Pump(new Size(300, 220));
        Assert.Contains(FindDescendants<RenderConstrainedBox>(macHarness.RenderView), value =>
            value.AdditionalConstraints == BoxConstraints.TightFor(width: 222.0));
        RenderBackdropFilter backdrop = Assert.Single(
            FindDescendants<RenderBackdropFilter>(macHarness.RenderView));
        var compose = Assert.IsType<ImageFilter.Compose>(backdrop.Filter);
        Assert.IsType<ImageFilter.ColorMatrix>(compose.Outer);
        Assert.IsType<ImageFilter.Blur>(compose.Inner);
    }

    [Fact]
    public void CupertinoAdaptiveToolbar_UsesMobileAndDesktopCupertinoFamilies()
    {
        var items = new ContextMenuButtonItem[]
        {
            new(() => { }, label: "Copy"),
            new(() => { }, label: "Paste"),
        };
        var anchors = new TextSelectionToolbarAnchors(new Offset(120, 80), new Offset(120, 104));

        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.IOS;
        using var iosHarness = CreateHarness(
            ThemeData.Light,
            CupertinoAdaptiveTextSelectionToolbar.FromButtonItems(items, anchors));
        iosHarness.Pump(new Size(300, 220));
        Assert.Single(FindDescendants<RenderCupertinoTextSelectionToolbarItems>(iosHarness.RenderView));

        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.MacOS;
        using var macHarness = CreateHarness(
            ThemeData.Light,
            CupertinoAdaptiveTextSelectionToolbar.FromButtonItems(items, anchors));
        macHarness.Pump(new Size(300, 220));
        Assert.Contains(FindDescendants<RenderBackdropFilter>(macHarness.RenderView), _ => true);
        PlatformDefaults.DebugTargetPlatformOverride = null;
    }

    [Fact]
    public void CupertinoToolbarButtonsAndSpellToolbarExposeFlutterContracts()
    {
        Assert.Throws<ArgumentException>(() => new CupertinoTextSelectionToolbar(default, default, []));
        Assert.Throws<ArgumentException>(() => new CupertinoDesktopTextSelectionToolbar(default, []));
        Assert.Throws<ArgumentException>(() => new CupertinoSpellCheckSuggestionsToolbar(
            default,
            Enumerable.Range(0, 4)
                .Select(index => new ContextMenuButtonItem(() => { }, label: index.ToString()))
                .ToArray()));
        Assert.Equal(8.0, CupertinoTextSelectionToolbar.ToolbarScreenPadding);
        Assert.Equal(222.0, CupertinoDesktopTextSelectionToolbar.ToolbarWidth);
        Assert.Equal(3, CupertinoSpellCheckSuggestionsToolbar.MaxSuggestions);

        ContextMenuButtonItem item = new(() => { }, ContextMenuButtonType.Copy, "Custom");
        CupertinoTextSelectionToolbarButton mobile =
            CupertinoTextSelectionToolbarButton.FromButtonItem(item);
        CupertinoDesktopTextSelectionToolbarButton desktop =
            CupertinoDesktopTextSelectionToolbarButton.FromButtonItem(item);
        Assert.Same(item, mobile.ButtonItem);
        Assert.Same(item, desktop.ButtonItem);
        Assert.Equal(20, CupertinoDesktopTextSelectionToolbar.SaturationMatrix(3.0).Count);
    }

    [Fact]
    public void CupertinoMobileButton_UsesSourceTypographyAndDisabledState()
    {
        int taps = 0;
        using var harness = CreateHarness(
            ThemeData.Light with { Platform = TargetPlatform.IOS },
            CupertinoTextSelectionToolbarButton.TextButton(() => taps++, "Copy"));
        SemanticsNode? semantics = harness.PumpAndGetSemantics(new Size(160, 80));

        RenderParagraph paragraph = Assert.Single(FindDescendants<RenderParagraph>(harness.RenderView));
        Assert.Equal(15.0, paragraph.FontSize);
        Assert.Equal(-0.15, paragraph.LetterSpacing);
        Assert.Equal(FontWeight.Normal, paragraph.FontWeight);
        SemanticsNode tap = Assert.IsType<SemanticsNode>(FindSemantics(
            semantics,
            node => node.Actions.HasFlag(SemanticsActions.Tap)));
        Assert.True(tap.PerformAction(SemanticsActions.Tap));
        Assert.Equal(1, taps);

        int disabledTaps = 0;
        using var disabledHarness = CreateHarness(
            ThemeData.Light with { Platform = TargetPlatform.IOS },
            CupertinoTextSelectionToolbarButton.TextButton(null, "Disabled"));
        SemanticsNode? disabledSemantics = disabledHarness.PumpAndGetSemantics(new Size(160, 80));

        // Dart's `_DefaultSemanticsGestureDelegate._getTapHandler` exposes the tap action whenever a
        // `TapGestureRecognizer` is registered, and `CupertinoButton` always registers one, so a
        // disabled button keeps an inert tap action rather than dropping it.
        SemanticsNode disabledTap = Assert.IsType<SemanticsNode>(FindSemantics(
            disabledSemantics,
            node => node.Actions.HasFlag(SemanticsActions.Tap)));
        disabledTap.PerformAction(SemanticsActions.Tap);
        Assert.Equal(0, disabledTaps);
    }

    [Fact]
    public void SpellCheckLayoutDelegate_CentersAndRaisesToolbarAboveViewportBottom()
    {
        var layoutDelegate = new SpellCheckSuggestionsToolbarLayoutDelegate(new Offset(140, 170));
        var constraints = new BoxConstraints(MinWidth: 50, MaxWidth: 280, MinHeight: 40, MaxHeight: 190);

        Assert.Equal(new BoxConstraints(MaxWidth: 280, MaxHeight: 190),
            layoutDelegate.GetConstraintsForChild(constraints));
        Assert.Equal(new Offset(57.5, 1),
            layoutDelegate.GetPositionForChild(new Size(280, 190), new Size(165, 189)));
        Assert.False(layoutDelegate.ShouldRelayout(
            new SpellCheckSuggestionsToolbarLayoutDelegate(new Offset(140, 170))));
        Assert.True(layoutDelegate.ShouldRelayout(
            new SpellCheckSuggestionsToolbarLayoutDelegate(new Offset(20, 30))));
    }

    [Fact]
    public void SpellCheckToolbar_ValidatesItemsAndMatchesMaterialGeometry()
    {
        var tooManyItems = Enumerable.Range(0, 5)
            .Select(index => new ContextMenuButtonItem(() => { }, label: index.ToString()))
            .ToArray();
        Assert.Throws<ArgumentException>(() => new SpellCheckSuggestionsToolbar(default, tooManyItems));
        Assert.Equal(
            new Offset(20, 30),
            SpellCheckSuggestionsToolbar.GetToolbarAnchor(
                new TextSelectionToolbarAnchors(new Offset(10, 12), new Offset(20, 30))));

        var items = new ContextMenuButtonItem[]
        {
            new(() => { }, label: "replacement"),
            new(() => { }, ContextMenuButtonType.Delete),
        };
        using var harness = CreateHarness(
            ThemeData.Light with { Platform = TargetPlatform.Android },
            new SpellCheckSuggestionsToolbar(new Offset(150, 180), items),
            padding: EdgeInsets.FromLTRB(0, 10, 0, 0),
            viewInsets: EdgeInsets.FromLTRB(0, 0, 0, 30));
        harness.Pump(new Size(300, 250));

        Assert.Contains(FindDescendants<RenderPadding>(harness.RenderView), value =>
            value.Padding == EdgeInsets.FromLTRB(8, 18, 8, 38));
        Assert.Contains(FindDescendants<RenderConstrainedBox>(harness.RenderView), value =>
            value.AdditionalConstraints == BoxConstraints.TightFor(width: 165, height: 97));
        Assert.Contains(
            FindDescendants<RenderParagraph>(harness.RenderView),
            value => value.PlainText == "replacement");
        RenderParagraph delete = Assert.Single(
            FindDescendants<RenderParagraph>(harness.RenderView),
            value => value.PlainText == "DELETE");
        Assert.Equal(
            new Color(0xFF2196F3),
            Assert.IsType<SolidColorBrush>(delete.Foreground).Color.ToPlumix());
        Assert.Contains(FindDescendants<RenderColoredBox>(harness.RenderView), value =>
            value.Color == new Color(0xFF9E9E9E));
    }

    private static RenderConstrainedBox FixedRenderBox(double width, double height)
    {
        return new RenderConstrainedBox(BoxConstraints.Tight(new Size(width, height)));
    }

    private static WidgetRenderHarness CreateHarness(
        ThemeData theme,
        Widget child,
        EdgeInsets padding = default,
        EdgeInsets viewInsets = default)
    {
        return new WidgetRenderHarness(
            new Theme(
                theme,
                new MediaQuery(
                    new MediaQueryData(Padding: padding, ViewInsets: viewInsets),
                    new Localizations(
                        locale: new Locale("en"),
                        delegates:
                        [
                            DefaultWidgetsLocalizations.Delegate,
                            DefaultMaterialLocalizations.Delegate,
                            DefaultCupertinoLocalizations.Delegate,
                        ],
                        child: new Directionality(TextDirection.Ltr, child)))));
    }

    private static SemanticsNode? FindSemantics(SemanticsNode? node, Func<SemanticsNode, bool> predicate)
    {
        if (node is null)
        {
            return null;
        }

        if (predicate(node))
        {
            return node;
        }

        foreach (SemanticsNode child in node.Children)
        {
            SemanticsNode? result = FindSemantics(child, predicate);
            if (result is not null)
            {
                return result;
            }
        }

        return null;
    }

    private static List<T> FindDescendants<T>(RenderObject? root) where T : RenderObject
    {
        var result = new List<T>();
        if (root is null)
        {
            return result;
        }

        if (root is T target)
        {
            result.Add(target);
        }

        root.VisitChildren(child => result.AddRange(FindDescendants<T>(child)));
        return result;
    }

    private sealed class WidgetRenderHarness : IDisposable
    {
        private readonly BuildOwner _owner = TestBuildOwner.Create();
        private readonly HarnessRootElement _rootElement;
        private readonly PipelineOwner _pipeline;

        public WidgetRenderHarness(Widget rootWidget)
        {
            RenderView = new RenderView(new FlutterView(new Size(800, 600)));
            _pipeline = new PipelineOwner(RenderView);
            _pipeline.Attach(RenderView);
            _rootElement = new HarnessRootElement(RenderView, rootWidget);
            _rootElement.Attach(_owner);
            _owner.BuildScope(_rootElement, () => _rootElement.Mount(parent: null, newSlot: null));
            _owner.PumpFrame();
        }

        public RenderView RenderView { get; }

        public void Pump(Size size)
        {
            _owner.PumpFrame(_pipeline, size);
        }

        public SemanticsNode? PumpAndGetSemantics(Size size)
        {
            _owner.PumpFrame(_pipeline, size, semantics: true);
            return _pipeline.SemanticsOwner!.RootNode;
        }

        public void Dispose() => _rootElement.UnmountRoot();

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
                _child = UpdateChild(_child, Widget, Slot);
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
                if (_child is not null)
                {
                    visitor(_child);
                }
            }

            public void InsertRenderObjectChild(RenderObject child, object? slot)
            {
                _renderView.Child = (RenderBox)child;
            }

            public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot)
            {
            }

            public void RemoveRenderObjectChild(RenderObject child, object? slot)
            {
                if (ReferenceEquals(_renderView.Child, child))
                {
                    _renderView.Child = null;
                }
            }

        }
    }

    private sealed class FixedHitRenderBox : RenderBox
    {
        private readonly Size _preferredSize;

        public FixedHitRenderBox(Size preferredSize)
        {
            _preferredSize = preferredSize;
        }

        protected override void PerformLayout()
        {
            Size = Constraints.Constrain(_preferredSize);
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
        }

        protected override bool HitTestSelf(Offset position) => true;
    }
}
