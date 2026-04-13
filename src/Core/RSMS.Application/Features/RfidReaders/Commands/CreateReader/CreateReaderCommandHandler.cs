using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidReaders.Commands.CreateReader;

public sealed class CreateReaderCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateReaderCommand, int>
{
    public async Task<int> Handle(
        CreateReaderCommand request,
        CancellationToken cancellationToken)
    {
        // Validate warehouse exists
        _ = await unitOfWork.Warehouses.GetByIdAsync(request.WarehouseId, cancellationToken)
            ?? throw new NotFoundException(nameof(Warehouse), request.WarehouseId);

        // Validate zone exists if provided
        if (request.ZoneId.HasValue)
        {
            _ = await unitOfWork.Zones.GetByIdAsync(request.ZoneId.Value, cancellationToken)
                ?? throw new NotFoundException(nameof(Zone), request.ZoneId.Value);
        }

        // Check serial number uniqueness
        if (await unitOfWork.RfidReaders.ExistsAsync(
            r => r.SerialNumber == request.SerialNumber, cancellationToken))
        {
            throw new ConflictException($"A reader with serial number '{request.SerialNumber}' already exists.");
        }

        var reader = new RfidReader(
            request.WarehouseId,
            request.ReaderType,
            request.SerialNumber,
            request.AntennaCount);

        reader.Update(
            request.ZoneId,
            request.ReaderType,
            request.Manufacturer,
            request.Model,
            request.IpAddress,
            request.Port,
            request.AntennaCount);

        await unitOfWork.RfidReaders.AddAsync(reader, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return reader.Id;
    }
}
