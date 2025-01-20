using System.Security.Cryptography;
using System.Text;

namespace Framework.Cryptography
{
    public class AES
    {
        private string key;

        public string Key
        {
            get { return key; }
            set
            {
                if (value != key)
                {
                    key = value;
                    var rijndaelManaged = new RijndaelManaged
                    {
                        Key = Encoding.UTF8.GetBytes(key), Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7
                    };

                    encryptoTransform = rijndaelManaged.CreateEncryptor();
                    decryptoTransform = rijndaelManaged.CreateDecryptor();
                }
            }
        }

        private ICryptoTransform encryptoTransform;
        private ICryptoTransform decryptoTransform;

        public AES(string key)
        {
            Key = key;
        }

        public byte[] Encrypt(byte[] encrypt)
        {
            return Encrypt(encrypt, encrypt.Length);
        }

        public byte[] Encrypt(byte[] encrypt, int inputCount)
        {
            return encryptoTransform.TransformFinalBlock(encrypt, 0, inputCount);
        }

        public byte[] Decrypt(byte[] decrypt)
        {
            return Decrypt(decrypt, decrypt.Length);
        }

        public byte[] Decrypt(byte[] decrypt, int inputCount)
        {
            return decryptoTransform.TransformFinalBlock(decrypt, 0, inputCount);
        }

        public static byte[] Encrypt(byte[] encrypt, string key)
        {
            return Encrypt(encrypt, encrypt.Length, key);
        }

        public static byte[] Encrypt(byte[] encrypt, int inputCount, string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return encrypt;
            }

            var rijndaelManaged = new RijndaelManaged
            {
                Key = Encoding.UTF8.GetBytes(key), Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7
            };

            return rijndaelManaged.CreateEncryptor().TransformFinalBlock(encrypt, 0, inputCount);
        }

        public static byte[] Decrypt(byte[] decrypt, string key)
        {
            return Decrypt(decrypt, decrypt.Length, key);
        }

        public static byte[] Decrypt(byte[] decrypt, int inputCount, string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return decrypt;
            }

            var rijndaelManaged = new RijndaelManaged
            {
                Key = Encoding.UTF8.GetBytes(key), Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7
            };

            return rijndaelManaged.CreateDecryptor().TransformFinalBlock(decrypt, 0, inputCount);
        }
    }
}