using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/search_anchor.dart
// Mirrors the search view tests of material-ui-src/test/search_anchor_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class SearchViewDartParityTests : IDisposable
{
    private readonly FrameworkDartTester _tester;

    public SearchViewDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester(fakeGestureTimers: true, registerTestTextInput: true);
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static readonly Finder ViewContent = Find.ByType<ViewContent>();

    private static readonly Finder ViewBar = Find.Descendant(of: ViewContent, matching: Find.ByType<SearchBar>());

    private static readonly Finder ViewField = Find.Descendant(of: ViewContent, matching: Find.ByType<TextField>());

    private MaterialWidget ViewMaterial => _tester.Widget<MaterialWidget>(
        Find.Descendant(of: ViewContent, matching: Find.ByType<MaterialWidget>()).First);

    private Rect ViewRect => _tester.GetRect(
        Find.Descendant(of: ViewContent, matching: Find.ByType<ConstrainedBox>()).First);

    private static ValueTask<IReadOnlyList<Widget>> NoSuggestions(
        BuildContext context,
        SearchController controller) => new(Array.Empty<Widget>());

    private static SuggestionsBuilder Suggest(params Widget[] suggestions) =>
        (_, _) => new ValueTask<IReadOnlyList<Widget>>(suggestions);

    private static Widget OpenViewButton(BuildContext context, SearchController controller) => new IconButton(
        icon: new Icon(Icons.Search),
        onPressed: controller.OpenView);

    private static Widget SearchIcon(BuildContext context, SearchController controller) => new Icon(Icons.Search);

    private void PumpHome(Widget anchor, ThemeData? theme = null, Alignment? alignment = null) =>
        _tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new MaterialWidget(
                child: alignment is { } value ? new Align(alignment: value, child: anchor) : anchor)));

    private void OpenView()
    {
        _tester.Tap(Find.ByIcon(Icons.Search));
        _tester.PumpAndSettle();
    }

    private void OpenView(Widget anchor, ThemeData? theme = null, Alignment? alignment = null)
    {
        _tester.PumpWidget(new Container());
        PumpHome(anchor, theme, alignment);
        OpenView();
    }

    private void TapBack()
    {
        _tester.Tap(Find.ByType<BackButton>());
        _tester.PumpAndSettle();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ForwardsInputConfiguration(bool bar)
    {
        OpenView(bar
            ? SearchAnchor.Bar(
                textCapitalization: TextCapitalization.Characters,
                keyboardType: TextInputType.Number,
                textInputAction: TextInputActionType.Previous,
                smartDashesType: SmartDashesType.Disabled,
                smartQuotesType: SmartQuotesType.Disabled,
                suggestionsBuilder: NoSuggestions)
            : new SearchAnchor(
                textCapitalization: TextCapitalization.Characters,
                keyboardType: TextInputType.Number,
                textInputAction: TextInputActionType.Previous,
                smartDashesType: SmartDashesType.Disabled,
                smartQuotesType: SmartQuotesType.Disabled,
                builder: OpenViewButton,
                suggestionsBuilder: NoSuggestions));
        ExpectField(_tester.Widget<TextField>(ViewField));

        TapBack();
        if (bar)
        {
            ExpectField(_tester.Widget<TextField>(Find.ByType<TextField>()));
        }

        static void ExpectField(TextField field)
        {
            Assert.Equal(TextCapitalization.Characters, field.TextCapitalization);
            Assert.Equal(TextInputType.Number, field.KeyboardType);
            Assert.Equal(TextInputActionType.Previous, field.TextInputAction);
            Assert.Equal(SmartDashesType.Disabled, field.SmartDashesType);
            Assert.Equal(SmartQuotesType.Disabled, field.SmartQuotesType);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RespectsOnChangedAndOnSubmitted(bool bar)
    {
        using var controller = new SearchController();
        int changed = 0;
        int submitted = 0;
        void OnSubmitted(string value)
        {
            submitted++;
            controller.CloseView(value);
        }

        PumpHome(bar
            ? SearchAnchor.Bar(
                searchController: controller,
                onChanged: _ => changed++,
                onSubmitted: OnSubmitted,
                suggestionsBuilder: NoSuggestions)
            : new SearchAnchor(
                searchController: controller,
                viewOnChanged: _ => changed++,
                viewOnSubmitted: OnSubmitted,
                builder: (_, _) => new SearchBar(onTap: () =>
                {
                    if (!controller.IsOpen)
                    {
                        controller.OpenView();
                    }
                }),
                suggestionsBuilder: NoSuggestions));
        _tester.Tap(Find.ByType<SearchBar>());
        _tester.PumpAndSettle();
        Assert.True(controller.IsOpen);

        _tester.EnterText(ViewField, "a");
        Assert.Equal(1, changed);
        _tester.EnterText(ViewField, "abc");
        Assert.Equal(2, changed);
        _tester.TestTextInput.ReceiveAction(TextInputActionType.Done);
        Assert.Equal(1, submitted);
        Assert.False(controller.IsOpen);
    }

    // Regression test for https://github.com/flutter/flutter/issues/178719.
    [Fact]
    public void BarAnchorLosesFocusAfterTheViewCloses()
    {
        using var controller = new SearchController();
        int submitted = 0;
        PumpHome(SearchAnchor.Bar(
            searchController: controller,
            onSubmitted: value =>
            {
                submitted++;
                controller.CloseView(value);
            },
            suggestionsBuilder: NoSuggestions));
        _tester.Tap(Find.ByType<SearchBar>());
        _tester.PumpAndSettle();
        Assert.True(_tester.Widget<TextField>(ViewField).FocusNode!.HasFocus);

        _tester.TestTextInput.ReceiveAction(TextInputActionType.Done);
        _tester.PumpAndSettle();
        Assert.Equal(1, submitted);
        Assert.False(controller.IsOpen);
        Assert.False(_tester.Widget<TextField>(Find.ByType<TextField>()).FocusNode!.HasFocus);
    }

    [Fact]
    public void ViewDefaults()
    {
        var theme = new ThemeData();
        OpenView(
            new SearchAnchor(viewHintText: "hint text", builder: SearchIcon, suggestionsBuilder: NoSuggestions),
            theme,
            Alignment.TopLeft);

        Assert.Equal(6.0, ViewMaterial.Elevation);
        ColorMatchers.AssertSameColorAs(theme.ColorScheme.SurfaceContainerHigh, ViewMaterial.Color!);
        ColorMatchers.AssertSameColorAs(MaterialColors.Transparent, ViewMaterial.SurfaceTintColor!);
        Assert.Equal(Clip.AntiAlias, ViewMaterial.ClipBehavior);
        ColorMatchers.AssertSameColorAs(theme.ColorScheme.Outline, DividerColor);
        Finds.OneWidget(Find.ByType<BackButton>());

        TextStyle hint = _tester.Widget<Text>(Find.Text("hint text")).Style!;
        ColorMatchers.AssertSameColorAs(theme.ColorScheme.OnSurfaceVariant, hint.Color!);
        Assert.Equal(16.0, hint.FontSize);
        Assert.Equal(FontWeight.W400, hint.FontWeight);

        _tester.EnterText(ViewField, "entered text");
        TextStyle input = _tester.Widget<EditableText>(Find.ByType<EditableText>()).Style!;
        ColorMatchers.AssertSameColorAs(theme.ColorScheme.OnSurface, input.Color!);
        Assert.Equal(16.0, input.FontSize);
    }

    private Color DividerColor => ((BoxDecoration)_tester.Widget<Container>(Find.Descendant(
            of: Find.ByType<Divider>(),
            matching: Find.ByType<Container>()).First).Decoration!)
        .Border!.Bottom.Color;

    [Theory]
    [InlineData(TargetPlatform.IOS, null, true)]
    [InlineData(TargetPlatform.Android, null, true)]
    [InlineData(TargetPlatform.Fuchsia, null, true)]
    [InlineData(TargetPlatform.Linux, null, false)]
    [InlineData(TargetPlatform.Windows, null, false)]
    [InlineData(TargetPlatform.Linux, true, true)]
    [InlineData(TargetPlatform.Windows, true, true)]
    public void DefaultSizeDependsOnThePlatformAndIsFullScreen(
        TargetPlatform platform,
        bool? isFullScreen,
        bool fillsTheScreen)
    {
        OpenView(
            new SearchAnchor(isFullScreen: isFullScreen, builder: SearchIcon, suggestionsBuilder: NoSuggestions),
            new ThemeData(platform: platform),
            Alignment.TopLeft);
        Assert.Equal(fillsTheScreen ? new Size(800.0, 600.0) : new Size(360.0, 400.0), ViewRect.Size);
    }

    [Fact]
    public void RespectsController()
    {
        using var controller = new SearchController { Text = "initial text" };
        OpenView(new SearchAnchor(
            searchController: controller,
            builder: OpenViewButton,
            suggestionsBuilder: NoSuggestions));
        Finds.OneWidget(Find.Text("initial text"));

        _tester.EnterText(ViewField, "updated text");
        Assert.Equal("updated text", controller.Text);
        Finds.Nothing(Find.Text("initial text"));
        Finds.OneWidget(Find.Text("updated text"));
    }

    [Fact]
    public void AttachesAndDetachesControllers()
    {
        using var controller1 = new SearchController();
        using var controller2 = new SearchController();
        Assert.False(controller1.IsAttached);
        PumpAnchor(controller1);
        Assert.True(controller1.IsAttached);
        PumpAnchor(null);
        Assert.False(controller1.IsAttached);
        PumpAnchor(controller2);
        Assert.False(controller1.IsAttached);
        Assert.True(controller2.IsAttached);
        PumpAnchor(null);
        Assert.False(controller2.IsAttached);

        void PumpAnchor(SearchController? controller) => PumpHome(new SearchAnchor(
            searchController: controller,
            builder: SearchIcon,
            suggestionsBuilder: NoSuggestions));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RespectsViewBuilder(bool bar)
    {
        OpenView(Anchor(null));
        // Default is a ListView.
        Finds.OneWidget(Find.ByType<ListView>());

        OpenView(Anchor(suggestions => GridView.Count(crossAxisCount: 5, children: suggestions)));
        Finds.Nothing(Find.ByType<ListView>());
        Finds.OneWidget(Find.ByType<GridView>());

        Widget Anchor(ViewBuilder? viewBuilder) => bar
            ? SearchAnchor.Bar(viewBuilder: viewBuilder, suggestionsBuilder: NoSuggestions)
            : new SearchAnchor(
                viewBuilder: viewBuilder,
                builder: OpenViewButton,
                suggestionsBuilder: NoSuggestions);
    }

    [Fact]
    public void RespectsViewLeadingAndViewTrailing()
    {
        OpenView(new SearchAnchor(builder: OpenViewButton, suggestionsBuilder: NoSuggestions));
        Finds.OneWidget(Find.ByType<BackButton>());
        // The default clear button only shows when the text input is not empty.
        Finds.Nothing(Find.WidgetWithIcon<IconButton>(Icons.Close));
        _tester.EnterText(ViewField, "a");
        _tester.Pump();
        Finds.OneWidget(Find.WidgetWithIcon<IconButton>(Icons.Close));
        _tester.EnterText(ViewField, "");
        _tester.Pump();
        Finds.Nothing(Find.WidgetWithIcon<IconButton>(Icons.Close));

        OpenView(new SearchAnchor(
            viewLeading: new Icon(Icons.History),
            viewTrailing: [new Icon(Icons.Menu)],
            builder: OpenViewButton,
            suggestionsBuilder: NoSuggestions));
        Finds.Nothing(Find.ByType<BackButton>());
        Finds.OneWidget(Find.ByIcon(Icons.History));
        Finds.OneWidget(Find.ByIcon(Icons.Menu));
    }

    [Fact]
    public void RespectsViewSurfaceProperties()
    {
        var side = new BorderSide(color: MaterialColors.Purple, width: 5.0);
        OpenView(new SearchAnchor(
            isFullScreen: false,
            viewBackgroundColor: MaterialColors.Purple,
            viewSurfaceTintColor: MaterialColors.Orange,
            viewElevation: 3.0,
            viewSide: side,
            dividerColor: MaterialColors.Red,
            builder: OpenViewButton,
            suggestionsBuilder: NoSuggestions));
        ColorMatchers.AssertSameColorAs(MaterialColors.Purple, ViewMaterial.Color!);
        ColorMatchers.AssertSameColorAs(MaterialColors.Orange, ViewMaterial.SurfaceTintColor!);
        Assert.Equal(3.0, ViewMaterial.Elevation);
        Assert.Equal(
            new RoundedRectangleBorder(side: side, borderRadius: BorderRadius.Circular(28.0)),
            ViewMaterial.Shape);
        ColorMatchers.AssertSameColorAs(MaterialColors.Red, DividerColor);

        var shape = new StadiumBorder(side: side);
        OpenView(new SearchAnchor(
            isFullScreen: false,
            viewShape: shape,
            builder: OpenViewButton,
            suggestionsBuilder: NoSuggestions));
        Assert.Equal(shape, ViewMaterial.Shape);
    }

    [Fact]
    public void RespectsHeaderStyles()
    {
        TextStyle style = new ThemeData().TextTheme.BodyLarge;
        OpenView(new SearchAnchor(
            viewHintText: "hint text",
            headerTextStyle: style.CopyWith(color: MaterialColors.Red),
            headerHintStyle: style.CopyWith(color: MaterialColors.Orange),
            builder: OpenViewButton,
            suggestionsBuilder: NoSuggestions));
        ColorMatchers.AssertSameColorAs(
            MaterialColors.Orange,
            _tester.Widget<Text>(Find.Text("hint text")).Style!.Color!);
        ColorMatchers.AssertSameColorAs(
            MaterialColors.Red,
            _tester.Widget<EditableText>(Find.ByType<EditableText>()).Style!.Color!);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RespectsHeaderHeight(bool bar)
    {
        OpenView(bar
            ? SearchAnchor.Bar(isFullScreen: true, viewHeaderHeight: 32.0, suggestionsBuilder: NoSuggestions)
            : new SearchAnchor(
                isFullScreen: true,
                headerHeight: 32.0,
                builder: SearchIcon,
                suggestionsBuilder: NoSuggestions));
        Assert.Equal(32.0, _tester.GetSize(ViewBar).Height);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RespectsViewPaddingUnlessFullScreen(bool isFullScreen)
    {
        EdgeInsetsGeometry padding = EdgeInsets.All(16.0);
        OpenView(new SearchAnchor(
            isFullScreen: isFullScreen,
            viewPadding: padding,
            builder: OpenViewButton,
            suggestionsBuilder: NoSuggestions));
        Assert.Equal(
            isFullScreen ? EdgeInsetsGeometry.Zero : padding,
            _tester.Widget<Padding>(Find.Descendant(of: ViewContent, matching: Find.ByType<Padding>()).First).Insets);
    }

    [Fact]
    public void RespectsViewBarPadding()
    {
        EdgeInsetsGeometry padding = EdgeInsets.Symmetric(horizontal: 16.0);
        OpenView(new SearchAnchor(
            viewBarPadding: padding,
            builder: OpenViewButton,
            suggestionsBuilder: NoSuggestions));
        Assert.Equal(
            padding,
            _tester.Widget<Padding>(Find.Descendant(of: ViewBar, matching: Find.ByType<Padding>()).First).Insets);
    }

    [Fact]
    public void RespectsShrinkWrap()
    {
        OpenView(new SearchAnchor(
            isFullScreen: false,
            shrinkWrap: true,
            viewConstraints: new BoxConstraints(MinWidth: 0.0),
            builder: OpenViewButton,
            suggestionsBuilder: (_, controller) => new ValueTask<IReadOnlyList<Widget>>(
                Enumerable.Range(0, controller.Text.Length)
                    .Select(index => (Widget)new ListTile(title: new Text($"Item {index}")))
                    .ToArray())));
        Finder divider = Find.Descendant(of: ViewContent, matching: Find.ByType<Divider>());
        Finder material = Find.Descendant(of: ViewContent, matching: Find.ByType<MaterialWidget>()).First;

        // Divider should not be shown if there are no suggestions.
        Finds.Nothing(divider);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 56.0), _tester.GetRect(material));

        _tester.EnterText(ViewField, "a");
        _tester.PumpAndSettle();
        Finds.OneWidget(divider);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 113.0), _tester.GetRect(material));
    }

    [Fact]
    public void RespectsViewConstraints()
    {
        OpenView(
            new SearchAnchor(
                isFullScreen: false,
                viewConstraints: BoxConstraints.Tight(new Size(280.0, 390.0)),
                builder: OpenViewButton,
                suggestionsBuilder: NoSuggestions),
            alignment: Alignment.Center);
        Assert.Equal(new Size(280.0, 390.0), ViewRect.Size);
    }

    [Theory]
    [InlineData(TextDirection.Ltr, 388.0, 748.0)]
    [InlineData(TextDirection.Rtl, 52.0, 412.0)]
    public void DockedViewStartsAtTheAnchor(TextDirection direction, double left, double right)
    {
        OpenView(new Directionality(direction, new Align(
            alignment: Alignment.TopCenter,
            child: new SearchAnchor(isFullScreen: false, builder: SearchIcon, suggestionsBuilder: NoSuggestions))));
        Assert.Equal(Rect.FromLTRB(left, 0.0, right, 400.0), ViewRect);
    }

    [Theory]
    [InlineData(TextDirection.Ltr, 440.0, 800.0)]
    [InlineData(TextDirection.Rtl, 0.0, 360.0)]
    public void DockedViewDoesNotGoOffTheScreen(TextDirection direction, double left, double right)
    {
        OpenView(new Directionality(direction, new Align(
            alignment: direction == TextDirection.Ltr ? Alignment.BottomRight : Alignment.BottomLeft,
            child: new SearchAnchor(
                isFullScreen: false,
                builder: OpenViewButton,
                suggestionsBuilder: NoSuggestions))));
        Assert.Equal(Rect.FromLTRB(left, 200.0, right, 600.0), ViewRect);
    }

    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void ViewBecomesSmallerInASmallWindow(TextDirection direction)
    {
        SetWindow(200.0, 200.0);
        OpenView(new Directionality(direction, new SearchAnchor(
            isFullScreen: false,
            builder: (context, controller) => new Align(
                alignment: Alignment.BottomRight,
                child: OpenViewButton(context, controller)),
            suggestionsBuilder: NoSuggestions)));
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 200.0, 200.0), ViewRect);
    }

    private void SetWindow(double width, double height)
    {
        _tester.View.PhysicalSize = new Size(width, height);
        _tester.View.DevicePixelRatio = 1.0;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OnlyTheDockedViewIsPoppedWhenTheWindowSizeChanges(bool isFullScreen)
    {
        SetWindow(500.0, 600.0);
        OpenView(new SearchAnchor(
            isFullScreen: isFullScreen,
            builder: (context, controller) => new Align(
                alignment: Alignment.BottomRight,
                child: OpenViewButton(context, controller)),
            suggestionsBuilder: NoSuggestions));
        Finds.OneWidget(Find.ByType<BackButton>());

        SetWindow(250.0, 200.0);
        _tester.PumpAndSettle();
        Finds.NWidgets(Find.ByType<BackButton>(), isFullScreen ? 1 : 0);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DockedViewIsPositionedInTheClosestNavigator(bool bottomRight)
    {
        const double rootSpacing = 100.0;
        if (bottomRight)
        {
            SetWindow(400.0, 400.0);
        }

        _tester.PumpWidget(new MaterialApp(
            builder: (_, child) => new Scaffold(body: new Padding(EdgeInsets.All(rootSpacing), child: child)),
            home: new MaterialWidget(child: new Align(
                alignment: bottomRight ? Alignment.BottomRight : Alignment.TopLeft,
                child: new SearchAnchor(
                    isFullScreen: false,
                    builder: OpenViewButton,
                    suggestionsBuilder: NoSuggestions)))));
        OpenView();
        if (bottomRight)
        {
            Assert.Equal(new Offset(300.0, 300.0), ViewRect.BottomRight);
        }
        else
        {
            Assert.Equal(new Offset(rootSpacing, rootSpacing), ViewRect.TopLeft);
        }
    }

    [Fact]
    public void SuggestionClosesTheViewAndFillsTheController()
    {
        using var controller = new SearchController();
        PumpHome(new SearchAnchor(
            searchController: controller,
            builder: SearchIcon,
            suggestionsBuilder: Suggest(new ListTile(
                title: new Text("suggestion text"),
                onTap: () => controller.CloseView("suggestion text")))));
        OpenView();
        _tester.Tap(Find.WidgetWithText<ListTile>("suggestion text"));
        _tester.PumpAndSettle();
        Assert.False(controller.IsOpen);
        Assert.Equal("suggestion text", controller.Text);

        controller.OpenView();
        Assert.True(controller.IsOpen);
    }

    [Fact]
    public void UpdatesSuggestionsOnChangesToTheController()
    {
        using var controller = new SearchController();
        PumpHome(new SearchAnchor(
            searchController: controller,
            builder: SearchIcon,
            suggestionsBuilder: (_, _) =>
            {
                if (controller.Text.Length == 0)
                {
                    return new ValueTask<IReadOnlyList<Widget>>([new Center(child: new Text("No Search"))]);
                }

                Widget[] matches = new[] { "foo", "far", "bim" }
                    .Where(suggestion => suggestion.Contains(controller.Text))
                    .Select(suggestion => (Widget)new ListTile(
                        title: new Text(suggestion),
                        trailing: new IconButton(
                            icon: new Icon(Icons.CallMissed),
                            onPressed: () => controller.Text = suggestion),
                        onTap: () => controller.CloseView(suggestion)))
                    .ToArray();
                return new ValueTask<IReadOnlyList<Widget>>(matches);
            }));
        OpenView();
        ExpectTiles();
        Finds.OneWidget(Find.Text("No Search"));

        _tester.EnterText(ViewField, "f");
        _tester.PumpAndSettle();
        Finds.Nothing(Find.Text("No Search"));
        ExpectTiles("foo", "far");

        _tester.Tap(Find.Descendant(
            of: Find.WidgetWithText<ListTile>("foo"),
            matching: Find.ByIcon(Icons.CallMissed)));
        _tester.PumpAndSettle();
        Assert.Equal("foo", controller.Text);
        ExpectTiles("foo");

        _tester.Tap(Find.WidgetWithText<ListTile>("foo"));
        _tester.PumpAndSettle();
        Assert.False(controller.IsOpen);
        Assert.Equal("foo", controller.Text);
        ExpectTiles();

        void ExpectTiles(params string[] expected)
        {
            foreach (string suggestion in new[] { "foo", "far", "bim" })
            {
                Finds.NWidgets(
                    Find.WidgetWithText<ListTile>(suggestion),
                    expected.Contains(suggestion) ? 1 : 0);
            }
        }
    }

    [Fact]
    public void BarHasADefaultSearchBarAsTheAnchor()
    {
        PumpHome(
            SearchAnchor.Bar(isFullScreen: false, suggestionsBuilder: NoSuggestions),
            alignment: Alignment.TopLeft);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 56.0), _tester.GetRect(Find.ByType<SearchBar>()));
        OpenView();
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 800.0, 400.0), ViewRect);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CallsOnOpenAndOnClose(bool bar)
    {
        string state = "Idle";
        PumpHome(bar
            ? SearchAnchor.Bar(
                onOpen: () => state = "Opened",
                onClose: () => state = "Closed",
                suggestionsBuilder: NoSuggestions)
            : new SearchAnchor(
                viewOnOpen: () => state = "Opened",
                viewOnClose: () => state = "Closed",
                builder: OpenViewButton,
                suggestionsBuilder: NoSuggestions));
        OpenView();
        Assert.Equal("Opened", state);
        TapBack();
        Assert.Equal("Closed", state);
        Assert.Null(_tester.TakeException());
    }

    [Fact]
    public void ViewRespectsThemeBrightness()
    {
        var anchor = new SearchAnchor(builder: OpenViewButton, suggestionsBuilder: NoSuggestions);
        var theme = new ThemeData(brightness: Brightness.Light);
        OpenView(anchor, theme);
        ColorMatchers.AssertSameColorAs(theme.ColorScheme.SurfaceContainerHigh, ViewMaterial.Color!);

        theme = new ThemeData(brightness: Brightness.Dark);
        PumpHome(anchor, theme);
        _tester.PumpAndSettle();
        ColorMatchers.AssertSameColorAs(theme.ColorScheme.SurfaceContainerHigh, ViewMaterial.Color!);
    }

    [Fact]
    public void ViewInheritsLocalThemes()
    {
        var localTheme = new ThemeData(
            colorSchemeSeed: MaterialColors.Green,
            cardTheme: new CardThemeData(Color: new Color(0xFF00FFFF)));
        PumpHome(
            new Theme(localTheme, new MaterialWidget(child: SearchAnchor.Bar(
                suggestionsBuilder: Suggest(new Card(
                    child: new ListTile(onTap: () => { }, title: new Text("Item 1"))))))),
            new ThemeData(colorSchemeSeed: MaterialColors.Red));
        OpenView();
        ColorMatchers.AssertSameColorAs(localTheme.ColorScheme.SurfaceContainerHigh, ViewMaterial.Color!);
        ColorMatchers.AssertSameColorAs(
            new Color(0xFF00FFFF),
            _tester.Widget<MaterialWidget>(Find.Descendant(
                of: Find.ByType<Card>(),
                matching: Find.ByType<MaterialWidget>()).First).Color!);
    }

    // Upstream's SearchAnchor.bar does not disable its SearchBar, so the anchor fades only once.
    [Fact]
    public void DisabledBarFadesOnceAndBlocksInput()
    {
        using var controller = new SearchController { Text = "init" };
        PumpHome(SearchAnchor.Bar(
            searchController: controller,
            enabled: false,
            suggestionsBuilder: NoSuggestions));
        Assert.Equal(
            0.38,
            _tester.Widget<AnimatedOpacity>(Find.Descendant(
                of: Find.BySubtype<SearchAnchor>(),
                matching: Find.ByType<AnimatedOpacity>()).First).Opacity);
        Assert.True(_tester.Widget<SearchBar>(Find.ByType<SearchBar>()).Enabled);

        _tester.TapAt(_tester.GetCenter(Find.ByType<SearchBar>()));
        _tester.PumpAndSettle();
        Assert.False(controller.IsOpen);
        Assert.Equal("init", controller.Text);
    }

    [Theory]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    public void TappingOutsideUnfocusesTheSearchBarOnMobile(TargetPlatform platform)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        using var focusNode = new FocusNode(debugLabel: "Test Node");
        PumpHome(new SearchAnchor(
            builder: (_, controller) => new SearchBar(
                controller: controller,
                onTap: controller.OpenView,
                onTapOutside: _ => focusNode.Unfocus(),
                onChanged: _ => controller.OpenView(),
                autoFocus: true,
                focusNode: focusNode),
            suggestionsBuilder: NoSuggestions), alignment: Alignment.BottomCenter);
        _tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        _tester.TapAt(new Offset(50.0, 50.0));
        _tester.Pump();
        Assert.False(focusNode.HasPrimaryFocus);
    }

    [Fact]
    public void SuggestionsBuilderIsNotCalledWhenTheSearchValueDoesNotChange()
    {
        int calls = 0;
        PumpHome(new SearchAnchor(
            builder: SearchIcon,
            suggestionsBuilder: (_, _) =>
            {
                calls++;
                return new ValueTask<IReadOnlyList<Widget>>(Array.Empty<Widget>());
            }));
        OpenView();
        int callsWhenOpen = calls;
        Assert.InRange(calls, 1, 2);

        _tester.View.ViewInsets = FakeViewPadding.Create(bottom: 500.0);
        _tester.PumpAndSettle();
        _tester.View.ViewInsets = FakeViewPadding.Create();
        _tester.TestTextInput.ReceiveAction(TextInputActionType.Done);
        _tester.PumpAndSettle();
        Assert.Equal(callsWhenOpen, calls);
    }

    [Fact]
    public void SuggestionsAreRefreshedAfterALongApiCall()
    {
        var request = new TaskCompletionSource<IReadOnlyList<Widget>>();
        PumpHome(new SearchAnchor(
            builder: SearchIcon,
            suggestionsBuilder: (_, _) => new ValueTask<IReadOnlyList<Widget>>(request.Task)));
        OpenView();
        _tester.View.ViewInsets = FakeViewPadding.Create(bottom: 500.0);
        _tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Item - 1"));

        request.SetResult([new ListTile(title: new Text("Item - 1"))]);
        _tester.RunAsync();
        _tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Item - 1"));
    }

    [Fact]
    public void ScrollPaddingAndContextMenuBuilderArePassedThroughToEditableText()
    {
        EditableTextContextMenuBuilder contextMenuBuilder = (_, _) => new Placeholder();
        PumpHome(SearchAnchor.Bar(
            scrollPadding: EdgeInsets.Zero,
            contextMenuBuilder: contextMenuBuilder,
            suggestionsBuilder: NoSuggestions));
        EditableText editable = _tester.Widget<EditableText>(Find.ByType<EditableText>());
        Assert.Equal(EdgeInsets.Zero, editable.ScrollPadding);
        Assert.Same(contextMenuBuilder, editable.ContextMenuBuilder);
    }

    [Fact]
    public void DoesNotDisposeAnExternalController()
    {
        using var controller = new SearchController();
        OpenView(new SearchAnchor(
            searchController: controller,
            builder: OpenViewButton,
            suggestionsBuilder: NoSuggestions));
        PumpHome(new Text("disposed"));
        _tester.PumpAndSettle();
        Assert.Null(_tester.TakeException());
        Assert.Null(Record.Exception(() => controller.Text = "still alive"));
    }

    [DebugOnlyFact]
    public void GracefullyClosesItsViewWhenDisposed()
    {
        OpenView(new SearchAnchor(
            builder: OpenViewButton,
            suggestionsBuilder: Suggest(new Text("suggestion"))));
        TextEditingController controller = _tester.Widget<EditableText>(Find.ByType<EditableText>()).Controller;
        PumpHome(new Text("disposed"));
        _tester.PumpAndSettle();
        Assert.Null(_tester.TakeException());
        Finds.Nothing(Find.ByType<TextField>());
        FlutterError error = Assert.Throws<FlutterError>(() => ChangeNotifier.DebugAssertNotDisposed(controller));
        Assert.Contains("A SearchController was used after being disposed.", error.ToString());
    }

    [Fact]
    public void DisposingTheAnchorDuringTheExitAnimationDoesNotCrash()
    {
        OpenView(new SearchAnchor(
            builder: OpenViewButton,
            suggestionsBuilder: Suggest(new Text("suggestion"))));
        _tester.State<NavigatorState>(Find.ByType<Navigator>()).Pop();
        _tester.Pump();
        PumpHome(new Text("disposed"));
        _tester.PumpAndSettle();
        Assert.Null(_tester.TakeException());
    }

    [Fact]
    public void LastSuggestionIsVisibleAboveTheKeyboardAtTheEndOfTheList()
    {
        PumpHome(SearchAnchor.Bar(suggestionsBuilder: Suggest(Enumerable.Range(0, 30)
            .Select(index => (Widget)new ListTile(title: new Text($"Item {index}")))
            .ToArray())));
        OpenView();
        const double keyboardHeight = 500.0;
        _tester.View.ViewInsets = FakeViewPadding.Create(bottom: keyboardHeight * _tester.View.DevicePixelRatio);
        _tester.PumpAndSettle();

        _tester.Fling(Find.ByType<ListView>(), new Offset(0.0, -5000.0), 5000.0);
        _tester.PumpAndSettle();
        Assert.True(_tester.GetRect(Find.Text("Item 29")).Bottom
                    <= _tester.GetSize(Find.ByType<MaterialApp>()).Height - keyboardHeight);
    }
}
