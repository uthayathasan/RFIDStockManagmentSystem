using MediatR;

namespace RSMS.Application.Features.Suppliers.Commands.UpdateSupplier;

public sealed class UpdateSupplierCommand : IRequest
{
    public int Id { get; set; }
    public string Name { get; init; } = string.Empty;
    public string? ContactPerson { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public string? TaxId { get; init; }
    public string? PaymentTerms { get; init; }
    public int? LeadTimeDays { get; init; }
    public decimal? Rating { get; init; }
    public bool IsActive { get; init; } = true;
}
