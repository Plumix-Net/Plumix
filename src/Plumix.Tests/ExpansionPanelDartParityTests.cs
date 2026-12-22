using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/expansion_panel.dart
// Mirrors material-ui-src/test/expansion_panel_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class ExpansionPanelDartParityTests : IDisposable
{
    private static readonly Finder List = Find.ByType<ExpansionPanelList>();
    private static readonly Finder Icons = Find.ByType<ExpandIcon>();

    private readonly FrameworkDartTester _tester;

    public ExpansionPanelDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester(fakeGestureTimers: true, semanticsEnabled: true);
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private void PumpList(Widget list, bool useMaterial3 = true) => _tester.PumpWidget(new MaterialApp(
        theme: new ThemeData(useMaterial3: useMaterial3, fontFamily: TestFonts.Ahem),
        home: new SingleChildScrollView(child: list)));

    private static ExpansionPanel Panel(
        string collapsed,
        string expanded,
        bool isExpanded = false,
        bool canTapOnHeader = false,
        Color? backgroundColor = null) =>
        new(
            headerBuilder: (_, open) => new Text(open ? expanded : collapsed),
            body: new SizedBox(height: 100.0),
            isExpanded: isExpanded,
            canTapOnHeader: canTapOnHeader,
            backgroundColor: backgroundColor);

    private static ExpansionPanelRadio RadioPanel(
        object value,
        string collapsed,
        string expanded,
        bool canTapOnHeader = false,
        Color? backgroundColor = null) =>
        new(
            value: value,
            headerBuilder: (_, open) => new Text(open ? expanded : collapsed),
            body: new SizedBox(height: 100.0),
            canTapOnHeader: canTapOnHeader,
            backgroundColor: backgroundColor);

    // The panels A/B, C/D, E/F: `texts` lists the header each one shows.
    private void ExpectHeaders(string texts)
    {
        foreach (char header in "ABCDEF")
        {
            Assert.Equal(texts.Contains(header), _tester.Any(Find.Text(header.ToString())));
        }
    }

    private void TapAndSettle(Finder finder)
    {
        _tester.Tap(finder);
        _tester.PumpAndSettle();
    }

    [Fact]
    public void SaltedKeyComparesSaltAndValue()
    {
        var key = new SaltedKey<string, int>("salt", 1);
        Assert.Equal(key, new SaltedKey<string, int>("salt", 1));
        Assert.Equal(key.GetHashCode(), new SaltedKey<string, int>("salt", 1).GetHashCode());
        Assert.NotEqual(key, new SaltedKey<string, int>("salt", 2));
        Assert.NotEqual(key, new SaltedKey<string, int>("other", 1));
        Assert.False(key.Equals(new SaltedKey<object, int>("salt", 1)));
        Assert.Equal("[<'salt'> <1>]", key.ToString());
        Assert.Equal("[<1> <'value'>]", new SaltedKey<int, string>(1, "value").ToString());
    }

    // Flutter: 'ExpansionPanelList test'
    [Fact]
    public void ReportsTheTapAndGrowsWhenExpanded()
    {
        (int Index, bool IsExpanded)? captured = null;
        ExpansionPanelList Build(bool isExpanded) => new(
            expansionCallback: (index, expanded) => captured = (index, expanded),
            children: [Panel("A", "B", isExpanded)]);
        PumpList(Build(false));
        ExpectHeaders("A");
        double oldHeight = _tester.GetSize(List).Height;
        _tester.Tap(Icons);
        Assert.Equal((0, true), captured);
        Assert.Equal(oldHeight, _tester.GetSize(List).Height);
        PumpList(Build(true));
        _tester.Pump(TimeSpan.FromMilliseconds(200));
        ExpectHeaders("B");
        Assert.True(_tester.GetSize(List).Height - oldHeight >= 100.0);
    }

    // Flutter: '(Material2|Material3) - ExpansionPanelList does not merge header when canTapOnHeader is false'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DoesNotMergeTheHeader(bool useMaterial3)
    {
        bool headerTapped = false;
        Key headerKey = new ValueKey<string>("header");
        PumpList(
            new ExpansionPanelList(children:
            [
                new ExpansionPanel(
                    headerBuilder: (_, _) => new MergeSemantics(
                        key: headerKey,
                        child: new GestureDetector(
                            onTap: () => headerTapped = true,
                            child: new Text("head1"))),
                    body: new Placeholder()),
            ]),
            useMaterial3);
        _tester.Tap(Find.Text("head1"));
        _tester.Pump();
        Assert.True(headerTapped);
        SemanticsNode header = _tester.GetSemantics(Find.ByKey(headerKey));
        Assert.Equal("head1", header.Label);
        Assert.True(header.Actions.HasFlag(SemanticsActions.Tap));
        AssertIconSemantics(Icons, "Expand", useMaterial3);
    }

    private void AssertIconSemantics(Finder icon, string label, bool useMaterial3)
    {
        SemanticsNode node = _tester.GetSemantics(icon);
        Assert.Equal(label, node.Label);
        SemanticsNode button = node;
        if (useMaterial3)
        {
            var children = new List<SemanticsNode>();
            node.VisitChildren(child =>
            {
                children.Add(child);
                return true;
            });
            button = Assert.Single(children);
        }

        Assert.True(button.Flags.HasFlag(SemanticsFlags.IsButton));
        Assert.True(button.Actions.HasFlag(SemanticsActions.Tap));
    }

    // Flutter: '(Material2|Material3) - Panel header has semantics, canTapOnHeader = false'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HeaderSemanticsWithSeparateIcon(bool useMaterial3)
    {
        PumpList(
            new ExpansionPanelList(children:
            [
                Panel("Collapsed", "Expanded", isExpanded: true),
                Panel("Collapsed", "Expanded"),
            ]),
            useMaterial3);
        AssertIconSemantics(Icons.At(0), "Collapse", useMaterial3);
        AssertIconSemantics(Icons.At(1), "Expand", useMaterial3);
        Assert.Equal("Expanded", _tester.GetSemantics(Find.Text("Expanded")).Label);
        Assert.Equal("Collapsed", _tester.GetSemantics(Find.Text("Collapsed")).Label);
    }

    // Flutter: 'Panel header has semantics, canTapOnHeader = true'
    [Fact]
    public void HeaderSemanticsMergedWithIcon()
    {
        PumpList(new ExpansionPanelList(children:
        [
            Panel("Collapsed", "Expanded", isExpanded: true, canTapOnHeader: true),
            Panel("Collapsed", "Expanded", canTapOnHeader: true),
        ]));
        foreach (string label in new[] { "Expanded", "Collapsed" })
        {
            SemanticsData node = _tester.GetSemantics(Find.Text(label)).GetSemanticsData();
            Assert.Equal(label, node.Label);
            Assert.True(node.Flags.HasFlag(SemanticsFlags.IsButton));
            Assert.True(node.Actions.HasFlag(SemanticsActions.Tap));
        }
    }

    // Flutter: 'Open/close animations'
    [Fact]
    public void OpenCloseAnimations()
    {
        TimeSpan duration = TimeSpan.FromMilliseconds(1000);

        void Build(params bool[] expanded) => _tester.PumpWidget(new MaterialApp(home: new Column(children:
        [
            new ExpansionPanelList(
                animationDuration: duration,
                children: expanded.Select(isExpanded => new ExpansionPanel(
                    headerBuilder: (_, _) => new Placeholder(fallbackHeight: 12.0),
                    body: new SizedBox(height: 100.0, child: new Placeholder()),
                    isExpanded: isExpanded)).ToArray()),
        ])));

        Rect Body(int index) => _tester.GetRect(Find.ByType<AnimatedSize>().At(index));

        void ExpectBodies(Rect first, Rect second, Rect third)
        {
            Assert.Equal(first, Body(0));
            Assert.Equal(second, Body(1));
            Assert.Equal(third, Body(2));
        }

        Rect closed0 = Rect.FromLTWH(0.0, 48.0, 800.0, 0.0);
        Rect closed1 = Rect.FromLTWH(0.0, 97.0, 800.0, 0.0);
        Rect closed2 = Rect.FromLTWH(0.0, 146.0, 800.0, 0.0);
        Build(false, false, false);
        Finds.NWidgets(Find.ByType<AnimatedSize>(), 3);
        ExpectBodies(closed0, closed1, closed2);
        _tester.Pump(TimeSpan.FromMilliseconds(200));
        ExpectBodies(closed0, closed1, closed2);

        Build(false, true, false);
        ExpectBodies(closed0, closed1, closed2);
        _tester.Pump(duration / 2);
        Assert.Equal(closed0, Body(0));
        Rect rect1 = Body(1);
        Assert.Equal(0.0, rect1.Left);
        // 16.0 material gap, plus 12.0 top and bottom margins added to the header
        Assert.True(rect1.Top is > 113.0 and < 113.0 + 16.0 + 24.0, rect1.ToString());
        Assert.Equal(800.0, rect1.Width);
        Assert.True(rect1.Height is > 0.0 and < 100.0, rect1.ToString());
        Rect rect2 = Body(2);
        // the 16.0 comes from the MaterialGap being introduced, the 48.0 is the header height.
        Assert.Equal(rect1.Bottom + 16.0 + 48.0, rect2.Top, 3);
        Assert.Equal(0.0, rect2.Height);

        Build(false, false, false);
        ExpectBodies(closed0, rect1, rect2);
        Build(false, false, true);
        ExpectBodies(closed0, rect1, rect2);
        // A few no-op pumps to make sure there's nothing fishy going on.
        _tester.Pump();
        _tester.Pump();
        _tester.Pump();
        ExpectBodies(closed0, rect1, rect2);
        _tester.PumpAndSettle();
        ExpectBodies(
            closed0,
            Rect.FromLTWH(0.0, 48.0 + 1.0 + 48.0, 800.0, 0.0),
            Rect.FromLTWH(0.0, 48.0 + 1.0 + 48.0 + 16.0 + 16.0 + 48.0 + 16.0, 800.0, 100.0));
    }

    // Flutter: 'Radio mode has max of one panel open at a time', 'Radio mode calls expansionCallback once ...',
    // '... twice if other panel open prior', 'ExpansionPanelList.radio callback displays true or false ...'
    [Fact]
    public void RadioModeOpensOnePanel()
    {
        var history = new List<(int, bool)>();
        PumpList(ExpansionPanelList.Radio(
            expansionCallback: (index, isExpanded) => history.Add((index, isExpanded)),
            children: [RadioPanel(0, "A", "B"), RadioPanel(1, "C", "D"), RadioPanel(2, "E", "F")]));
        ExpectHeaders("ACE");
        double oldHeight = _tester.GetSize(List).Height;
        Finds.NWidgets(Icons, 3);
        TapAndSettle(Icons.At(0));
        ExpectHeaders("BCE");
        Assert.Equal([(0, true)], history);
        Assert.True(_tester.GetSize(List).Height - oldHeight >= 100.0);
        history.Clear();
        TapAndSettle(Icons.At(1));
        ExpectHeaders("ADE");
        Assert.Equal([(0, false), (1, true)], history);
        history.Clear();
        TapAndSettle(Icons.At(1));
        ExpectHeaders("ACE");
        Assert.Equal([(1, false)], history);
    }

    // Flutter: 'didUpdateWidget accounts for toggling between ExpansionPanelList and ExpansionPaneList.radio'
    [Fact]
    public void TogglesBetweenListAndRadio()
    {
        bool[] expanded = [true, true, false];
        ExpansionPanelList Regular() => new(children:
            [Panel("A", "B", expanded[0]), Panel("C", "D", expanded[1]), Panel("E", "F", expanded[2])]);
        ExpansionPanelList Radio() => ExpansionPanelList.Radio(
            initialOpenPanelValue: 2,
            children: [RadioPanel(0, "A", "B"), RadioPanel(1, "C", "D"), RadioPanel(2, "E", "F")]);
        PumpList(Regular());
        ExpectHeaders("BDE");
        PumpList(Radio());
        _tester.PumpAndSettle();
        ExpectHeaders("ACF");
        PumpList(Regular());
        _tester.PumpAndSettle();
        ExpectHeaders("BDE");
        PumpList(Radio());
        _tester.PumpAndSettle();
        ExpectHeaders("ACF");
    }

    // Flutter: 'No duplicate global keys at layout/build time'
    [Fact]
    public void RemovingAnOpenPanelKeepsKeysUnique()
    {
        PumpList(ExpansionPanelList.Radio(
            children: [RadioPanel(0, "A", "B"), RadioPanel(1, "C", "D"), RadioPanel(2, "E", "F")]));
        TapAndSettle(Icons.At(1));
        ExpectHeaders("ADE");
        PumpList(ExpansionPanelList.Radio(children: [RadioPanel(0, "A", "B"), RadioPanel(3, "C", "D")]));
        _tester.PumpAndSettle();
        ExpectHeaders("AC");
        TapAndSettle(Icons.At(1));
        ExpectHeaders("AD");
        Assert.Null(_tester.TakeException());
    }

    [DebugOnlyFact]
    public void RadioIdentifiersMustBeUnique()
    {
        PumpList(ExpansionPanelList.Radio(children: [RadioPanel(0, "A", "B"), RadioPanel(0, "C", "D")]));
        Assert.Contains(
            "All ExpansionPanelRadio identifier values must be unique.",
            _tester.TakeException()!.ToString());
    }

    // Flutter: '(Do not) toggle ExpansionPanel(Radio) when tapping header and canTapOnHeader is ...'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TappingTheHeader(bool canTapOnHeader)
    {
        Assert.False(Panel("A", "B").CanTapOnHeader);
        PumpList(ExpansionPanelList.Radio(
            children: [RadioPanel(0, "A", "B", canTapOnHeader), RadioPanel(1, "C", "D", canTapOnHeader)]));
        TapAndSettle(Find.Text("A"));
        ExpectHeaders(canTapOnHeader ? "BC" : "AC");
        TapAndSettle(Find.Text("C"));
        ExpectHeaders(canTapOnHeader ? "AD" : "AC");
        PumpList(new Container());

        var reported = new List<(int, bool)>();
        PumpList(new ExpansionPanelList(
            expansionCallback: (index, isExpanded) => reported.Add((index, isExpanded)),
            children: [Panel("A", "B", canTapOnHeader: canTapOnHeader)]));
        TapAndSettle(Find.Text("A"));
        Assert.Equal(canTapOnHeader ? [(0, true)] : [], reported);
    }

    // Flutter: 'Correct default header padding', 'Correct custom header padding',
    // 'The AnimatedContainer and IconButton have the same height of 48px'
    [Theory]
    [InlineData(null, 80.0)]
    [InlineData(40.0, 128.0)]
    public void HeaderPadding(double? padding, double expandedHeight)
    {
        ExpansionPanelList Build(bool isExpanded) => new(
            expandedHeaderPadding: padding is { } value ? EdgeInsets.Symmetric(vertical: value) : null,
            children: [Panel("A", "B", isExpanded, canTapOnHeader: true)]);
        Finder container = Find.Ancestor(
            of: Find.Descendant(of: List, matching: Find.ByType<Text>()),
            matching: Find.ByType<AnimatedContainer>()).First;
        PumpList(Build(false));
        Assert.Equal(new Size(744.0, 48.0), _tester.GetSize(container));
        Assert.Equal(48.0, _tester.GetSize(Find.ByType<IconButton>().First).Height);
        PumpList(Build(true));
        _tester.PumpAndSettle();
        Assert.Equal(new Size(744.0, expandedHeight), _tester.GetSize(container));
    }

    // Flutter: 'ExpansionPanelList(.radio) respects dividerColor / expandIconColor',
    // 'elevation is propagated properly to MergeableMaterial', 'ExpansionPanel(Radio).backgroundColor test'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PropagatesAppearance(bool radio)
    {
        Color red = Plumix.Material.Colors.Red;
        Color brown = Plumix.Material.Colors.Brown;
        PumpList(radio
            ? ExpansionPanelList.Radio(
                dividerColor: red,
                expandIconColor: brown,
                elevation: 8,
                children:
                [
                    RadioPanel(0, "A", "B", backgroundColor: red),
                    RadioPanel(1, "C", "D", backgroundColor: brown),
                ])
            : new ExpansionPanelList(
                dividerColor: red,
                expandIconColor: brown,
                elevation: 8,
                children:
                [
                    Panel("A", "B", backgroundColor: red),
                    Panel("C", "D", backgroundColor: brown),
                ]));
        // For the last DecoratedBox, we will have a Border.top with the provided dividerColor.
        var decoration = (BoxDecoration)_tester.Widget<DecoratedBox>(Find.ByType<DecoratedBox>().Last).Decoration;
        Assert.Equal(red, ((Border)decoration.Border!).Top.Color);
        Assert.Equal(brown, _tester.Widget<ExpandIcon>(Icons.First).Color);
        MergeableMaterial material = _tester.Widget<MergeableMaterial>(Find.ByType<MergeableMaterial>());
        Assert.Equal(8.0, material.Elevation);
        Assert.Equal(red, ((MaterialSlice)material.Children[0]).Color);
        Assert.Equal(brown, ((MaterialSlice)material.Children[^1]).Color);
    }

    // Flutter: 'Using a value non defined value throws assertion error'
    [DebugOnlyFact]
    public void UndefinedElevationAsserts()
    {
        PumpList(new ExpansionPanelList(elevation: 19, children: [Panel("A", "B")]));
        Assert.Contains(
            "Invalid value for elevation. See the kElevationToShadow constant for possible elevation values.",
            _tester.TakeException()!.ToString());
    }

    // Flutter: 'ExpansionPanelList.materialGapSize defaults to 16.0', '... respects materialGapSize'
    [Theory]
    [InlineData(null, 16.0)]
    [InlineData(0.0, 0.0)]
    [InlineData(20.0, 20.0)]
    public void MaterialGapSize(double? size, double expected)
    {
        ExpansionPanel[] children = [Panel("A", "B", isExpanded: true), Panel("C", "D")];
        PumpList(size is { } value
            ? new ExpansionPanelList(materialGapSize: value, children: children)
            : new ExpansionPanelList(children: children));
        IReadOnlyList<MergeableMaterialItem> items =
            _tester.Widget<MergeableMaterial>(Find.ByType<MergeableMaterial>()).Children;
        Assert.Equal(3, items.Count);
        Assert.Equal(expected, Assert.Single(items.OfType<MaterialGap>()).Size);
        Assert.Equal(2, items.OfType<MaterialSlice>().Count());
    }

    // Flutter: 'Ensure IconButton / InkWell splashColor and highlightColor are correctly set ...',
    // 'ExpandIcon ignores pointer/tap events when canTapOnHeader is true'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InteractionColors(bool canTapOnHeader)
    {
        Color splash = Plumix.Material.Colors.Green;
        Color highlight = Plumix.Material.Colors.Yellow;
        PumpList(new ExpansionPanelList(children:
        [
            new ExpansionPanel(
                headerBuilder: (_, _) => new Text("Panel 1"),
                body: new Text("Content for Panel 1"),
                canTapOnHeader: canTapOnHeader,
                splashColor: splash,
                highlightColor: highlight),
        ]));
        IconButton iconButton = _tester.Widget<IconButton>(Find.ByType<IconButton>().First);
        Assert.Equal(splash, iconButton.SplashColor);
        Assert.Equal(highlight, iconButton.HighlightColor);
        if (canTapOnHeader)
        {
            InkWell inkWell = _tester.Widget<InkWell>(Find.Descendant(
                of: List,
                matching: Find.ByWidgetPredicate(widget => widget is InkWell { OnTap: not null })).First);
            Assert.Equal(splash, inkWell.SplashColor);
            Assert.Equal(highlight, inkWell.HighlightColor);
        }

        Finder ignorePointer = Find.Descendant(of: List, matching: Find.ByType<IgnorePointer>()).First;
        Assert.Equal(canTapOnHeader, _tester.Widget<IgnorePointer>(ignorePointer).Ignoring);
    }
}
