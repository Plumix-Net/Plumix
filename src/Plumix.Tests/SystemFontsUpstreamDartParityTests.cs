using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/painting/system_fonts_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SystemFontsUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName =
        "Safe to query a RelayoutWhenSystemFontsChangeMixin for text layout after system fonts changes")]
    public void SafeToQueryARelayoutWhenSystemFontsChangeMixinForTextLayoutAfterSystemFontsChang()
    {
        using FrameworkDartTester tester = CreateTester();
        var child = new RenderCustomRelayoutWhenSystemFontsChange();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new WidgetToRenderBoxAdapter(renderBox: child)));
        Dictionary<string, object> data = new Dictionary<string, object>
        {
            ["type"] = "fontsChange",
        };
        tester.Binding.DefaultBinaryMessenger.HandlePlatformMessage(
            "flutter/system",
            SystemChannels.System.Codec.EncodeMessage(data),
            data => { });
        Assert.True(child.HasValidTextLayout);
    }

    // Dart mixins: RelayoutWhenSystemFontsChangeMixin
    private sealed class RenderCustomRelayoutWhenSystemFontsChange : RenderBox
    {
        public bool HasValidTextLayout { get; set; } = false;

        private readonly RelayoutWhenSystemFontsChangeMixin _systemFonts;

        public RenderCustomRelayoutWhenSystemFontsChange()
        {
            _systemFonts = new RelayoutWhenSystemFontsChangeMixin(this, SystemFontsDidChange);
        }

        protected override void OnAttach()
        {
            base.OnAttach();
            _systemFonts.OnAttach();
        }

        protected override void OnDetach()
        {
            _systemFonts.OnDetach();
            base.OnDetach();
        }

        private void SystemFontsDidChange()
        {
            _systemFonts.SystemFontsDidChange();
            HasValidTextLayout = false;
        }

        protected override void PerformLayout()
        {
            Size = Constraints.Biggest;
            HasValidTextLayout = true;
        }
    }
}
