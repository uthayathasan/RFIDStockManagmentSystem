using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidTags.Commands.DeactivateTag;

public sealed class DeactivateTagCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeactivateTagCommand>
{
    public async Task Handle(
        DeactivateTagCommand request,
        CancellationToken cancellationToken)
    {
        var tag = await unitOfWork.RfidTags.GetByEpcAsync(request.EPC, cancellationToken)
            ?? throw new NotFoundException(nameof(RfidTag), request.EPC);

        tag.Deactivate();

        unitOfWork.RfidTags.Update(tag);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
