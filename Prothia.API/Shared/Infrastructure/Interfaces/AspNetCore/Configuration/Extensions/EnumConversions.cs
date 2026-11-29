using System.Globalization;

namespace Prothia.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

/// <summary>
///     Shared helper for converting between domain enumerations and API string representations.
/// </summary>
public static class EnumConversions
{
    /// <summary>
    ///     Parses a string value into a domain enum value (case-insensitive, ignoring hyphens and underscores).
    ///     Numeric values are rejected so clients cannot depend on underlying integer values.
    /// </summary>
    public static TEnum Parse<TEnum>(string? value, string paramName) where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{paramName} cannot be null or whitespace.", paramName);

        var trimmed = value.Trim();
        // Reject numeric strings and comma-separated flag lists so Enum.TryParse only accepts named values.
        if (char.IsDigit(trimmed[0]) ||
            trimmed[0] == '-' ||
            trimmed[0] == '+' ||
            trimmed.Contains(',') ||
            int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            throw new ArgumentException($"Invalid {paramName} value '{value}'.", paramName);
        }

        // Strip separators so kebab-case and snake_case inputs match PascalCase enum names.
        var normalized = trimmed.Replace("-", string.Empty).Replace("_", string.Empty);

        if (string.IsNullOrEmpty(normalized) ||
            char.IsDigit(normalized[0]) ||
            int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _) ||
            !Enum.TryParse<TEnum>(normalized, ignoreCase: true, out var parsed) ||
            !Enum.IsDefined(parsed))
        {
            throw new ArgumentException($"Invalid {paramName} value '{value}'.", paramName);
        }

        return parsed;
    }

    /// <summary>
    ///     Formats a domain enum value as a camelCase string (e.g. <c>InProgress</c> -> <c>inProgress</c>).
    /// </summary>
    public static string ToCamelCaseString<TEnum>(this TEnum value) where TEnum : struct, Enum
    {
        var name = value.ToString();
        return string.IsNullOrEmpty(name) ? name : char.ToLowerInvariant(name[0]) + name[1..];
    }
}