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

// Dart parity source: material_ui/lib/src/chip.dart
// Mirrors material-ui-src/test/chip_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class ChipDartParityTests : IDisposable
{
    private readonly FrameworkDartTester _tester;

    public ChipDartParityTests()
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

    // flutter_test measures text with an Ahem-like font: every glyph is one em wide.
    private static ThemeData AhemTheme(
        bool useMaterial3 = true,
        MaterialTapTargetSize? materialTapTargetSize = null) =>
        new(fontFamily: TestFonts.Ahem, useMaterial3: useMaterial3, materialTapTargetSize: materialTapTargetSize);

    internal static Widget WrapForChip(
        Widget child,
        TextDirection textDirection = TextDirection.Ltr,
        TextScaler? textScaler = null,
        ThemeData? theme = null)
    {
        return new MaterialApp(
            theme: theme ?? AhemTheme(),
            home: new Directionality(
                textDirection: textDirection,
                child: new MediaQuery(
                    data: new MediaQueryData(TextScaler: textScaler ?? TextScaler.NoScaling),
                    child: new MaterialWidget(child: child))));
    }

    private void Pump(
        Widget child,
        TextDirection textDirection = TextDirection.Ltr,
        TextScaler? textScaler = null,
        ThemeData? theme = null) => _tester.PumpWidget(WrapForChip(child, textDirection, textScaler, theme));

    private void PumpMs(double milliseconds) => _tester.Pump(TimeSpan.FromMilliseconds(milliseconds));

    private RenderBox MaterialBox() => _tester.FirstRenderObject<RenderBox>(
        Find.Descendant(of: Find.ByType<RawChip>(), matching: Find.ByType<CustomPaint>()));

    private MaterialWidget ChipMaterial() => _tester.Widget<MaterialWidget>(
        Find.Descendant(of: Find.ByType<RawChip>(), matching: Find.ByType<MaterialWidget>()));

    private IconThemeData IconData() => _tester.FirstWidget<IconTheme>(
        Find.Descendant(of: Find.ByType<RawChip>(), matching: Find.ByType<IconTheme>())).Data;

    private TextStyle LabelStyle(string text) => _tester.Widget<DefaultTextStyle>(
        Find.Ancestor(of: Find.Text(text), matching: Find.ByType<DefaultTextStyle>()).First).Style;

    private Color? IconColor(IconData icon) => _tester.Widget<RichText>(
        Find.Descendant(of: Find.ByIcon(icon).First, matching: Find.ByType<RichText>())).Text.Style?.Color;

    private RenderChip Chip() => _tester.RenderObject<RenderChip>(Find.ByType<ChipRenderWidget>());

    private static void Close(double expected, double actual, double epsilon = 0.1) =>
        Assert.InRange(actual, expected - epsilon, expected + epsilon);

    private static void Close(Offset expected, Offset actual, double epsilon = 0.1)
    {
        Close(expected.Dx, actual.Dx, epsilon);
        Close(expected.Dy, actual.Dy, epsilon);
    }

    private static Finder TooltipContainer(string text) =>
        Find.Ancestor(of: Find.Text(text), matching: Find.ByType<Container>());

    private static Widget ChipWithOptionalDeleteButton(
        Key? deleteButtonKey = null,
        Key? labelKey = null,
        bool deletable = true,
        string? chipTooltip = null,
        string? deleteButtonTooltipMessage = null)
    {
        return new Wrap(children:
        [
            new RawChip(
                tooltip: chipTooltip,
                onPressed: () => { },
                onDeleted: deletable ? () => { } : null,
                deleteIcon: new Icon(Icons.Close, key: deleteButtonKey),
                deleteButtonTooltipMessage: deleteButtonTooltipMessage,
                label: new Text(
                    deletable ? "Chip with Delete Button" : "Chip without Delete Button",
                    key: labelKey)),
        ]);
    }

    private TestGesture HoverAt(Offset location)
    {
        TestGesture gesture = _tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(location);
        return gesture;
    }

    // Flutter: 'M3 Chip defaults'
    [Fact]
    public void M3ChipDefaults()
    {
        void Check(ThemeData theme)
        {
            _tester.PumpWidget(new MaterialApp(
                theme: theme,
                home: new Scaffold(body: new Center(child: new Chip(
                    avatar: new CircleAvatar(child: new Text("A")),
                    label: new Text("Chip A"),
                    onDeleted: () => { })))));
            _tester.PumpAndSettle();
            Assert.Null(ChipMaterial().Color);
            Assert.Equal(0, ChipMaterial().Elevation);
            Assert.Equal(
                new RoundedRectangleBorder(
                    side: new BorderSide(color: theme.ColorScheme.OutlineVariant),
                    borderRadius: BorderRadius.All(Radius.Circular(8.0))),
                ChipMaterial().Shape);
            ColorMatchers.AssertSameColorAs(theme.ColorScheme.Primary, IconData().Color);
            Assert.Null(IconData().Opacity);
            Assert.Equal(18, IconData().Size);
            TextStyle labelStyle = LabelStyle("Chip A");
            ColorMatchers.AssertSameColorAs(theme.ColorScheme.OnSurfaceVariant, labelStyle.Color);
            Assert.Equal(14, labelStyle.FontSize);
            Assert.Equal(FontWeight.W500, labelStyle.FontWeight);
            Assert.Equal(1.43, labelStyle.Height!.Value, 2);
            Assert.Equal(0.1, labelStyle.LetterSpacing);
        }

        Check(new ThemeData());
        Check(ThemeData.Dark);
    }

    // Flutter: 'Material 2' group, 'M2 Chip defaults'
    [Fact]
    public void M2ChipDefaults()
    {
        Pump(
            new Center(child: new Chip(
                avatar: new CircleAvatar(child: new Text("A")),
                label: new Text("Chip A"),
                onDeleted: () => { })),
            theme: AhemTheme(useMaterial3: false));
        Assert.Equal(new StadiumBorder(), ChipMaterial().Shape);
        Assert.Equal(0, ChipMaterial().Elevation);
        ColorMatchers.AssertSameColorAs(new Color(0xdd000000), IconData().Color);
        Assert.Equal(18, IconData().Size);
        ColorMatchers.AssertSameColorAs(MaterialColors.Black.WithAlpha(0xde), LabelStyle("Chip A").Color);
        PaintAssert.Paints(MaterialBox(), PaintPattern.Paints.RRect(color: new Color(0x1f000000)));
    }

    // Flutter: 'Chip control test'
    [Fact]
    public void ChipControlTest()
    {
        var deleted = new List<string>();
        Chip Build(string name) => new(
            avatar: new CircleAvatar(child: new Text(name)),
            label: new Text($"Chip {name}"),
            onDeleted: () => deleted.Add(name),
            deleteButtonTooltipMessage: $"Delete chip {name}");
        Pump(new Column(children: [Build("A"), Build("B")]));
        Finds.OneWidget(Find.ByTooltip("Delete chip A"));
        Finds.OneWidget(Find.ByTooltip("Delete chip B"));

        _tester.Tap(Find.ByTooltip("Delete chip A"));
        Assert.Equal(["A"], deleted);
        _tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        _tester.Tap(Find.ByTooltip("Delete chip B"));
        Assert.Equal(["A", "B"], deleted);
        _tester.PumpAndSettle(TimeSpan.FromSeconds(1));
    }

    // Flutter: 'Chip does not constrain size of label widget if it does not exceed the available space'
    [Fact]
    public void DoesNotConstrainALabelThatFits()
    {
        var labelKey = new UniqueKey();
        Pump(new Center(child: SizedBox.Square(500.0, child: new Column(children:
        [
            new Chip(label: new SizedBox(key: labelKey, width: 50.0, height: 30.0)),
        ]))));
        Assert.Equal(new Size(50.0, 30.0), _tester.GetSize(Find.ByKey(labelKey)));
    }

    // Flutter: 'Chip constrains the size of the label widget when it exceeds the available space ...'
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void ConstrainsAnOversizedLabel(bool avatar, bool deletable)
    {
        var labelKey = new UniqueKey();
        Pump(new Center(child: new SizedBox(
            width: 75.0,
            height: 25.0,
            child: new Chip(
                avatar: avatar ? new CircleAvatar(child: new Text("A")) : null,
                label: new SizedBox(key: labelKey, width: 100.0, height: 50.0),
                onDeleted: deletable ? () => { } : null))));
        Size labelSize = _tester.GetSize(Find.ByKey(labelKey));
        Assert.True(labelSize.Width < 75.0);
        Assert.True(labelSize.Height <= 25.0);
        Assert.Equal(new Size(75.0, 25.0), _tester.GetSize(Find.ByType<Chip>()));
    }

    // Flutter: 'Chip constrains the avatar, label, and delete icons to the bounds of the chip when it
    // exceeds the available space'
    [Fact]
    public void KeepsAvatarLabelAndDeleteIconInsideTheChip()
    {
        const string text = "Very long text that will be clipped";

        void Build(Widget? avatar = null, Action? onDeleted = null)
        {
            _tester.PumpWidget(new MaterialApp(
                theme: AhemTheme(),
                home: new Scaffold(body: new SizedBox(width: 150, child: new Column(children:
                [
                    new Chip(avatar: avatar, label: new Text(text), onDeleted: onDeleted),
                ])))));
            _tester.PumpAndSettle();
        }

        void Contains(Finder finder)
        {
            Rect chip = _tester.GetRect(Find.ByType<Chip>());
            Rect rect = _tester.GetRect(finder);
            Assert.True(chip.Contains(rect.TopLeft));
            Assert.True(chip.Contains(rect.TopRight));
            Assert.True(chip.Contains(rect.BottomLeft));
            Assert.True(chip.Contains(rect.BottomRight));
        }

        Build();
        Contains(Find.Text(text));
        Build(avatar: new CircleAvatar(child: new Text("A")));
        Contains(Find.ByType<CircleAvatar>());
        Contains(Find.Text(text));
        Build(avatar: new CircleAvatar(child: new Text("A")), onDeleted: () => { });
        Contains(Find.ByType<CircleAvatar>());
        Contains(Find.Text(text));
        Contains(Find.ByIcon(Icons.Cancel));
    }

    // Flutter: 'Material3 - Chip responds to materialTapTargetSize'
    [Fact]
    public void RespondsToMaterialTapTargetSize()
    {
        Pump(new Column(children:
        [
            new Chip(label: new Text("X"), materialTapTargetSize: MaterialTapTargetSize.Padded),
            new Chip(label: new Text("X"), materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap),
        ]));
        Size padded = _tester.GetSize(Find.ByType<Chip>().First);
        Size shrinkWrap = _tester.GetSize(Find.ByType<Chip>().Last);
        Close(48.1, padded.Width, 0.01);
        Assert.Equal(48.0, padded.Height);
        Close(48.1, shrinkWrap.Width, 0.01);
        Assert.Equal(38.0, shrinkWrap.Height);
    }

    // Flutter: 'Material3 - Chip size is configurable by ThemeData.materialTapTargetSize'
    [Theory]
    [InlineData(MaterialTapTargetSize.Padded, 48.0)]
    [InlineData(MaterialTapTargetSize.ShrinkWrap, 38.0)]
    public void SizeFollowsTheThemeTapTargetSize(MaterialTapTargetSize size, double height)
    {
        Pump(
            new Center(child: new RawChip(label: new Text("test"))),
            theme: AhemTheme(materialTapTargetSize: size));
        Close(90.4, _tester.GetSize(Find.ByType<RawChip>()).Width);
        Assert.Equal(height, _tester.GetSize(Find.ByType<RawChip>()).Height);
    }

    // Flutter: 'Delete button tap target is the right proportion of the chip'
    [Fact]
    public void DeleteButtonTapTargetIsTheRightProportionOfTheChip()
    {
        var deleteKey = new UniqueKey();
        bool deleted = false;

        void Build(Widget label, IconData icon)
        {
            Pump(new Column(children:
            [
                new Chip(label: label, deleteIcon: new Icon(icon, key: deleteKey), onDeleted: () => deleted = true),
            ]));
        }

        bool TapLeftOfIcon(double distance)
        {
            deleted = false;
            _tester.TapAt(_tester.GetCenter(Find.ByKey(deleteKey)) - new Offset(distance, 0.0));
            _tester.Pump();
            return deleted;
        }

        Build(new Text("Really Long Label"), Icons.Delete);
        // Half the width of the delete button + right label padding.
        // Dart taps at exactly 18.0; the edge itself depends on how the label's width rounds.
        Assert.True(TapLeftOfIcon(17.999));
        Assert.False(TapLeftOfIcon(18.001));

        Build(new SizedBox(), Icons.Cancel);
        Assert.True(TapLeftOfIcon(7.0));
        Assert.False(TapLeftOfIcon(8.0));
    }

    // Flutter: 'Delete button tap target area does not include label'
    [Fact]
    public void DeleteTapTargetDoesNotIncludeTheLabel()
    {
        bool deleted = false;
        Pump(new Column(children: [new Chip(label: new Text("Chip"), onDeleted: () => deleted = true)]));

        bool TapAt(Offset location)
        {
            deleted = false;
            _tester.TapAt(location);
            _tester.Pump();
            return deleted;
        }

        Assert.True(TapAt(_tester.GetCenter(Find.ByType<Icon>())));
        Offset labelCenter = _tester.GetCenter(Find.Text("Chip"));
        double halfWidth = _tester.GetSize(Find.Text("Chip")).Width / 2;
        Assert.False(TapAt(labelCenter));
        Assert.False(TapAt(new Offset(labelCenter.Dx + halfWidth - 1, labelCenter.Dy)));
        Assert.True(TapAt(new Offset(labelCenter.Dx + halfWidth + 0.01, labelCenter.Dy)));
    }

    // Flutter: 'Delete button takes up at most half of the chip'
    [Fact]
    public void DeleteButtonTakesUpAtMostHalfOfTheChip()
    {
        bool chipPressed = false;
        bool deletePressed = false;
        Pump(new Wrap(children:
        [
            new RawChip(
                onPressed: () => chipPressed = true,
                onDeleted: () => deletePressed = true,
                label: new Text(string.Empty)),
        ]));
        Offset center = _tester.GetCenter(Find.ByType<RawChip>());
        _tester.TapAt(center);
        _tester.Pump();
        Assert.True(chipPressed);
        Assert.False(deletePressed);
        chipPressed = false;
        _tester.TapAt(center + new Offset(1.0, 0.0));
        _tester.Pump();
        Assert.False(chipPressed);
        Assert.True(deletePressed);
    }

    // Flutter: 'Chip elements are ordered horizontally for locale'
    [Fact]
    public void ElementsAreOrderedForTheTextDirection()
    {
        Widget Build() => new Chip(deleteIcon: new Icon(Icons.Delete), onDeleted: () => { }, label: new Text("ABC"));
        Pump(Build(), textDirection: TextDirection.Rtl);
        _tester.PumpAndSettle();
        Assert.True(_tester.GetCenter(Find.Text("ABC")).Dx > _tester.GetCenter(Find.ByIcon(Icons.Delete)).Dx);
        Pump(Build());
        _tester.PumpAndSettle();
        Assert.True(_tester.GetCenter(Find.Text("ABC")).Dx < _tester.GetCenter(Find.ByIcon(Icons.Delete)).Dx);
    }

    // Flutter: 'Material2 - Chip responds to textScaleFactor' (its M3 steps)
    [Fact]
    public void RespondsToTextScaleFactor()
    {
        Chip Build() => new(avatar: new CircleAvatar(child: new Text("A")), label: new Text("Chip A"));
        Pump(new Column(children: [Build()]), theme: AhemTheme(useMaterial3: false));
        Assert.Equal(new Size(84.0, 14.0), _tester.GetSize(Find.Text("Chip A")));
        Assert.Equal(new Size(132.0, 48.0), _tester.GetSize(Find.ByType<Chip>()));

        Pump(new Column(children: [Build()]), textScaler: TextScaler.Linear(3.0), theme: AhemTheme(false));
        Assert.Equal(new Size(252.0, 42.0), _tester.GetSize(Find.Text("Chip A")));
        Assert.Equal(new Size(310.0, 50.0), _tester.GetSize(Find.ByType<Chip>()));
    }

    // Flutter: 'Avatars can be non-circle avatar widgets', 'Delete icons can be non-icon widgets'
    [Fact]
    public void AvatarAndDeleteIconCanBeAnyWidget()
    {
        var avatarKey = new UniqueKey();
        var deleteKey = new UniqueKey();
        Pump(new Column(children:
        [
            new Chip(
                avatar: new SizedBox(key: avatarKey, width: 20.0, height: 20.0),
                deleteIcon: new SizedBox(key: deleteKey, width: 20.0, height: 20.0),
                onDeleted: () => { },
                label: new Text("Chip A")),
        ]));
        Assert.Equal(new Size(20.0, 20.0), _tester.GetSize(Find.ByKey(avatarKey)));
        Assert.Equal(new Size(20.0, 20.0), _tester.GetSize(Find.ByKey(deleteKey)));
    }

    // Flutter: 'Chip padding - LTR', 'Chip padding - RTL'
    [Theory]
    [InlineData(TextDirection.Ltr, 332.0, 439.0)]
    [InlineData(TextDirection.Rtl, 428.0, 343.0)]
    public void ChipPadding(TextDirection textDirection, double avatarLeft, double iconLeft)
    {
        var avatarKey = new UniqueKey();
        var labelKey = new UniqueKey();
        Pump(
            new Center(child: new Chip(
                avatar: new Placeholder(key: avatarKey),
                label: new SizedBox(key: labelKey, width: 40.0, height: 40.0),
                onDeleted: () => { })),
            textDirection: textDirection);
        Assert.Equal(Rect.FromLTWH(avatarLeft, 280.0, 40.0, 40.0), _tester.GetRect(Find.ByKey(avatarKey)));
        Assert.Equal(Rect.FromLTWH(380.0, 280.0, 40.0, 40.0), _tester.GetRect(Find.ByKey(labelKey)));
        Assert.Equal(Rect.FromLTWH(iconLeft, 291.0, 18.0, 18.0), _tester.GetRect(Find.ByType<Icon>()));
    }

    // Flutter: 'Material3 - Avatar drawer works as expected on RawChip'
    [Fact]
    public void AvatarDrawerWorksAsExpected()
    {
        var labelKey = new UniqueKey();
        var avatarKey = new UniqueKey();

        void Push(bool avatar) => Pump(new Wrap(children:
        [
            new RawChip(
                avatar: avatar
                    ? new Container(key: avatarKey, color: new Color(0xff000000), width: 40.0, height: 40.0)
                    : null,
                label: new Text("Chip", key: labelKey),
                shape: new StadiumBorder()),
        ]));

        void Check(double width, double avatarLeft, double labelLeft)
        {
            Size size = _tester.GetSize(Find.ByType<RawChip>());
            Close(width, size.Width);
            Assert.Equal(48.0, size.Height);
            Assert.Equal(new Size(20.0, 20.0), _tester.GetSize(Find.ByKey(avatarKey)));
            Close(new Offset(avatarLeft, 14.0), _tester.GetTopLeft(Find.ByKey(avatarKey)));
            Close(new Offset(labelLeft, 14.0), _tester.GetTopLeft(Find.ByKey(labelKey)));
        }

        Push(avatar: false);
        Close(90.4, _tester.GetSize(Find.ByType<RawChip>()).Width);
        Push(avatar: true);
        Check(90.4, -11.0, 17.0);
        PumpMs(20);
        Check(91.3, -10.0, 17.9);
        PumpMs(20);
        Check(95.9, -5.4, 22.5);
        PumpMs(20);
        Check(102.6, 1.2, 29.2);
        PumpMs(20);
        Check(106.6, 5.2, 33.2);
        _tester.PumpAndSettle(TimeSpan.FromMilliseconds(200));
        Check(110.4, 9.0, 37.0);

        Push(avatar: false);
        Check(110.4, 9.0, 37.0);
        PumpMs(20);
        Check(109.5, 8.1, 36.1);
        PumpMs(20);
        Check(105.4, 4.0, 32.0);
        PumpMs(20);
        Check(93.7, -7.6, 20.3);
        PumpMs(20);
        Check(90.4, -11.0, 17.0);
        _tester.PumpAndSettle(TimeSpan.FromMilliseconds(200));
        Close(90.4, _tester.GetSize(Find.ByType<RawChip>()).Width);
        Assert.Equal(new Offset(17.0, 14.0), _tester.GetTopLeft(Find.ByKey(labelKey)));
        Finds.Nothing(Find.ByKey(avatarKey));
    }

    // Flutter: 'Material3 - Delete button drawer works as expected on RawChip'
    [Fact]
    public void DeleteButtonDrawerWorksAsExpected()
    {
        var labelKey = new ValueKey<string>("label");
        var deleteKey = new ValueKey<string>("delete");
        bool deleted = false;

        void Push(bool deletable) => Pump(new Wrap(children:
        [
            new RawChip(
                onDeleted: deletable ? () => deleted = true : null,
                deleteIcon: new Container(width: 40.0, height: 40.0, color: MaterialColors.Blue, key: deleteKey),
                label: new Text("Chip", key: labelKey),
                shape: new StadiumBorder()),
        ]));

        void Check(double width, double deleteLeft)
        {
            Close(width, _tester.GetSize(Find.ByType<RawChip>()).Width);
            Assert.Equal(48.0, _tester.GetSize(Find.ByType<RawChip>()).Height);
            Assert.Equal(new Size(20.0, 20.0), _tester.GetSize(Find.ByKey(deleteKey)));
            Close(new Offset(deleteLeft, 14.0), _tester.GetTopLeft(Find.ByKey(deleteKey)));
            Assert.Equal(new Offset(17.0, 14.0), _tester.GetTopLeft(Find.ByKey(labelKey)));
        }

        Push(deletable: false);
        Close(90.4, _tester.GetSize(Find.ByType<RawChip>()).Width);
        Push(deletable: true);
        Check(90.4, 61.4);
        PumpMs(20);
        Check(91.3, 62.3);
        PumpMs(20);
        Check(95.9, 66.9);
        PumpMs(20);
        Check(102.6, 73.6);
        PumpMs(20);
        Check(106.6, 77.6);
        _tester.PumpAndSettle(TimeSpan.FromMilliseconds(200));
        Check(110.4, 81.4);

        // Test the tap work for the delete button, but not the rest of the chip.
        _tester.Tap(Find.ByKey(labelKey));
        Assert.False(deleted);
        _tester.Tap(Find.ByKey(deleteKey));
        Assert.True(deleted);

        Push(deletable: false);
        Check(110.4, 81.4);
        PumpMs(20);
        Check(110.1, 81.1);
        PumpMs(20);
        Check(109.4, 80.4);
        PumpMs(20);
        Check(107.9, 78.9);
        PumpMs(20);
        Check(104.9, 75.9);
        _tester.PumpAndSettle(TimeSpan.FromMilliseconds(200));
        Close(90.4, _tester.GetSize(Find.ByType<RawChip>()).Width);
        Finds.Nothing(Find.ByKey(deleteKey));
    }

    // Flutter: 'Delete button is focusable'
    [Fact]
    public void DeleteButtonIsFocusable()
    {
        var labelKey = new LabeledGlobalKey<State>(null);
        var deleteKey = new LabeledGlobalKey<State>(null);
        Pump(ChipWithOptionalDeleteButton(labelKey: labelKey, deleteButtonKey: deleteKey));
        FocusNode DeleteNode() => Focus.Of(deleteKey.CurrentContext!);
        FocusNode LabelNode() => Focus.Of(labelKey.CurrentContext!);

        DeleteNode().RequestFocus();
        _tester.Pump();
        Assert.NotSame(LabelNode(), DeleteNode());
        Assert.True(DeleteNode().HasPrimaryFocus);
        // Delete button is a child widget of the Chip, so the Chip should have focus if
        // the delete button does.
        Assert.True(LabelNode().HasFocus);
        Assert.False(LabelNode().HasPrimaryFocus);

        LabelNode().RequestFocus();
        _tester.Pump();
        Assert.False(DeleteNode().HasFocus);
        Assert.True(LabelNode().HasPrimaryFocus);
    }

    // Flutter: 'Material3 - Selection with avatar works as expected on RawChip',
    // 'Material3 - Selection without avatar works as expected on RawChip',
    // 'Material3 - Activation works as expected on RawChip'
    [Theory]
    [InlineData(true, null)]
    [InlineData(false, null)]
    [InlineData(true, false)]
    public void SelectionWorksAsExpected(bool avatar, bool? showCheckmark)
    {
        bool selected = false;
        var labelKey = new UniqueKey();
        Pump(new Wrap(children:
        [
            new StatefulBuilder((_, setState) => new RawChip(
                avatar: avatar ? new SizedBox(width: 40.0, height: 40.0) : null,
                onSelected: value => setState(() => selected = value),
                selected: selected,
                label: new Text("Long Chip Label", key: labelKey),
                shape: new StadiumBorder(),
                showCheckmark: showCheckmark)),
        ]));
        Assert.Equal(new Size(avatar ? 265.5 : 245.5, 48.0), RoundedSize(Find.ByType<RawChip>()));
        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        void Check(double select, double avatarDrawer)
        {
            Close(select, Chip().CheckmarkAnimation.Value, 0.01);
            Close(avatar ? 1.0 : avatarDrawer, Chip().AvatarDrawerAnimation.Value, 0.01);
            Assert.Equal(0.0, Chip().DeleteDrawerAnimation.Value);
        }

        _tester.Tap(Find.ByKey(labelKey));
        Assert.True(selected);
        _tester.Pump();
        PumpMs(50);
        Check(0.002, 0.459);
        PumpMs(50);
        Check(0.54, 0.92);
        PumpMs(100);
        Check(1.0, 1.0);
        _tester.PumpAndSettle();

        _tester.Tap(Find.ByKey(labelKey));
        Assert.False(selected);
        _tester.Pump();
        PumpMs(20);
        Check(0.875, 0.96);
        PumpMs(20);
        Check(0.13, 0.75);
        PumpMs(100);
        Check(0.0, 0.0);
    }

    private Size RoundedSize(Finder finder)
    {
        Size size = _tester.GetSize(finder);
        return new Size(Math.Round(size.Width, 3), Math.Round(size.Height, 3));
    }

    // Flutter: 'Chip uses ThemeData chip theme if present'
    [Fact]
    public void UsesTheThemeDataChipTheme()
    {
        var color = new Color(0xffff0000);
        Pump(new Theme(
            data: new ThemeData(chipTheme: new ChipThemeData(BackgroundColor: color)),
            child: new InputChip(label: new Text("Label"), onPressed: () => { })));
        PaintAssert.Paints(MaterialBox(), PaintPattern.Paints.RRect(color: color));
    }

    // Flutter: 'Chip merges ChipThemeData label style with the provided label style',
    // 'ChipTheme labelStyle with inherit:true',
    // 'Chip does not merge inherit:false label style with the theme label style'
    [Fact]
    public void MergesLabelStyles()
    {
        Pump(new Theme(
            data: new ThemeData(fontFamily: "MyFont"),
            child: new Chip(label: new Text("Label"), labelStyle: new TextStyle(FontWeight: FontWeight.W200))));
        TextStyle style = LabelStyle("Label");
        Assert.False(style.Inherit);
        Assert.Equal("MyFont", style.FontFamily);
        Assert.Equal(FontWeight.W200, style.FontWeight);

        Pump(new Theme(
            data: new ThemeData(chipTheme: new ChipThemeData(LabelStyle: new TextStyle(Height: 4))),
            child: new Chip(label: new Text("Label"))));
        style = LabelStyle("Label");
        Assert.True(style.Inherit);
        Assert.Equal(4, style.Height);

        Pump(new Theme(
            data: new ThemeData(fontFamily: "MyFont"),
            child: new DefaultTextStyle(
                style: new TextStyle(Height: 8),
                child: new Chip(
                    label: new Text("Label"),
                    labelStyle: new TextStyle(FontWeight: FontWeight.W200, Inherit: false)))));
        style = LabelStyle("Label");
        Assert.False(style.Inherit);
        Assert.Null(style.FontFamily);
        Assert.Null(style.Height);
        Assert.Equal(FontWeight.W200, style.FontWeight);
    }

    // Flutter: 'Chip uses the right theme colors for the right components'
    [Fact]
    public void UsesTheRightThemeColors()
    {
        ChipThemeData defaultTheme = ChipThemeData.FromDefaults(
            brightness: Brightness.Light,
            secondaryColor: MaterialColors.Blue,
            labelStyle: new ThemeData().TextTheme.BodyLarge!);
        bool value = false;

        void Build(ChipThemeData chipTheme, bool isSelectable = true)
        {
            Pump(new ChipTheme(
                data: chipTheme,
                child: new StatefulBuilder((_, setState) => new RawChip(
                    showCheckmark: true,
                    onDeleted: () => { },
                    isEnabled: isSelectable,
                    shape: chipTheme.Shape,
                    selected: isSelectable && value,
                    label: new Text($"{value}"),
                    onSelected: isSelectable ? next => setState(() => value = next) : null))));
            _tester.PumpAndSettle();
        }

        void Paints(Color? color) =>
            PaintAssert.Paints(MaterialBox(), PaintPattern.Paints.RRect(color: color));

        void TapChip()
        {
            _tester.Tap(Find.ByType<RawChip>());
            _tester.PumpAndSettle();
        }

        Build(defaultTheme);
        Paints(defaultTheme.BackgroundColor);
        ColorMatchers.AssertSameColorAs(new Color(0xde000000), IconData().Color);
        ColorMatchers.AssertSameColorAs(new Color(0xde000000), LabelStyle("False").Color);
        TapChip();
        Paints(defaultTheme.SelectedColor);
        TapChip();
        Build(defaultTheme, isSelectable: false);
        Paints(defaultTheme.DisabledColor);
        ColorMatchers.AssertSameColorAs(new Color(0xde000000), LabelStyle("False").Color);

        ChipThemeData customTheme = defaultTheme.CopyWith(
            brightness: Brightness.Dark,
            backgroundColor: new Color(0xcafefeed),
            disabledColor: new Color(0xdeadbeef),
            selectedColor: new Color(0xbeefcafe),
            deleteIconColor: new Color(0xaddedabe));
        Build(customTheme);
        Paints(customTheme.BackgroundColor);
        ColorMatchers.AssertSameColorAs(customTheme.DeleteIconColor!, IconData().Color);
        TapChip();
        Paints(customTheme.SelectedColor);
        TapChip();
        Build(customTheme, isSelectable: false);
        Paints(customTheme.DisabledColor);
    }

    // Flutter: 'Chip uses the resolved color based on its state for the delete icon color'
    [Fact]
    public void DeleteIconColorResolvesStates()
    {
        var chipTheme = new ChipThemeData(DeleteIconColor: WidgetStateColor.ResolveWith(states =>
            states.Contains(WidgetState.Selected) ? MaterialColors.Green : MaterialColors.Blue));

        void Build(bool selected) => Pump(new ChipTheme(
            data: chipTheme,
            child: new InputChip(
                label: new Text("Label"),
                selected: selected,
                onSelected: _ => { },
                onDeleted: () => { })));

        Build(selected: false);
        ColorMatchers.AssertSameColorAs(MaterialColors.Blue, IconData().Color);
        Build(selected: true);
        ColorMatchers.AssertSameColorAs(MaterialColors.Green, IconData().Color);
    }

    public enum SemanticsCase
    {
        LabelOnly,
        OnPressed,
        OnSelected,
        Disabled,
        TapEnabledFalse,
    }

    // Flutter: group 'Chip semantics'
    [Theory]
    [InlineData(SemanticsCase.LabelOnly)]
    [InlineData(SemanticsCase.OnPressed)]
    [InlineData(SemanticsCase.OnSelected)]
    [InlineData(SemanticsCase.Disabled)]
    [InlineData(SemanticsCase.TapEnabledFalse)]
    public void ChipSemantics(SemanticsCase scenario)
    {
        bool selected = scenario == SemanticsCase.OnSelected;
        Pump(new RawChip(
            label: new Text("test"),
            onPressed: scenario is SemanticsCase.OnPressed or SemanticsCase.Disabled ? () => { } : null,
            onSelected: selected ? _ => { } : null,
            selected: selected,
            isEnabled: scenario != SemanticsCase.Disabled,
            tapEnabled: scenario != SemanticsCase.TapEnabledFalse));
        SemanticsNode node = _tester.GetSemantics(Find.ByType<RawChip>());
        bool canTap = scenario is SemanticsCase.OnPressed or SemanticsCase.OnSelected;
        Assert.Equal("test", node.Label);
        Assert.True(node.Flags.HasFlag(SemanticsFlags.HasSelectedState));
        Assert.Equal(selected, node.Flags.HasFlag(SemanticsFlags.IsSelected));
        Assert.False(node.Flags.HasFlag(SemanticsFlags.HasCheckedState));
        Assert.Equal(
            scenario != SemanticsCase.TapEnabledFalse,
            node.Flags.HasFlag(SemanticsFlags.HasEnabledState));
        Assert.Equal(canTap, node.Flags.HasFlag(SemanticsFlags.IsEnabled));
        Assert.Equal(scenario != SemanticsCase.TapEnabledFalse, node.Flags.HasFlag(SemanticsFlags.IsButton));
        Assert.Equal(canTap, node.Actions.HasFlag(SemanticsActions.Tap));
    }

    // Flutter: group 'Chip semantics', 'delete'
    [Fact]
    public void DeleteButtonSemantics()
    {
        Pump(new RawChip(label: new Text("test"), onDeleted: () => { }));
        SemanticsNode node = _tester.GetSemantics(Find.ByType<Icon>());
        Assert.Equal("Delete", node.Tooltip);
        Assert.True(node.Flags.HasFlag(SemanticsFlags.IsButton));
        Assert.True(node.Flags.HasFlag(SemanticsFlags.IsFocusable));
        Assert.True(node.Actions.HasFlag(SemanticsActions.Tap));
        Assert.True(node.Actions.HasFlag(SemanticsActions.Focus));
    }

    // Flutter: 'can be tapped outside of chip delete icon', 'can be tapped outside of chip body'
    [Fact]
    public void CanBeTappedOutsideOfTheChip()
    {
        bool deleted = false;
        Pump(new Row(children:
        [
            new Chip(
                materialTapTargetSize: MaterialTapTargetSize.Padded,
                shape: new RoundedRectangleBorder(),
                avatar: new CircleAvatar(child: new Text("A")),
                label: new Text("Chip A"),
                onDeleted: () => deleted = true,
                deleteIcon: new Icon(Icons.Delete)),
        ]));
        _tester.TapAt(_tester.GetTopRight(Find.ByType<Chip>()) - new Offset(2.0, -2.0));
        _tester.PumpAndSettle();
        Assert.True(deleted);

        bool pressed = false;
        Pump(new Row(children:
        [
            new InputChip(
                materialTapTargetSize: MaterialTapTargetSize.Padded,
                shape: new RoundedRectangleBorder(),
                avatar: new CircleAvatar(child: new Text("A")),
                label: new Text("Chip A"),
                onPressed: () => pressed = true),
        ]));
        _tester.TapAt(_tester.GetRect(Find.ByType<InputChip>()).TopCenter);
        _tester.PumpAndSettle();
        Assert.True(pressed);
    }

    // Flutter: 'Material3 - Chip elevation and shadow color work correctly'
    [Fact]
    public void ElevationAndShadowColor()
    {
        void Build(InputChip chip)
        {
            Pump(chip);
            _tester.PumpAndSettle();
        }

        Build(new InputChip(label: new Text("Label")));
        Assert.Equal(0.0, ChipMaterial().Elevation);
        ColorMatchers.AssertSameColorAs(MaterialColors.Transparent, ChipMaterial().ShadowColor);
        Build(new InputChip(
            label: new Text("Label"),
            elevation: 4.0,
            shadowColor: MaterialColors.Green,
            selectedShadowColor: MaterialColors.Blue));
        Assert.Equal(4.0, ChipMaterial().Elevation);
        ColorMatchers.AssertSameColorAs(MaterialColors.Green, ChipMaterial().ShadowColor);
        Build(new InputChip(
            label: new Text("Label"),
            selected: true,
            shadowColor: MaterialColors.Green,
            selectedShadowColor: MaterialColors.Blue));
        ColorMatchers.AssertSameColorAs(MaterialColors.Blue, ChipMaterial().ShadowColor);
    }

    // Flutter: 'Chip clipBehavior properly passes through to the Material'
    [Fact]
    public void ClipBehaviorPassesToTheMaterial()
    {
        Pump(new Chip(label: new Text("label")));
        Assert.Equal(Clip.None, ChipMaterial().ClipBehavior);
        Pump(new Chip(label: new Text("label"), clipBehavior: Clip.AntiAlias));
        Assert.Equal(Clip.AntiAlias, ChipMaterial().ClipBehavior);
    }

    // Flutter: 'Material2/3 - selected chip and avatar draw darkened layer within avatar circle'
    [Theory]
    [InlineData(false, 16.0, 12.0)]
    [InlineData(true, 18.0, 10.0)]
    public void SelectedChipDrawsADarkenedLayerWithinTheAvatar(bool useMaterial3, double center, double radius)
    {
        Pump(
            new FilterChip(
                avatar: new CircleAvatar(child: new Text("t")),
                label: new Text("test"),
                selected: true,
                onSelected: null),
            theme: AhemTheme(useMaterial3));
        PaintAssert.Paints(
            Chip(),
            PaintPattern.Paints
                .Circle(x: center, y: center, radius: radius)
                .Circle(color: new Color(0x60191919), x: center, y: center, radius: radius));
    }

    // Flutter: 'Chips should use InkWell instead of InkResponse.'
    [Fact]
    public void ActionChipUsesOneInkWell()
    {
        Pump(new ActionChip(onPressed: () => { }, label: new Text("action chip")));
        Finds.OneWidget(Find.ByType<InkWell>());
    }

    // Flutter: 'Chip uses stateful color for text color in different states',
    // 'Material3 - Chip uses stateful border side color from resolveWith',
    // 'Material3 - Chip uses stateful shape in different states'
    [Fact]
    public void LabelColorSideAndShapeResolveStates()
    {
        var focusNode = new FocusNode();
        var pressed = new Color(0x00000001);
        var hovered = new Color(0x00000002);
        var focused = new Color(0x00000003);
        var defaultColor = new Color(0x00000004);
        var selectedColor = new Color(0x00000005);
        var disabled = new Color(0x00000006);
        var stadium = new StadiumBorder();
        var rectangle = new RoundedRectangleBorder();

        Color Resolve(IReadOnlySet<WidgetState> states) =>
            states.Contains(WidgetState.Disabled) ? disabled
            : states.Contains(WidgetState.Pressed) ? pressed
            : states.Contains(WidgetState.Hovered) ? hovered
            : states.Contains(WidgetState.Focused) ? focused
            : states.Contains(WidgetState.Selected) ? selectedColor
            : defaultColor;

        void Build(bool enabled = true, bool selected = false) => Pump(new Focus(
            focusNode: focusNode,
            child: new ChoiceChip(
                label: new Text("Chip"),
                selected: selected,
                onSelected: enabled ? _ => { } : null,
                labelStyle: new TextStyle(Color: WidgetStateColor.ResolveWith(Resolve)),
                side: WidgetStateBorderSide.ResolveWith(states => new BorderSide(color: Resolve(states))),
                shape: WidgetStateOutlinedBorder.ResolveWith(states =>
                    states.Contains(WidgetState.Selected) ? stadium : rectangle))));

        void Check(Color expected, OutlinedBorder shape)
        {
            ColorMatchers.AssertSameColorAs(expected, LabelStyle("Chip").Color);
            Assert.Equal(shape.CopyWith(side: new BorderSide(color: expected)), ChipMaterial().Shape);
        }

        Build();
        Check(defaultColor, rectangle);
        Build(selected: true);
        Check(selectedColor, stadium);

        Build();
        Focus.Of(Find.Text("Chip").Evaluate(_tester)[0]).RequestFocus();
        _tester.PumpAndSettle();
        Check(focused, rectangle);

        TestGesture gesture = HoverAt(_tester.GetCenter(Find.ByType<ChoiceChip>()));
        _tester.PumpAndSettle();
        Check(hovered, rectangle);

        gesture.Down(_tester.GetCenter(Find.ByType<ChoiceChip>()));
        _tester.PumpAndSettle();
        Check(pressed, rectangle);
        gesture.Up();
        gesture.RemovePointer();

        Build(enabled: false);
        _tester.PumpAndSettle();
        Check(disabled, rectangle);
    }

    // Flutter: 'Chip defers to theme, if shape and side resolves to null'
    [Fact]
    public void DefersToTheThemeIfShapeAndSideResolveToNull()
    {
        var themeSide = new BorderSide(color: new Color(0x00000001));
        var selectedSide = new BorderSide(color: new Color(0x00000002));

        void Build(bool selected) => Pump(
            new ChoiceChip(
                selected: selected,
                label: new Text("Chip"),
                shape: WidgetStateOutlinedBorder.ResolveWith(states =>
                    states.Contains(WidgetState.Selected) ? new RoundedRectangleBorder() : null),
                side: WidgetStateBorderSide.ResolveWith(states =>
                    states.Contains(WidgetState.Selected) ? selectedSide : null),
                onSelected: _ => { }),
            theme: new ThemeData(chipTheme: new ChipThemeData(Shape: new StadiumBorder(), Side: themeSide)));

        Build(selected: false);
        Assert.Equal(new StadiumBorder(themeSide), ChipMaterial().Shape);
        Build(selected: true);
        Assert.Equal(new RoundedRectangleBorder(selectedSide), ChipMaterial().Shape);
    }

    // A plain side applies in every state, unlike Checkbox's backwards-compatible rule.
    [Fact]
    public void PlainSideAppliesToASelectedChip()
    {
        var side = new BorderSide(color: new Color(0xff00ff00));
        Pump(new RawChip(label: new Text("Chip"), selected: true, side: side));
        Assert.Equal(side, ((OutlinedBorder)ChipMaterial().Shape!).Side);
    }

    // Flutter: 'Material3 - Custom shape without provided side uses default side'
    [Fact]
    public void CustomShapeWithoutSideUsesTheDefaultSide()
    {
        ThemeData theme = new();
        var defaultSide = new BorderSide(color: theme.ColorScheme.OutlineVariant);
        Pump(new RawChip(shape: new StadiumBorder(), label: new Text("RawChip")), theme: theme);
        Assert.Equal(new StadiumBorder(defaultSide), ChipMaterial().Shape);

        // A shape that carries its own side keeps it.
        var shapeSide = new BorderSide(color: new Color(0xff0000ff), width: 2.0);
        Pump(new RawChip(shape: new StadiumBorder(shapeSide), label: new Text("RawChip")), theme: theme);
        Assert.Equal(new StadiumBorder(shapeSide), ChipMaterial().Shape);
    }

    // Flutter: 'Material3 - Chip responds to density changes'
    [Theory]
    [InlineData(0.0, 0.0, 48.0, 14.0)]
    [InlineData(3.0, 3.0, 60.0, 20.0)]
    [InlineData(-3.0, -3.0, 36.0, 8.0)]
    [InlineData(3.0, -3.0, 36.0, 8.0)]
    [InlineData(-1.0, -1.0, 44.0, 12.0)]
    [InlineData(-2.0, -2.0, 40.0, 10.0)]
    public void RespondsToDensityChanges(double horizontal, double vertical, double height, double textTop)
    {
        Pump(new Center(child: new Column(children:
        [
            new InputChip(
                visualDensity: new VisualDensity(horizontal, vertical),
                onPressed: () => { },
                onDeleted: () => { },
                label: new Text("Test"),
                deleteIcon: new Icon(Icons.Delete),
                avatar: new Icon(Icons.PlayArrow)),
        ])));
        Rect box = _tester.GetRect(Find.ByType<InputChip>());
        Rect text = _tester.GetRect(Find.Text("Test"));
        Close(130.4, box.Width);
        Assert.Equal(height, box.Height);
        Close(56.4, text.Width);
        Assert.Equal(20.0, text.Height);
        Assert.Equal(new Size(18, 18), _tester.GetSize(Find.ByIcon(Icons.Delete)));
        Assert.Equal(new Size(18, 18), _tester.GetSize(Find.ByIcon(Icons.PlayArrow)));
        Assert.Equal(textTop, text.Top);
        Assert.Equal(textTop, box.Bottom - text.Bottom);
        Close(371.79, text.Left);
        Close(37, box.Right - text.Right, 0.001);
    }

    // Flutter: 'Chip delete button tooltip is disabled if deleteButtonTooltipMessage is empty',
    // 'Disabling delete button tooltip does not disable chip tooltip',
    // 'Triggering delete button tooltip does not trigger Chip tooltip'
    [Theory]
    [InlineData("", null)]
    [InlineData("", "Chip Tooltip")]
    [InlineData(null, "Chip Tooltip")]
    public void DeleteButtonAndChipTooltips(string? deleteMessage, string? chipTooltip)
    {
        var deleteKey = new UniqueKey();
        Pump(ChipWithOptionalDeleteButton(
            deleteButtonKey: deleteKey,
            chipTooltip: chipTooltip,
            deleteButtonTooltipMessage: deleteMessage));
        TestGesture gesture = HoverAt(_tester.GetCenter(Find.ByKey(deleteKey)));
        _tester.Pump();
        _tester.PumpAndSettle();
        Finds.Nothing(TooltipContainer(string.Empty));
        if (deleteMessage is null)
        {
            Finds.Nothing(TooltipContainer("Chip Tooltip"));
            Finds.OneWidget(TooltipContainer("Delete"));
        }
        else if (chipTooltip is not null)
        {
            Finds.OneWidget(TooltipContainer("Chip Tooltip"));
        }

        gesture.RemovePointer();
    }

    // Flutter: 'Delete button tooltip is not shown on disabled RawChip'
    [Fact]
    public void DeleteTooltipIsNotShownOnADisabledChip()
    {
        void Build(bool enabled) =>
            Pump(new RawChip(isEnabled: enabled, label: new Text("Label"), onDeleted: () => { }));

        Build(enabled: true);
        TestGesture gesture = HoverAt(_tester.GetCenter(Find.ByType<Icon>()));
        _tester.Pump();
        Finds.OneWidget(TooltipContainer("Delete"));
        Build(enabled: false);
        _tester.Pump();
        Finds.Nothing(TooltipContainer("Delete"));
        gesture.RemovePointer();
    }

    // Flutter: 'Material3 - Chip background color and shape are drawn on Ink'
    [Fact]
    public void BackgroundColorAndShapeAreDrawnOnInk()
    {
        ThemeData theme = new();
        var backgroundColor = new Color(0xff00ff00);
        Pump(
            new RawChip(
                label: new Text("text"),
                backgroundColor: backgroundColor,
                shape: new ContinuousRectangleBorder()),
            theme: theme);
        Ink ink = _tester.Widget<Ink>(Find.Descendant(of: Find.ByType<RawChip>(), matching: Find.ByType<Ink>()));
        ShapeDecoration decoration = Assert.IsType<ShapeDecoration>(ink.Decoration);
        ColorMatchers.AssertSameColorAs(backgroundColor, decoration.Color);
        Assert.Equal(
            new ContinuousRectangleBorder().CopyWith(new BorderSide(color: theme.ColorScheme.OutlineVariant)),
            decoration.Shape);
    }

    // Flutter: 'Chip highlight color is drawn on top of the backgroundColor'
    [Fact]
    public void HighlightIsDrawnOnTopOfTheBackground()
    {
        var focusNode = new FocusNode(debugLabel: "RawChip");
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var backgroundColor = new Color(0xff00ff00);
        Pump(new RawChip(
            label: new Text("text"),
            backgroundColor: backgroundColor,
            autofocus: true,
            focusNode: focusNode,
            onPressed: () => { }));
        _tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            Find.ByType<MaterialWidget>().Last,
            PaintPattern.Paints.RRect(color: backgroundColor).Rect(color: new Color(0x1f000000)));
    }

    // Flutter: 'RawChip.color resolves material states', 'RawChip uses provided state color properties'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StateColors(bool useColor)
    {
        var disabledSelected = new Color(0xffffff00);
        var disabled = new Color(0xff00ff00);
        var background = new Color(0xff0000ff);
        var selectedColor = new Color(0xffff0000);

        void Check(bool enabled, bool selected, Color expected)
        {
            Pump(new RawChip(
                isEnabled: enabled,
                selected: selected,
                color: useColor
                    ? WidgetStateProperty<Color?>.ResolveWith(states =>
                        states.Contains(WidgetState.Disabled)
                            ? states.Contains(WidgetState.Selected) ? disabledSelected : disabled
                            : states.Contains(WidgetState.Selected) ? selectedColor : background)
                    : null,
                disabledColor: useColor ? null : disabled,
                backgroundColor: useColor ? null : background,
                selectedColor: useColor ? null : selectedColor,
                label: new Text("RawChip")));
            _tester.PumpAndSettle();
            PaintAssert.Paints(MaterialBox(), PaintPattern.Paints.RRect(color: expected));
        }

        Check(enabled: true, selected: false, background);
        Check(enabled: false, selected: false, disabled);
        Check(enabled: true, selected: true, selectedColor);
        Check(enabled: false, selected: true, useColor ? disabledSelected : selectedColor);
    }

    // Flutter: 'Material3 - Chip.iconTheme respects default iconTheme.size',
    // 'ChipThemeData.iconTheme updates avatar and delete icons',
    // 'RawChip.deleteIconColor overrides iconTheme color'
    [Fact]
    public void IconThemeUpdatesAvatarAndDeleteIcons()
    {
        var iconColor = new Color(0xffff00ff);

        void Build(IconThemeData iconTheme, Color? deleteIconColor = null) => Pump(new Center(child: new RawChip(
            iconTheme: iconTheme,
            deleteIconColor: deleteIconColor,
            avatar: new Icon(Icons.Favorite),
            deleteIcon: new Icon(Icons.Delete),
            onDeleted: () => { },
            label: new SizedBox(height: 100))));

        Build(new IconThemeData(Color: iconColor, Size: 28.0));
        Assert.Equal(28.0, _tester.GetSize(Find.ByIcon(Icons.Favorite)).Width);
        Assert.Equal(28.0, _tester.GetSize(Find.ByIcon(Icons.Delete)).Width);
        ColorMatchers.AssertSameColorAs(iconColor, IconColor(Icons.Favorite));
        ColorMatchers.AssertSameColorAs(iconColor, IconColor(Icons.Delete));

        Build(new IconThemeData(Color: iconColor));
        Assert.Equal(18.0, _tester.GetSize(Find.ByIcon(Icons.Favorite)).Width);
        Assert.Equal(18.0, _tester.GetSize(Find.ByIcon(Icons.Delete)).Width);

        var deleteIconColor = new Color(0xff00ff00);
        Build(new IconThemeData(Color: iconColor), deleteIconColor);
        ColorMatchers.AssertSameColorAs(iconColor, IconColor(Icons.Favorite));
        ColorMatchers.AssertSameColorAs(deleteIconColor, IconColor(Icons.Delete));
    }

    // Flutter: 'Chip avatar layout constraints can be customized',
    // 'Chip delete icon layout constraints can be customized'
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IconLayoutConstraintsCanBeCustomized(bool avatar)
    {
        void Build(BoxConstraints? constraints)
        {
            Pump(new Center(child: new Chip(
                avatarBoxConstraints: avatar ? constraints : null,
                deleteIconBoxConstraints: avatar ? null : constraints,
                avatar: avatar ? new Icon(Icons.Favorite) : null,
                onDeleted: avatar ? null : () => { },
                label: new Container(width: 100, height: 100, color: new Color(0xFFFF0000)))));
            _tester.Pump();
        }

        Build(null);
        Assert.Equal(new Size(234.0, 118.0), _tester.GetSize(Find.ByType<Chip>()));
        Build(BoxConstraints.TightForFinite());
        Assert.Equal(new Size(152.0, 118.0), _tester.GetSize(Find.ByType<Chip>()));
    }

    // Flutter: 'Default delete button InkWell shape', 'Default delete button overlay'
    [Fact]
    public void DefaultDeleteButtonInkWell()
    {
        ThemeData theme = AhemTheme();
        Pump(new Center(child: new RawChip(onDeleted: () => { }, label: new Text("RawChip"))), theme: theme);
        InkWell inkWell = _tester.Widget<InkWell>(
            Find.Ancestor(of: Find.ByIcon(Icons.Cancel), matching: Find.ByType<InkWell>()).First);
        Assert.Equal(new CircleBorder(), inkWell.CustomBorder);

        RenderObject InkFeatures() => _tester.AllRenderObjects.First(render => render is RenderInkFeatures);
        PaintAssert.DoesNotPaint(InkFeatures(), PaintPattern.Paints.Rect(color: theme.HoverColor));
        TestGesture gesture = HoverAt(_tester.GetCenter(Find.ByType<Icon>()));
        _tester.PumpAndSettle();
        PaintAssert.Paints(InkFeatures(), PaintPattern.Paints.Rect(color: theme.HoverColor));
        Assert.Equal(1, PaintRecording.Record(InkFeatures()).CountCalls("clipPath"));
        gesture.RemovePointer();
    }

    // Flutter: 'Chip Baseline location'
    [Fact]
    public void ChipBaselineLocation()
    {
        var text = new Text("A", style: new TextStyle(FontSize: 10.0, Height: 1.0));
        Pump(new Align(child: new Row(
            crossAxisAlignment: CrossAxisAlignment.Baseline,
            textBaseline: TextBaseline.Alphabetic,
            children: [text, new RawChip(label: text)])));
        Finds.NWidgets(Find.Text("A"), 2);
        Assert.Equal(_tester.GetTopLeft(Find.Text("A").First).Dy, _tester.GetTopLeft(Find.Text("A").Last).Dy);
    }

    // The dry layout and dry baseline must agree with the real ones.
    [Fact]
    public void DryLayoutAndDryBaselineMatchTheLayout()
    {
        Pump(new Center(child: new RawChip(
            label: new Text("Chip"),
            avatar: new SizedBox(),
            onDeleted: () => { },
            visualDensity: new VisualDensity(0, 2))));
        RenderChip chip = Chip();
        Assert.Equal(chip.Size, chip.GetDryLayout(chip.Constraints));
        RenderBox label = _tester.RenderObject<RenderBox>(Find.Text("Chip"));
        double labelTop = _tester.GetTopLeft(Find.Text("Chip")).Dy
                          - _tester.GetTopLeft(Find.ByType<ChipRenderWidget>()).Dy;
        Assert.Equal(
            labelTop + label.GetDryBaseline(label.Constraints, TextBaseline.Alphabetic)!.Value,
            chip.GetDryBaseline(chip.Constraints, TextBaseline.Alphabetic)!.Value,
            6);
    }

    // Flutter: 'Chip label only does layout once'
    [Fact]
    public void LabelOnlyDoesLayoutOnce()
    {
        var counter = new RenderLayoutCount();
        Pump(new RawChip(label: new Center(child: new RenderBoxAdapter(counter))));
        Assert.Equal(1, counter.LayoutCount);
    }

    // Flutter: 'ChipAnimationStyle.enableAnimation overrides chip enable animation duration'
    [Fact]
    public void EnableAnimationDurationCanBeOverridden()
    {
        void Build(bool enabled) => Pump(new Center(child: new RawChip(
            chipAnimationStyle: new ChipAnimationStyle(EnableAnimation: new AnimationStyle(
                Duration: TimeSpan.FromMilliseconds(300),
                ReverseDuration: TimeSpan.FromMilliseconds(150))),
            isEnabled: enabled,
            disabledColor: new Color(0xffff0000),
            backgroundColor: new Color(0xff00ff00),
            label: new Text("RawChip"))));

        void Paints(uint color) =>
            PaintAssert.Paints(MaterialBox(), PaintPattern.Paints.RRect(color: new Color(color)));

        Build(enabled: true);
        Paints(0xff00ff00);
        // While disabled only the disabled color is an override, so the other end of the tween is null.
        Build(enabled: false);
        PumpMs(75);
        Paints(0x80ff0000);
        PumpMs(75);
        Paints(0xffff0000);
        Build(enabled: true);
        PumpMs(150);
        Paints(0x8000ff00);
        PumpMs(150);
        Paints(0xff00ff00);
    }

    // Flutter: 'ChipAnimationStyle.selectAnimation / avatarDrawerAnimation / deleteDrawerAnimation
    // overrides chip ... animation duration'
    [Fact]
    public void SelectAndDrawerAnimationDurationsCanBeOverridden()
    {
        AnimationStyle Style(double duration, double reverse) => new(
            Duration: TimeSpan.FromMilliseconds(duration),
            ReverseDuration: TimeSpan.FromMilliseconds(reverse));
        var style = new ChipAnimationStyle(
            SelectAnimation: Style(600, 300),
            AvatarDrawerAnimation: Style(800, 400),
            DeleteDrawerAnimation: Style(500, 250));

        void Build(bool on) => Pump(new Center(child: new RawChip(
            chipAnimationStyle: style,
            selected: on,
            avatar: on ? new SizedBox() : null,
            onDeleted: on ? () => { } : null,
            label: new Text("RawChip"))));

        Build(on: false);
        Build(on: true);
        PumpMs(500);
        Assert.Equal(1.0, Chip().DeleteDrawerAnimation.Value);
        Assert.InRange(Chip().CheckmarkAnimation.Value, 0.01, 0.999);
        PumpMs(100);
        Assert.Equal(1.0, Chip().CheckmarkAnimation.Value);
        Assert.InRange(Chip().AvatarDrawerAnimation.Value, 0.01, 0.9999);
        PumpMs(200);
        Assert.Equal(1.0, Chip().AvatarDrawerAnimation.Value);

        Build(on: false);
        PumpMs(125);
        Assert.InRange(Chip().DeleteDrawerAnimation.Value, 0.01, 0.99);
        PumpMs(125);
        Assert.Equal(0.0, Chip().DeleteDrawerAnimation.Value);
        PumpMs(150);
        Assert.Equal(0.0, Chip().CheckmarkAnimation.Value);
        Assert.Equal(0.0, Chip().AvatarDrawerAnimation.Value);
    }

    // Flutter: 'Chip does not glitch on hover when providing ThemeData.hoverColor'
    [Fact]
    public void DoesNotGlitchOnHover()
    {
        var hoverColor = new Color(0xff00ff00);
        var backgroundColor = new Color(0xff0000ff);
        Pump(
            new Center(child: new RawChip(
                color: WidgetStateProperty<Color?>.ResolveWith(states =>
                    states.Contains(WidgetState.Hovered) ? hoverColor : backgroundColor),
                label: new Text("Chip"),
                onPressed: () => { })),
            theme: new ThemeData(hoverColor: new Color(0xffff0000)));
        PaintAssert.Paints(MaterialBox(), PaintPattern.Paints.RRect(color: backgroundColor));
        TestGesture gesture = HoverAt(_tester.GetCenter(Find.ByType<RawChip>()));
        _tester.PumpAndSettle();
        PaintAssert.Paints(
            MaterialBox(),
            PaintPattern.Paints.RRect(color: hoverColor).Rect(color: MaterialColors.Transparent));
        gesture.RemovePointer();
    }

    // Flutter: 'Chip mouse cursor behavior', 'Mouse cursor resolves in disabled states'
    [DebugOnlyFact]
    public void MouseCursorBehavior()
    {
        MouseCursor? Hover(MouseCursor cursor)
        {
            Pump(new Center(child: new Chip(mouseCursor: cursor, label: new Text("Chip"))));
            TestGesture gesture = HoverAt(_tester.GetCenter(Find.Text("Chip")));
            _tester.Pump();
            MouseCursor? active = RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer);
            gesture.RemovePointer();
            return active;
        }

        Assert.Equal(SystemMouseCursors.Grab, Hover(SystemMouseCursors.Grab));
        Assert.Equal(
            SystemMouseCursors.Forbidden,
            Hover(WidgetStateMouseCursor.ResolveWith(states =>
                states.Contains(WidgetState.Disabled) ? SystemMouseCursors.Forbidden : SystemMouseCursors.Basic)));
    }

    // Flutter: 'Delete button semantic tap target complies with Material guideline',
    // 'Delete button semantic tap target is 32x32 on desktop'
    [Theory]
    [InlineData(TargetPlatform.Android, 48.0)]
    [InlineData(TargetPlatform.Linux, 32.0)]
    [InlineData(TargetPlatform.MacOS, 32.0)]
    public void DeleteButtonSemanticTapTarget(TargetPlatform platform, double extent)
    {
        PlatformDefaults.DebugTargetPlatformOverride = platform;
        Pump(new Column(children:
        [
            new Chip(label: new Text("Label"), deleteIcon: new Icon(Icons.Delete), onDeleted: () => { }),
        ]));
        Size iconSize = _tester.GetSize(Find.ByIcon(Icons.Delete));
        Rect semanticRect = _tester.GetSemantics(Find.ByIcon(Icons.Delete)).Rect;
        Assert.Equal(new Size(extent, extent), semanticRect.Size);
        Assert.Equal(new Offset(iconSize.Width / 2, iconSize.Height / 2), semanticRect.Center);
    }

    // Flutter: 'Delete button semantic tap target can be larger than the minimum interactive dimension'
    [Fact]
    public void DeleteButtonSemanticTapTargetCanBeLarger()
    {
        Pump(new Column(children:
        [
            new Chip(
                label: new Text("Label", style: new TextStyle(FontSize: 60)),
                deleteIcon: new Icon(Icons.Delete, size: 60),
                onDeleted: () => { }),
        ]));
        Assert.Equal(
            _tester.GetSize(Find.ByIcon(Icons.Delete)),
            _tester.GetSemantics(Find.ByIcon(Icons.Delete)).Rect.Size);
    }

    // Flutter: 'Chip renders at zero area', 'RawChip renders at zero area' and the same tests of
    // ActionChip, ChoiceChip, FilterChip and InputChip
    [Fact]
    public void RendersAtZeroArea()
    {
        Widget[] chips =
        [
            new Chip(label: new Text("X")),
            new RawChip(label: new Text("X")),
            new ActionChip(label: new Text("X"), onPressed: () => { }),
            new ChoiceChip(label: new Text("X"), selected: true, onSelected: _ => { }),
            new FilterChip(label: new Text("X"), selected: true, onSelected: _ => { }),
            new InputChip(label: new Text("X"), selected: true, onSelected: _ => { }, onDeleted: () => { }),
        ];
        foreach (Widget chip in chips)
        {
            _tester.PumpWidget(new MaterialApp(
                home: new Center(child: SizedBox.Shrink(child: new Scaffold(body: chip)))));
            Assert.True(_tester.GetSize(Find.Text("X")).IsEmpty);
        }
    }

    // Flutter: 'intrinsicHeight implementation meets constraints'
    [Fact]
    public void IntrinsicSizesIncludeEveryPart()
    {
        Pump(new Center(child: new IntrinsicWidth(child: new IntrinsicHeight(child: new Chip(
            label: new Text("text"),
            padding: EdgeInsets.Symmetric(horizontal: 20))))));
        Assert.Null(_tester.TakeException());
        RenderChip chip = Chip();
        Assert.Equal(32.0, chip.GetMinIntrinsicHeight(100.0));
        Assert.Equal(chip.GetMinIntrinsicHeight(100.0), chip.GetMaxIntrinsicHeight(100.0));
    }

    private sealed class RenderBoxAdapter(RenderBox renderBox) : LeafRenderObjectWidget
    {
        public override RenderObject CreateRenderObject(BuildContext context) => renderBox;
    }

    private sealed class RenderLayoutCount : RenderBox
    {
        public int LayoutCount { get; private set; }

        protected override Size ComputeDryLayout(BoxConstraints constraints) => constraints.Biggest;

        protected override void PerformLayout()
        {
            LayoutCount++;
            Size = Constraints.Biggest;
        }

        public override void Paint(PaintingContext context, Offset offset)
        {
        }
    }
}
