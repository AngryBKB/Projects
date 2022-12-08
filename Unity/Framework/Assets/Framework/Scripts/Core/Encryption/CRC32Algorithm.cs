using System;
using System.Security.Cryptography;

namespace Framework.Core
{
    /// <summary>
    /// Implementation of CRC-32.
    /// This class supports several convenient static methods returning the CRC as UInt32.
    /// </summary>
    public class CRC32Algorithm : HashAlgorithm
    {
        private uint _currentCrc;
        private readonly bool _isBigEndian = true;
        private static readonly SafeProxy _proxy = new SafeProxy();
        
        /// <summary>
        /// Initializes a new instance of the <see cref="T:Force.Crc32.Crc32Algorithm" /> class.
        /// </summary>
        public CRC32Algorithm()
        {
            HashSizeValue = 32;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="T:Force.Crc32.Crc32Algorithm" /> class.
        /// </summary>
        /// <param name="isBigEndian">Should return bytes result as big endian or little endian</param>
        public CRC32Algorithm(bool isBigEndian = true)
        {
            _isBigEndian = isBigEndian;
        }
        
        /// <summary>
        /// Computes CRC-32 from multiple buffers.
        /// Call this method multiple times to chain multiple buffers.
        /// </summary>
        /// <param name="initial">
        /// Initial CRC value for the algorithm. It is zero for the first buffer.
        /// Subsequent buffers should have their initial value set to CRC value returned by previous call to this method.
        /// </param>
        /// <param name="input">Input buffer with data to be checksummed.</param>
        /// <param name="offset">Offset of the input data within the buffer.</param>
        /// <param name="length">Length of the input data in the buffer.</param>
        /// <returns>Accumulated CRC-32 of all buffers processed so far.</returns>
        public static uint Append(uint initial, byte[] input, int offset, int length)
        {
            if (input == null)
            {
                throw new ArgumentNullException();
            }
            
            if (offset < 0 || length < 0 || offset + length > input.Length)
            {
                throw new ArgumentOutOfRangeException("Selected range is outside the bounds of the input array");
            }
            
            return AppendInternal(initial, input, offset, length);
        }
        
        /// <summary>
        /// Computes CRC-32 from multiple buffers.
        /// Call this method multiple times to chain multiple buffers.
        /// </summary>
        /// <param name="initial">
        /// Initial CRC value for the algorithm. It is zero for the first buffer.
        /// Subsequent buffers should have their initial value set to CRC value returned by previous call to this method.
        /// </param>
        /// <param name="input">Input buffer containing data to be checksummed.</param>
        /// <returns>Accumulated CRC-32 of all buffers processed so far.</returns>
        public static uint Append(uint initial, byte[] input)
        {
            if (input == null)
            {
                throw new ArgumentNullException();
            }
            
            return AppendInternal(initial, input, 0, input.Length);
        }

        /// <summary>Computes CRC-32 from input buffer.</summary>
        /// <param name="input">Input buffer with data to be checksummed.</param>
        /// <param name="offset">Offset of the input data within the buffer.</param>
        /// <param name="length">Length of the input data in the buffer.</param>
        /// <returns>CRC-32 of the data in the buffer.</returns>
        public static uint Compute(byte[] input, int offset, int length)
        {
            return Append(0U, input, offset, length);
        }
        
        /// <summary>Computes CRC-32 from input buffer.</summary>
        /// <param name="input">Input buffer containing data to be checksummed.</param>
        /// <returns>CRC-32 of the buffer.</returns>
        public static uint Compute(byte[] input)
        {
            return Append(0U, input);
        }

        /// <summary>
        /// Computes CRC-32 from input buffer and writes it after end of data (buffer should have 4 bytes reserved space for it). Can be used in conjunction with <see cref="M:Force.Crc32.Crc32Algorithm.IsValidWithCrcAtEnd(System.Byte[],System.Int32,System.Int32)" />
        /// </summary>
        /// <param name="input">Input buffer with data to be checksummed.</param>
        /// <param name="offset">Offset of the input data within the buffer.</param>
        /// <param name="length">Length of the input data in the buffer.</param>
        /// <returns>CRC-32 of the data in the buffer.</returns>
        public static uint ComputeAndWriteToEnd(byte[] input, int offset, int length)
        {
            if (length + 4 > input.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(length), "Length of data should be less than array length - 4 bytes of CRC data");
            }
            
            var andWriteToEnd = Append(0U, input, offset, length);
            var index = offset + length;
            input[index] = (byte) andWriteToEnd;
            input[index + 1] = (byte) (andWriteToEnd >> 8);
            input[index + 2] = (byte) (andWriteToEnd >> 16);
            input[index + 3] = (byte) (andWriteToEnd >> 24);
            return andWriteToEnd;
        }

        /// <summary>
        /// Computes CRC-32 from input buffer - 4 bytes and writes it as last 4 bytes of buffer. Can be used in conjunction with <see cref="M:Force.Crc32.Crc32Algorithm.IsValidWithCrcAtEnd(System.Byte[])" />
        /// </summary>
        /// <param name="input">Input buffer with data to be checksummed.</param>
        /// <returns>CRC-32 of the data in the buffer.</returns>
        public static uint ComputeAndWriteToEnd(byte[] input)
        {
            return input.Length >= 4 ? ComputeAndWriteToEnd(input, 0, input.Length - 4) : throw new ArgumentOutOfRangeException(nameof (input), "input array should be 4 bytes at least");
        }

        /// <summary>
        /// Validates correctness of CRC-32 data in source buffer with assumption that CRC-32 data located at end of buffer in reverse bytes order. Can be used in conjunction with <see cref="M:Force.Crc32.Crc32Algorithm.ComputeAndWriteToEnd(System.Byte[],System.Int32,System.Int32)" />
        /// </summary>
        /// <param name="input">Input buffer with data to be checksummed.</param>
        /// <param name="offset">Offset of the input data within the buffer.</param>
        /// <param name="lengthWithCrc">Length of the input data in the buffer with CRC-32 bytes.</param>
        /// <returns>Is checksum valid.</returns>
        public static bool IsValidWithCrcAtEnd(byte[] input, int offset, int lengthWithCrc)
        {
            return Append(0U, input, offset, lengthWithCrc) == 558161692U;
        } 

        /// <summary>
        /// Validates correctness of CRC-32 data in source buffer with assumption that CRC-32 data located at end of buffer in reverse bytes order. Can be used in conjunction with <see cref="M:Force.Crc32.Crc32Algorithm.ComputeAndWriteToEnd(System.Byte[],System.Int32,System.Int32)" />
        /// </summary>
        /// <param name="input">Input buffer with data to be checksummed.</param>
        /// <returns>Is checksum valid.</returns>
        public static bool IsValidWithCrcAtEnd(byte[] input)
        {
            if (input.Length < 4)
            {
                throw new ArgumentOutOfRangeException(nameof(input), "input array should be 4 bytes at least");
            }
            
            return Append(0U, input, 0, input.Length) == 558161692U;
        }

        /// <summary>
        /// Resets internal state of the algorithm. Used internally.
        /// </summary>
        public override void Initialize()
        {
            _currentCrc = 0U;
        }

        /// <summary>Appends CRC-32 from given buffer</summary>
        protected override void HashCore(byte[] input, int offset, int length)
        {
            _currentCrc = AppendInternal(_currentCrc, input, offset, length);
        }

        /// <summary>
        /// Computes CRC-32 from <see cref="M:Force.Crc32.Crc32Algorithm.HashCore(System.Byte[],System.Int32,System.Int32)" />
        /// </summary>
        protected override byte[] HashFinal()
        {
            return _isBigEndian ? new[]
                {
                    (byte)(_currentCrc >> 24),
                    (byte)(_currentCrc >> 16),
                    (byte)(_currentCrc >> 8),
                    (byte)_currentCrc
                }
                : new[]
                {
                    (byte)_currentCrc,
                    (byte)(_currentCrc >> 8),
                    (byte)(_currentCrc >> 16),
                    (byte)(_currentCrc >> 24)
                };
        }

        private static uint AppendInternal(uint initial, byte[] input, int offset, int length)
        {
            return length > 0 ? _proxy.Append(initial, input, offset, length) : initial;
        } 
    }
    
    internal class SafeProxy
    {
        private const uint Poly = 3988292384;
        private readonly uint[] _table = new uint[4096];

        internal SafeProxy()
        {
            Init(Poly);
        }

        protected void Init(uint poly)
        {
            var table = _table;
            for (uint index1 = 0; index1 < 256U; ++index1)
            {
                uint num = index1;
                for (int index2 = 0; index2 < 16; ++index2)
                {
                    for (int index3 = 0; index3 < 8; ++index3)
                    {
                        num = ((int)num & 1) == 1 ? poly ^ num >> 1 : num >> 1;
                    }
                    
                    table[index2 * 256 + index1] = num;
                }
            }
        }

        public uint Append(uint crc, byte[] input, int offset, int length)
        {
            var num1 = uint.MaxValue ^ crc;
            var table = _table;
            for (; length >= 16; length -= 16)
            {
                uint num2 = table[768 + input[offset + 12]] ^ table[512 + input[offset + 13]] ^ table[256 + input[offset + 14]] ^ table[input[offset + 15]];
                uint num3 = table[1792 + input[offset + 8]] ^ table[1536 + input[offset + 9]] ^ table[1280 + input[offset + 10]] ^ table[1024 + input[offset + 11]];
                uint num4 = table[2816 + input[offset + 4]] ^ table[2560 + input[offset + 5]] ^ table[2304 + input[offset + 6]] ^ table[2048 + input[offset + 7]];
                num1 = table[(uint) (3840 + (((int) num1 ^ input[offset]) & byte.MaxValue))] 
                       ^ table[(uint) (3584 + (((int) (num1 >> 8) ^ input[offset + 1]) & byte.MaxValue))] 
                       ^ table[(uint) (3328 + (((int) (num1 >> 16) ^ input[offset + 2]) & byte.MaxValue))] 
                       ^ table[(uint) (3072 + (((int) (num1 >> 24) ^ input[offset + 3]) & byte.MaxValue))] ^ num4 ^ num3 ^ num2;
                offset += 16;
            }
            
            while (--length >= 0)
            {
                num1 = table[(uint)(((int)num1 ^ input[offset++]) & byte.MaxValue)] ^ num1 >> 8;
            }
            
            return num1 ^ uint.MaxValue;
        }
    }
}