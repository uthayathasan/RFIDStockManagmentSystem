namespace RSMS.Domain.ValueObjects;

public sealed record Address(
    string Line1,
    string? Line2,
    string City,
    string? State,
    string? PostalCode,
    string Country)
{
    public override string ToString()
    {
        var parts = new List<string> { Line1 };
        if (!string.IsNullOrWhiteSpace(Line2)) parts.Add(Line2);
        parts.Add(City);
        if (!string.IsNullOrWhiteSpace(State)) parts.Add(State);
        if (!string.IsNullOrWhiteSpace(PostalCode)) parts.Add(PostalCode);
        parts.Add(Country);
        return string.Join(", ", parts);
    }
}
