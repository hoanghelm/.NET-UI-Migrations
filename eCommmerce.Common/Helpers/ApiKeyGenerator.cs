using System.Security.Cryptography;

namespace eCommmerce.Common.Helpers;

public static class ApiKeyGenerator
{
    public static string Generate(int length = 32)
    {
        var bytes = RandomNumberGenerator.GetBytes(length);
        return Convert.ToBase64String(bytes).Replace("+", "").Replace("/", "").Replace("=", "")[..length];
    }
}
