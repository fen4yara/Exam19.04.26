using System.Security.Cryptography;
using System.Text;

namespace Exam.Core;

public static class PasswordHasher
{
    public static string HashSha256Hex(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public static bool Verify(string password, string storedHex)
    {
        if (string.IsNullOrEmpty(storedHex)) return false;
        var h = HashSha256Hex(password);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(h),
            Encoding.UTF8.GetBytes(storedHex.ToLowerInvariant()));
    }
}
