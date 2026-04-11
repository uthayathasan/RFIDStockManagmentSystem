namespace RSMS.Domain.ValueObjects;

public sealed record DocumentNumber
{
    private static readonly HashSet<string> ValidPrefixes =
        ["BIN", "BOUT", "TRF", "ADJ", "CNT", "PO", "SO"];

    public string Value { get; }

    public DocumentNumber(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        var prefix = value.Split('-')[0];
        if (!ValidPrefixes.Contains(prefix))
            throw new ArgumentException(
                $"Invalid document number prefix: '{prefix}'. Valid prefixes: {string.Join(", ", ValidPrefixes)}.",
                nameof(value));

        Value = value;
    }

    public override string ToString() => Value;
}
