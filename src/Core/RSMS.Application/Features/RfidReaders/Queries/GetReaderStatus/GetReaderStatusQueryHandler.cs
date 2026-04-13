using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidReaders.Queries.GetReaderStatus;

public sealed class GetReaderStatusQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetReaderStatusQuery, ReaderStatusDto>
{
    public async Task<ReaderStatusDto> Handle(
        GetReaderStatusQuery request,
        CancellationToken cancellationToken)
    {
        var reader = await unitOfWork.RfidReaders.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(RfidReader), request.Id);

        return new ReaderStatusDto
        {
            Id = reader.Id,
            SerialNumber = reader.SerialNumber,
            Status = reader.Status,
            LastHeartbeat = reader.LastHeartbeat,
            IsStale = reader.IsStale(TimeSpan.FromMinutes(5)),
        };
    }
}
