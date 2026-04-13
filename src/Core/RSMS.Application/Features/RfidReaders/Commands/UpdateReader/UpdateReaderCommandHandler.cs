using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidReaders.Commands.UpdateReader;

public sealed class UpdateReaderCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateReaderCommand>
{
    public async Task Handle(
        UpdateReaderCommand request,
        CancellationToken cancellationToken)
    {
        var reader = await unitOfWork.RfidReaders.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(RfidReader), request.Id);

        if (request.ZoneId.HasValue)
        {
            _ = await unitOfWork.Zones.GetByIdAsync(request.ZoneId.Value, cancellationToken)
                ?? throw new NotFoundException(nameof(Zone), request.ZoneId.Value);
        }

        reader.Update(
            request.ZoneId,
            request.ReaderType,
            request.Manufacturer,
            request.Model,
            request.IpAddress,
            request.Port,
            request.AntennaCount);

        unitOfWork.RfidReaders.Update(reader);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
