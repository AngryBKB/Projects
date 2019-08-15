using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using File = UnityEngine.Windows.File;

public class AES {
    public static string defaultKey { get; set; }
    
    public static byte[] Encrypt(byte[] encrypt, string key = null) {
        if (encrypt == null) {
            throw new ArgumentNullException();
        }

        key = string.IsNullOrEmpty(key) ? defaultKey : key;
        RijndaelManaged rm = new RijndaelManaged {
            Key = Encoding.UTF8.GetBytes(key), Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7
        };

        ICryptoTransform cTransform = rm.CreateEncryptor();
        return cTransform.TransformFinalBlock(encrypt, 0, encrypt.Length);
    }

    public static byte[] Decrypt(byte[] decrypt, string key = null) {
        if (decrypt == null) {
            throw new ArgumentNullException();
        }
        
        key = string.IsNullOrEmpty(key) ? defaultKey : key;
        RijndaelManaged rm = new RijndaelManaged {
            Key = Encoding.UTF8.GetBytes(key), Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7
        };

        ICryptoTransform cTransform = rm.CreateDecryptor();
        return cTransform.TransformFinalBlock(decrypt, 0, decrypt.Length);
    }
}