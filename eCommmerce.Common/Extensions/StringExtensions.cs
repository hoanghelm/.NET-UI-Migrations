using System.Text.RegularExpressions;

namespace eCommmerce.Common.Extensions;

public static class StringExtensions
{
    public static string Truncate(this string value, int maxLength)
        => string.IsNullOrEmpty(value) ? value : value.Length <= maxLength ? value : value[..maxLength] + "...";

    public static bool IsValidEmail(this string value)
        => !string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public static string ToSlug(this string value)
        => string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : Regex.Replace(value.ToLowerInvariant().Trim(), @"[^a-z0-9\s-]", "")
                   .Replace(' ', '-');
}
