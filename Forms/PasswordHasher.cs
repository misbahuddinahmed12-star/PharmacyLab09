using System.Security.Cryptography;
using System.Text;

namespace Pharmacy.Utils
{
    /// <summary>
    /// Turns a password into a SHA-256 hash.
    /// We store the hash in the database, never the real password.
    /// </summary>
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));   // two hex digits per byte
                return sb.ToString();
            }
        }
    }
}
