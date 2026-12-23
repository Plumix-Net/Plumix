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

// Dart parity source: flutter/packages/flutter/test/foundation/observer_list_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ObserverListUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ObserverList")]
    public void ObserverListTest()
    {
        var list = new ObserverList<int>();
        for (int i = 0; i < 10; ++i)
        {
            list.Add(i);
        }
        IEnumerator<int> iterator = list.GetEnumerator();
        for (int i = 0; i < 10 && iterator.MoveNext(); ++i)
        {
            Assert.Equal(i, iterator.Current);
        }
        for (int i = 9; i >= 0; --i)
        {
            Assert.True(list.Remove(i));
            iterator = list.GetEnumerator();
            for (int j = 0; j < i && iterator.MoveNext(); ++j)
            {
                Assert.Equal(j, iterator.Current);
            }
        }
    }

    [Fact(DisplayName = "HashedObserverList")]
    public void HashedObserverListTest()
    {
        var list = new HashedObserverList<int>();
        for (int i = 0; i < 10; ++i)
        {
            list.Add(i);
        }
        IEnumerator<int> iterator = list.GetEnumerator();
        for (int i = 0; i < 10 && iterator.MoveNext(); ++i)
        {
            Assert.Equal(i, iterator.Current);
        }
        for (int i = 9; i >= 0; --i)
        {
            Assert.True(list.Remove(i));
            iterator = list.GetEnumerator();
            for (int j = 0; j < i && iterator.MoveNext(); ++j)
            {
                Assert.Equal(j, iterator.Current);
            }
        }
        list.Add(0);
        for (int i = 0; i < 10; ++i)
        {
            list.Add(1);
        }
        list.Add(2);
        iterator = list.GetEnumerator();
        for (int i = 0; iterator.MoveNext(); ++i)
        {
            Assert.Equal(i, iterator.Current);
            Assert.True(i < 3);
        }
        for (int i = 2; i >= 0; --i)
        {
            Assert.True(list.Remove(i));
            iterator = list.GetEnumerator();
            for (int j = 0; iterator.MoveNext(); ++j)
            {
                Assert.Equal(i != 0 ? j : 1, iterator.Current);
                Assert.True(j < 3);
            }
        }
        iterator = list.GetEnumerator();
        for (int j = 0; iterator.MoveNext(); ++j)
        {
            Assert.Equal(1, iterator.Current);
            Assert.Equal(0, j);
        }
        Assert.False(list.IsEmpty);
        iterator = list.GetEnumerator();
        iterator.MoveNext();
        Assert.Equal(1, iterator.Current);
        for (int i = 0; i < 9; ++i)
        {
            Assert.True(list.Remove(1));
        }
        Assert.True(list.IsEmpty);
    }
}
