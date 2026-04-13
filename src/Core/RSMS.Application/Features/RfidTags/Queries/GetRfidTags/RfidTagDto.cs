using RSMS.Domain.Enums;

namespace RSMS.Application.Features.RfidTags.Queries.GetRfidTags;

public sealed record RfidTagDto
{
    public int Id { get; init; }
    public string EPC { get; init; } = string.Empty;
    public string? TID { get; init; }
    public int? ProductId { get; init; }
    public string? ProductName { get; init; }
    public string? ProductSku { get; init; }
    public string? SerialNumber { get; init; }
    public string? BatchNumber { get; init; }
    public TagType TagType { get; init; }
    public TagStatus Status { get; init; }
    public DateTime? AssignedAt { get; init; }
    public DateTime? DeactivatedAt { get; init; }
    public DateTime? ExpiryDate { get; init; }
    public DateTime CreatedAt { get; init; }
}
