using System.Security.Cryptography;
using System.Text;

namespace UserProfileApp.Utilities;

public static class PasswordHelper
{
    public static string HashPassword(string plainText)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(plainText);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}

