using System;

namespace Framework.Hash
{
    public static class EncryptionUtility
    {
        public static string GenerateToken(int bit = 32)
        {
            if (bit > 0)
            {
                var bytes = new byte[bit];
                System.Security.Cryptography.RandomNumberGenerator.Fill(bytes);
                return Convert.ToBase64String(bytes);
            }

            return string.Empty;
        }
    }
}