using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class Supplier : SoftDeletableEntity
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? ContactPerson { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Address { get; private set; }
    public string? City { get; private set; }
    public string? Country { get; private set; }
    public string? TaxId { get; private set; }
    public string? PaymentTerms { get; private set; }
    public int? LeadTimeDays { get; private set; }
    public decimal? Rating { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation
    public ICollection<PurchaseOrder> PurchaseOrders { get; private set; } = [];
    public ICollection<BookIn> BookIns { get; private set; } = [];

    private Supplier() { }

    public Supplier(string code, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Code = code.Trim().ToUpperInvariant();
        Name = name;
    }

    public void Update(
        string name,
        string? contactPerson,
        string? email,
        string? phone,
        string? address,
        string? city,
        string? country,
        string? taxId,
        string? paymentTerms,
        int? leadTimeDays,
        decimal? rating)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (rating.HasValue && (rating.Value < 0 || rating.Value > 5))
            throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 0 and 5.");

        Name = name;
        ContactPerson = contactPerson;
        Email = email;
        Phone = phone;
        Address = address;
        City = city;
        Country = country;
        TaxId = taxId;
        PaymentTerms = paymentTerms;
        LeadTimeDays = leadTimeDays;
        Rating = rating;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
