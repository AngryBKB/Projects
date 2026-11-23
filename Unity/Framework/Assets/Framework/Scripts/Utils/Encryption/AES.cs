using System;
using System.Security.Cryptography;
using System.Text;

namespace Framework.Cryptography
{
    /// <summary>
    /// AES 加密工具。实例缓存 key 对应的派生密钥，避免每次加解密重复 PBKDF2。
    /// CBC 模式 + 每次随机 IV。密文格式为 IV + ciphertext。
    /// </summary>
    public sealed class AES : IDisposable
    {
        private const int IvSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 10000;
        private static readonly byte[] Salt = Encoding.UTF8.GetBytes("Framework.AES.v1");

        private readonly byte[] derivedKey;

        public AES(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("AES key cannot be null or empty.", nameof(key));
            }

            derivedKey = DeriveKey(key, Salt);
        }

        public byte[] Encrypt(byte[] encrypt)
        {
            return Encrypt(encrypt, 0, encrypt == null ? 0 : encrypt.Length);
        }

        public byte[] Encrypt(byte[] encrypt, int offset, int count)
        {
            if (encrypt == null)
            {
                throw new ArgumentNullException(nameof(encrypt));
            }

            ValidateRange(encrypt, offset, count);

            var iv = new byte[IvSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(iv);
            }

            byte[] cipher;
            using (var aes = Aes.Create())
            {
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                using (var encryptor = aes.CreateEncryptor(derivedKey, iv))
                {
                    cipher = encryptor.TransformFinalBlock(encrypt, offset, count);
                }
            }

            var result = new byte[IvSize + cipher.Length];
            Buffer.BlockCopy(iv, 0, result, 0, IvSize);
            Buffer.BlockCopy(cipher, 0, result, IvSize, cipher.Length);
            return result;
        }

        public byte[] Decrypt(byte[] decrypt)
        {
            return Decrypt(decrypt, 0, decrypt == null ? 0 : decrypt.Length);
        }

        public byte[] Decrypt(byte[] decrypt, int offset, int count)
        {
            if (decrypt == null)
            {
                throw new ArgumentNullException(nameof(decrypt));
            }

            ValidateRange(decrypt, offset, count);
            if (count < IvSize)
            {
                throw new ArgumentException("Encrypted data is too short.", nameof(decrypt));
            }

            var iv = new byte[IvSize];
            Buffer.BlockCopy(decrypt, offset, iv, 0, IvSize);

            using (var aes = Aes.Create())
            {
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                using (var decryptor = aes.CreateDecryptor(derivedKey, iv))
                {
                    return decryptor.TransformFinalBlock(decrypt, offset + IvSize, count - IvSize);
                }
            }
        }

        public static byte[] Encrypt(byte[] encrypt, string key)
        {
            return Encrypt(encrypt, 0, encrypt == null ? 0 : encrypt.Length, key);
        }

        public static byte[] Encrypt(byte[] encrypt, int offset, int count, string key)
        {
            using (var aes = new AES(key))
            {
                return aes.Encrypt(encrypt, offset, count);
            }
        }

        public static byte[] Decrypt(byte[] decrypt, string key)
        {
            return Decrypt(decrypt, 0, decrypt == null ? 0 : decrypt.Length, key);
        }

        public static byte[] Decrypt(byte[] decrypt, int offset, int count, string key)
        {
            using (var aes = new AES(key))
            {
                return aes.Decrypt(decrypt, offset, count);
            }
        }

        private static byte[] DeriveKey(string password, byte[] salt)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                return kdf.GetBytes(KeySize);
            }
        }

        private static void ValidateRange(byte[] data, int offset, int count)
        {
            if (offset < 0 || count < 0 || offset > data.Length - count)
            {
                throw new ArgumentOutOfRangeException(nameof(count), "Invalid offset or count for the input buffer.");
            }
        }

        public void Dispose()
        {
            Array.Clear(derivedKey, 0, derivedKey.Length);
        }
    }
}
