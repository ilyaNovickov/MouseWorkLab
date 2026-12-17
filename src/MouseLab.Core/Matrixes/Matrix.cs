using System;
using System.Collections.Immutable;
using MouseLabAvaloniaDesktop.Models.Core;

namespace MouseLabAvaloniaDesktop.Models.Matrixes;

public sealed class Matrix : IMatrix
{
    private byte[] _array;

    private Size _size;

    public Matrix(int width, int height) : this(new byte[width * height], width, height)
    {

    }

    public Matrix(byte[] array, int width, int height)
    {
        if (width < 0 || height < 0)
            throw new ArgumentException("Dimension must be positive");
        if (array.Length != width * height)
            throw new Exception("Array has to be length equal width * height");

        _array = array;
        _size = new Size(width, height);
    }

    public Size Size => _size;

    public int Width => _size.Width;

    public int Height => _size.Height;

    public ImmutableArray<byte> ImmutableBytes => _array.ToImmutableArray<byte>();

    public byte[] Bytes => _array;

    public Span<byte> SpanBytes => _array.AsSpan<byte>();

    public ReadOnlySpan<byte> ReadOnlySpanBytes => _array.AsSpan<byte>();

    public void Dispose()
    {

    }
}
