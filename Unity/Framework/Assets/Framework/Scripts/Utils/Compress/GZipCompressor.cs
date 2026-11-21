using System;
using System.IO;
using System.IO.Compression;
using Framework.Pool;

namespace Framework.Compress
{
    /// <summary>
    /// 解压输出超过上限时抛出，通常意味着恶意构造的压缩包（gzip 炸弹）。
    /// </summary>
    public class GZipLimitExceededException : InvalidOperationException
    {
        public GZipLimitExceededException(long outputBytes, long maxOutputBytes)
            : base($"decompressed size exceeds limit: {outputBytes} > {maxOutputBytes}")
        {
        }
    }

    public static class GZipCompressor
    {
        /// <summary>库级兜底上限，调用方可按场景传入更紧的限制。</summary>
        private const int DefaultMaxOutputBytes = 64 * 1024 * 1024;
        private const int ReadBufferSize = 8192;

        private static readonly MemoryStreamPool pool = new MemoryStreamPool();

        public static byte[] Compress(byte[] bytes)
        {
            var stream = pool.Get();
            try
            {
                Compress(bytes, 0, bytes.Length, stream);
                return stream.ToArray();
            }
            finally
            {
                pool.Release(stream);
            }
        }

        public static byte[] Decompress(byte[] bytes, int maxOutputBytes = DefaultMaxOutputBytes)
        {
            var stream = pool.Get();
            try
            {
                Decompress(bytes, 0, bytes.Length, stream, maxOutputBytes);
                return stream.ToArray();
            }
            finally
            {
                pool.Release(stream);
            }
        }

        public static void Compress(byte[] bytes, int offset, int count, MemoryStream outStream)
        {
            using var gzip = new GZipStream(outStream, CompressionMode.Compress, true);
            gzip.Write(bytes, offset, count);
        }

        public static void Compress(MemoryStream stream, MemoryStream outStream)
        {
            if (stream.TryGetBuffer(out var buffers) && buffers.Array != null)
            {
                using var gzip = new GZipStream(outStream, CompressionMode.Compress, true);
                gzip.Write(buffers.Array, buffers.Offset, buffers.Count);
            }
        }

        public static void Decompress(byte[] bytes, MemoryStream outStream, int maxOutputBytes = DefaultMaxOutputBytes)
        {
            Decompress(bytes, 0, bytes.Length, outStream, maxOutputBytes);
        }

        /// <summary>
        /// 有限解压：输出超过 maxOutputBytes 立即抛 GZipLimitExceededException，不完整解压。
        /// </summary>
        public static void Decompress(byte[] bytes, int offset, int count, MemoryStream outStream, int maxOutputBytes = DefaultMaxOutputBytes)
        {
            if (maxOutputBytes < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxOutputBytes));
            }

            var stream = pool.Get();
            try
            {
                stream.Write(bytes, offset, count);
                stream.Seek(0, SeekOrigin.Begin);

                var readBuffer = new byte[ReadBufferSize];
                using var gzip = new GZipStream(stream, CompressionMode.Decompress, true);
                while (true)
                {
                    var read = gzip.Read(readBuffer, 0, readBuffer.Length);
                    if (read == 0)
                    {
                        return;
                    }

                    if (outStream.Length + read > maxOutputBytes)
                    {
                        throw new GZipLimitExceededException(outStream.Length + read, maxOutputBytes);
                    }

                    outStream.Write(readBuffer, 0, read);
                }
            }
            finally
            {
                pool.Release(stream);
            }
        }

        public static void Decompress(MemoryStream stream, MemoryStream outStream, int maxOutputBytes = DefaultMaxOutputBytes)
        {
            var readBuffer = new byte[ReadBufferSize];
            using var gzip = new GZipStream(stream, CompressionMode.Decompress, true);
            while (true)
            {
                var read = gzip.Read(readBuffer, 0, readBuffer.Length);
                if (read == 0)
                {
                    return;
                }

                if (outStream.Length + read > maxOutputBytes)
                {
                    throw new GZipLimitExceededException(outStream.Length + read, maxOutputBytes);
                }

                outStream.Write(readBuffer, 0, read);
            }
        }

        public static void Dispose()
        {
            pool.Dispose();
        }
    }
}
