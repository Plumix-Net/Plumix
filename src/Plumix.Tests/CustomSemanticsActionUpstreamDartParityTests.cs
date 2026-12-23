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

// Dart parity source: flutter/packages/flutter/test/semantics/custom_semantics_action_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CustomSemanticsActionUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "CustomSemanticsAction is provided a canonical id based on the label")]
    public void IsProvidedACanonicalIdBasedOnTheLabel()
    {
        var action1 = new CustomSemanticsAction(label: Nonconst("test"));
        var action2 = new CustomSemanticsAction(label: Nonconst("test"));
        var action3 = new CustomSemanticsAction(label: Nonconst("not test"));
        int id1 = CustomSemanticsAction.GetIdentifier(action1);
        int id2 = CustomSemanticsAction.GetIdentifier(action2);
        int id3 = CustomSemanticsAction.GetIdentifier(action3);

        Assert.Equal(id2, id1);
        Assert.NotEqual(id3, id2);
        Assert.Equal(action1, CustomSemanticsAction.GetAction(id1));
        Assert.Equal(action1, CustomSemanticsAction.GetAction(id2));
        Assert.Equal(action3, CustomSemanticsAction.GetAction(id3));
    }

    private static T Nonconst<T>(T value) => value;
}
