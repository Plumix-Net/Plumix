using Plumix.Cupertino;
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

// Dart parity source: material_ui/test/chip_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ChipUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Chip does not constrain size of label widget if it does not exceed the available space")]
    public void ChipDoesNotConstrainSizeOfLabelWidgetIfItDoesNotExceedTheAvailableSpace()
    {
        using FrameworkDartTester tester = CreateTester();
        double labelWidth = 50.0;
        double labelHeight = 30.0;
        Key labelKey = new UniqueKey();

        tester.PumpWidget(WrapForChip(child: new Center(child: SizedBox.Square(
            dimension: 500.0,
            child: new Column(children: [
                new Chip(label: new SizedBox(key: labelKey, width: labelWidth, height: labelHeight))
            ])))));

        Size labelSize = tester.GetSize(Find.ByKey(labelKey));
        Assert.Equal(labelWidth, labelSize.Width);
        Assert.Equal(labelHeight, labelSize.Height);
    }

    [Fact(DisplayName = "Chip constrains the size of the label widget when it exceeds the available space")]
    public void ChipConstrainsTheSizeOfTheLabelWidgetWhenItExceedsTheAvailableSpace()
    {
        using FrameworkDartTester tester = CreateTester();
        TestConstrainedLabel(tester);
    }

    [Fact(DisplayName =
        "Chip constrains the size of the label widget when it exceeds the available space and the avatar is present")]
    public void ChipConstrainsTheSizeOfTheLabelWidgetWhenItExceedsTheAvailableSpaceAndTheAvatarIsPresent()
    {
        using FrameworkDartTester tester = CreateTester();
        TestConstrainedLabel(tester, avatar: new CircleAvatar(child: new Text("A")));
    }

    [Fact(DisplayName =
        "Chip constrains the size of the label widget when it exceeds the available space and the delete icon "
        + "is present")]
    public void ChipConstrainsTheSizeOfTheLabelWidgetWhenItExceedsTheAvailableSpaceAndTheDeleteIconIsPrese()
    {
        using FrameworkDartTester tester = CreateTester();
        TestConstrainedLabel(tester, onDeleted: () => { });
    }

    [Fact(DisplayName =
        "Chip constrains the size of the label widget when it exceeds the available space and both avatar and "
        + "delete icons are present")]
    public void ChipConstrainsTheSizeOfTheLabelWidgetWhenItExceedsTheAvailableSpaceAndBothAvatarAndDeleteI()
    {
        using FrameworkDartTester tester = CreateTester();
        TestConstrainedLabel(tester, avatar: new CircleAvatar(child: new Text("A")), onDeleted: () => { });
    }

    [Fact(DisplayName =
        "Chip constrains the avatar, label, and delete icons to the bounds of the chip when it exceeds the "
        + "available space")]
    public void ChipConstrainsTheAvatarLabelAndDeleteIconsToTheBoundsOfTheChipWhenItExceedsTheAvailableSpa()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/11523
        Widget ChipBuilder(string text, Widget? avatar = null, Action? onDeleted = null)
        {
            return new MaterialApp(home: new Scaffold(body: new SizedBox(
                width: 150,
                child: new Column(children: [
                    new Chip(avatar: avatar, label: new Text(text), onDeleted: onDeleted)
                ]))));
        }

        void ChipRectContains(Rect chipRect, Rect rect)
        {
            Assert.True(chipRect.Contains(rect.TopLeft));
            Assert.True(chipRect.Contains(rect.TopRight));
            Assert.True(chipRect.Contains(rect.BottomLeft));
            Assert.True(chipRect.Contains(rect.BottomRight));
        }

        Rect chipRect = default;
        Rect avatarRect = default;
        Rect labelRect = default;
        Rect deleteIconRect = default;
        string text = "Very long text that will be clipped";

        tester.PumpWidget(ChipBuilder(text));

        chipRect = tester.GetRect(Find.ByType<Chip>());
        labelRect = tester.GetRect(Find.Text(text));
        ChipRectContains(chipRect, labelRect);

        tester.PumpWidget(ChipBuilder(text, avatar: new CircleAvatar(child: new Text("A"))));
        tester.PumpAndSettle();

        chipRect = tester.GetRect(Find.ByType<Chip>());
        avatarRect = tester.GetRect(Find.ByType<CircleAvatar>());
        ChipRectContains(chipRect, avatarRect);

        labelRect = tester.GetRect(Find.Text(text));
        ChipRectContains(chipRect, labelRect);

        tester.PumpWidget(ChipBuilder(text, avatar: new CircleAvatar(child: new Text("A")), onDeleted: () => { }));
        tester.PumpAndSettle();

        chipRect = tester.GetRect(Find.ByType<Chip>());
        avatarRect = tester.GetRect(Find.ByType<CircleAvatar>());
        ChipRectContains(chipRect, avatarRect);

        labelRect = tester.GetRect(Find.Text(text));
        ChipRectContains(chipRect, labelRect);

        deleteIconRect = tester.GetRect(Find.ByIcon(Icons.Cancel));
        ChipRectContains(chipRect, deleteIconRect);
    }

    [Fact(DisplayName = "Material2 - Chip in row works ok")]
    public void Material2ChipInRowWorksOk()
    {
        using FrameworkDartTester tester = CreateTester();
        var style = new TextStyle(FontSize: 10.0);
        tester.PumpWidget(WrapForChip(
            theme: new ThemeData(useMaterial3: false),
            child: new Row(children: [new Chip(label: new Text("Test"), labelStyle: style)])));
        Assert.Equal(new Size(40.0, 10.0), tester.GetSize(Find.ByType<Text>()));
        Assert.Equal(new Size(64.0, 48.0), tester.GetSize(Find.ByType<Chip>()));
        tester.PumpWidget(WrapForChip(child: new Row(children: [
            new Flexible(child: new Chip(label: new Text("Test"), labelStyle: style))
        ])));
        Assert.Equal(new Size(40.0, 10.0), tester.GetSize(Find.ByType<Text>()));
        Assert.Equal(new Size(64.0, 48.0), tester.GetSize(Find.ByType<Chip>()));
        tester.PumpWidget(WrapForChip(child: new Row(children: [
            new Expanded(child: new Chip(label: new Text("Test"), labelStyle: style))
        ])));
        Assert.Equal(new Size(40.0, 10.0), tester.GetSize(Find.ByType<Text>()));
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<Chip>()));
    }

    [Fact(DisplayName = "Material3 - Chip in row works ok")]
    public void Material3ChipInRowWorksOk()
    {
        using FrameworkDartTester tester = CreateTester();
        var style = new TextStyle(FontSize: 10.0);
        tester.PumpWidget(WrapForChip(child: new Row(children: [
            new Chip(label: new Text("Test"), labelStyle: style)
        ])));
        Near(40.4, tester.GetSize(Find.ByType<Text>()).Width, 0.01);
        Assert.Equal(14.0, tester.GetSize(Find.ByType<Text>()).Height);
        Near(74.4, tester.GetSize(Find.ByType<Chip>()).Width, 0.01);
        Assert.Equal(48.0, tester.GetSize(Find.ByType<Chip>()).Height);
        tester.PumpWidget(WrapForChip(child: new Row(children: [
            new Flexible(child: new Chip(label: new Text("Test"), labelStyle: style))
        ])));
        Near(40.4, tester.GetSize(Find.ByType<Text>()).Width, 0.01);
        Assert.Equal(14.0, tester.GetSize(Find.ByType<Text>()).Height);
        Near(74.4, tester.GetSize(Find.ByType<Chip>()).Width, 0.01);
        Assert.Equal(48.0, tester.GetSize(Find.ByType<Chip>()).Height);
        tester.PumpWidget(WrapForChip(child: new Row(children: [
            new Expanded(child: new Chip(label: new Text("Test"), labelStyle: style))
        ])));
        Near(40.4, tester.GetSize(Find.ByType<Text>()).Width, 0.01);
        Assert.Equal(14.0, tester.GetSize(Find.ByType<Text>()).Height);
        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByType<Chip>()));
    }

    [Fact(DisplayName = "Chip elements are ordered horizontally for locale")]
    public void ChipElementsAreOrderedHorizontallyForLocale()
    {
        using FrameworkDartTester tester = CreateTester();
        var iconKey = new UniqueKey();
        OverlayEntry entry = null!;
        AddTearDown(() => With(entry, it =>
        {
            it.Remove();
            it.Dispose();
        }));
        Widget test = new Overlay(initialEntries: [
            entry = new OverlayEntry(builder: _ =>
            {
                return new Material.Material(child: new Chip(
                    deleteIcon: new Icon(Icons.Delete, key: iconKey),
                    onDeleted: () => { },
                    label: new Text("ABC")));
            })
        ]);

        tester.PumpWidget(WrapForChip(child: test, textDirection: TextDirection.Rtl));
        tester.PumpAndSettle(Ms(500));
        Assert.True(tester.GetCenter(Find.Text("ABC")).Dx > tester.GetCenter(Find.ByKey(iconKey)).Dx);
        tester.PumpWidget(WrapForChip(child: test));
        tester.PumpAndSettle(Ms(500));
        Assert.True(tester.GetCenter(Find.Text("ABC")).Dx < tester.GetCenter(Find.ByKey(iconKey)).Dx);
    }

    [Fact(DisplayName = "Material2 - Labels can be non-text widgets")]
    public void Material2LabelsCanBeNonTextWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyA = new LabeledGlobalKey<State<StatefulWidget>>(null);
        Key keyB = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(WrapForChip(
            theme: new ThemeData(useMaterial3: false),
            child: new Column(children: [
                new Chip(avatar: new CircleAvatar(child: new Text("A")), label: new Text("Chip A", key: keyA)),
                new Chip(
                    avatar: new CircleAvatar(child: new Text("B")),
                    label: new SizedBox(key: keyB, width: 10.0, height: 10.0))
            ])));

        Assert.Equal(new Size(84.0, 14.0), tester.GetSize(Find.ByKey(keyA)));
        Assert.Equal(new Size(10.0, 10.0), tester.GetSize(Find.ByKey(keyB)));
        Assert.Equal(new Size(132.0, 48.0), tester.GetSize(Find.ByType<Chip>().First));
        Assert.Equal(new Size(58.0, 48.0), tester.GetSize(Find.ByType<Chip>().Last));
    }

    [Fact(DisplayName = "Material3 - Labels can be non-text widgets")]
    public void Material3LabelsCanBeNonTextWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyA = new LabeledGlobalKey<State<StatefulWidget>>(null);
        Key keyB = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(WrapForChip(child: new Column(children: [
            new Chip(avatar: new CircleAvatar(child: new Text("A")), label: new Text("Chip A", key: keyA)),
            new Chip(
                avatar: new CircleAvatar(child: new Text("B")),
                label: new SizedBox(key: keyB, width: 10.0, height: 10.0))
        ])));

        Near(84.5, tester.GetSize(Find.ByKey(keyA)).Width, 0.1);
        Assert.Equal(20.0, tester.GetSize(Find.ByKey(keyA)).Height);
        Assert.Equal(new Size(10.0, 10.0), tester.GetSize(Find.ByKey(keyB)));
        Near(138.5, tester.GetSize(Find.ByType<Chip>().First).Width, 0.1);
        Assert.Equal(48.0, tester.GetSize(Find.ByType<Chip>().First).Height);
        Assert.Equal(new Size(60.0, 48.0), tester.GetSize(Find.ByType<Chip>().Last));
    }

    [Fact(DisplayName = "Avatars can be non-circle avatar widgets")]
    public void AvatarsCanBeNonCircleAvatarWidgets()
    {
        using FrameworkDartTester tester = CreateTester();
        Key keyA = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(WrapForChip(child: new Column(children: [
            new Chip(avatar: new SizedBox(key: keyA, width: 20.0, height: 20.0), label: new Text("Chip A"))
        ])));

        Assert.Equal(new Size(20.0, 20.0), tester.GetSize(Find.ByKey(keyA)));
    }

    [Fact(DisplayName = "Material2 - Chip creates centered, unique ripple when label is tapped")]
    public void Material2ChipCreatesCenteredUniqueRippleWhenLabelIsTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelKey = new UniqueKey();
        var deleteButtonKey = new UniqueKey();

        tester.PumpWidget(ChipWithOptionalDeleteButton(
            themeData: new ThemeData(useMaterial3: false),
            labelKey: labelKey,
            deleteButtonKey: deleteButtonKey,
            deletable: true));

        RenderBox box = GetMaterialBox(tester);

        // Taps at a location close to the center of the label.
        Offset centerOfLabel = tester.GetCenter(Find.ByKey(labelKey));
        Offset tapLocationOfLabel = centerOfLabel + new Offset(-10.0, -10.0);
        TestGesture gesture = tester.StartGesture(tapLocationOfLabel, PointerDeviceKind.Touch);
        tester.Pump();

        // Waits for 100 ms.
        tester.Pump(Ms(100));

        // There should be one unique, centered ink ripple.
        PaintAssert.Paints(box, RipplePattern(new Offset(163.0, 6.0), 20.9));
        PaintAssert.Paints(box, UniqueRipplePattern(new Offset(163.0, 6.0), 20.9));

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for 100 ms again.
        tester.Pump(Ms(100));

        // The ripple should grow, with the same center.
        PaintAssert.Paints(box, RipplePattern(new Offset(163.0, 6.0), 41.8));
        PaintAssert.Paints(box, UniqueRipplePattern(new Offset(163.0, 6.0), 41.8));

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for a very long time.
        tester.PumpAndSettle();

        // There should still be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        gesture.Up();
    }

    [Fact(DisplayName = "Material3 - Chip creates centered, unique sparkle when label is tapped")]
    public void Material3ChipCreatesCenteredUniqueSparkleWhenLabelIsTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelKey = new UniqueKey();
        var deleteButtonKey = new UniqueKey();

        tester.PumpWidget(ChipWithOptionalDeleteButton(
            labelKey: labelKey,
            deleteButtonKey: deleteButtonKey,
            deletable: true));

        // Taps at a location close to the center of the label.
        Offset centerOfLabel = tester.GetCenter(Find.ByKey(labelKey));
        Offset tapLocationOfLabel = centerOfLabel + new Offset(-10.0, -10.0);
        TestGesture gesture = tester.StartGesture(tapLocationOfLabel, PointerDeviceKind.Touch);
        tester.Pump();

        // Waits for 100 ms.
        tester.Pump(Ms(100));

        // There should be one unique, centered ink sparkle.

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for 100 ms again.
        tester.Pump(Ms(100));

        // The sparkle should grow, with the same center.

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for a very long time.
        tester.PumpAndSettle();

        // There should still be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        gesture.Up();
    }

    [Fact(DisplayName = "Material2 - Delete button creates centered, unique ripple when tapped")]
    public void Material2DeleteButtonCreatesCenteredUniqueRippleWhenTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelKey = new UniqueKey();
        var deleteButtonKey = new UniqueKey();

        tester.PumpWidget(ChipWithOptionalDeleteButton(
            themeData: new ThemeData(useMaterial3: false),
            labelKey: labelKey,
            deleteButtonKey: deleteButtonKey,
            deletable: true));

        RenderBox box = GetMaterialBox(tester);

        // Taps at a location close to the center of the delete icon.
        Offset centerOfDeleteButton = tester.GetCenter(Find.ByKey(deleteButtonKey));
        Offset tapLocationOfDeleteButton = centerOfDeleteButton + new Offset(-10.0, -10.0);
        TestGesture gesture = tester.StartGesture(tapLocationOfDeleteButton, PointerDeviceKind.Touch);
        tester.Pump();

        // Waits for 200 ms.
        tester.Pump(Ms(100));
        tester.Pump(Ms(100));

        // There should be one unique ink ripple.
        PaintAssert.Paints(box, RipplePattern(Offset.Zero, 1.44));
        PaintAssert.Paints(box, UniqueRipplePattern(Offset.Zero, 1.44));

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for 200 ms again.
        tester.Pump(Ms(100));
        tester.Pump(Ms(100));

        // The ripple should grow, but the center should move,
        // Towards the center of the delete icon.
        PaintAssert.Paints(box, RipplePattern(new Offset(2.0, 2.0), 4.32));
        PaintAssert.Paints(box, UniqueRipplePattern(new Offset(2.0, 2.0), 4.32));

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for a very long time.
        // This is pressing and holding the delete button.
        tester.PumpAndSettle();

        // There should be a tooltip.
        Finds.OneWidget(FindTooltipContainer("Delete"));

        gesture.Up();
    }

    [Fact(DisplayName = "Material3 - Delete button creates non-centered, unique sparkle when tapped")]
    public void Material3DeleteButtonCreatesNonCenteredUniqueSparkleWhenTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelKey = new UniqueKey();
        var deleteButtonKey = new UniqueKey();

        tester.PumpWidget(ChipWithOptionalDeleteButton(
            labelKey: labelKey,
            deleteButtonKey: deleteButtonKey,
            deletable: true,
            size: 18.0));

        // Taps at a location close to the center of the delete icon.
        Offset centerOfDeleteButton = tester.GetCenter(Find.ByKey(deleteButtonKey));
        Offset tapLocationOfDeleteButton = centerOfDeleteButton + new Offset(-10.0, -10.0);
        TestGesture gesture = tester.StartGesture(tapLocationOfDeleteButton, PointerDeviceKind.Touch);
        tester.Pump();

        // Waits for 200 ms.
        tester.Pump(Ms(100));
        tester.Pump(Ms(100));

        // There should be one unique ink sparkle.

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for 200 ms again.
        tester.Pump(Ms(100));
        tester.Pump(Ms(100));

        // The sparkle should grow, but the center should move,
        // towards the center of the delete icon.

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for a very long time.
        // This is pressing and holding the delete button.
        tester.PumpAndSettle();

        // There should be a tooltip.
        Finds.OneWidget(FindTooltipContainer("Delete"));

        gesture.Up();
    }

    [Fact(DisplayName = "Material2 - Delete button in a chip with null onPressed creates ripple when tapped")]
    public void Material2DeleteButtonInAChipWithNullOnPressedCreatesRippleWhenTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelKey = new UniqueKey();
        var deleteButtonKey = new UniqueKey();

        tester.PumpWidget(ChipWithOptionalDeleteButton(
            themeData: new ThemeData(useMaterial3: false),
            labelKey: labelKey,
            onPressed: null,
            deleteButtonKey: deleteButtonKey,
            deletable: true));

        RenderBox box = GetMaterialBox(tester);

        // Taps at a location close to the center of the delete icon.
        Offset centerOfDeleteButton = tester.GetCenter(Find.ByKey(deleteButtonKey));
        Offset tapLocationOfDeleteButton = centerOfDeleteButton + new Offset(-10.0, -10.0);
        TestGesture gesture = tester.StartGesture(tapLocationOfDeleteButton, PointerDeviceKind.Touch);
        tester.Pump();

        // Waits for 200 ms.
        tester.Pump(Ms(100));
        tester.Pump(Ms(100));

        // There should be one unique ink ripple.
        PaintAssert.Paints(box, RipplePattern(Offset.Zero, 1.44));
        PaintAssert.Paints(box, UniqueRipplePattern(Offset.Zero, 1.44));

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for 200 ms again.
        tester.Pump(Ms(100));
        tester.Pump(Ms(100));

        // The ripple should grow, but the center should move,
        // Towards the center of the delete icon.
        PaintAssert.Paints(box, RipplePattern(new Offset(2.0, 2.0), 4.32));
        PaintAssert.Paints(box, UniqueRipplePattern(new Offset(2.0, 2.0), 4.32));

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for a very long time.
        // This is pressing and holding the delete button.
        tester.PumpAndSettle();

        // There should be a tooltip.
        Finds.OneWidget(FindTooltipContainer("Delete"));

        gesture.Up();
    }

    [Fact(DisplayName = "Material3 - Delete button in a chip with null onPressed creates sparkle when tapped")]
    public void Material3DeleteButtonInAChipWithNullOnPressedCreatesSparkleWhenTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelKey = new UniqueKey();
        var deleteButtonKey = new UniqueKey();

        tester.PumpWidget(ChipWithOptionalDeleteButton(
            labelKey: labelKey,
            onPressed: null,
            deleteButtonKey: deleteButtonKey,
            deletable: true,
            size: 18.0));

        // Taps at a location close to the center of the delete icon.
        Offset centerOfDeleteButton = tester.GetCenter(Find.ByKey(deleteButtonKey));
        Offset tapLocationOfDeleteButton = centerOfDeleteButton + new Offset(-10.0, -10.0);
        TestGesture gesture = tester.StartGesture(tapLocationOfDeleteButton, PointerDeviceKind.Touch);
        tester.Pump();

        // Waits for 200 ms.
        tester.Pump(Ms(100));
        tester.Pump(Ms(100));

        // There should be one unique ink sparkle.

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for 200 ms again.
        tester.Pump(Ms(100));
        tester.Pump(Ms(100));

        // The sparkle should grow, but the center should move,
        // towards the center of the delete icon.

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for a very long time.
        // This is pressing and holding the delete button.
        tester.PumpAndSettle();

        // There should be a tooltip.
        Finds.OneWidget(FindTooltipContainer("Delete"));

        gesture.Up();
    }

    [Fact(DisplayName = "RTL delete button responds to tap on the left of the chip")]
    public void RTLDeleteButtonRespondsToTapOnTheLeftOfTheChip()
    {
        using FrameworkDartTester tester = CreateTester();
        // Creates an RTL chip with a delete button.
        var labelKey = new UniqueKey();
        var deleteButtonKey = new UniqueKey();

        tester.PumpWidget(ChipWithOptionalDeleteButton(
            labelKey: labelKey,
            deleteButtonKey: deleteButtonKey,
            deletable: true,
            textDirection: TextDirection.Rtl));

        // Taps at a location close to the center of the delete icon,
        // Which is on the left side of the chip.
        Offset topLeftOfInkWell = tester.GetTopLeft(Find.ByType<InkWell>().First);
        Offset tapLocation = topLeftOfInkWell + new Offset(8, 8);
        TestGesture gesture = tester.StartGesture(tapLocation, PointerDeviceKind.Touch);
        tester.Pump();

        tester.PumpAndSettle();

        // The existence of a 'Delete' tooltip indicates the delete icon is tapped,
        // Instead of the label.
        Finds.OneWidget(FindTooltipContainer("Delete"));

        gesture.Up();
    }

    [Fact(DisplayName = "Material2 - Chip without delete button creates correct ripple")]
    public void Material2ChipWithoutDeleteButtonCreatesCorrectRipple()
    {
        using FrameworkDartTester tester = CreateTester();
        // Creates a chip with a delete button.
        var labelKey = new UniqueKey();

        tester.PumpWidget(ChipWithOptionalDeleteButton(
            themeData: new ThemeData(useMaterial3: false),
            labelKey: labelKey,
            deletable: false));

        RenderBox box = GetMaterialBox(tester);

        // Taps at a location close to the bottom-right corner of the chip.
        Offset bottomRightOfInkWell = tester.GetBottomRight(Find.ByType<InkWell>());
        Offset tapLocation = bottomRightOfInkWell + new Offset(-10.0, -10.0);
        TestGesture gesture = tester.StartGesture(tapLocation, PointerDeviceKind.Touch);
        tester.Pump();

        // Waits for 100 ms.
        tester.Pump(Ms(100));

        // There should be exactly one ink-creating widget.
        Finds.OneWidget(Find.ByType<InkWell>());
        Finds.Nothing(Find.ByType<InkResponse>());

        // There should be one unique, centered ink ripple.
        PaintAssert.Paints(box, RipplePattern(new Offset(378.0, 22.0), 37.9));
        PaintAssert.Paints(box, UniqueRipplePattern(new Offset(378.0, 22.0), 37.9));

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for 100 ms again.
        tester.Pump(Ms(100));

        // The ripple should grow, with the same center.
        // This indicates that the tap is not on a delete icon.
        PaintAssert.Paints(box, RipplePattern(new Offset(378.0, 22.0), 75.8));
        PaintAssert.Paints(box, UniqueRipplePattern(new Offset(378.0, 22.0), 75.8));

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for a very long time.
        tester.PumpAndSettle();

        // There should still be no tooltip.
        // This indicates that the tap is not on a delete icon.
        Finds.Nothing(FindTooltipContainer("Delete"));

        gesture.Up();
    }

    [Fact(DisplayName = "Material3 - Chip without delete button creates correct sparkle")]
    public void Material3ChipWithoutDeleteButtonCreatesCorrectSparkle()
    {
        using FrameworkDartTester tester = CreateTester();
        // Creates a chip with a delete button.
        var labelKey = new UniqueKey();

        tester.PumpWidget(ChipWithOptionalDeleteButton(labelKey: labelKey, deletable: false));

        // Taps at a location close to the bottom-right corner of the chip.
        Offset bottomRightOfInkWell = tester.GetBottomRight(Find.ByType<InkWell>());
        Offset tapLocation = bottomRightOfInkWell + new Offset(-10.0, -10.0);
        TestGesture gesture = tester.StartGesture(tapLocation, PointerDeviceKind.Touch);
        tester.Pump();

        // Waits for 100 ms.
        tester.Pump(Ms(100));

        // There should be exactly one ink-creating widget.
        Finds.OneWidget(Find.ByType<InkWell>());
        Finds.Nothing(Find.ByType<InkResponse>());

        // There should be one unique, centered ink sparkle.

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for 100 ms again.
        tester.Pump(Ms(100));

        // The sparkle should grow, with the same center.
        // This indicates that the tap is not on a delete icon.

        // There should be no tooltip.
        Finds.Nothing(FindTooltipContainer("Delete"));

        // Waits for a very long time.
        tester.PumpAndSettle();

        // There should still be no tooltip.
        // This indicates that the tap is not on a delete icon.
        Finds.Nothing(FindTooltipContainer("Delete"));

        gesture.Up();
    }

    [Fact(DisplayName = "Material2 - Selection with avatar works as expected on RawChip")]
    public void Material2SelectionWithAvatarWorksAsExpectedOnRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        bool selected = false;
        var labelKey = new UniqueKey();
        void PushChip(Widget? avatar = null, bool selectable = false)
        {
            tester.PumpWidget(WrapForChip(
                theme: new ThemeData(useMaterial3: false),
                child: new Wrap(children: [
                    new StatefulBuilder(builder: (_, setState) =>
                    {
                        return new RawChip(
                            avatar: avatar,
                            onSelected: selectable
                                ? value =>
                                {
                                    setState(() =>
                                    {
                                        selected = value;
                                    });
                                }
                                : null,
                            selected: selected,
                            label: new Text("Long Chip Label", key: labelKey),
                            shape: new StadiumBorder());
                    })
                ])));
        }

        // With avatar, but not selectable.
        var avatarKey = new UniqueKey();
        PushChip(avatar: new SizedBox(width: 40.0, height: 40.0, key: avatarKey));
        Assert.Equal(new Size(258.0, 48.0), tester.GetSize(Find.ByType<RawChip>()));

        // Turn on selection.
        PushChip(avatar: new SizedBox(width: 40.0, height: 40.0, key: avatarKey), selectable: true);
        tester.PumpAndSettle();

        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        // Simulate a tap on the label to select the chip.
        tester.Tap(Find.ByKey(labelKey));
        Assert.True(selected);
        Assert.Equal(2, SchedulerBinding.Instance.TransientCallbackCount);
        tester.Pump();
        tester.Pump(Ms(50));
        Near(0.002, GetSelectProgress(tester), 0.01);
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(50));
        Near(0.54, GetSelectProgress(tester), 0.01);
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(100));
        Assert.Equal(1.0, GetSelectProgress(tester));
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.PumpAndSettle();

        // Simulate another tap on the label to deselect the chip.
        tester.Tap(Find.ByKey(labelKey));
        Assert.False(selected);
        Assert.Equal(2, SchedulerBinding.Instance.TransientCallbackCount);
        tester.Pump();
        tester.Pump(Ms(20));
        Near(0.875, GetSelectProgress(tester), 0.01);
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(20));
        Near(0.13, GetSelectProgress(tester), 0.01);
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(100));
        Assert.Equal(0.0, GetSelectProgress(tester));
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
    }

    [Fact(DisplayName = "Material3 - Selection with avatar works as expected on RawChip")]
    public void Material3SelectionWithAvatarWorksAsExpectedOnRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        bool selected = false;
        var labelKey = new UniqueKey();
        void PushChip(Widget? avatar = null, bool selectable = false)
        {
            tester.PumpWidget(WrapForChip(child: new Wrap(children: [
                new StatefulBuilder(builder: (_, setState) =>
                {
                    return new RawChip(
                        avatar: avatar,
                        onSelected: selectable
                            ? value =>
                            {
                                setState(() =>
                                {
                                    selected = value;
                                });
                            }
                            : null,
                        selected: selected,
                        label: new Text("Long Chip Label", key: labelKey),
                        shape: new StadiumBorder());
                })
            ])));
        }

        // With avatar, but not selectable.
        var avatarKey = new UniqueKey();
        PushChip(avatar: new SizedBox(width: 40.0, height: 40.0, key: avatarKey));
        Near(new Size(265.5, 48.0), tester.GetSize(Find.ByType<RawChip>()));

        // Turn on selection.
        PushChip(avatar: new SizedBox(width: 40.0, height: 40.0, key: avatarKey), selectable: true);
        tester.PumpAndSettle();

        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        // Simulate a tap on the label to select the chip.
        tester.Tap(Find.ByKey(labelKey));
        Assert.True(selected);
        Assert.Equal(false ? 3 : 1, SchedulerBinding.Instance.TransientCallbackCount);
        tester.Pump();
        tester.Pump(Ms(50));
        Near(0.002, GetSelectProgress(tester), 0.01);
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(50));
        Near(0.54, GetSelectProgress(tester), 0.01);
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(100));
        Assert.Equal(1.0, GetSelectProgress(tester));
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.PumpAndSettle();

        // Simulate another tap on the label to deselect the chip.
        tester.Tap(Find.ByKey(labelKey));
        Assert.False(selected);
        Assert.Equal(false ? 3 : 1, SchedulerBinding.Instance.TransientCallbackCount);
        tester.Pump();
        tester.Pump(Ms(20));
        Near(0.875, GetSelectProgress(tester), 0.01);
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(20));
        Near(0.13, GetSelectProgress(tester), 0.01);
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(100));
        Assert.Equal(0.0, GetSelectProgress(tester));
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
    }

    [Fact(DisplayName = "Material2 - Selection without avatar works as expected on RawChip")]
    public void Material2SelectionWithoutAvatarWorksAsExpectedOnRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        bool selected = false;
        var labelKey = new UniqueKey();
        void PushChip(bool selectable = false)
        {
            tester.PumpWidget(WrapForChip(
                theme: new ThemeData(useMaterial3: false),
                child: new Wrap(children: [
                    new StatefulBuilder(builder: (_, setState) =>
                    {
                        return new RawChip(
                            onSelected: selectable
                                ? value =>
                                {
                                    setState(() =>
                                    {
                                        selected = value;
                                    });
                                }
                                : null,
                            selected: selected,
                            label: new Text("Long Chip Label", key: labelKey),
                            shape: new StadiumBorder());
                    })
                ])));
        }

        // Without avatar, but not selectable.
        PushChip();
        Assert.Equal(new Size(234.0, 48.0), tester.GetSize(Find.ByType<RawChip>()));

        // Turn on selection.
        PushChip(selectable: true);
        tester.PumpAndSettle();

        // Simulate a tap on the label to select the chip.
        tester.Tap(Find.ByKey(labelKey));
        Assert.True(selected);
        Assert.Equal(2, SchedulerBinding.Instance.TransientCallbackCount);
        tester.Pump();
        tester.Pump(Ms(50));
        Near(0.002, GetSelectProgress(tester), 0.01);
        Near(0.459, GetAvatarDrawerProgress(tester), 0.01);
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(50));
        Near(0.54, GetSelectProgress(tester), 0.01);
        Near(0.92, GetAvatarDrawerProgress(tester), 0.01);
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(100));
        Assert.Equal(1.0, GetSelectProgress(tester));
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));

        tester.PumpAndSettle();

        // Simulate another tap on the label to deselect the chip.
        tester.Tap(Find.ByKey(labelKey));
        Assert.False(selected);
        Assert.Equal(2, SchedulerBinding.Instance.TransientCallbackCount);
        tester.Pump();
        tester.Pump(Ms(20));
        Near(0.875, GetSelectProgress(tester), 0.01);
        Near(0.96, GetAvatarDrawerProgress(tester), 0.01);
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(20));
        Near(0.13, GetSelectProgress(tester), 0.01);
        Near(0.75, GetAvatarDrawerProgress(tester), 0.01);
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(100));
        Assert.Equal(0.0, GetSelectProgress(tester));
        Assert.Equal(0.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
    }

    [Fact(DisplayName = "Material3 - Selection without avatar works as expected on RawChip")]
    public void Material3SelectionWithoutAvatarWorksAsExpectedOnRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        bool selected = false;
        var labelKey = new UniqueKey();
        void PushChip(bool selectable = false)
        {
            tester.PumpWidget(WrapForChip(child: new Wrap(children: [
                new StatefulBuilder(builder: (_, setState) =>
                {
                    return new RawChip(
                        onSelected: selectable
                            ? value =>
                            {
                                setState(() =>
                                {
                                    selected = value;
                                });
                            }
                            : null,
                        selected: selected,
                        label: new Text("Long Chip Label", key: labelKey),
                        shape: new StadiumBorder());
                })
            ])));
        }

        // Without avatar, but not selectable.
        PushChip();
        Near(new Size(245.5, 48.0), tester.GetSize(Find.ByType<RawChip>()));

        // Turn on selection.
        PushChip(selectable: true);
        tester.PumpAndSettle();

        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        // Simulate a tap on the label to select the chip.
        tester.Tap(Find.ByKey(labelKey));
        Assert.True(selected);
        Assert.Equal(false ? 3 : 1, SchedulerBinding.Instance.TransientCallbackCount);
        tester.Pump();
        tester.Pump(Ms(50));
        Near(0.002, GetSelectProgress(tester), 0.01);
        Near(0.459, GetAvatarDrawerProgress(tester), 0.01);
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(50));
        Near(0.54, GetSelectProgress(tester), 0.01);
        Near(0.92, GetAvatarDrawerProgress(tester), 0.01);
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(100));
        Assert.Equal(1.0, GetSelectProgress(tester));
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));

        tester.PumpAndSettle();

        // Simulate another tap on the label to deselect the chip.
        tester.Tap(Find.ByKey(labelKey));
        Assert.False(selected);
        Assert.Equal(false ? 3 : 1, SchedulerBinding.Instance.TransientCallbackCount);
        tester.Pump();
        tester.Pump(Ms(20));
        Near(0.875, GetSelectProgress(tester), 0.01);
        Near(0.96, GetAvatarDrawerProgress(tester), 0.01);
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(20));
        Near(0.13, GetSelectProgress(tester), 0.01);
        Near(0.75, GetAvatarDrawerProgress(tester), 0.01);
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(100));
        Assert.Equal(0.0, GetSelectProgress(tester));
        Assert.Equal(0.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
    }

    [Fact(DisplayName = "Material2 - Activation works as expected on RawChip")]
    public void Material2ActivationWorksAsExpectedOnRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        bool selected = false;
        var labelKey = new UniqueKey();
        void PushChip(Widget? avatar = null, bool selectable = false)
        {
            tester.PumpWidget(WrapForChip(
                theme: new ThemeData(useMaterial3: false),
                child: new Wrap(children: [
                    new StatefulBuilder(builder: (_, setState) =>
                    {
                        return new RawChip(
                            avatar: avatar,
                            onSelected: selectable
                                ? value =>
                                {
                                    setState(() =>
                                    {
                                        selected = value;
                                    });
                                }
                                : null,
                            selected: selected,
                            label: new Text("Long Chip Label", key: labelKey),
                            shape: new StadiumBorder(),
                            showCheckmark: false);
                    })
                ])));
        }

        var avatarKey = new UniqueKey();
        PushChip(avatar: new SizedBox(width: 40.0, height: 40.0, key: avatarKey), selectable: true);
        tester.PumpAndSettle();

        tester.Tap(Find.ByKey(labelKey));
        Assert.True(selected);
        Assert.Equal(2, SchedulerBinding.Instance.TransientCallbackCount);
        tester.Pump();
        tester.Pump(Ms(50));
        Near(0.002, GetSelectProgress(tester), 0.01);
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(50));
        Near(0.54, GetSelectProgress(tester), 0.01);
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(100));
        Assert.Equal(1.0, GetSelectProgress(tester));
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Material3 - Activation works as expected on RawChip")]
    public void Material3ActivationWorksAsExpectedOnRawChip()
    {
        using FrameworkDartTester tester = CreateTester();
        bool selected = false;
        var labelKey = new UniqueKey();
        void PushChip(Widget? avatar = null, bool selectable = false)
        {
            tester.PumpWidget(WrapForChip(child: new Wrap(children: [
                new StatefulBuilder(builder: (_, setState) =>
                {
                    return new RawChip(
                        avatar: avatar,
                        onSelected: selectable
                            ? value =>
                            {
                                setState(() =>
                                {
                                    selected = value;
                                });
                            }
                            : null,
                        selected: selected,
                        label: new Text("Long Chip Label", key: labelKey),
                        shape: new StadiumBorder(),
                        showCheckmark: false);
                })
            ])));
        }

        var avatarKey = new UniqueKey();
        PushChip(avatar: new SizedBox(width: 40.0, height: 40.0, key: avatarKey), selectable: true);
        tester.PumpAndSettle();

        Assert.Equal(0, SchedulerBinding.Instance.TransientCallbackCount);

        tester.Tap(Find.ByKey(labelKey));
        Assert.True(selected);
        Assert.Equal(false ? 3 : 1, SchedulerBinding.Instance.TransientCallbackCount);
        tester.Pump();
        tester.Pump(Ms(50));
        Near(0.002, GetSelectProgress(tester), 0.01);
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(50));
        Near(0.54, GetSelectProgress(tester), 0.01);
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.Pump(Ms(100));
        Assert.Equal(1.0, GetSelectProgress(tester));
        Assert.Equal(1.0, GetAvatarDrawerProgress(tester));
        Assert.Equal(0.0, GetDeleteDrawerProgress(tester));
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Chip merges ChipThemeData label style with the provided label style")]
    public void ChipMergesChipThemeDataLabelStyleWithTheProvidedLabelStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        // The font family should be preserved even if the chip overrides some label style properties
        var theme = new ThemeData(fontFamily: "MyFont");

        Widget BuildChip()
        {
            return WrapForChip(child: new Theme(
                data: theme,
                child: new Chip(label: new Text("Label"), labelStyle: new TextStyle(FontWeight: FontWeight.W200))));
        }

        tester.PumpWidget(BuildChip());

        TextStyle labelStyle = GetLabelStyle(tester, "Label").Style;
        Assert.False(labelStyle.Inherit);
        Assert.Equal("MyFont", labelStyle.FontFamily);
        Assert.Equal(FontWeight.W200, labelStyle.FontWeight);
    }

    [Fact(DisplayName = "ChipTheme labelStyle with inherit:true")]
    public void ChipThemeLabelStyleWithInheritTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildChip()
        {
            return WrapForChip(child: new Theme(
                data: new ThemeData(chipTheme: new ChipThemeData(LabelStyle: new TextStyle(Height: 4))),
                child: new Chip(label: new Text("Label"))));
        }

        tester.PumpWidget(BuildChip());
        TextStyle labelStyle = GetLabelStyle(tester, "Label").Style;
        Assert.True(labelStyle.Inherit); // because chipTheme.labelStyle.merge(null)
        Assert.Equal(4.0, labelStyle.Height);
    }

    [Fact(DisplayName = "Chip does not merge inherit:false label style with the theme label style")]
    public void ChipDoesNotMergeInheritFalseLabelStyleWithTheThemeLabelStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildChip()
        {
            return WrapForChip(child: new Theme(
                data: new ThemeData(fontFamily: "MyFont"),
                child: new DefaultTextStyle(
                    style: new TextStyle(Height: 8),
                    child: new Chip(
                        label: new Text("Label"),
                        labelStyle: new TextStyle(FontWeight: FontWeight.W200, Inherit: false)))));
        }

        tester.PumpWidget(BuildChip());
        TextStyle labelStyle = GetLabelStyle(tester, "Label").Style;
        Assert.False(labelStyle.Inherit);
        Assert.Null(labelStyle.FontFamily);
        Assert.Null(labelStyle.Height);
        Assert.Equal(FontWeight.W200, labelStyle.FontWeight);
    }

    [Fact(DisplayName = "Material2 - Chip size is configurable by ThemeData.materialTapTargetSize")]
    public void Material2ChipSizeIsConfigurableByThemeDataMaterialTapTargetSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key1 = new UniqueKey();
        tester.PumpWidget(WrapForChip(child: new Theme(
            data: new ThemeData(useMaterial3: false, materialTapTargetSize: MaterialTapTargetSize.Padded),
            child: new Center(child: new RawChip(key: key1, label: new Text("test"))))));

        Assert.Equal(new Size(80.0, 48.0), tester.GetSize(Find.ByKey(key1)));

        Key key2 = new UniqueKey();
        tester.PumpWidget(WrapForChip(child: new Theme(
            data: new ThemeData(useMaterial3: false, materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap),
            child: new Center(child: new RawChip(key: key2, label: new Text("test"))))));

        Assert.Equal(new Size(80.0, 32.0), tester.GetSize(Find.ByKey(key2)));
    }

    [Fact(DisplayName = "Material3 - Chip size is configurable by ThemeData.materialTapTargetSize")]
    public void Material3ChipSizeIsConfigurableByThemeDataMaterialTapTargetSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key1 = new UniqueKey();
        tester.PumpWidget(WrapForChip(child: new Theme(
            data: new ThemeData(materialTapTargetSize: MaterialTapTargetSize.Padded),
            child: new Center(child: new RawChip(key: key1, label: new Text("test"))))));

        Near(90.4, tester.GetSize(Find.ByKey(key1)).Width, 0.1);
        Assert.Equal(48.0, tester.GetSize(Find.ByKey(key1)).Height);

        Key key2 = new UniqueKey();
        tester.PumpWidget(WrapForChip(child: new Theme(
            data: new ThemeData(materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap),
            child: new Center(child: new RawChip(key: key2, label: new Text("test"))))));

        Near(90.4, tester.GetSize(Find.ByKey(key2)).Width, 0.1);
        Assert.Equal(38.0, tester.GetSize(Find.ByKey(key2)).Height);
    }

    [Fact(DisplayName = "Chip uses the resolved color based on its state for the delete icon color")]
    public void ChipUsesTheResolvedColorBasedOnItsStateForTheDeleteIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildApp(ChipThemeData chipTheme, bool isSelected = false)
        {
            return WrapForChip(child: new ChipTheme(
                data: chipTheme,
                child: new StatefulBuilder(builder: (_, _) =>
                {
                    return new InputChip(
                        label: new Text("Label"),
                        selected: isSelected,
                        onSelected: _ => { },
                        onDeleted: () => { });
                })));
        }

        var chipTheme = new ChipThemeData(DeleteIconColor: WidgetStateColor.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Selected))
            {
                return MaterialColors.Green;
            }
            return MaterialColors.Blue;
        }));

        tester.PumpWidget(BuildApp(chipTheme: chipTheme));

        IconThemeData iconData = GetIconData(tester);
        Assert.Equal(MaterialColors.Blue, iconData.Color);

        tester.PumpWidget(BuildApp(chipTheme: chipTheme, isSelected: true));

        iconData = GetIconData(tester);
        Assert.Equal(MaterialColors.Green, iconData.Color);
    }

    [Fact(DisplayName = "with onPressed")]
    public void WithOnPressed()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new RawChip(
            label: new Text("test"),
            onPressed: () => { }))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    textDirection: TextDirection.Ltr,
                    children: [
                        new TestSemantics(children: [
                            new TestSemantics(
                                flags: SemanticsFlags.ScopesRoute,
                                children: [
                                    new TestSemantics(
                                        label: "test",
                                        textDirection: TextDirection.Ltr,
                                        flags: (false ? SemanticsFlags.HasCheckedState : SemanticsFlags.None)
                                        | (!false ? SemanticsFlags.HasSelectedState : SemanticsFlags.None)
                                        | SemanticsFlags.HasEnabledState
                                        | SemanticsFlags.IsButton
                                        | SemanticsFlags.IsEnabled
                                        | SemanticsFlags.IsFocusable,
                                        actions: SemanticsActions.Tap | SemanticsActions.Focus)
                                ])
                        ])
                    ])
            ]),
            ignoreTransform: true,
            ignoreId: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    private static Finder FindRenderChipElement()
    {
        return Find.ByElementPredicate(e => e.RenderObject is RenderChip);
    }

    private static RenderBox GetMaterialBox(FrameworkDartTester tester)
    {
        return tester.FirstRenderObject<RenderBox>(Find.Descendant(
            of: Find.ByType<RawChip>(),
            matching: Find.ByType<CustomPaint>()));
    }

    private static IconThemeData GetIconData(FrameworkDartTester tester)
    {
        IconTheme iconTheme = tester.FirstWidget<IconTheme>(Find.Descendant(
            of: Find.ByType<RawChip>(),
            matching: Find.ByType<IconTheme>()));
        return iconTheme.Data;
    }

    private static DefaultTextStyle GetLabelStyle(FrameworkDartTester tester, string labelText)
    {
        return tester.Widget<DefaultTextStyle>(Find.Ancestor(
            of: Find.Text(labelText),
            matching: Find.ByType<DefaultTextStyle>()).First);
    }

    private static RenderChip? GetRenderChip(FrameworkDartTester tester)
    {
        if (!tester.Any(FindRenderChipElement()))
        {
            return null;
        }
        Element element = tester.Element(FindRenderChipElement().First);
        return (RenderChip?)element.RenderObject;
    }

    private static double GetSelectProgress(FrameworkDartTester tester)
    {
        return GetRenderChip(tester)!.CheckmarkAnimation.Value;
    }

    private static double GetAvatarDrawerProgress(FrameworkDartTester tester)
    {
        return GetRenderChip(tester)!.AvatarDrawerAnimation.Value;
    }

    private static double GetDeleteDrawerProgress(FrameworkDartTester tester)
    {
        return GetRenderChip(tester)!.DeleteDrawerAnimation.Value;
    }

    private static Widget WrapForChip(
        Widget child,
        TextDirection textDirection = TextDirection.Ltr,
        TextScaler? textScaler = null,
        ThemeData? theme = null)
    {
        TextScaler textScalerValue = textScaler ?? TextScaler.NoScaling;
        return new MaterialApp(
            theme: theme,
            home: new Directionality(
                textDirection: textDirection,
                child: new MediaQuery(
                    data: new MediaQueryData(TextScaler: textScalerValue),
                    child: new Material.Material(child: child))));
    }

    private static void TestConstrainedLabel(
        FrameworkDartTester tester,
        CircleAvatar? avatar = null,
        Action? onDeleted = null)
    {
        double labelWidth = 100.0;
        double labelHeight = 50.0;
        double chipParentWidth = 75.0;
        double chipParentHeight = 25.0;
        Key labelKey = new UniqueKey();

        tester.PumpWidget(WrapForChip(child: new Center(child: new SizedBox(
            width: chipParentWidth,
            height: chipParentHeight,
            child: new Chip(
                avatar: avatar,
                label: new SizedBox(key: labelKey, width: labelWidth, height: labelHeight),
                onDeleted: onDeleted)))));

        Size labelSize = tester.GetSize(Find.ByKey(labelKey));
        Assert.True(labelSize.Width < chipParentWidth);
        Assert.True(labelSize.Height <= chipParentHeight);

        Size chipSize = tester.GetSize(Find.ByType<Chip>());
        Assert.Equal(chipParentWidth, chipSize.Width);
        Assert.Equal(chipParentHeight, chipSize.Height);
    }

    private static void DoNothing()
    {
    }

    private static Widget ChipWithOptionalDeleteButton(
        bool deletable,
        Key? deleteButtonKey = null,
        Key? labelKey = null,
        TextDirection textDirection = TextDirection.Ltr,
        string? chipTooltip = null,
        string? deleteButtonTooltipMessage = null,
        double? size = null,
        Action? onPressed = null,
        ThemeData? themeData = null)
    {
        Action? onPressedValue = onPressed ?? DoNothing;
        return WrapForChip(
            textDirection: textDirection,
            theme: themeData,
            child: new Wrap(children: [
                new RawChip(
                    tooltip: chipTooltip,
                    onPressed: onPressedValue,
                    onDeleted: deletable ? DoNothing : null,
                    deleteIcon: new Icon(Icons.Close, key: deleteButtonKey, size: size),
                    deleteButtonTooltipMessage: deleteButtonTooltipMessage,
                    label: new Text(
                        deletable ? "Chip with Delete Button" : "Chip without Delete Button",
                        key: labelKey))
            ]));
    }

    private static bool OffsetsAreClose(Offset a, Offset b) => (a - b).Distance < 1.0;

    private static bool RadiiAreClose(double a, double b) => Math.Abs((a - b)) < 1.0;

    private static PaintPattern RipplePattern(Offset expectedCenter, double expectedRadius)
    {
        return PaintPattern.Paints
            .Something(call =>
            {
                if (call.Method != "drawCircle")
                {
                    return false;
                }
                Offset center = call.Center!.Value;
                double radius = call.Radius!.Value;
                return OffsetsAreClose(center, expectedCenter) && RadiiAreClose(radius, expectedRadius);
            });
    }

    private static PaintPattern UniqueRipplePattern(Offset expectedCenter, double expectedRadius)
    {
        return PaintPattern.Paints
            .Everything(call =>
            {
                if (call.Method != "drawCircle")
                {
                    return true;
                }
                Offset center = call.Center!.Value;
                double radius = call.Radius!.Value;
                if (OffsetsAreClose(center, expectedCenter) && RadiiAreClose(radius, expectedRadius))
                {
                    return true;
                }
                throw new Exception(
                    $"              Expected: center == {expectedCenter}, radius == {expectedRadius}\n          "
                        + "    Found: center == {center} radius == {radius}");
            });
    }

    private static Finder FindTooltipContainer(string tooltipText)
    {
        return Find.Ancestor(of: Find.Text(tooltipText), matching: Find.ByType<Container>());
    }
}
