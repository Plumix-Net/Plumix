namespace Plumix.Tests;

// Dart parity source: flutter/packages/flutter/test/image_data.dart

/// <summary>The small encoded images Flutter's own tests share.</summary>
internal static class DartImageData
{
    /// <summary>A 1x1 png.</summary>
    public static byte[] TransparentImage => Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAABmJLR0QA/wD/AP+gvaeTAAAACXBIWXMAAAsTAAALEwEAmpwY"
        + "AAAAB3RJTUUH5gMQFwcdLl4wmwAAAAtJREFUCNdjYAACAAAFAAHiJgWbAAAAAElFTkSuQmCC");

    /// <summary>A 50x50 png.</summary>
    public static byte[] BlueSquarePng => Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAADIAAAAyCAYAAAAeP4ixAAAASElEQVR42u3PMQ0AMAgAsGFjL/4tYQU08JLWQSN/9TsgRERE"
        + "REREREREREREREREREREREREREREREREREREREREREREREQ2BgNuaUcSjuqqAAAAAElFTkSuQmCC");

    /// <summary><c>kAnimatedGif</c>: three frames of one pixel.</summary>
    public static byte[] AnimatedGif => Convert.FromBase64String(
        "R0lGODlhAQABAKEDAAAA//8AAAD/AP///yH/C05FVFNDQVBFMi4wAwEAAAAh+QQACgD/ACwAAAAAAQABAAACAkwBACH5BAAKAP8A"
        + "LAAAAAABAAEAAAICVAEAIfkEAAoA/wAsAAAAAAEAAQAAAgJEAQA7");

    /// <summary>A 50x100 png.</summary>
    public static byte[] BluePortraitPng => Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAADIAAABkCAYAAADE6GNbAAAABHNCSVQICAgIfAhkiAAAAIxJREFUeJztzwENwDAMwLB+/Dn3"
        + "JC4tumwEyTOzOz9wbgd8xUiNkRojNUZqjNQYqTFSY6TGSI2RGiM1RmqM1BipMVJjpMZIjZEaIzVGaozUGKkxUmOkxkiNkRoj"
        + "NUZqjNQYqTFSY6TGSI2RGiM1RmqM1BipMVJjpMZIjZEaIzVGaozUGKkxUmOkxkjNC2kIAsZjjJlXAAAAAElFTkSuQmCC");

    /// <summary>A 100x50 png.</summary>
    public static byte[] BlueLandscapePng => Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAGQAAAAyCAYAAACqNX6+AAAABHNCSVQICAgIfAhkiAAAAI9JREFUeJzt0UENACAQwLAD/57h"
        + "jQL2aBUs2Zo5Z8jYvwN4GRJjSIwhMYbEGBJjSIwhMYbEGBJjSIwhMYbEGBJjSIwhMYbEGBJjSIwhMYbEGBJjSIwhMYbEGBJj"
        + "SIwhMYbEGBJjSIwhMYbEGBJjSIwhMYbEGBJjSIwhMYbEGBJjSIwhMYbEGBJjSIwhMYbEXKS+AmI1A2OuAAAAAElFTkSuQmCC");
}
