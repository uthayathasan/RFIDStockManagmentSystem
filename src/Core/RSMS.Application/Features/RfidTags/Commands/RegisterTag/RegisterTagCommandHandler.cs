using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidTags.Commands.RegisterTag;

public sealed class RegisterTagCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterTagCommand, int>
{
    public async Task<int> Handle(
        RegisterTagCommand request,
        CancellationToken cancellationToken)
    {
        var epcNormalized = request.EPC.Trim().ToUpperInvariant();

        if (await unitOfWork.RfidTags.EpcExistsAsync(epcNormalized, cancellationToken))
            throw new ConflictException($"A tag with EPC '{epcNormalized}' already exists.");

        var tag = new RfidTag(epcNormalized, request.TagType);

        await unitOfWork.RfidTags.AddAsync(tag, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return tag.Id;
    }
}
