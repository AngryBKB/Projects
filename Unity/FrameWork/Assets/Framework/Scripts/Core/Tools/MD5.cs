using System;
using System.IO;
using System.Security.Cryptography;

public class MD5 {
    public static string GetMD5FromFile(string fileName) {
        var file = File.Open(fileName, FileMode.Open);
        byte[] bytes = new MD5CryptoServiceProvider().ComputeHash(file);
        file.Close();
        
        return BitConverter.ToString(bytes).Replace("-", "");
    }
}