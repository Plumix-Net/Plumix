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
// Mirrors material-ui-src/test/search_anchor_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class SearchAnchorDartParityTests : IDisposable
{
    public SearchAnchorDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
    }

    public void Dispose()
    {
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static FrameworkDartTester CreateTester() =>
        new(fakeGestureTimers: true, semanticsEnabled: true, registerTestTextInput: true);

    private static ValueTask<IReadOnlyList<Widget>> NoSuggestions(
        BuildContext context,
        SearchController controller) => new(Array.Empty<Widget>());

    private static Widget SearchIcon(BuildContext context, SearchController controller) => new Icon(Icons.Search);

    private static Widget OpenViewButton(BuildContext context, SearchController controller) => new IconButton(
        icon: new Icon(Icons.Search),
        onPressed: controller.OpenView);

    private static Widget ClearButton() =>
        new IconButton(tooltip: "Clear", icon: new Icon(Icons.Clear), onPressed: () => { });

    // Dart's `getSearchViewSize`.
    private static Size GetSearchViewSize(FrameworkDartTester tester) => tester.GetSize(
        Find.Descendant(of: Find.ByType<SearchViewContent>(), matching: Find.ByType<ConstrainedBox>()).First);

    // Flutter: 'SearchAnchor ignores out-of-order async suggestions'
    [Fact]
    public void IgnoresOutOfOrderAsyncSuggestions()
    {
        using FrameworkDartTester tester = CreateTester();
        var requests = new Dictionary<string, TaskCompletionSource<IReadOnlyList<Widget>>>();
        tester.PumpWidget(new MaterialApp(
            home: new SearchAnchor(
                builder: SearchIcon,
                suggestionsBuilder: (_, controller) =>
                {
                    string query = controller.Text;
                    if (query.Length == 0)
                    {
                        return new ValueTask<IReadOnlyList<Widget>>(Array.Empty<Widget>());
                    }

                    var request = new TaskCompletionSource<IReadOnlyList<Widget>>();
                    requests[query] = request;
                    return new ValueTask<IReadOnlyList<Widget>>(request.Task);
                })));

        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        tester.EnterText(Find.ByType<TextField>(), "a");
        tester.Pump();
        tester.EnterText(Find.ByType<TextField>(), "ab");
        tester.Pump();

        requests["ab"].SetResult([new Text("ab-result")]);
        tester.RunAsync();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("ab-result"));

        requests["a"].SetResult([new Text("a-result")]);
        tester.RunAsync();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("ab-result"));
        Finds.Nothing(Find.Text("a-result"));
    }

    // Flutter: 'SearchAnchor.bar respects barFocusNode property'
    // Flutter: 'SearchAnchor.bar barFocusNode can be used to control focus'
    [Fact]
    public void BarRespectsBarFocusNodeAndItControlsFocus()
    {
        using FrameworkDartTester tester = CreateTester();
        using var focusNode = new FocusNode();
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: new MaterialWidget(
                    child: SearchAnchor.Bar(barFocusNode: focusNode, suggestionsBuilder: NoSuggestions)))));

        Assert.Same(focusNode, tester.Widget<TextField>(Find.ByType<TextField>()).FocusNode);

        Assert.False(focusNode.HasFocus);
        focusNode.RequestFocus();
        tester.Pump();
        Assert.True(focusNode.HasFocus);
        focusNode.Unfocus();
        tester.Pump();
        Assert.False(focusNode.HasFocus);
    }

    // Flutter: 'SearchBar meets labeledTapTargetGuideline'
    [Fact]
    public void SearchBarMeetsLabeledTapTargetGuideline()
    {
        using FrameworkDartTester tester = CreateTester();
        using var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(
            home: new MaterialWidget(
                child: new Center(
                    child: new SearchBar(hintText: "Search...", trailing: [ClearButton()])))));

        AccessibilityGuideline.ExpectMeetsGuideline(tester, AccessibilityGuideline.LabeledTapTargetGuideline);
        // The outer InkWell should not create an intermediate unlabeled focusable semantics node wrapping the
        // TextField and trailing IconButton.
        Assert.False(semantics.IncludesNodeWith(
            actions: SemanticsActions.Focus,
            flags: SemanticsFlags.IsFocusable));
    }

    // Flutter: 'SearchAnchor.bar meets labeledTapTargetGuideline'
    [Fact]
    public void SearchAnchorBarMeetsLabeledTapTargetGuideline()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: SearchAnchor.Bar(
                    barHintText: "Search...",
                    barTrailing: [ClearButton()],
                    suggestionsBuilder: NoSuggestions))));

        AccessibilityGuideline.ExpectMeetsGuideline(tester, AccessibilityGuideline.LabeledTapTargetGuideline);
    }

    // Flutter: 'SearchAnchor with enableTapHandling: false meets labeledTapTargetGuideline'
    [Fact]
    public void WithoutTapHandlingMeetsLabeledTapTargetGuideline()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SearchAnchor(
                    enableTapHandling: false,
                    builder: (_, controller) => new SearchBar(
                        controller: controller,
                        hintText: "Search...",
                        trailing: [ClearButton()]),
                    suggestionsBuilder: NoSuggestions))));

        AccessibilityGuideline.ExpectMeetsGuideline(tester, AccessibilityGuideline.LabeledTapTargetGuideline);
    }

    // Flutter: 'SearchAnchor with enableTapHandling provides tap semantics for passive child'
    [Fact]
    public void WithTapHandlingProvidesTapSemanticsForPassiveChild()
    {
        using FrameworkDartTester tester = CreateTester();
        using var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SearchAnchor(builder: SearchIcon, suggestionsBuilder: NoSuggestions))));

        Assert.True(semantics.IncludesNodeWith(actions: SemanticsActions.Tap));
    }

    // Flutter: 'SearchAnchor with enableTapHandling: false does not build GestureDetector'
    [Fact]
    public void WithoutTapHandlingDoesNotBuildGestureDetector()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SearchAnchor(
                    enableTapHandling: false,
                    builder: SearchIcon,
                    suggestionsBuilder: NoSuggestions))));

        Finds.Nothing(Find.Descendant(
            of: Find.ByType<SearchAnchor>(),
            matching: Find.ByType<GestureDetector>()));
    }

    // Flutter: 'SearchAnchor.bar respects SearchBarThemeData.padding'
    [Fact]
    public void BarRespectsSearchBarThemeDataPadding()
    {
        // Regression test for https://github.com/flutter/flutter/issues/185889.
        EdgeInsetsGeometry customPadding = EdgeInsets.All(32.0);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SearchBarTheme(
                    data: new SearchBarThemeData(
                        Padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(customPadding)),
                    child: SearchAnchor.Bar(suggestionsBuilder: NoSuggestions)))));

        Padding padding = tester.Widget<Padding>(
            Find.Descendant(of: Find.ByType<SearchBar>(), matching: Find.ByType<Padding>()).First);
        Assert.Equal(customPadding, padding.Insets);
    }

    // Flutter: 'SearchAnchor full-screen view expands to fit screen when rotated'
    [Fact]
    public void FullScreenViewExpandsToFitScreenWhenRotated()
    {
        // Regression test for https://github.com/flutter/flutter/issues/186154.
        using FrameworkDartTester tester = CreateTester();

        // Start in portrait mode.
        var portrait = new Size(360.0, 800.0);
        tester.View.PhysicalSize = portrait;
        tester.View.DevicePixelRatio = 1.0;
        tester.PumpWidget(new MaterialApp(
            home: new Center(
                child: new SearchAnchor(
                    isFullScreen: true,
                    builder: OpenViewButton,
                    suggestionsBuilder: NoSuggestions))));

        // Open search view.
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        // Verify starting sizes match portrait mode.
        Assert.Equal(portrait, GetSearchViewSize(tester));

        // Rotate to landscape mode.
        var landscape = new Size(800.0, 360.0);
        tester.View.PhysicalSize = landscape;
        tester.PumpAndSettle();

        // Verify the view expands to match landscape mode.
        Assert.Equal(landscape, GetSearchViewSize(tester));
    }

    // Flutter: 'SearchAnchor resizes itself to match Navigator parent'
    [Fact]
    public void ResizesItselfToMatchNavigatorParent()
    {
        // Regression test for https://github.com/flutter/flutter/issues/186154.
        using FrameworkDartTester tester = CreateTester();
        var parent = new Size(600.0, 400.0);
        StateSetter? setState = null;
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new StatefulBuilder((_, stateSetter) =>
                {
                    setState = stateSetter;
                    return new SizedBox(
                        height: parent.Height,
                        width: parent.Width,
                        child: new Navigator(
                            onGenerateRoute: _ => new MaterialPageRoute(_ => new Scaffold(
                                body: new SearchAnchor(
                                    isFullScreen: true,
                                    builder: OpenViewButton,
                                    suggestionsBuilder: NoSuggestions))),
                            initialRouteData: new RouteData("/")));
                }))));

        // Open search view.
        tester.Tap(Find.ByIcon(Icons.Search));
        tester.PumpAndSettle();

        // Verify search view size matches parent.
        Assert.Equal(new Size(600.0, 400.0), GetSearchViewSize(tester));

        // The view expands, then shrinks, to match the resized parent.
        foreach (Size size in new[] { new Size(700.0, 500.0), new Size(400.0, 300.0) })
        {
            setState!(() => parent = size);
            tester.PumpAndSettle();
            Assert.Equal(size, GetSearchViewSize(tester));
        }
    }
}
