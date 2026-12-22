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

// Dart parity source: material_ui/test/text_field_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class TextFieldMouseCursorDartParityTests : TextFieldDartTestBase
{
    [DebugOnlyFact(DisplayName = "TextField changes mouse cursor when hovered")]
    public void TextFieldChangesMouseCursorWhenHovered()
    {
        FrameworkDartTester tester = Tester;
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new TextField(
                            mouseCursor: SystemMouseCursors.Grab,
                            decoration: new InputDecoration(
                                // Add an icon so that the left edge is not the text area
                                icon: new Icon(Icons.Person)))))));

        // Center, which is within the text area
        Offset center = tester.GetCenter(Find.ByType<TextField>());
        // Top left, which is not the text area
        Offset edge = tester.GetTopLeft(Find.ByType<TextField>()) + new Offset(1, 1);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: center);

        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Grab,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test default cursor
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new TextField(decoration: new InputDecoration(icon: new Icon(Icons.Person)))))));

        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        gesture.MoveTo(edge);
        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        gesture.MoveTo(center);

        // Test default cursor when disabled
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new TextField(
                            enabled: false,
                            decoration: new InputDecoration(icon: new Icon(Icons.Person)))))));

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        gesture.MoveTo(edge);
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        gesture.MoveTo(center);
    }

    [DebugOnlyFact(DisplayName = "TextField icons change mouse cursor when hovered")]
    public void TextFieldIconsChangeMouseCursorWhenHovered()
    {
        FrameworkDartTester tester = Tester;
        // Test default cursor in icons area.
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new TextField(
                            decoration: new InputDecoration(
                                icon: new Icon(Icons.Label),
                                prefixIcon: new Icon(Icons.Cabin),
                                suffixIcon: new Icon(Icons.Person)))))));

        // Center, which is within the text area
        Offset center = tester.GetCenter(Find.ByType<TextField>());
        // The Icon area
        Offset iconArea = tester.GetCenter(Find.ByIcon(Icons.Label));
        // The prefix Icon area
        Offset prefixIconArea = tester.GetCenter(Find.ByIcon(Icons.Cabin));
        // The suffix Icon area
        Offset suffixIconArea = tester.GetCenter(Find.ByIcon(Icons.Person));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: center);

        tester.Pump();

        gesture.MoveTo(center);
        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        gesture.MoveTo(iconArea);
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        gesture.MoveTo(prefixIconArea);
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        gesture.MoveTo(suffixIconArea);
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        gesture.MoveTo(center);

        // Test click cursor in icons area for buttons.
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new TextField(
                            decoration: new InputDecoration(
                                icon: new IconButton(
                                    icon: new Icon(Icons.Label),
                                    onPressed: () =>
                                    {
                                    }),
                                prefixIcon: new IconButton(
                                    icon: new Icon(Icons.Cabin),
                                    onPressed: () =>
                                    {
                                    }),
                                suffixIcon: new IconButton(
                                    icon: new Icon(Icons.Person),
                                    onPressed: () =>
                                    {
                                    })))))));

        tester.Pump();

        gesture.MoveTo(center);
        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        gesture.MoveTo(iconArea);
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        gesture.MoveTo(prefixIconArea);
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        gesture.MoveTo(suffixIconArea);
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [DebugOnlyTheory(DisplayName = "Text selection menu does not change mouse cursor when hovered")]
    [MemberData(nameof(TargetPlatformVariant.DesktopData), MemberType = typeof(TargetPlatformVariant))]
    public void TextSelectionMenuDoesNotChangeMouseCursorWhenHovered(TargetPlatform platform)
    {
        SetPlatform(platform);
        FrameworkDartTester tester = Tester;
        TextEditingController controller = NewTextEditingController(text: "Atwater Peel Sherbrooke Bonaventure");
        tester.PumpWidget(
            new MaterialApp(
                home: new MaterialWidget(
                    child: new MouseRegion(
                        cursor: SystemMouseCursors.Forbidden,
                        child: new TextField(controller: controller)))));

        Finds.Nothing(Find.Text("Copy"));

        TestGesture gesture = tester.StartGesture(
            TextOffsetToPosition(tester, 3),
            kind: PointerDeviceKind.Mouse,
            buttons: PointerButtons.Secondary);
        tester.Pump();
        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        Finds.OneWidget(Find.Text("Paste"));

        gesture.MoveTo(tester.GetCenter(Find.Text("Paste")));
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }
}
