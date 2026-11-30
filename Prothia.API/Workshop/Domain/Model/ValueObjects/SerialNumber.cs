namespace Prothia.API.Workshop.Domain.Model.ValueObjects;

/// <summary>
/// Represents a validated, uppercase serial number value object with a maximum length of 50 characters.
/// </summary>

public sealed record SerialNumber
{
    public const int MaxLength = 50;

    public string Value { get; }

    public SerialNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("SerialNumber cannot be null or whitespace.", nameof(value));

        var trimmed = value.Trim().ToUpperInvariant();
        if (trimmed.Length > MaxLength)
            throw new ArgumentException($"SerialNumber cannot exceed {MaxLength} characters.", nameof(value));

        Value = trimmed;
    }

    public override string ToString() => Value;
}