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

// Dart parity source: flutter/packages/flutter/test/foundation/double_precision_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DoublePrecisionUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "debugFormatDouble formats doubles")]
    public void DebugFormatDoubleFormatsDoubles()
    {
        Assert.Equal("1.0", FoundationDebug.DebugFormatDouble(1.0));
        Assert.Equal("1.1", FoundationDebug.DebugFormatDouble(1.1));
        Assert.Equal("null", FoundationDebug.DebugFormatDouble(null));
    }

    [Fact(DisplayName = "debugDoublePrecision can control double precision")]
    public void DebugDoublePrecisionCanControlDoublePrecision()
    {
        FoundationDebug.DebugDoublePrecision = 3;
        Assert.Equal("1.00", FoundationDebug.DebugFormatDouble(1.0));
        FoundationDebug.DebugDoublePrecision = null;
    }
}
