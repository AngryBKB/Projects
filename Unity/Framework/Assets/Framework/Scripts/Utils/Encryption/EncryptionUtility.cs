using System;

namespace Framework.Hash
{
    public static class EncryptionUtility
    {
        public static string GenerateToken(int byteCount = 32)
        {
            if (byteCount > 0)
            {
                var bytes = new byte[byteCount];
                System.Security.Cryptography.RandomNumberGenerator.Fill(bytes);
                return Convert.ToBase64String(bytes);
            }

            return string.Empty;
        }
    }
}