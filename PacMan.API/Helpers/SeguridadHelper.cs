using System.Security.Cryptography;
using System.Text;

namespace PacMan.API.Helpers
{
    public static class SeguridadHelper
    {
        public static string GenerarHashSHA256(string texto)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(texto);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToHexString(hash);
        }
    }
}
