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

// Dart parity source: flutter/packages/flutter/test/foundation/debug_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class FoundationDebugUpstreamDartParityTests : UpstreamDartTestBase
{
    private DebugPrintCallback _originalDebugPrintCallback = null!;

    private System.Text.StringBuilder _printBuffer = null!;

    private void DebugInstrumentActionSetUp()
    {
        FoundationDebug.DebugInstrumentationEnabled = true;
        _printBuffer = new System.Text.StringBuilder();
        _originalDebugPrintCallback = Print.DebugPrint;
        Print.DebugPrint = (message, wrapWidth) => _printBuffer.Append(message).Append('\n');
    }

    private void DebugInstrumentActionTearDown()
    {
        FoundationDebug.DebugInstrumentationEnabled = false;
        Print.DebugPrint = _originalDebugPrintCallback;
    }

    [DebugOnlyFact(DisplayName = "debugInstrumentAction works with non-failing actions")]
    public void WorksWithNonFailingActions()
    {
        DebugInstrumentActionSetUp();
        try
        {
            int result = Await(FoundationDebug.DebugInstrumentAction<int>(
                "no-op",
                () =>
                {
                    Print.DebugPrint("action()");
                    return Task.FromResult(1);
                }));
            Assert.Equal(1, result);
            Assert.Matches(
                new System.Text.RegularExpressions.Regex(
                    "^action\\(\\)\n" + "Action \"no-op\" took .+$",
                    System.Text.RegularExpressions.RegexOptions.Multiline),
                _printBuffer.ToString());
        }
        finally
        {
            DebugInstrumentActionTearDown();
        }
    }

    [DebugOnlyFact(DisplayName = "debugInstrumentAction returns failing future if action throws")]
    public void ReturnsFailingFutureIfActionThrows()
    {
        DebugInstrumentActionSetUp();
        try
        {
            Assert.ThrowsAny<Exception>(() => Await(FoundationDebug.DebugInstrumentAction<object?>(
                "throws",
                async () =>
                {
                    await Task.Yield();
                    throw new Exception("Error");
                })));
            Assert.Matches("^Action \"throws\" took .+", _printBuffer.ToString());
        }
        finally
        {
            DebugInstrumentActionTearDown();
        }
    }

    private ObjectEvent? _dispatchedEvent;

    private readonly object _object = Enumerable.Repeat(0, 1).ToList();

    private void Listener(ObjectEvent @event)
    {
        Assert.Null(_dispatchedEvent);
        _dispatchedEvent = @event;
    }

    private void MemoryAllocationsSetUp()
    {
        _dispatchedEvent = null;
        FlutterMemoryAllocations.Instance.AddListener(Listener);
    }

    private void MemoryAllocationsTearDown()
    {
        FlutterMemoryAllocations.Instance.RemoveListener(Listener);
    }

    [Fact(DisplayName = "Memory allocations debugMaybeDispatchCreated")]
    public void DebugMaybeDispatchCreated()
    {
        MemoryAllocationsSetUp();
        try
        {
            FoundationDebug.DebugMaybeDispatchCreated("library", "class", _object);

            if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
            {
                var theEvent = _dispatchedEvent;

                if (theEvent is not ObjectCreated)
                {
                    Assert.Fail("Expected ObjectCreated event");
                }

                Assert.Equal(_object, ((ObjectCreated)theEvent!).Object);
                Assert.Equal("package:flutter/library.dart", ((ObjectCreated)theEvent!).Library);
                Assert.Equal("class", ((ObjectCreated)theEvent!).ClassName);
            }
            else
            {
                Assert.Null(_dispatchedEvent);
            }
        }
        finally
        {
            MemoryAllocationsTearDown();
        }
    }

    [Fact(DisplayName = "Memory allocations debugMaybeDispatchDisposed")]
    public void DebugMaybeDispatchDisposed()
    {
        MemoryAllocationsSetUp();
        try
        {
            FoundationDebug.DebugMaybeDispatchDisposed(_object);

            if (FlutterMemoryAllocations.KFlutterMemoryAllocationsEnabled)
            {
                var theEvent = _dispatchedEvent;

                if (theEvent is not ObjectDisposed)
                {
                    Assert.Fail("Expected ObjectDisposed event");
                }

                Assert.Equal(_object, ((ObjectDisposed)theEvent!).Object);
            }
            else
            {
                Assert.Null(_dispatchedEvent);
            }
        }
        finally
        {
            MemoryAllocationsTearDown();
        }
    }
}
