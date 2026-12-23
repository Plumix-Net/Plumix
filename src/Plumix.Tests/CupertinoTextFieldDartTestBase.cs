using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

/// <summary>The helpers of cupertino_ui/test/text_field_test.dart its gesture and handle tests share.</summary>
public abstract class CupertinoTextFieldDartTestBase : CupertinoDartTestBase
{
    internal const string Atwater = "Atwater Peel Sherbrooke Bonaventure";

    private readonly MockClipboardPlatform _clipboard = new("Clipboard data");

    protected CupertinoTextFieldDartTestBase() => AddTearDown(_clipboard.Dispose);

    public static TheoryData<TargetPlatform> ApplePlatforms => new(TargetPlatform.IOS, TargetPlatform.MacOS);

    public static TheoryData<TargetPlatform> NonApplePlatforms => new(
        TargetPlatform.Android,
        TargetPlatform.Fuchsia,
        TargetPlatform.Linux,
        TargetPlatform.Windows);

    public static TheoryData<TargetPlatform> DesktopPlatforms =>
        new(TargetPlatform.Linux, TargetPlatform.MacOS, TargetPlatform.Windows);

    public static TheoryData<TargetPlatform> MobilePlatforms =>
        new(TargetPlatform.Android, TargetPlatform.Fuchsia, TargetPlatform.IOS);

    internal static TimeSpan DoubleTapTimeout => GestureConstants.DoubleTapTimeout;

    internal static Finder Field => Find.ByType<CupertinoTextField>();

    internal static bool IsIOS => PlatformDefaults.TargetPlatform == TargetPlatform.IOS;

    internal static bool IsApple => PlatformDefaults.TargetPlatform is TargetPlatform.IOS or TargetPlatform.MacOS;

    internal static bool IsMobile => PlatformDefaults.TargetPlatform
        is TargetPlatform.Android or TargetPlatform.Fuchsia or TargetPlatform.IOS;

    internal EditableText.EditableTextState EditableState =>
        Tester.State<EditableText.EditableTextState>(Find.ByType<EditableText>());

    internal Offset FieldStart => Tester.GetTopLeft(Field);

    internal TextEditingController NewController(string text = "") =>
        Track(new TextEditingController(text), value => value.Dispose());

    /// <summary><c>CupertinoApp(home: Center(child: CupertinoTextField(…)))</c>.</summary>
    internal TextEditingController PumpField(
        string text = Atwater,
        int? maxLines = 1,
        int? minLines = null,
        bool autofocus = false,
        double? fontSize = null,
        FocusNode? focusNode = null,
        ScrollController? scrollController = null,
        TextMagnifierConfiguration? magnifier = null,
        SpellCheckConfiguration? spellCheck = null,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start)
    {
        TextEditingController controller = NewController(text);
        Tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTextField(
            controller: controller,
            maxLines: maxLines,
            minLines: minLines,
            autofocus: autofocus,
            focusNode: focusNode,
            scrollController: scrollController,
            magnifierConfiguration: magnifier,
            spellCheckConfiguration: spellCheck,
            dragStartBehavior: dragStartBehavior,
            style: fontSize is null ? null : new TextStyle(FontSize: fontSize)))));
        Tester.Pump();
        return controller;
    }

    /// <summary>The tests that pump an empty field and then <c>enterText</c>.</summary>
    internal TextEditingController PumpFieldAndEnterText(
        string text,
        int? maxLines = 1,
        double? fontSize = null,
        TextMagnifierConfiguration? magnifier = null)
    {
        TextEditingController controller = PumpField(
            "",
            maxLines,
            fontSize: fontSize,
            magnifier: magnifier,
            dragStartBehavior: DragStartBehavior.Down);
        Tester.EnterText(Field, text);
        Tester.PumpAndSettle();
        Tester.Pump(Ms(200));
        return controller;
    }

    internal static void ExpectSelection(TextEditingController controller, int baseOffset, int extentOffset) =>
        Assert.Equal(
            (baseOffset, extentOffset),
            (controller.Selection.BaseOffset, controller.Selection.ExtentOffset));

    internal static void ExpectSelection(TextEditingController controller, int offset) =>
        ExpectSelection(controller, offset, offset);

    /// <summary>A down and an up of <paramref name="gesture"/>, with a pump after the down.</summary>
    internal void Click(TestGesture gesture, Offset at)
    {
        gesture.Down(at);
        Tester.Pump();
        gesture.Up();
    }

    internal TestGesture NewGesture(
        PointerDeviceKind kind = PointerDeviceKind.Touch,
        PointerButtons buttons = PointerButtons.Primary) => Tester.CreateGesture(kind, buttons);

    /// <summary>Drags from <paramref name="from"/> to <paramref name="to"/>, a pump after every step.</summary>
    internal void DragHandle(Offset from, params Offset[] to)
    {
        TestGesture gesture = StartGesture(from);
        Tester.Pump();
        foreach (Offset target in to)
        {
            gesture.MoveTo(target);
            Tester.Pump();
        }

        gesture.Up();
        Tester.Pump();
    }

    /// <summary>Dart's <c>globalize(renderEditable.getEndpointsForSelection(…))</c>.</summary>
    internal IReadOnlyList<Offset> Endpoints(TextSelection selection)
    {
        RenderEditable editable = FindRenderEditable();
        return editable.GetEndpointsForSelection(selection)
            .Select(point => editable.LocalToGlobal(point.Point))
            .ToList();
    }

    internal static void ExpectNoToolbar() => Finds.Nothing(Find.ByType<CupertinoButton>());

    private static void ExpectToolbar(params string[] labels)
    {
        Finds.NWidgets(Find.ByType<CupertinoButton>(), labels.Length);
        foreach (string label in labels)
        {
            Finds.OneWidget(Find.Text(label));
        }
    }

    internal static void ExpectToolbarForPartialSelection() => ExpectToolbar(PlatformDefaults.TargetPlatform switch
    {
        TargetPlatform.Android => ["Cut", "Copy", "Paste", "Share...", "Select All"],
        TargetPlatform.IOS => ["Cut", "Copy", "Paste", "Share...", "Look Up", "Search Web"],
        TargetPlatform.MacOS => ["Cut", "Copy", "Paste"],
        _ => ["Cut", "Copy", "Paste", "Select All"],
    });

    internal static void ExpectToolbarForFullSelection() => ExpectToolbar(PlatformDefaults.TargetPlatform switch
    {
        TargetPlatform.Android => ["Cut", "Copy", "Paste", "Share..."],
        TargetPlatform.IOS => ["Cut", "Copy", "Paste", "Share...", "Look Up", "Search Web"],
        _ => ["Cut", "Copy", "Paste"],
    });

    /// <summary>Upstream has a branch for android too, which none of its tests reaches.</summary>
    internal static void ExpectToolbarForCollapsedSelection() =>
        ExpectToolbar(IsIOS ? ["Paste", "Select All"] : ["Paste"]);
}
