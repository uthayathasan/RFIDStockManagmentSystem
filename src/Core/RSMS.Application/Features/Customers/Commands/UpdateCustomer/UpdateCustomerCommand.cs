using MediatR;

namespace RSMS.Application.Features.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerCommand : IRequest
{
    public int Id { get; set; }
    public string Name { get; init; } = string.Empty;
    public string? ContactPerson { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public decimal? CreditLimit { get; init; }
    public string? PaymentTerms { get; init; }
    public bool IsActive { get; init; } = true;
}
