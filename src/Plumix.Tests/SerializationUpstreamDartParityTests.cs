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

// Dart parity source: flutter/packages/flutter/test/foundation/serialization_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SerializationUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Write and read buffer round-trip of empty buffer")]
    public void OfEmptyBuffer()
    {
        var write = new WriteBuffer();
        ByteData written = write.Done();

        Assert.Equal(0, written.LengthInBytes);
    }

    [Fact(DisplayName = "Write and read buffer round-trip of single byte")]
    public void OfSingleByte()
    {
        var write = new WriteBuffer();
        write.PutUint8(201);
        ByteData written = write.Done();
        Assert.Equal(1, written.LengthInBytes);
        var read = new ReadBuffer(written);
        Assert.Equal(201, read.GetUint8());
    }

    [Fact(DisplayName = "Write and read buffer round-trip of 32-bit integer")]
    public void Of32BitInteger()
    {
        var write = new WriteBuffer();
        write.PutInt32(-9);
        ByteData written = write.Done();
        Assert.Equal(4, written.LengthInBytes);
        var read = new ReadBuffer(written);
        Assert.Equal(-9, read.GetInt32());
    }

    [Fact(DisplayName = "Write and read buffer round-trip of 32-bit integer in big endian")]
    public void Of32BitIntegerInBigEndian()
    {
        var write = new WriteBuffer();
        write.PutInt32(-9, endian: Endian.Big);
        ByteData written = write.Done();
        Assert.Equal(4, written.LengthInBytes);
        var read = new ReadBuffer(written);
        Assert.Equal(-9, read.GetInt32(endian: Endian.Big));
    }

    [Fact(DisplayName = "Write and read buffer round-trip of 64-bit integer")]
    public void Of64BitInteger()
    {
        var write = new WriteBuffer();
        write.PutInt64(-9000000000000);
        ByteData written = write.Done();
        Assert.Equal(8, written.LengthInBytes);
        var read = new ReadBuffer(written);
        Assert.Equal(-9000000000000, read.GetInt64());
    }

    [Fact(DisplayName = "Write and read buffer round-trip of 64-bit integer in big endian")]
    public void Of64BitIntegerInBigEndian()
    {
        var write = new WriteBuffer();
        write.PutInt64(-9000000000000, endian: Endian.Big);
        ByteData written = write.Done();
        Assert.Equal(8, written.LengthInBytes);
        var read = new ReadBuffer(written);
        Assert.Equal(-9000000000000, read.GetInt64(endian: Endian.Big));
    }

    [Fact(DisplayName = "Write and read buffer round-trip of double")]
    public void OfDouble()
    {
        var write = new WriteBuffer();
        write.PutFloat64(3.14);
        ByteData written = write.Done();
        Assert.Equal(8, written.LengthInBytes);
        var read = new ReadBuffer(written);
        Assert.Equal(3.14, read.GetFloat64());
    }

    [Fact(DisplayName = "Write and read buffer round-trip of double in big endian")]
    public void OfDoubleInBigEndian()
    {
        var write = new WriteBuffer();
        write.PutFloat64(3.14, endian: Endian.Big);
        ByteData written = write.Done();
        Assert.Equal(8, written.LengthInBytes);
        var read = new ReadBuffer(written);
        Assert.Equal(3.14, read.GetFloat64(endian: Endian.Big));
    }

    [Fact(DisplayName = "Write and read buffer round-trip of 32-bit int list when unaligned")]
    public void Of32BitIntListWhenUnaligned()
    {
        int[] integers = [-99, 2, 99];
        var write = new WriteBuffer();
        write.PutUint8(9);
        write.PutInt32List(integers);
        ByteData written = write.Done();
        Assert.Equal(16, written.LengthInBytes);
        var read = new ReadBuffer(written);
        read.GetUint8();
        Assert.Equal(integers, read.GetInt32List(3));
    }

    [Fact(DisplayName = "Write and read buffer round-trip of 64-bit int list when unaligned")]
    public void Of64BitIntListWhenUnaligned()
    {
        long[] integers = [-99, 2, 99];
        var write = new WriteBuffer();
        write.PutUint8(9);
        write.PutInt64List(integers);
        ByteData written = write.Done();
        Assert.Equal(32, written.LengthInBytes);
        var read = new ReadBuffer(written);
        read.GetUint8();
        Assert.Equal(integers, read.GetInt64List(3));
    }

    [Fact(DisplayName = "Write and read buffer round-trip of float list when unaligned")]
    public void OfFloatListWhenUnaligned()
    {
        float[] floats = [3.14f, float.NaN];
        var write = new WriteBuffer();
        write.PutUint8(9);
        write.PutFloat32List(floats);
        ByteData written = write.Done();
        Assert.Equal(12, written.LengthInBytes);
        var read = new ReadBuffer(written);
        read.GetUint8();
        float[] readFloats = read.GetFloat32List(2);
        Assert.Equal(3.14, readFloats[0], 0.0001);
        Assert.True(double.IsNaN(readFloats[1]));
    }

    [Fact(DisplayName = "Write and read buffer round-trip of double list when unaligned")]
    public void OfDoubleListWhenUnaligned()
    {
        double[] doubles = [3.14, double.NaN];
        var write = new WriteBuffer();
        write.PutUint8(9);
        write.PutFloat64List(doubles);
        ByteData written = write.Done();
        Assert.Equal(24, written.LengthInBytes);
        var read = new ReadBuffer(written);
        read.GetUint8();
        double[] readDoubles = read.GetFloat64List(2);
        Assert.Equal(3.14, readDoubles[0]);
        Assert.True(double.IsNaN(readDoubles[1]));
    }

    [Fact(DisplayName = "Write and read buffer round-trip done twice")]
    public void DoneTwice()
    {
        var write = new WriteBuffer();
        write.Done();
        Assert.ThrowsAny<InvalidOperationException>(() => write.Done());
    }

    [DebugOnlyFact(DisplayName = "Write and read buffer round-trip empty WriteBuffer")]
    public void EmptyWriteBuffer()
    {
        Assert.ThrowsAny<AssertionError>(() => new WriteBuffer(startCapacity: 0));
    }

    [Fact(DisplayName = "Write and read buffer round-trip size 1")]
    public void WriteAndReadBufferRoundTripSize1()
    {
        new WriteBuffer(startCapacity: 1);
    }
}
