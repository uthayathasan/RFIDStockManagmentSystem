using AutoMapper;
using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Application.Features.RfidReaders.Queries.GetRfidReaders;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidReaders.Queries.GetRfidReaderById;

public sealed class GetRfidReaderByIdQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetRfidReaderByIdQuery, RfidReaderDto>
{
    public async Task<RfidReaderDto> Handle(
        GetRfidReaderByIdQuery request,
        CancellationToken cancellationToken)
    {
        var reader = await unitOfWork.RfidReaders.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(RfidReader), request.Id);

        return mapper.Map<RfidReaderDto>(reader);
    }
}
