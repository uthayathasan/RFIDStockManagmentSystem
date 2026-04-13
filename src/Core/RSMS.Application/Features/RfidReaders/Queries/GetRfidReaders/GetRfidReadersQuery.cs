using MediatR;
using RSMS.Application.Common.Models;
using RSMS.Domain.Enums;

namespace RSMS.Application.Features.RfidReaders.Queries.GetRfidReaders;

public sealed record GetRfidReadersQuery : IRequest<PaginatedList<RfidReaderDto>>
{
    public int PageIndex { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? SortColumn { get; init; }
    public string? SortDirection { get; init; }
    public string? SearchTerm { get; init; }
    public int? WarehouseId { get; init; }
    public ReaderStatus? Status { get; init; }
}
