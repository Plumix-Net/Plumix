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

// Dart parity source: material_ui/lib/src/dropdown_menu.dart
// Mirrors material-ui-src/test/dropdown_menu_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class DropdownMenuDartParityTests : IDisposable
{
    private const string LongText = "one two three four five six seven eight nine ten eleven twelve";

    private static readonly string[] Labels = ["Item 0", "Menu 1", "Item 2", "Item 3", "Item 4", "Item 5"];

    private readonly FrameworkDartTester _tester;

    public DropdownMenuDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester(
            fakeGestureTimers: true,
            semanticsEnabled: true,
            registerTestTextInput: true);
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static readonly Finder Menu = Find.ByType<DropdownMenu<string>>();

    private static readonly Finder Field = Find.ByType<TextField>();

    private static readonly Finder Panel = Find.ByType<MenuPanel>();

    private static readonly Finder PanelMaterial =
        Find.Descendant(of: Panel, matching: Find.ByType<MaterialWidget>()).First;

    // For each menu item there are two MenuItemButton widgets: the first one only measures the menu
    // inside DropdownMenuBody, the last one is the real button in the menu.
    private static Finder Item(string label) => Find.WidgetWithText<MenuItemButton>(label).Last;

    private static DropdownMenuEntry<string>[] Entries(params string[] labels) =>
        labels.Select(label => new DropdownMenuEntry<string>(label, label)).ToArray();

    private static readonly DropdownMenuEntry<string>[] MenuChildren = Entries(Labels);

    private static readonly DropdownMenuEntry<string>[] ShortMenuItems = Entries("I0", "I1", "I2");

    private static readonly DropdownMenuEntry<string>[] MenuChildrenWithIcons = Labels
        .Select(label => new DropdownMenuEntry<string>(
            label,
            label,
            leadingIcon: new Icon(Icons.Alarm, key: new ValueKey<string>($"leading-{label}")),
            trailingIcon: new Icon(Icons.Abc)))
        .ToArray();

    private void Pump(Widget body, ThemeData? theme = null) => _tester.PumpWidget(
        new MaterialApp(theme: theme ?? new ThemeData(), home: new Scaffold(body: body)));

    private void PumpFresh(Widget body, ThemeData? theme = null)
    {
        _tester.PumpWidget(new Container());
        Pump(body, theme);
    }

    private void TapAndSettle(Finder finder)
    {
        _tester.Tap(finder);
        _tester.PumpAndSettle();
    }

    private void Press(LogicalKeyboardKey key)
    {
        _tester.SendKeyEvent(key);
        _tester.Pump();
    }

    private void Enter(string text)
    {
        _tester.EnterText(Field.First, text);
        _tester.Pump();
    }

    private Color ItemColor(string label) => _tester.Widget<MaterialWidget>(
        Find.Descendant(of: Item(label), matching: Find.ByType<MaterialWidget>())).Color!;

    private bool IsHighlighted(string label) =>
        ItemColor(label).Value == new ThemeData().ColorScheme.OnSurface.WithOpacity(0.12).Value;

    // ---- geometry ----

    [Fact]
    public void Defaults()
    {
        var theme = new ThemeData();
        Pump(new DropdownMenu<string>(MenuChildren), theme);
        TextStyle style = _tester.Widget<EditableText>(Find.ByType<EditableText>()).Style!;
        ColorMatchers.AssertSameColorAs(theme.TextTheme.BodyLarge.Color!, style.Color!);
        Assert.Equal(16.0, style.FontSize);
        Assert.Equal(1.5, style.Height);
        Assert.Equal(new OutlineInputBorder(), _tester.Widget<TextField>(Field).Decoration!.Border);

        _tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First);
        _tester.Pump();
        Finds.OneWidget(Find.ByType<MenuAnchor>());
        MaterialWidget material = _tester.Widget<MaterialWidget>(PanelMaterial);
        ColorMatchers.AssertSameColorAs(theme.ColorScheme.SurfaceContainer, material.Color!);
        ColorMatchers.AssertSameColorAs(theme.ColorScheme.Shadow, material.ShadowColor!);
        ColorMatchers.AssertSameColorAs(MaterialColors.Transparent, material.SurfaceTintColor!);
        Assert.Equal(3.0, material.Elevation);
        Assert.Equal(new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(4.0)), material.Shape);

        ColorMatchers.AssertSameColorAs(MaterialColors.Transparent, ItemColor("Item 0"));
        Assert.Null(_tester.TakeException());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TextFieldAndMenuHaveTheSameWidth(bool useMaterial3)
    {
        var theme = new ThemeData(useMaterial3: useMaterial3);
        Pump(new SafeArea(child: new DropdownMenu<string>(MenuChildren)), theme);
        double width = _tester.GetSize(Field).Width;
        TapAndSettle(Menu);
        Assert.Equal(width, _tester.GetSize(PanelMaterial).Width, precision: 6);

        PumpFresh(new DropdownMenu<string>(MenuChildren, width: 200.0), theme);
        Assert.Equal(200.0, _tester.GetSize(Field).Width);
        TapAndSettle(Field);
        Assert.Equal(200.0, _tester.GetSize(PanelMaterial).Width);
    }

    [Theory]
    [InlineData(250.0)]
    [InlineData(100.0)]
    public void WidthCustomizesTheMenu(double width)
    {
        Pump(new DropdownMenu<string>(ShortMenuItems, width: width));
        Assert.Equal(width, _tester.GetSize(Menu).Width);
        _tester.Tap(Menu);
        _tester.Pump();
        Finds.NWidgets(Find.ByType<MenuItemButton>(), 6);
        Assert.Equal(width, _tester.GetSize(Item("I0")).Width);
    }

    [Fact]
    public void WidthCanBeUpdated()
    {
        Pump(new DropdownMenu<string>(ShortMenuItems, width: 250.0));
        Assert.Equal(250.0, _tester.GetSize(Menu).Width);
        Pump(new DropdownMenu<string>(ShortMenuItems, width: 400.0));
        Assert.Equal(400.0, _tester.GetSize(Menu).Width);
    }

    [Theory]
    [InlineData(null, 200.0)]
    [InlineData(120.0, 200.0)]
    public void WidthIsDeterminedByTheEntriesOrTheLongerLabel(double? labelWidth, double expected)
    {
        // Entries: 100 label + 16 leading + 56 trailing + 24 entry padding + 4 start gap.
        // Label: 120 label + 8 label padding + 16 leading + 56 trailing.
        Pump(new DropdownMenu<string>(
            [new DropdownMenuEntry<string>("Flutter", "Flutter", labelWidget: new SizedBox(width: 100.0))],
            label: labelWidth is { } width ? new SizedBox(width: width) : null));
        Assert.Equal(expected, _tester.GetSize(Menu).Width);
    }

    [Fact]
    public void PreferredWidthTakesLabelTextIntoAccount()
    {
        Pump(new DropdownMenu<string>(ShortMenuItems));
        double narrow = _tester.GetSize(Menu).Width;
        PumpFresh(new DropdownMenu<string>(
            ShortMenuItems,
            decorationBuilder: (_, _) => new InputDecoration { LabelText = "A rather long label text" }));
        double withLabelText = _tester.GetSize(Menu).Width;
        PumpFresh(new DropdownMenu<string>(
            ShortMenuItems,
            decorationBuilder: (_, _) => new InputDecoration { Label = new Text("A rather long label text") }));
        Assert.True(withLabelText > narrow);
        Assert.Equal(withLabelText, _tester.GetSize(Menu).Width);
    }

    public static TheoryData<EdgeInsetsGeometry, double> ExpandedInsetsCases => new()
    {
        { EdgeInsets.Zero, 500.0 },
        { EdgeInsets.Only(left: 35.0, top: 50.0, right: 20.0), 445.0 },
        { EdgeInsetsGeometry.DirectionalOnly(start: 35.0, top: 50.0, end: 20.0), 445.0 },
    };

    [Theory]
    [MemberData(nameof(ExpandedInsetsCases), DisableDiscoveryEnumeration = true)]
    public void WidthRespectsExpandedInsets(EdgeInsetsGeometry expandedInsets, double expected)
    {
        Pump(SizedBox.Square(
            dimension: 500.0,
            child: new DropdownMenu<string>(ShortMenuItems, expandedInsets: expandedInsets)));
        Assert.Equal(expected, _tester.GetSize(Field).Width);
        // The vertical insets are ignored.
        Assert.Equal(0.0, _tester.GetRect(Field).Top);
        TapAndSettle(Field);
        Assert.Equal(expected, _tester.GetSize(Item("I0")).Width);
    }

    [Fact]
    public void MenuCanExpandToTheFullScreenWidth()
    {
        Pump(new DropdownMenu<string>(Entries("Flutter"), expandedInsets: EdgeInsets.Zero));
        Assert.Equal(800.0, _tester.GetSize(Menu).Width);
        _tester.Tap(Menu);
        _tester.Pump();
        Assert.Equal(800.0, _tester.GetSize(Item("Flutter")).Width);
    }

    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void MenuTextAndIconsAlignWithTheTextField(TextDirection direction)
    {
        // Without a leading icon.
        Pump(new Directionality(direction, new DropdownMenu<string>(MenuChildren, label: new Text("label"))));
        TapAndSettle(Menu);
        ExpectAligned(Find.Text("label").First, Find.Text("Item 0").Last);

        // With a wide leading icon the item text still lines up with the label.
        PumpFresh(new Directionality(direction, new DropdownMenu<string>(
            MenuChildren,
            leadingIcon: new SizedBox(width: 100.0, child: new Icon(Icons.Search)),
            label: new Text("label"))));
        TapAndSettle(Menu);
        ExpectAligned(Find.Text("label").First, Find.Text("Item 0").Last);

        PumpFresh(new Directionality(direction, new DropdownMenu<string>(
            MenuChildrenWithIcons,
            leadingIcon: new Icon(Icons.Search),
            label: new Text("label"))));
        Finder dropdownIcon = Find.Descendant(
            of: Find.ByIcon(Icons.Search).First,
            matching: Find.ByType<RichText>()).Last;
        TapAndSettle(Menu);
        ExpectAligned(dropdownIcon, Find.ByKey(new ValueKey<string>("leading-Item 0")).Last);

        void ExpectAligned(Finder field, Finder item)
        {
            Rect fieldRect = _tester.GetRect(field);
            Rect itemRect = _tester.GetRect(item);
            if (direction == TextDirection.Ltr)
            {
                Assert.Equal(fieldRect.Left, itemRect.Left, precision: 6);
            }
            else
            {
                Assert.Equal(fieldRect.Right, itemRect.Right, precision: 6);
            }
        }
    }

    [Fact]
    public void EntryLeadingIconDefaultLayout()
    {
        Pump(new DropdownMenu<string>(
            [
                new DropdownMenuEntry<string>("0", "Item 0", leadingIcon: new Icon(Icons.Alarm)),
                new DropdownMenuEntry<string>("1", "Item 1"),
            ],
            leadingIcon: new Icon(Icons.Search),
            hintText: "Hint"));
        TapAndSettle(Menu);
        Assert.Equal(52.0, _tester.GetTopLeft(Find.Text("Hint")).Dx);
        Assert.Equal(52.0, _tester.GetTopLeft(Find.Text("Item 0").Last).Dx);
        Assert.Equal(52.0, _tester.GetTopLeft(Find.Text("Item 1").Last).Dx);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void MenuIsAttachedAtTheBottomOfTheTextField(bool expanded, bool tight)
    {
        Widget menu = new DropdownMenu<string>(
            MenuChildrenWithIcons,
            expandedInsets: expanded ? EdgeInsets.Zero : null,
            initialSelection: "Item 3");
        Pump(tight ? new SizedBox(width: 200.0, height: 300.0, child: menu) : menu);
        _tester.Tap(Field);
        _tester.Pump();
        Assert.Equal(56.0, _tester.GetRect(PanelMaterial).Top);
    }

    [Theory]
    [InlineData(-1.0, 0.0)]
    [InlineData(0.0, 272.0)]
    [InlineData(1.0, 544.0)]
    public void ExpandedMenuCanBeAligned(double alignmentY, double top)
    {
        Pump(new Row(children:
        [
            new Expanded(child: new Align(
                alignment: new Alignment(0.0, alignmentY),
                child: new DropdownMenu<string>(MenuChildren, expandedInsets: EdgeInsets.All(16.0)))),
        ]));
        Assert.Equal(new Offset(16.0, top), _tester.GetTopLeft(Field));
    }

    [Fact]
    public void MenuHasTheSameWidthAsTheFieldInAListView()
    {
        Pump(new ListView(children: [new DropdownMenu<string>(MenuChildren)]));
        double width = _tester.GetSize(Field).Width;
        TapAndSettle(Field);
        Assert.Equal(width, _tester.GetSize(Panel).Width, precision: 6);

        PumpFresh(new ListView(children: [new DropdownMenu<string>(MenuChildren, width: 200.0)]));
        TapAndSettle(Field);
        Assert.Equal(200.0, _tester.GetSize(Field).Width);
        Assert.Equal(200.0, _tester.GetSize(Panel).Width);
    }

    [Fact]
    public void MenuStyleMaximumSizeConstrainsTheItems()
    {
        const string longLabel = "This is a long text that it can overflow.";
        var small = new MenuStyle(maximumSize: WidgetStateProperty<Size?>.All(new Size(150.0, 50.0)));
        Pump(new DropdownMenu<string>(Entries(longLabel), menuStyle: small));
        TapAndSettle(Field);
        Assert.Null(_tester.TakeException());
        Assert.Equal(150.0, _tester.GetSize(Item(longLabel)).Width);

        PumpFresh(new DropdownMenu<string>(MenuChildren, width: 200.0, menuStyle: small));
        TapAndSettle(Field);
        Assert.Null(_tester.TakeException());
        Assert.Equal(150.0, _tester.GetSize(Item("Item 0")).Width);

        PumpFresh(new DropdownMenu<string>(MenuChildren, width: 200.0, menuStyle: new MenuStyle()));
        TapAndSettle(Field);
        Assert.Equal(200.0, _tester.GetSize(Item("Item 0")).Width);

        PumpFresh(new SizedBox(
            width: double.PositiveInfinity,
            child: new DropdownMenu<string>(
                Entries("Male"),
                expandedInsets: EdgeInsets.Symmetric(horizontal: 20.0),
                menuStyle: new MenuStyle())));
        TapAndSettle(Field);
        Assert.Null(_tester.TakeException());
        Assert.Equal(760.0, _tester.GetSize(Item("Male")).Width);
    }

    [Fact]
    public void MenuHeightShowsAShorterScrollableMenu()
    {
        Pump(new DropdownMenu<string>(MenuChildren));
        TapAndSettle(Menu);
        Assert.Equal(304.0, _tester.GetSize(PanelMaterial).Height);

        PumpFresh(new DropdownMenu<string>(MenuChildren, menuHeight: 100.0));
        TapAndSettle(Menu);
        Assert.Equal(100.0, _tester.GetSize(PanelMaterial).Height);
        Finds.OneWidget(Find.ByType<Scrollbar>());
    }

    [Fact]
    public void LongTextsDoNotOverflow()
    {
        string text = string.Concat(
            Enumerable.Repeat("This is a long text that is multiplied by 4 so it can overflow. ", 4));
        Pump(new DropdownMenu<string>(Entries(text)));
        TapAndSettle(Menu);
        Assert.Null(_tester.TakeException());

        PumpFresh(new SizedBox(width: 300.0, child: new DropdownMenu<string>(Entries(text))));
        Assert.Equal(300.0, _tester.GetSize(Field).Width);
        Assert.Null(_tester.TakeException());
    }

    [Fact]
    public void EntriesDoNotOverflowWhenWidthIsSpecified()
    {
        using var controller = new TextEditingController();
        string[] labels = Labels.Select(label => $"{label} {LongText}").ToArray();
        Pump(new DropdownMenu<string>(Entries(labels), width: 100.0, controller: controller));
        TapAndSettle(Menu);
        Assert.Null(_tester.TakeException());
        Finder text = Find.Descendant(of: Item(labels[0]), matching: Find.ByType<Text>()).Last;
        Assert.Equal(100.0 - 12.0 - 12.0 - 4.0, _tester.GetSize(text).Width, precision: 6);
        Assert.True(_tester.GetSize(text).Height > 200.0);
        TapAndSettle(text);
        Assert.Equal(labels[0], controller.Text);
    }

    [Theory]
    [InlineData(1, 20.0)]
    [InlineData(2, 40.0)]
    public void LabelWidgetMaxLines(int maxLines, double height)
    {
        using var controller = new TextEditingController();
        Pump(new DropdownMenu<string>(
            Labels.Select(label => new DropdownMenuEntry<string>(
                label,
                $"{label} {LongText}",
                labelWidget: new Text($"{label} {LongText}", maxLines: maxLines))).ToArray(),
            controller: controller,
            width: 100.0));
        TapAndSettle(Menu);
        foreach (string label in Labels.Take(4))
        {
            Assert.Equal(height, _tester.GetSize(Find.Descendant(
                of: Item($"{label} {LongText}"),
                matching: Find.ByType<Text>()).Last).Height, tolerance: 0.05);
        }

        TapAndSettle(Field);
        Assert.Equal("", controller.Text);
    }

    // ---- trailing icon ----

    [Fact]
    public void TrailingIconButtonStatus()
    {
        Pump(new DropdownMenu<string>(MenuChildren, width: 100.0, menuHeight: 100.0));
        ExpectIcon(Icons.ArrowDropDown, Icons.ArrowDropUp);
        _tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First);
        _tester.Pump();
        ExpectIcon(Icons.ArrowDropUp, Icons.ArrowDropDown);

        // Tapping outside closes the menu.
        _tester.TapAt(new Offset(500.0, 500.0));
        _tester.Pump();
        ExpectIcon(Icons.ArrowDropDown, Icons.ArrowDropUp);

        void ExpectIcon(IconData shown, IconData hidden)
        {
            Finds.Widgets(Find.WidgetWithIcon<IconButton>(shown));
            Finds.Nothing(Find.WidgetWithIcon<IconButton>(hidden));
        }
    }

    [Fact]
    public void TrailingIconCanBeCustomized()
    {
        Pump(new DropdownMenu<string>(MenuChildren, trailingIcon: new Icon(Icons.AcUnit)));
        Finds.Nothing(Panel);
        _tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.AcUnit).First);
        _tester.Pump();
        Finds.OneWidget(Panel);
    }

    [Fact]
    public void TrailingIconButtonRespectsSuffixIconConstraintsAndIsCollapsed()
    {
        Pump(new DropdownMenu<string>(MenuChildren));
        Finder iconButton = Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First;
        Assert.Equal(new Size(48.0, 48.0), _tester.GetSize(iconButton));
        Assert.Equal(56.0, _tester.GetSize(Field).Height);

        Pump(new DropdownMenu<string>(MenuChildren, inputDecorationTheme: new InputDecorationThemeData(
            suffixIconConstraints: new BoxConstraints(MinWidth: 66.0, MinHeight: 62.0))));
        Assert.Equal(new Size(66.0, 62.0), _tester.GetSize(iconButton));

        Pump(new DropdownMenu<string>(
            MenuChildren,
            inputDecorationTheme: new InputDecorationThemeData(isCollapsed: true)));
        // The minimum height of the icon button.
        Assert.Equal(48.0, _tester.GetSize(Field).Height);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TrailingIconFocusNodeIsTraversedBeforeTheTextField(bool provided)
    {
        using var textFieldFocusNode = new FocusNode();
        using var trailingIconFocusNode = new FocusNode();
        using var buttonFocusNode = new FocusNode();
        Pump(new Column(children:
        [
            new DropdownMenu<string>(
                MenuChildren,
                focusNode: textFieldFocusNode,
                trailingIconFocusNode: provided ? trailingIconFocusNode : null),
            new ElevatedButton(focusNode: buttonFocusNode, onPressed: () => { }, child: new Text("Button")),
        ]));
        Next();
        if (provided)
        {
            Assert.True(trailingIconFocusNode.HasFocus);
        }

        Assert.True(Focus.Of(_tester.FirstElement(Find.ByIcon(Icons.ArrowDropDown))).HasFocus);
        Next();
        Assert.True(textFieldFocusNode.HasFocus);
        // The measured entries inside the field are never traversed.
        Next();
        Assert.True(buttonFocusNode.HasFocus);

        void Next()
        {
            FocusManager.Instance.PrimaryFocus!.NextFocus();
            _tester.Pump();
        }
    }

    [Fact]
    public void DecorationBuilderIsCalledWhenTheMenuOpensAndCloses()
    {
        Pump(new DropdownMenu<string>(
            MenuChildren,
            decorationBuilder: (_, controller) => new InputDecoration
            {
                SuffixIcon = new Icon(controller.IsOpen ? Icons.ArrowDropUp : Icons.ArrowDropDown),
            }));
        Finds.NWidgets(Find.ByIcon(Icons.ArrowDropDown), 2);
        Finds.Nothing(Find.ByType<IconButton>());
        _tester.Tap(Menu);
        _tester.Pump();
        Finds.Nothing(Find.ByIcon(Icons.ArrowDropDown));
        Finds.NWidgets(Find.ByIcon(Icons.ArrowDropUp), 2);
    }

    // ---- keyboard ----

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UpAndDownKeysHighlightTheMenuItems(bool expanded)
    {
        Pump(new DropdownMenu<string>(
            MenuChildren,
            expandedInsets: expanded ? EdgeInsets.Zero : null,
            requestFocusOnTap: true));
        _tester.Tap(Menu);
        _tester.Pump();
        Press(LogicalKeyboardKey.ArrowUp);
        Assert.True(IsHighlighted("Item 5"));
        Press(LogicalKeyboardKey.ArrowUp);
        Assert.True(IsHighlighted("Item 4"));
        Assert.False(IsHighlighted("Item 5"));
        Press(LogicalKeyboardKey.ArrowDown);
        Assert.True(IsHighlighted("Item 5"));
        Press(LogicalKeyboardKey.ArrowDown);
        Assert.True(IsHighlighted("Item 0"));
        Press(LogicalKeyboardKey.ArrowDown);
        Assert.True(IsHighlighted("Menu 1"));
        Assert.False(IsHighlighted("Item 0"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LeftAndRightKeysMoveTheTextFieldSelection(bool expanded)
    {
        using var controller = new TextEditingController();
        Pump(new DropdownMenu<string>(
            MenuChildren,
            expandedInsets: expanded ? EdgeInsets.Zero : null,
            requestFocusOnTap: true,
            enableFilter: true,
            filterCallback: (entries, filter) => entries.Where(entry => entry.Label.Contains(filter)).ToList(),
            controller: controller));
        _tester.Tap(Menu);
        _tester.Pump();
        Enter("example");
        Assert.Equal(TextSelection.Collapsed(7), controller.Selection);
        Press(LogicalKeyboardKey.ArrowLeft);
        Assert.Equal(TextSelection.Collapsed(6), controller.Selection);
        Press(LogicalKeyboardKey.ArrowRight);
        Assert.Equal(TextSelection.Collapsed(7), controller.Selection);
    }

    [Fact]
    public void KeyboardNavigationDoesNotThrowWhenNoEntriesMatchTheFilter()
    {
        Pump(new DropdownMenu<string>(MenuChildren, requestFocusOnTap: true, enableFilter: true));
        _tester.Tap(Menu);
        _tester.Pump();
        Enter("No match");
        Press(LogicalKeyboardKey.ArrowDown);
        Enter("No match 2");
        Assert.Null(_tester.TakeException());
    }

    [Fact]
    public void KeyboardNavigationOnlyTraversesFilteredEntries()
    {
        using var controller = new TextEditingController();
        Pump(new DropdownMenu<string>(
            Entries("Good Match 1", "Bad Match 1", "Good Match 2", "Bad Match 2", "Good Match 3", "Bad Match 3"),
            requestFocusOnTap: true,
            enableFilter: true,
            controller: controller));
        _tester.Tap(Menu);
        _tester.Pump();
        Enter("Good Match");
        foreach (string expected in new[] { "Good Match 2", "Good Match 3", "Good Match 1" })
        {
            Press(LogicalKeyboardKey.ArrowDown);
            Assert.Equal(expected, controller.Text);
        }
    }

    [Fact]
    public void DisabledEntriesAreSkipped()
    {
        Pump(new DropdownMenu<string>(
            Labels.Select((label, index) =>
                new DropdownMenuEntry<string>(label, label, enabled: index is 0 or 3 or 4)).ToArray(),
            requestFocusOnTap: true));
        TapAndSettle(Menu);
        Press(LogicalKeyboardKey.ArrowDown);
        Assert.True(IsHighlighted("Item 0"));
        Press(LogicalKeyboardKey.ArrowDown);
        Assert.True(IsHighlighted("Item 3"));
        Press(LogicalKeyboardKey.ArrowUp);
        Assert.True(IsHighlighted("Item 0"));
        Press(LogicalKeyboardKey.ArrowUp);
        Assert.True(IsHighlighted("Item 4"));
    }

    [Theory]
    [InlineData(TargetPlatform.Android)]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    [InlineData(TargetPlatform.Windows)]
    public void KeyboardNavigationSelectsFromTheTrailingIcon(TargetPlatform platform)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        string? selected = null;
        Pump(new Center(child: new DropdownMenu<string>(MenuChildren, onSelected: value => selected = value)));
        Press(LogicalKeyboardKey.Tab);
        Assert.True(Focus.Of(_tester.FirstElement(Find.ByIcon(Icons.ArrowDropDown))).HasPrimaryFocus);
        Press(LogicalKeyboardKey.Enter);
        Press(LogicalKeyboardKey.ArrowDown);
        Press(LogicalKeyboardKey.Enter);
        Assert.Equal("Item 0", selected);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void EscapeClosesTheMenu(bool requestFocusOnTap, bool changeSelectionFirst)
    {
        Pump(new Center(child: new DropdownMenu<string>(MenuChildren, requestFocusOnTap: requestFocusOnTap)));
        _tester.Tap(Field);
        _tester.Pump();
        if (changeSelectionFirst)
        {
            Press(LogicalKeyboardKey.ArrowDown);
        }

        Finds.OneWidget(Panel);
        Press(LogicalKeyboardKey.Escape);
        Finds.Nothing(Panel);
    }

    [Fact]
    public void SelectOnly_EnterOpensTheMenu()
    {
        var menuController = new MenuController();
        using var focusNode = new FocusNode();
        Pump(new DropdownMenu<string>(
            MenuChildren,
            menuController: menuController,
            focusNode: focusNode,
            selectOnly: true));
        focusNode.RequestFocus();
        _tester.Pump();
        Assert.True(_tester.Widget<EditableText>(Find.ByType<EditableText>()).FocusNode.HasFocus);
        Assert.False(menuController.IsOpen);
        Press(LogicalKeyboardKey.Enter);
        Assert.True(menuController.IsOpen);
    }

    // ---- search and filter ----

    [Fact]
    public void DefaultSearchPrioritisesTheCurrentHighlight()
    {
        Pump(new DropdownMenu<string>(MenuChildren, requestFocusOnTap: true));
        _tester.Tap(Menu);
        _tester.Pump();
        Enter("Item 2");
        Assert.True(IsHighlighted("Item 2"));
        Enter("Item");
        Assert.True(IsHighlighted("Item 2"));
        Press(LogicalKeyboardKey.ArrowDown);
        Assert.True(IsHighlighted("Item 3"));
    }

    [Fact]
    public void InitialSelectionIsHighlighted()
    {
        Pump(new DropdownMenu<string>(MenuChildren, requestFocusOnTap: true, initialSelection: "Menu 1"));
        _tester.Tap(Menu);
        _tester.Pump();
        Assert.True(IsHighlighted("Menu 1"));
    }

    [Fact]
    public void SearchAlgorithmCanBeCustomized()
    {
        PumpWith(null);
        _tester.Tap(Menu);
        _tester.Pump();
        Enter("read");
        // "Unread" contains "read".
        ExpectHighlight("Unread");

        PumpWith((_, _) => 0);
        Enter("read");
        ExpectHighlight("All");

        PumpWith((entries, query) =>
        {
            int index = entries.ToList().FindIndex(entry => entry.Label == query);
            return index != -1 ? index : null;
        });
        Enter("read");
        ExpectHighlight(null);
        Enter("Read");
        ExpectHighlight("Read");

        void PumpWith(DropdownMenuSearchCallback<string>? searchCallback) => Pump(new DropdownMenu<string>(
            Entries("All", "Unread", "Read"),
            requestFocusOnTap: true,
            searchCallback: searchCallback));

        void ExpectHighlight(string? label)
        {
            foreach (string entry in new[] { "All", "Unread", "Read" })
            {
                Assert.Equal(entry == label, IsHighlighted(entry));
            }
        }
    }

    [Fact]
    public void FilteringHidesTheOtherEntries()
    {
        Pump(new DropdownMenu<string>(MenuChildren, requestFocusOnTap: true, enableFilter: true));
        _tester.Tap(Menu);
        _tester.Pump();
        Enter("Menu 1");
        foreach (string label in Labels)
        {
            // One of the two is the measured entry inside the field.
            Finds.NWidgets(Find.WidgetWithText<MenuItemButton>(label), label == "Menu 1" ? 2 : 1);
        }
    }

    [Fact]
    public void ScrollsToTheHighlightedItem()
    {
        Pump(new DropdownMenu<string>(MenuChildren, requestFocusOnTap: true, menuHeight: 100.0));
        TapAndSettle(Menu);
        Rect panel = _tester.GetRect(PanelMaterial);
        Assert.True(_tester.GetRect(Item("Item 5")).Top >= panel.Bottom);
        Enter("5");
        _tester.PumpAndSettle();
        Rect item = _tester.GetRect(Item("Item 5"));
        Assert.True(item.Top >= panel.Top && item.Bottom <= panel.Bottom);
    }

    [Fact]
    public void ScrollToHighlightDoesNotScrollTheParent()
    {
        using var controller = new ScrollController();
        Pump(new ListView(
            controller: controller,
            children:
            [
                new ListView(
                    shrinkWrap: true,
                    children: [new DropdownMenu<string>(MenuChildren, initialSelection: "Item 5")]),
                new SizedBox(height: 1000.0),
            ]));
        TapAndSettle(Field.First);
        Assert.Equal(0.0, controller.Offset);
    }

    // ---- selection ----

    [Fact]
    public void SelectedItemIsKeptAfterTheEntriesListIsUpdated()
    {
        using var controller = new TextEditingController();
        Pump(new StatefulBuilder((_, setState) => new DropdownMenu<string>(
            MenuChildren.ToArray(),
            controller: controller,
            requestFocusOnTap: true,
            enableFilter: true,
            onSelected: _ => setState(() => { }))));
        _tester.Tap(Menu);
        _tester.Pump();
        Enter("Menu 1");
        TapAndSettle(Item("Menu 1"));
        Assert.Equal("Menu 1", controller.Text);
        _tester.EnterText(Field, "New Item");
        Assert.Equal("New Item", controller.Text);
    }

    [Fact]
    public void MenuClosesWhenTextEditingIsComplete()
    {
        Pump(new DropdownMenu<string>(MenuChildren, requestFocusOnTap: true, enableFilter: true));
        MenuController controller = _tester.Widget<MenuAnchor>(Find.ByType<MenuAnchor>()).Controller!;
        TapAndSettle(Menu);
        Assert.True(controller.IsOpen);
        _tester.TestTextInput.ReceiveAction(TextInputActionType.Done);
        _tester.PumpAndSettle();
        Assert.False(controller.IsOpen);
    }

    [Fact]
    public void OnSelectedIsCalledInANestedMenu()
    {
        int selections = 0;
        Pump(new StatefulBuilder((_, setState) => new MenuAnchor(
            menuChildren:
            [
                new DropdownMenu<string>(Entries("Item 0"), onSelected: _ => setState(() => selections++)),
            ],
            builder: (_, controller, _) => new IconButton(
                icon: new Icon(Icons.SmartphoneRounded),
                onPressed: () => controller.Open()))));
        _tester.Tap(Find.ByType<IconButton>());
        _tester.Pump();
        _tester.Tap(Menu);
        _tester.Pump();
        TapAndSettle(Item("Item 0"));
        Assert.Equal(1, selections);
        Assert.Null(_tester.TakeException());
    }

    [Theory]
    [InlineData(DropdownMenuCloseBehavior.All)]
    [InlineData(DropdownMenuCloseBehavior.Self)]
    [InlineData(DropdownMenuCloseBehavior.None)]
    public void CloseBehaviorInANestedMenu(DropdownMenuCloseBehavior closeBehavior)
    {
        Pump(new MenuAnchor(
            menuChildren: [new DropdownMenu<string>(MenuChildren, closeBehavior: closeBehavior)],
            child: new Text("Open Menu"),
            builder: (_, controller, child) => new ElevatedButton(onPressed: () => controller.Open(), child: child!)));
        TapAndSettle(Find.ByType<ElevatedButton>());
        TapAndSettle(Field);
        MenuController controller = _tester.Widget<MenuAnchor>(Find.ByType<MenuAnchor>().Last).Controller!;
        Assert.True(controller.IsOpen);
        TapAndSettle(Item("Item 0"));
        Finds.NWidgets(Menu, closeBehavior == DropdownMenuCloseBehavior.All ? 0 : 1);
        if (closeBehavior != DropdownMenuCloseBehavior.All)
        {
            Assert.Equal(closeBehavior == DropdownMenuCloseBehavior.None, controller.IsOpen);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TapSelectsWithAndWithoutFocusableField(bool requestFocusOnTap)
    {
        Pump(new Column(children: [new DropdownMenu<string>(MenuChildren, requestFocusOnTap: requestFocusOnTap)]));
        Assert.Equal(requestFocusOnTap, _tester.Widget<TextField>(Field).CanRequestFocus);
        _tester.Tap(Field);
        _tester.PumpAndSettle();
        Assert.Equal(requestFocusOnTap, _tester.Widget<EditableText>(Find.ByType<EditableText>()).FocusNode.HasFocus);
        _tester.Tap(Item("Item 0"));
        _tester.Pump();
        Finds.OneWidget(Find.WidgetWithText<TextField>("Item 0"));
    }

    [Fact]
    public void DisabledMenuDoesNotOpen()
    {
        Pump(new DropdownMenu<string>(MenuChildren, enabled: false));
        Assert.False(_tester.Widget<TextField>(Field).Enabled);
        Assert.Null(_tester.Widget<IconButton>(Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First).OnPressed);
        _tester.TapAt(_tester.GetCenter(Field));
        _tester.Pump();
        Finds.Nothing(Panel);
    }

    [Fact]
    public void FieldWithLargeHelperTextCanBeSelected()
    {
        Pump(new Center(child: new DropdownMenu<string>(
            Entries("MenuEntry 1"),
            hintText: "Hint text",
            helperText: "Menu Helper text",
            inputDecorationTheme: new InputDecorationThemeData(
                helperMaxLines: 2,
                helperStyle: new TextStyle(FontSize: 30.0)))));
        _tester.TapAt(_tester.GetCenter(Find.Text("Hint text")));
        _tester.PumpAndSettle();
        Finds.NWidgets(Find.WidgetWithText<MenuItemButton>("MenuEntry 1"), 2);
    }

    // ---- lifecycle ----

    [Fact]
    public void DoesNotCrashWhenTheWindowIsResizedWhileOpen()
    {
        Pump(new Builder(context => new DropdownMenu<string>(MenuChildren, width: MediaQuery.WidthOf(context))));
        _tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First);
        _tester.Pump();
        Finds.OneWidget(Item("Item 0"));
        _tester.View.PhysicalSize = new Size(700.0, 700.0);
        _tester.Pump();
        Assert.Null(_tester.TakeException());
    }

    [Fact]
    public void PostFrameCallbackDoesNotCallSetStateAfterUnmount()
    {
        Pump(ListView.Builder(
            itemCount: 500,
            itemBuilder: (_, index) => index == 250
                ? new DropdownMenu<string>(MenuChildren)
                : new Container(height: 50.0)));
        _tester.Fling(Find.ByType<ListView>(), new Offset(0.0, -20000.0), 200000.0);
        _tester.PumpAndSettle();
        Assert.Null(_tester.TakeException());
    }

    // ---- semantics ----

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FieldIsAButtonOnlyWhenItCannotRequestFocus(bool requestFocusOnTap)
    {
        Pump(new Center(child: new DropdownMenu<string>(
            MenuChildren,
            requestFocusOnTap: requestFocusOnTap,
            hintText: "Test")));
        SemanticsData data = _tester.GetSemantics(Field).GetSemanticsData();
        Assert.Equal("Test", data.Label);
        Assert.True(data.Flags.HasFlag(SemanticsFlags.IsTextField));
        Assert.True(data.Flags.HasFlag(SemanticsFlags.HasExpandedState));
        Assert.False(data.Flags.HasFlag(SemanticsFlags.IsExpanded));
        Assert.Equal(!requestFocusOnTap, data.Flags.HasFlag(SemanticsFlags.IsButton));
        Assert.Equal(!requestFocusOnTap, data.Flags.HasFlag(SemanticsFlags.IsReadOnly));
        Assert.True(data.Actions.HasFlag(SemanticsActions.Expand));
    }

    [Fact]
    public void MeasuredEntriesHaveNoSemantics()
    {
        Pump(new Center(child: new DropdownMenu<string>(MenuChildren, requestFocusOnTap: true)));
        foreach (string label in Labels)
        {
            Finds.Nothing(Find.BySemanticsLabel(label));
        }

        _tester.Tap(Find.WidgetWithIcon<IconButton>(Icons.ArrowDropDown).First);
        _tester.Pump();
        foreach (string label in Labels)
        {
            Finds.OneWidget(Find.BySemanticsLabel(label));
        }
    }
}
