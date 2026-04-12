namespace RSMS.Application.Features.Customers.Queries.GetCustomers;

public sealed record CustomerDto
{
    public int Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? ContactPerson { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public decimal? CreditLimit { get; init; }
    public string? PaymentTerms { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
}
