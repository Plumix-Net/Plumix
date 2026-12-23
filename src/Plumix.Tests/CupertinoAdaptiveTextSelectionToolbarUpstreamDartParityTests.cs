using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/adaptive_text_selection_toolbar_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoAdaptiveTextSelectionToolbarUpstreamDartParityTests : UpstreamDartTestBase
{
    private MockClipboard _mockClipboard = null!;

    private void SetUp1()
    {
        _mockClipboard = new MockClipboard();
        AddTearDown(_mockClipboard.Dispose);
        // Fill the clipboard so that the Paste option is available in the text
        // selection menu.
        Clipboard.SetData(new ClipboardData("Clipboard data"));
    }

    [Theory(DisplayName = "Builds the correct button per-platform")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void BuildsTheCorrectButtonPerPlatform(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        string buttonText = "Click me";

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new Builder(builder: context =>
        {
            return new Column(children: CupertinoAdaptiveTextSelectionToolbar.GetAdaptiveButtons(
                context,
                [new ContextMenuButtonItem(label: buttonText, onPressed: () => { })]).ToList());
        }))));

        Finds.OneWidget(Find.Text(buttonText));

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.IOS:
                Finds.OneWidget(Find.ByType<CupertinoTextSelectionToolbarButton>());
                Finds.Nothing(Find.ByType<CupertinoDesktopTextSelectionToolbarButton>());
                break;
            case TargetPlatform.MacOS:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                Finds.Nothing(Find.ByType<CupertinoTextSelectionToolbarButton>());
                Finds.OneWidget(Find.ByType<CupertinoDesktopTextSelectionToolbarButton>());
                break;
        }
    }

    [Theory(DisplayName = "Builds empty toolbar when children and buttonItems are null")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void BuildsEmptyToolbarWhenChildrenAndButtonItemsAreNull(TargetPlatform platform)
    {
        SetUp1();
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoAdaptiveTextSelectionToolbar(
            anchors: new TextSelectionToolbarAnchors(PrimaryAnchor: Offset.Zero),
            children: null))));

        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoAdaptiveTextSelectionToolbar>()));
        Assert.Null(tester.TakeException());
    }
}
