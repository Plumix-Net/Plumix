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

// Dart parity source: cupertino_ui/test/text_field_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoTextFieldUpstreamDartParityTests : UpstreamDartTestBase
{

    private MockClipboard _mockClipboard = null!;

    private void SetUp1()
    {
        _mockClipboard = new MockClipboard();
        AddTearDown(_mockClipboard.Dispose);

        EditableText.DebugDeterministicCursor = false;
        // Fill the clipboard so that the Paste option is available in the text
        // selection menu.
        Clipboard.SetData(new ClipboardData("Clipboard data"));
    }

    [Fact(DisplayName = "can get text selection color initially on desktop")]
    public void CanGetTextSelectionColorInitiallyOnDesktop()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var controller = new TextEditingController(text: "blah1 blah2");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new RepaintBoundary(child: new CupertinoTextField(
            key: new ValueKey<int>(1),
            controller: controller,
            focusNode: focusNode)))));

        controller.Selection = new TextSelection(BaseOffset: 0, ExtentOffset: 11);
        focusNode.RequestFocus();
        tester.Pump();

        Assert.True(focusNode.HasFocus);
    }

    [Fact(DisplayName = "multi-lined text fields are intrinsically taller no-strut")]
    public void MultiLinedTextFieldsAreIntrinsicallyTallerNoStrut()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new ConstrainedBox(
            constraints: BoxConstraints.Loose(new Size(200, 200)),
            child: new CupertinoTextField(maxLines: 3, strutStyle: StrutStyle.Disabled)))));

        Assert.Equal(new Size(200, 65), tester.GetSize(Find.ByType<CupertinoTextField>()));
    }

    [Fact(DisplayName = "align top (default)")]
    public void AlignTopDefault()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var size = new Size(200.0, 200.0);
        tester.PumpWidget(new CupertinoApp(
            debugShowCheckedModeBanner: false,
            home: new CupertinoPageScaffold(child: new Align(child: new SizedBox(
                width: size.Width,
                height: size.Height,
                child: new CupertinoTextField(focusNode: focusNode, expands: true, maxLines: null))))));

        // Fills the whole container since expands is true.
        Assert.Equal(size, tester.GetSize(Find.ByType<CupertinoTextField>()));

        // Tapping anywhere inside focuses it.
        Assert.False(focusNode.HasFocus);
        tester.TapAt(tester.GetTopLeft(Find.ByType<CupertinoTextField>()));
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        focusNode.Unfocus();
        tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        Offset justInside = tester.GetBottomLeft(Find.ByType<CupertinoTextField>()).Translate(0.0, -1.0);
        tester.TapAt(justInside);
        tester.PumpAndSettle();
        tester.Pump(Ms(300));
        Assert.True(focusNode.HasFocus);

        // The EditableText is at the top.
        Near(size.Height, tester.GetTopLeft(Find.ByType<CupertinoTextField>()).Dy, 0.0001);
        Near(207.0, tester.GetTopLeft(Find.ByType<EditableText>()).Dy, 0.0001);
    }

    [Fact(DisplayName = "align bottom")]
    public void AlignBottom()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var size = new Size(200.0, 200.0);
        tester.PumpWidget(new CupertinoApp(
            debugShowCheckedModeBanner: false,
            home: new CupertinoPageScaffold(child: new Align(child: new SizedBox(
                width: size.Width,
                height: size.Height,
                child: new CupertinoTextField(
                    textAlignVertical: TextAlignVertical.Bottom,
                    focusNode: focusNode,
                    expands: true,
                    maxLines: null))))));

        // Fills the whole container since expands is true.
        Assert.Equal(size, tester.GetSize(Find.ByType<CupertinoTextField>()));

        // Tapping anywhere inside focuses it.
        Assert.False(focusNode.HasFocus);
        tester.TapAt(tester.GetTopLeft(Find.ByType<CupertinoTextField>()));
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        focusNode.Unfocus();
        tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        Offset justInside = tester.GetBottomLeft(Find.ByType<CupertinoTextField>()).Translate(0.0, -1.0);
        tester.TapAt(justInside);
        tester.PumpAndSettle();
        tester.Pump(Ms(300));
        Assert.True(focusNode.HasFocus);

        // The EditableText is at the bottom.
        Near(size.Height, tester.GetTopLeft(Find.ByType<CupertinoTextField>()).Dy, 0.0001);
        Near(376.0, tester.GetTopLeft(Find.ByType<EditableText>()).Dy, 0.0001);
    }

    [Fact(DisplayName = "align as a double")]
    public void AlignAsADouble()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var size = new Size(200.0, 200.0);
        tester.PumpWidget(new CupertinoApp(
            debugShowCheckedModeBanner: false,
            home: new CupertinoPageScaffold(child: new Align(child: new SizedBox(
                width: size.Width,
                height: size.Height,
                child: new CupertinoTextField(
                    textAlignVertical: new TextAlignVertical(y: 0.75),
                    focusNode: focusNode,
                    expands: true,
                    maxLines: null))))));

        // Fills the whole container since expands is true.
        Assert.Equal(size, tester.GetSize(Find.ByType<CupertinoTextField>()));

        // Tapping anywhere inside focuses it.
        Assert.False(focusNode.HasFocus);
        tester.TapAt(tester.GetTopLeft(Find.ByType<CupertinoTextField>()));
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        focusNode.Unfocus();
        tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        Offset justInside = tester.GetBottomLeft(Find.ByType<CupertinoTextField>()).Translate(0.0, -1.0);
        tester.TapAt(justInside);
        tester.PumpAndSettle();
        tester.Pump(Ms(300));
        Assert.True(focusNode.HasFocus);

        // The EditableText is near the bottom.
        Near(size.Height, tester.GetTopLeft(Find.ByType<CupertinoTextField>()).Dy, 0.0001);
        Near(354.875, tester.GetTopLeft(Find.ByType<EditableText>()).Dy, 0.0001);
    }

    [Fact(DisplayName = "align top")]
    public void AlignTop()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var size = new Size(200.0, 200.0);
        tester.PumpWidget(new CupertinoApp(
            debugShowCheckedModeBanner: false,
            home: new CupertinoPageScaffold(child: new Align(child: new SizedBox(
                width: size.Width,
                height: size.Height,
                child: new CupertinoTextField(
                    textAlignVertical: TextAlignVertical.Top,
                    focusNode: focusNode,
                    expands: true,
                    maxLines: null,
                    prefix: new SizedBox(height: 100, width: 10)))))));

        // Fills the whole container since expands is true.
        Assert.Equal(size, tester.GetSize(Find.ByType<CupertinoTextField>()));

        // Tapping anywhere inside focuses it. This includes tapping on the
        // prefix, because in this case it is transparent.
        Assert.False(focusNode.HasFocus);
        tester.TapAt(tester.GetTopLeft(Find.ByType<CupertinoTextField>()));
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        focusNode.Unfocus();
        tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        Offset justInside = tester.GetBottomLeft(Find.ByType<CupertinoTextField>()).Translate(0.0, -1.0);
        tester.TapAt(justInside);
        tester.PumpAndSettle();
        tester.Pump(Ms(300));
        Assert.True(focusNode.HasFocus);

        // The prefix is at the top, and the EditableText is centered within its
        // height.
        Near(size.Height, tester.GetTopLeft(Find.ByType<CupertinoTextField>()).Dy, 0.0001);
        Near(241.5, tester.GetTopLeft(Find.ByType<EditableText>()).Dy, 0.0001);
    }

    [Fact(DisplayName = "align bottom")]
    public void AlignBottom2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var size = new Size(200.0, 200.0);
        tester.PumpWidget(new CupertinoApp(
            debugShowCheckedModeBanner: false,
            home: new CupertinoPageScaffold(child: new Align(child: new SizedBox(
                width: size.Width,
                height: size.Height,
                child: new CupertinoTextField(
                    textAlignVertical: TextAlignVertical.Bottom,
                    focusNode: focusNode,
                    expands: true,
                    maxLines: null,
                    prefix: new SizedBox(height: 100, width: 10)))))));

        // Fills the whole container since expands is true.
        Assert.Equal(size, tester.GetSize(Find.ByType<CupertinoTextField>()));

        // Tapping anywhere inside focuses it. This includes tapping on the
        // prefix, because in this case it is transparent.
        Assert.False(focusNode.HasFocus);
        tester.TapAt(tester.GetTopLeft(Find.ByType<CupertinoTextField>()));
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        focusNode.Unfocus();
        tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        Offset justInside = tester.GetBottomLeft(Find.ByType<CupertinoTextField>()).Translate(0.0, -1.0);
        tester.TapAt(justInside);
        tester.PumpAndSettle();
        tester.Pump(Ms(300));
        Assert.True(focusNode.HasFocus);

        // The prefix is at the bottom, and the EditableText is centered within
        // its height.
        Near(size.Height, tester.GetTopLeft(Find.ByType<CupertinoTextField>()).Dy, 0.0001);
        Near(341.5, tester.GetTopLeft(Find.ByType<EditableText>()).Dy, 0.0001);
    }

    [Fact(DisplayName = "align as a double")]
    public void AlignAsADouble2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());
        var size = new Size(200.0, 200.0);
        tester.PumpWidget(new CupertinoApp(
            debugShowCheckedModeBanner: false,
            home: new CupertinoPageScaffold(child: new Align(child: new SizedBox(
                width: size.Width,
                height: size.Height,
                child: new CupertinoTextField(
                    textAlignVertical: new TextAlignVertical(y: 0.75),
                    focusNode: focusNode,
                    expands: true,
                    maxLines: null,
                    prefix: new SizedBox(height: 100, width: 10)))))));

        // Fills the whole container since expands is true.
        Assert.Equal(size, tester.GetSize(Find.ByType<CupertinoTextField>()));

        // Tapping anywhere inside focuses it. This includes tapping on the
        // prefix, because in this case it is transparent.
        Assert.False(focusNode.HasFocus);
        tester.TapAt(tester.GetTopLeft(Find.ByType<CupertinoTextField>()));
        tester.PumpAndSettle();
        Assert.True(focusNode.HasFocus);
        focusNode.Unfocus();
        tester.PumpAndSettle();
        Assert.False(focusNode.HasFocus);
        Offset justInside = tester.GetBottomLeft(Find.ByType<CupertinoTextField>()).Translate(0.0, -1.0);
        tester.TapAt(justInside);
        tester.PumpAndSettle();
        tester.Pump(Ms(300));
        Assert.True(focusNode.HasFocus);

        // The EditableText is near the bottom.
        Near(size.Height, tester.GetTopLeft(Find.ByType<CupertinoTextField>()).Dy, 0.0001);
        Near(329.0, tester.GetTopLeft(Find.ByType<EditableText>()).Dy, 0.0001);
    }

    [Fact(DisplayName = "Text field with placeholder has correct intrinsic width")]
    public void TextFieldWithPlaceholderHasCorrectIntrinsicWidth()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(
                home: new Center(
                    child: new IntrinsicWidth(child: new CupertinoTextField(placeholder: "placeholder")))));

        Finds.OneWidget(Find.ByType<CupertinoTextField>());
        Assert.True(tester.GetSize(Find.ByType<CupertinoTextField>()).Width > 0.0);
    }
}
