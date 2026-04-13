using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidTags.Queries.LocateTag;

public sealed class LocateTagQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<LocateTagQuery, TagLocationDto>
{
    public async Task<TagLocationDto> Handle(
        LocateTagQuery request,
        CancellationToken cancellationToken)
    {
        var tag = await unitOfWork.RfidTags.GetByEpcAsync(request.EPC, cancellationToken)
            ?? throw new NotFoundException(nameof(RfidTag), request.EPC);

        var latestRead = await unitOfWork.TagReads.GetLatestByEpcAsync(request.EPC, cancellationToken);

        string? warehouseName = null;
        string? zoneName = null;

        if (latestRead?.ReaderId != null)
        {
            var reader = await unitOfWork.RfidReaders.GetByIdAsync(latestRead.ReaderId.Value, cancellationToken);
            if (reader != null)
            {
                var warehouse = await unitOfWork.Warehouses.GetByIdAsync(reader.WarehouseId, cancellationToken);
                warehouseName = warehouse?.Name;

                if (reader.ZoneId.HasValue)
                {
                    var zone = await unitOfWork.Zones.GetByIdAsync(reader.ZoneId.Value, cancellationToken);
                    zoneName = zone?.ZoneCode;
                }
            }
        }

        return new TagLocationDto
        {
            EPC = tag.EPC,
            ReaderId = latestRead?.ReaderId,
            ReaderSerialNumber = latestRead?.ReaderSerialNumber,
            WarehouseName = warehouseName,
            ZoneName = zoneName,
            LastSeenAt = latestRead?.ScannedAt,
            RSSI = latestRead?.RSSI,
        };
    }
}
