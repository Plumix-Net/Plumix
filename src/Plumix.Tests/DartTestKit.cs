using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// C#-only test infrastructure: what the transliterated Flutter tests need on top of `FrameworkDartTester`. The other
// parts of `DartTestKit` are ports of the helper libraries in flutter/packages/flutter/test.

/// <summary>The top-level declarations of Flutter's test helper libraries; import with <c>using static</c>.</summary>
internal static partial class DartTestKit
{
    /// <summary>Dart's <c>await tester.runAsync(callback)</c>: the callback runs outside the fake clock.</summary>
    public static void RunAsync(this FrameworkDartTester tester, Action callback)
    {
        callback();
        tester.RunAsync();
    }

    /// <inheritdoc cref="RunAsync(FrameworkDartTester, Action)"/>
    public static T RunAsync<T>(this FrameworkDartTester tester, Func<T> callback)
    {
        T result = callback();
        tester.RunAsync();
        return result;
    }

    /// <inheritdoc cref="RunAsync(FrameworkDartTester, Action)"/>
    public static T RunAsync<T>(this FrameworkDartTester tester, Func<Task<T>> callback)
    {
        Task<T> task = callback();
        EventLoopPump.SpinUntil(() =>
        {
            tester.RunAsync();
            return task.IsCompleted;
        });
        return task.GetAwaiter().GetResult();
    }

    /// <inheritdoc cref="DartImageData.AnimatedGif"/>
    public static byte[] KAnimatedGif => DartImageData.AnimatedGif;

    /// <inheritdoc cref="DartImageData.TransparentImage"/>
    public static byte[] KTransparentImage => DartImageData.TransparentImage;

    /// <inheritdoc cref="DartImageData.BlueSquarePng"/>
    public static byte[] KBlueSquarePng => DartImageData.BlueSquarePng;

    /// <inheritdoc cref="TestImageData.BlueRectPng"/>
    public static byte[] KBlueRectPng => TestImageData.BlueRectPng;

    /// <summary>flutter_test's <c>createTestImage</c>; <paramref name="cache"/> has nothing to speed up here.</summary>
    public static RasterImage CreateTestImage(int width = 1, int height = 1, bool cache = true) =>
        DartTestImageProvider.CreateTestImage(width, height);

    /// <summary>rendering_tester.dart's <c>TestClipPaintingContext</c>: records the clip, paints nothing.</summary>
    public sealed class TestClipPaintingContext() : PaintingContext(new OffsetLayer(), default)
    {
        public Clip ClipBehavior { get; private set; } = Clip.None;

        public override ClipRectLayer? PushClipRect(
            bool needsCompositing,
            Offset offset,
            Rect clipRect,
            PaintingContextCallback painter,
            Clip clipBehavior = Clip.HardEdge,
            ClipRectLayer? oldLayer = null)
        {
            ClipBehavior = clipBehavior;
            return null;
        }

        public void Dispose()
        {
        }
    }
}
