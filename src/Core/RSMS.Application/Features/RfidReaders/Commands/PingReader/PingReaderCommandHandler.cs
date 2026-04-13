using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidReaders.Commands.PingReader;

public sealed class PingReaderCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<PingReaderCommand, PingReaderResult>
{
    public async Task<PingReaderResult> Handle(
        PingReaderCommand request,
        CancellationToken cancellationToken)
    {
        var reader = await unitOfWork.RfidReaders.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(RfidReader), request.Id);

        reader.RecordHeartbeat();
        unitOfWork.RfidReaders.Update(reader);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new PingReaderResult
        {
            Id = reader.Id,
            SerialNumber = reader.SerialNumber,
            IsOnline = true,
            HeartbeatRecordedAt = reader.LastHeartbeat!.Value,
        };
    }
}
