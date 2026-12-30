using System.Security.Cryptography;

namespace InventoryApp
{
    internal static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        public static byte[] CreateSalt()
        {
            return RandomNumberGenerator.GetBytes(SaltSize);
        }

        public static byte[] Hash(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations,
                                             HashAlgorithmName.SHA256, HashSize);
        }

        public static bool Verify(string password, byte[] salt, byte[] storedHash)
        {
            return CryptographicOperations.FixedTimeEquals(Hash(password, salt), storedHash);
        }
    }
}
