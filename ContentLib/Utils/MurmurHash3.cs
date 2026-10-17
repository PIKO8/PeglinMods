namespace ContentLib.Utils;

using System;
using System.Text;

public static class MurmurHash3
{
    private const uint C1 = 0xcc9e2d51;
    private const uint C2 = 0x1b873593;

    public static int Hash(string value, uint seed = 0)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        byte[] data = Encoding.UTF8.GetBytes(value);
        return Hash(data, seed);
    }

    public static int HashOffset(string value, uint offset = 1000, uint seed = 0)
    {
        var hash = Hash(value, seed);
        if (hash > 0 && hash < offset) return hash - ((int)offset + 1);
        return hash;
    }

    public static int Hash(byte[] data, uint seed)
    {
        if (data is null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        unchecked
        {
            int length = data.Length;
            int blockCount = length / 4;
            uint h1 = seed;

            for (int i = 0; i < blockCount; i++)
            {
                int offset = i * 4;

                uint k1 = (uint)(
                    data[offset] |
                    (data[offset + 1] << 8) |
                    (data[offset + 2] << 16) |
                    (data[offset + 3] << 24)
                );

                k1 *= C1;
                k1 = RotateLeft(k1, 15);
                k1 *= C2;

                h1 ^= k1;
                h1 = RotateLeft(h1, 13);
                h1 = h1 * 5 + 0xe6546b64;
            }

            int tailIndex = blockCount * 4;
            uint kTail = 0;

            switch (length & 3)
            {
                case 3:
                    kTail ^= (uint)data[tailIndex + 2] << 16;
                    kTail ^= (uint)data[tailIndex + 1] << 8;
                    kTail ^= data[tailIndex];
                    kTail *= C1;
                    kTail = RotateLeft(kTail, 15);
                    kTail *= C2;
                    h1 ^= kTail;
                    break;

                case 2:
                    kTail ^= (uint)data[tailIndex + 1] << 8;
                    kTail ^= data[tailIndex];
                    kTail *= C1;
                    kTail = RotateLeft(kTail, 15);
                    kTail *= C2;
                    h1 ^= kTail;
                    break;

                case 1:
                    kTail ^= data[tailIndex];
                    kTail *= C1;
                    kTail = RotateLeft(kTail, 15);
                    kTail *= C2;
                    h1 ^= kTail;
                    break;
            }

            h1 ^= (uint)length;
            h1 = FMix(h1);

            return (int)h1;
        }
    }

    private static uint RotateLeft(uint value, int shift)
    {
        return (value << shift) | (value >> (32 - shift));
    }

    private static uint FMix(uint hash)
    {
        hash ^= hash >> 16;
        hash *= 0x85ebca6b;
        hash ^= hash >> 13;
        hash *= 0xc2b2ae35;
        hash ^= hash >> 16;
        return hash;
    }
}