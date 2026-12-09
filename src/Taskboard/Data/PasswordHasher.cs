using System.Security.Cryptography;

namespace Taskboard.Data
{
    /// <summary>PBKDF2-SHA256 with a random salt per user.</summary>
    public static class PasswordHasher
    {
        private const int Iterations = 100_000;

        public static (string Hash, string Salt) Hash(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            return (Derive(password, salt), Convert.ToBase64String(salt));
        }

        public static bool Verify(string password, string hash, string salt)
        {
            var expected = Convert.FromBase64String(hash);
            var actual = Convert.FromBase64String(Derive(password, Convert.FromBase64String(salt)));
            return CryptographicOperations.FixedTimeEquals(expected, actual);
        }

        public static string TemporaryPassword() =>
            "Tb-" + Convert.ToBase64String(RandomNumberGenerator.GetBytes(6)).Replace('+', 'x').Replace('/', 'y');

        private static string Derive(string password, byte[] salt) =>
            Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32));
    }
}
