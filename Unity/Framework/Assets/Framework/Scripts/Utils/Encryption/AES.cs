using System;
using System.Security.Cryptography;
using System.Text;

namespace Framework.Cryptography
{
    public class AES : IDisposable
    {
        private Aes aes;
        
        private string key;

        public string Key
        {
            get { return key; }
            set
            {
                if (value == key)
                {
                    return;
                }
                
                key = value;
                Clear();

                aes = CreateAes(value);
                encryptorTransform = aes.CreateEncryptor();
                decryptorTransform = aes.CreateDecryptor();
            }
        }

        private ICryptoTransform encryptorTransform;
        private ICryptoTransform decryptorTransform;

        public AES(string key)
        {
            Key = key;
        }

        private static Aes CreateAes(string key)
        {
            var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.Mode = CipherMode.ECB;
            aes.Padding = PaddingMode.PKCS7;
            return aes;
        }

        public byte[] Encrypt(byte[] encrypt)
        {
            return Encrypt(encrypt, 0, encrypt.Length);
        }

        public byte[] Encrypt(byte[] encrypt, int inputOffset, int inputCount)
        {
            return encryptorTransform.TransformFinalBlock(encrypt, inputOffset, inputCount);
        }

        public byte[] Decrypt(byte[] decrypt)
        {
            return Decrypt(decrypt, 0, decrypt.Length);
        }

        public byte[] Decrypt(byte[] decrypt, int inputOffset, int inputCount)
        {
            return decryptorTransform.TransformFinalBlock(decrypt, inputOffset, inputCount);
        }

        public static byte[] Encrypt(byte[] encrypt, string key)
        {
            return Encrypt(encrypt, 0, encrypt.Length, key);
        }

        public static byte[] Encrypt(byte[] encrypt, int inputOffset, int inputCount, string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return encrypt;
            }

            using var aes = CreateAes(key);
            using var encryptor = aes.CreateEncryptor();
            return encryptor.TransformFinalBlock(encrypt, inputOffset, inputCount);
        }

        public static byte[] Decrypt(byte[] decrypt, string key)
        {
            return Decrypt(decrypt, 0, decrypt.Length, key);
        }

        public static byte[] Decrypt(byte[] decrypt, int inputOffset, int inputCount, string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return decrypt;
            }

            using var aes = CreateAes(key);
            using var decryptor = aes.CreateDecryptor();
            return decryptor.TransformFinalBlock(decrypt, inputOffset, inputCount);
        }

        private void Clear()
        {
            if (encryptorTransform != null)
            {
                encryptorTransform.Dispose();
                encryptorTransform = null;
            }
            
            if (decryptorTransform != null)
            {
                decryptorTransform.Dispose();
                decryptorTransform = null;
            }
            
            if (aes != null)
            {
                aes.Dispose();
                aes = null;
            }
        }
        
        public void Dispose()
        {
            Clear();
        }
    }
}