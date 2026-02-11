using System.IO;
using System.IO.Compression;
using Framework.Pool;

namespace Framework.Compress
{
    public static class GZipCompressor
    {
        private static readonly MemoryStreamPool pool = new MemoryStreamPool();

        public static byte[] Compress(byte[] bytes)
        {
            var stream = pool.Get();
            Compress(bytes, stream);

            var result = stream.ToArray();
            pool.Release(stream);
            return result;
        }

        public static byte[] Decompress(byte[] bytes)
        {
            var stream = pool.Get();
            Decompress(bytes, stream);

            var result = stream.ToArray();
            pool.Release(stream);
            return result;
        }
        
        public static void Compress(byte[] bytes, MemoryStream outStream)
        {
            Compress(bytes, 0, bytes.Length, outStream);
        }
        
        public static void Compress(byte[] bytes, int offset, int count, MemoryStream outStream)
        {
            using (var gzip = new GZipStream(outStream, CompressionMode.Compress, true))
            {
                gzip.Write(bytes, offset, count);
            }
        }
        
        public static void Compress(MemoryStream stream, MemoryStream outStream)
        {
            if (stream.TryGetBuffer(out var buffers) && buffers.Array != null)
            {
                using (var gzip = new GZipStream(outStream, CompressionMode.Compress, true))
                {
                    gzip.Write(buffers.Array, buffers.Offset, buffers.Count);
                }
            }
        }

        public static void Decompress(byte[] bytes, MemoryStream outStream)
        {
            Decompress(bytes, 0, bytes.Length, outStream);
        }
        
        public static void Decompress(byte[] bytes, int offset, int count, MemoryStream outStream)
        {
            var stream = pool.Get();
            stream.Write(bytes, offset, count);
            stream.Seek(0, SeekOrigin.Begin);

            Decompress(stream, outStream);

            pool.Release(stream);
        }
        
        public static void Decompress(MemoryStream stream, MemoryStream outStream)
        {
            using (var gzip = new GZipStream(stream, CompressionMode.Decompress, true))
            {
                gzip.CopyTo(outStream);
            }
        }

        public static void Dispose()
        {
            pool.Dispose();
        }
    }
}