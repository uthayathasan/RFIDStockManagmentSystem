using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class Customer : SoftDeletableEntity
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? ContactPerson { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Address { get; private set; }
    public string? City { get; private set; }
    public string? Country { get; private set; }
    public decimal? CreditLimit { get; private set; }
    public string? PaymentTerms { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation
    public ICollection<SalesOrder> SalesOrders { get; private set; } = [];
    public ICollection<BookOut> BookOuts { get; private set; } = [];

    private Customer() { }

    public Customer(string code, string name)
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
        decimal? creditLimit,
        string? paymentTerms)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (creditLimit.HasValue && creditLimit.Value < 0)
            throw new ArgumentOutOfRangeException(nameof(creditLimit));

        Name = name;
        ContactPerson = contactPerson;
        Email = email;
        Phone = phone;
        Address = address;
        City = city;
        Country = country;
        CreditLimit = creditLimit;
        PaymentTerms = paymentTerms;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
