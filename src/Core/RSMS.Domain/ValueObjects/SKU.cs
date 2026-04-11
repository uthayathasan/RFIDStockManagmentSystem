namespace RSMS.Domain.ValueObjects;

public sealed record SKU
{
    public string Value { get; }

    public SKU(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        if (value.Length > 50)
            throw new ArgumentException("SKU cannot exceed 50 characters.", nameof(value));

        Value = value.Trim().ToUpperInvariant();
    }

    public override string ToString() => Value;
}
