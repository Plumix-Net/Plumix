using System.Collections;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/text_field_splash_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class TextFieldSplashDartParityTests : TextFieldDartTestBase
{
    private static bool _confirmCalled;
    private static bool _cancelCalled;

    public TextFieldSplashDartParityTests()
    {
        _confirmCalled = false;
        _cancelCalled = false;
    }

    [Fact(DisplayName = "Tapping should never cause a splash")]
    public void TappingShouldNeverCauseASplash()
    {
        FrameworkDartTester tester = Tester;
        Key textField1 = new UniqueKey();
        Key textField2 = new UniqueKey();

        tester.PumpWidget(
            new MaterialApp(
                home: new Theme(
                    data: new ThemeData(splashFactory: new TestInkSplashFactory()),
                    child: new MaterialWidget(
                        child: new Container(
                            alignment: Alignment.TopLeft,
                            child: new Column(children: [
                                new TextField(key: textField1, decoration: new InputDecoration(labelText: "label")),
                                new TextField(key: textField2, decoration: new InputDecoration(labelText: "label"))
                            ]))))));

        tester.Tap(Find.ByKey(textField1));
        tester.PumpAndSettle();
        Assert.False(_confirmCalled);
        Assert.False(_cancelCalled);

        tester.Tap(Find.ByKey(textField1));
        tester.PumpAndSettle();
        Assert.False(_confirmCalled);
        Assert.False(_cancelCalled);

        tester.Tap(Find.ByKey(textField2));
        tester.PumpAndSettle();
        Assert.False(_confirmCalled);
        Assert.False(_cancelCalled);

        tester.TapAt(tester.GetTopLeft(Find.ByKey(textField1)));
        tester.PumpAndSettle();
        Assert.False(_confirmCalled);
        Assert.False(_cancelCalled);

        tester.Tap(Find.ByKey(textField2));
        tester.PumpAndSettle();
        Assert.False(_confirmCalled);
        Assert.False(_cancelCalled);
    }

    [Fact(DisplayName = "Splash should never be created or canceled")]
    public void SplashShouldNeverBeCreatedOrCanceled()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new Theme(
                    data: new ThemeData(splashFactory: new TestInkSplashFactory()),
                    child: new MaterialWidget(
                        child: new ListView(children: [
                            new TextField(decoration: new InputDecoration(labelText: "label1")),
                            new TextField(decoration: new InputDecoration(labelText: "label2")),
                            new Container(height: 1000.0, color: new Color(0xFF00FF00))
                        ])))));

        // If there were a splash, this would cancel the splash.
        TestGesture gesture1 = tester.StartGesture(
            tester.GetCenter(Find.Text("label1")),
            kind: PointerDeviceKind.Touch);

        tester.Pump(GestureConstants.PressTimeout);

        gesture1.MoveTo(new Offset(400.0, 300.0));
        gesture1.Up();
        Assert.False(_confirmCalled);
        Assert.False(_cancelCalled);

        // Pointer is dragged upwards causing a scroll, splash would be canceled.
        TestGesture gesture2 = tester.StartGesture(
            tester.GetCenter(Find.Text("label2")),
            kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.PressTimeout);
        gesture2.MoveBy(new Offset(0.0, -200.0));
        gesture2.Up();
        Assert.False(_confirmCalled);
        Assert.False(_cancelCalled);
    }

    private sealed class TestInkSplash(
        MaterialInkController controller,
        RenderBox referenceBox,
        TextDirection textDirection,
        Color color,
        Offset? position,
        bool containedInkWell,
        RectCallback? rectCallback,
        BorderRadius? borderRadius,
        ShapeBorder? customBorder,
        double? radius,
        Action? onRemoved)
        : InkSplash(
            controller: controller,
            referenceBox: referenceBox,
            textDirection: textDirection,
            color: color,
            position: position,
            containedInkWell: containedInkWell,
            rectCallback: rectCallback,
            borderRadius: borderRadius,
            customBorder: customBorder,
            radius: radius,
            onRemoved: onRemoved)
    {
        public override void Confirm()
        {
            _confirmCalled = true;
            base.Confirm();
        }

        public override void Cancel()
        {
            _cancelCalled = true;
            base.Cancel();
        }
    }

    private sealed class TestInkSplashFactory : InteractiveInkFeatureFactory
    {
        public override InteractiveInkFeature Create(
            MaterialInkController controller,
            RenderBox referenceBox,
            Offset position,
            Color color,
            TextDirection textDirection,
            bool containedInkWell = false,
            RectCallback? rectCallback = null,
            BorderRadius? borderRadius = null,
            ShapeBorder? customBorder = null,
            double? radius = null,
            Action? onRemoved = null) => new TestInkSplash(
                controller,
                referenceBox,
                textDirection,
                color,
                position,
                containedInkWell,
                rectCallback,
                borderRadius,
                customBorder,
                radius,
                onRemoved);
    }
}
