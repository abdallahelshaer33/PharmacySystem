using System.Security.Cryptography;
using System.Text;

namespace PharmacySystemApi.Dtos
{
    public class PasswordHasher
    {
        public static string Hash(string password)
        {
            using var sha256 = SHA256.Create();
            var Bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(Bytes);
            return Convert.ToBase64String(hash);
        }

        public static bool Verify (string password , string storedHash)
        {
            var hashOfInput = Hash(password);
            return hashOfInput == storedHash;
        }
    }
}
