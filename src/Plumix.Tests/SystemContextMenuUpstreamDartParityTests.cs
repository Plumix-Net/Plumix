using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/system_context_menu_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SystemContextMenuUpstreamDartParityTests
{
    [Fact(DisplayName = "can get the IOSSystemContextMenuItemData representation of an IOSSystemContextMenuItemCopy")]
    public void CanGetTheIOSSystemContextMenuItemDataRepresentationOfAnIOSSystemContextMenuItemC()
    {
        var item = new IOSSystemContextMenuItemCopy();
        WidgetsLocalizations localizations = new DefaultWidgetsLocalizations();
        Assert.Equal(new IOSSystemContextMenuItemDataCopy(), item.GetData(localizations));
    }

    [Fact(DisplayName = "can get the IOSSystemContextMenuItemData representation of an IOSSystemContextMenuItemCut")]
    public void CanGetTheIOSSystemContextMenuItemDataRepresentationOfAnIOSSystemContextMenuItemC2()
    {
        var item = new IOSSystemContextMenuItemCut();
        WidgetsLocalizations localizations = new DefaultWidgetsLocalizations();
        Assert.Equal(new IOSSystemContextMenuItemDataCut(), item.GetData(localizations));
    }

    [Fact(DisplayName = "can get the IOSSystemContextMenuItemData representation of an IOSSystemContextMenuItemPaste")]
    public void CanGetTheIOSSystemContextMenuItemDataRepresentationOfAnIOSSystemContextMenuItemP()
    {
        var item = new IOSSystemContextMenuItemPaste();
        WidgetsLocalizations localizations = new DefaultWidgetsLocalizations();
        Assert.Equal(new IOSSystemContextMenuItemDataPaste(), item.GetData(localizations));
    }

    [Fact(DisplayName =
        "can get the IOSSystemContextMenuItemData representation of an IOSSystemContextMenuItemSelectAll")]
    public void CanGetTheIOSSystemContextMenuItemDataRepresentationOfAnIOSSystemContextMenuItemS()
    {
        var item = new IOSSystemContextMenuItemSelectAll();
        WidgetsLocalizations localizations = new DefaultWidgetsLocalizations();
        Assert.Equal(new IOSSystemContextMenuItemDataSelectAll(), item.GetData(localizations));
    }

    [Fact(DisplayName = "can get the IOSSystemContextMenuItemData representation of an IOSSystemContextMenuItemLookUp")]
    public void CanGetTheIOSSystemContextMenuItemDataRepresentationOfAnIOSSystemContextMenuItemL()
    {
        var item = new IOSSystemContextMenuItemLookUp();
        WidgetsLocalizations localizations = new DefaultWidgetsLocalizations();
        Assert.Equal(
            new IOSSystemContextMenuItemDataLookUp(title: localizations.LookUpButtonLabel),
            item.GetData(localizations));
    }

    [Fact(DisplayName =
        "can get the IOSSystemContextMenuItemData representation of an IOSSystemContextMenuItemSearchWeb")]
    public void CanGetTheIOSSystemContextMenuItemDataRepresentationOfAnIOSSystemContextMenuItemS2()
    {
        var item = new IOSSystemContextMenuItemSearchWeb();
        WidgetsLocalizations localizations = new DefaultWidgetsLocalizations();
        Assert.Equal(
            new IOSSystemContextMenuItemDataSearchWeb(title: localizations.SearchWebButtonLabel),
            item.GetData(localizations));
    }

    [Fact(DisplayName = "can get the IOSSystemContextMenuItemData representation of an IOSSystemContextMenuItemShare")]
    public void CanGetTheIOSSystemContextMenuItemDataRepresentationOfAnIOSSystemContextMenuItemS3()
    {
        var item = new IOSSystemContextMenuItemShare();
        WidgetsLocalizations localizations = new DefaultWidgetsLocalizations();
        Assert.Equal(
            new IOSSystemContextMenuItemDataShare(title: localizations.ShareButtonLabel),
            item.GetData(localizations));
    }

    [Fact(DisplayName =
        "can get the IOSSystemContextMenuItemData representation of an IOSSystemContextMenuItemLiveText")]
    public void CanGetTheIOSSystemContextMenuItemDataRepresentationOfAnIOSSystemContextMenuItemL2()
    {
        var item = new IOSSystemContextMenuItemLiveText();
        WidgetsLocalizations localizations = new DefaultWidgetsLocalizations();
        IOSSystemContextMenuItemData data = item.GetData(localizations);
        Assert.IsAssignableFrom<IOSSystemContextMenuItemDataLiveText>(data);
    }

    [DebugOnlyFact(DisplayName = "IOSSystemContextMenuItemLookUp debugFillProperties")]
    public void IOSSystemContextMenuItemLookUpDebugFillProperties()
    {
        const string title = "my title";
        var item = new IOSSystemContextMenuItemLookUp(title: title);
        List<DiagnosticsNode> diagnosticsNodes = ((IDiagnosticable)item).ToDiagnosticsNode().GetProperties();
        Assert.Equal(1, diagnosticsNodes.Count);
        Assert.Equal("title", diagnosticsNodes[0].Name);
        Assert.Equal(title, diagnosticsNodes[0].Value);
    }

    [DebugOnlyFact(DisplayName = "IOSSystemContextMenuItemSearchWeb debugFillProperties")]
    public void IOSSystemContextMenuItemSearchWebDebugFillProperties()
    {
        const string title = "my title";
        var item = new IOSSystemContextMenuItemSearchWeb(title: title);
        List<DiagnosticsNode> diagnosticsNodes = ((IDiagnosticable)item).ToDiagnosticsNode().GetProperties();
        Assert.Equal(1, diagnosticsNodes.Count);
        Assert.Equal("title", diagnosticsNodes[0].Name);
        Assert.Equal(title, diagnosticsNodes[0].Value);
    }

    [DebugOnlyFact(DisplayName = "IOSSystemContextMenuItemShare debugFillProperties")]
    public void IOSSystemContextMenuItemShareDebugFillProperties()
    {
        const string title = "my title";
        var item = new IOSSystemContextMenuItemShare(title: title);
        List<DiagnosticsNode> diagnosticsNodes = ((IDiagnosticable)item).ToDiagnosticsNode().GetProperties();
        Assert.Equal(1, diagnosticsNodes.Count);
        Assert.Equal("title", diagnosticsNodes[0].Name);
        Assert.Equal(title, diagnosticsNodes[0].Value);
    }

    [Theory(DisplayName = "when supportsShowingSystemContextMenu is true and the platform is iOS, isSupported is true")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void WhenSupportsShowingSystemContextMenuIsTrueAndThePlatformIsIOSIsSupportedIsTrue(TargetPlatform platform)
    {
        using IDisposable variant = TargetPlatformVariant.Override(platform);
        using var tester = new FrameworkDartTester();
        var controller = new TextEditingController(text: "one two three");
        tester.AddTearDown(() => controller.Dispose());
        BuildContext buildContext = null!;
        tester.PumpWidget(BuildSystemContextMenuTestApp(
            supportsShowingSystemContextMenu: true,
            child: new Builder(builder: context =>
            {
                buildContext = context;
                return new TestTextField(
                    controller: controller,
                    contextMenuBuilder: (context, editableTextState) => SystemContextMenu.EditableText(
                        editableTextState: editableTextState));
            })));

        Assert.Equal(
            PlatformDefaults.TargetPlatform == TargetPlatform.IOS,
            SystemContextMenu.IsSupported(buildContext));
    }

    private static Widget BuildSystemContextMenuTestApp(Widget child, bool supportsShowingSystemContextMenu = false)
    {
        return new TestWidgetsApp(
            home: child,
            builder: (context, appChild) =>
            {
                MediaQueryData mediaQueryData = MediaQuery.MaybeOf(context)
                    ?? MediaQueryData.FromView(View.Of(context));
                return new MediaQuery(
                    data: mediaQueryData.CopyWith(supportsShowingSystemContextMenu: supportsShowingSystemContextMenu),
                    child: appChild ?? SizedBox.Shrink());
            });
    }
}
