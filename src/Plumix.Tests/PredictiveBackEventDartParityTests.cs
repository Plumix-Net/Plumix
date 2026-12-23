using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/services/predictive_back_event_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PredictiveBackEventDartParityTests
{
    [Fact(DisplayName = "fromMap can be created with valid Map - SwipeEdge.left")]
    public void FromMapCanBeCreatedWithValidMapSwipeEdgeLeft()
    {
        var @event = PredictiveBackEvent.FromMap(new Dictionary<string, object?>
        {
            ["touchOffset"] = new List<object?> { 0.0, 100.0 },
            ["progress"] = 0.0,
            ["swipeEdge"] = 0,
        });
        Assert.Equal(SwipeEdge.Left, @event.SwipeEdge);
        Assert.False(@event.IsButtonEvent);
    }

    [Fact(DisplayName = "fromMap can be created with valid Map - SwipeEdge.right")]
    public void FromMapCanBeCreatedWithValidMapSwipeEdgeRight()
    {
        var @event = PredictiveBackEvent.FromMap(new Dictionary<string, object?>
        {
            ["touchOffset"] = new List<object?> { 0.0, 100.0 },
            ["progress"] = 0.0,
            ["swipeEdge"] = 1,
        });
        Assert.Equal(SwipeEdge.Right, @event.SwipeEdge);
        Assert.False(@event.IsButtonEvent);
    }

    [Fact(DisplayName = "fromMap can be created with valid Map - isButtonEvent zero position")]
    public void FromMapCanBeCreatedWithValidMapIsButtonEventZeroPosition()
    {
        var @event = PredictiveBackEvent.FromMap(new Dictionary<string, object?>
        {
            ["touchOffset"] = new List<object?> { 0.0, 0.0 },
            ["progress"] = 0.0,
            ["swipeEdge"] = 1,
        });
        Assert.True(@event.IsButtonEvent);
    }

    [Fact(DisplayName = "fromMap can be created with valid Map - isButtonEvent null position")]
    public void FromMapCanBeCreatedWithValidMapIsButtonEventNullPosition()
    {
        var @event = PredictiveBackEvent.FromMap(new Dictionary<string, object?>
        {
            ["touchOffset"] = null,
            ["progress"] = 0.0,
            ["swipeEdge"] = 1,
        });
        Assert.True(@event.IsButtonEvent);
    }

    [DebugOnlyFact(DisplayName = "fromMap throws when given invalid progress")]
    public void FromMapThrowsWhenGivenInvalidProgress()
    {
        Assert.ThrowsAny<AssertionError>(() => PredictiveBackEvent.FromMap(new Dictionary<string, object?>
        {
            ["touchOffset"] = new List<object?> { 0.0, 100.0 },
            ["progress"] = 2.0,
            ["swipeEdge"] = 1,
        }));
    }

    [Fact(DisplayName = "fromMap throws when given invalid swipeEdge")]
    public void FromMapThrowsWhenGivenInvalidSwipeEdge()
    {
        Assert.ThrowsAny<ArgumentOutOfRangeException>(
            () => PredictiveBackEvent.FromMap(new Dictionary<string, object?>
            {
                ["touchOffset"] = new List<object?> { 0.0, 100.0 },
                ["progress"] = 0.0,
                ["swipeEdge"] = 2,
            }));
    }

    [Fact(DisplayName = "equality when created with the same parameters")]
    public void EqualityWhenCreatedWithTheSameParameters()
    {
        var eventA = PredictiveBackEvent.FromMap(new Dictionary<string, object?>
        {
            ["touchOffset"] = new List<object?> { 0.0, 100.0 },
            ["progress"] = 0.0,
            ["swipeEdge"] = 0,
        });
        var eventB = PredictiveBackEvent.FromMap(new Dictionary<string, object?>
        {
            ["touchOffset"] = new List<object?> { 0.0, 100.0 },
            ["progress"] = 0.0,
            ["swipeEdge"] = 0,
        });
        Assert.Equal(eventB, eventA);
        Assert.Equal(eventB.GetHashCode(), eventA.GetHashCode());
        Assert.Equal(eventB.ToString(), eventA.ToString());
    }

    [Fact(DisplayName = "when created with different parameters")]
    public void WhenCreatedWithDifferentParameters()
    {
        var eventA = PredictiveBackEvent.FromMap(new Dictionary<string, object?>
        {
            ["touchOffset"] = new List<object?> { 0.0, 100.0 },
            ["progress"] = 0.0,
            ["swipeEdge"] = 0,
        });
        var eventB = PredictiveBackEvent.FromMap(new Dictionary<string, object?>
        {
            ["touchOffset"] = new List<object?> { 1.0, 100.0 },
            ["progress"] = 0.0,
            ["swipeEdge"] = 0,
        });
        Assert.NotEqual(eventB, eventA);
        Assert.NotEqual(eventB.GetHashCode(), eventA.GetHashCode());
        Assert.NotEqual(eventB.ToString(), eventA.ToString());
    }
}
