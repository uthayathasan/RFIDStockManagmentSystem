using AutoMapper;
using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Application.Features.RfidTags.Queries.GetRfidTags;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidTags.Queries.GetRfidTagByEpc;

public sealed class GetRfidTagByEpcQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetRfidTagByEpcQuery, RfidTagDto>
{
    public async Task<RfidTagDto> Handle(
        GetRfidTagByEpcQuery request,
        CancellationToken cancellationToken)
    {
        var tag = await unitOfWork.RfidTags.GetByEpcAsync(request.EPC, cancellationToken)
            ?? throw new NotFoundException(nameof(RfidTag), request.EPC);

        return mapper.Map<RfidTagDto>(tag);
    }
}
