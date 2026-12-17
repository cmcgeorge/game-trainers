using System.IO;
using System.IO.Compression;
using System.Numerics;

namespace YuGiOhEarlyDaysCollectionTrainer.Game;

/// <summary>
/// Reader for the collection's <c>assets.pie</c>: an ordinary ZIP archive (the engine reads it with miniz)
/// behind a stream cipher. Every 4-byte block at file offset <i>o</i> is XORed with
/// <c>MurmurHash3_x86_32(o as 4 little-endian bytes, seed = key)</c>, the block offset being the low 32 bits
/// of the position rounded down to a multiple of four — recovered from the decrypt routine at RVA
/// <c>0x5E130</c>, which the archive's read callback (<c>0x5E230</c>) calls with the key stored at mount
/// time (<c>mov dword ptr [rdi+0xF0], 0x55D7F83B</c>).
///
/// <para>The trainer itself never needs the archive; it exists so <c>FormatCheck</c> can check the profile
/// table against the ROMs in the player's own install. Nothing from the archive is ever committed.</para>
/// </summary>
public static class PieArchive
{
    public const uint Key = 0x55D7F83B;

    /// <summary>The 32-bit keystream word for the block at <paramref name="blockOffset"/> (a multiple of four).</summary>
    public static uint KeystreamWord(uint blockOffset, uint key = Key)
    {
        uint k = blockOffset * 0xCC9E2D51;
        k = BitOperations.RotateLeft(k, 15);
        k *= 0x1B873593;

        uint h = key ^ k;
        h = BitOperations.RotateLeft(h, 13);
        h = h * 5 + 0xE6546B64;

        h ^= 4;                 // length of the hashed input
        h ^= h >> 16;
        h *= 0x85EBCA6B;
        h ^= h >> 13;
        h *= 0xC2B2AE35;
        h ^= h >> 16;
        return h;
    }

    /// <summary>XORs <paramref name="data"/>, which starts at file position <paramref name="position"/>, with the keystream.</summary>
    public static void Crypt(Span<byte> data, long position, uint key = Key)
    {
        int i = 0;
        while (i < data.Length)
        {
            long at = position + i;
            uint word = KeystreamWord((uint)at & 0xFFFFFFFC, key);
            int shift = (int)(at & 3);
            for (; shift < 4 && i < data.Length; shift++, i++)
                data[i] ^= (byte)(word >> (8 * shift));
        }
    }

    /// <summary>Opens the archive for reading. The caller disposes the returned <see cref="ZipArchive"/>.</summary>
    public static ZipArchive Open(string path) =>
        new(new PieStream(File.OpenRead(path)), ZipArchiveMode.Read, leaveOpen: false);

    private sealed class PieStream(Stream inner) : Stream
    {
        public override bool CanRead => true;
        public override bool CanSeek => true;
        public override bool CanWrite => false;
        public override long Length => inner.Length;

        public override long Position
        {
            get => inner.Position;
            set => inner.Position = value;
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            long position = inner.Position;
            int read = inner.Read(buffer, offset, count);
            Crypt(buffer.AsSpan(offset, read), position);
            return read;
        }

        public override long Seek(long offset, SeekOrigin origin) => inner.Seek(offset, origin);
        public override void Flush() { }
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            if (disposing) inner.Dispose();
            base.Dispose(disposing);
        }
    }
}
