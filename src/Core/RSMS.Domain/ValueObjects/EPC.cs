namespace RSMS.Domain.ValueObjects;

public sealed record EPC
{
    public string Value { get; }

    public EPC(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        if (!IsValidFormat(value))
            throw new ArgumentException($"Invalid EPC format: '{value}'. Expected hex string of 24 characters.", nameof(value));

        Value = value.ToUpperInvariant();
    }

    private static bool IsValidFormat(string value)
    {
        if (value.Length != 24)
            return false;

        foreach (var c in value)
        {
            if (!char.IsAsciiHexDigit(c))
                return false;
        }

        return true;
    }

    public override string ToString() => Value;
}
