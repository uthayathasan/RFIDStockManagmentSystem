using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidTags.Commands.AssignTag;

public sealed class AssignTagCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<AssignTagCommand>
{
    public async Task Handle(
        AssignTagCommand request,
        CancellationToken cancellationToken)
    {
        var tag = await unitOfWork.RfidTags.GetByEpcAsync(request.EPC, cancellationToken)
            ?? throw new NotFoundException(nameof(RfidTag), request.EPC);

        var product = await unitOfWork.Products.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.ProductId);

        tag.AssignToProduct(product.Id, request.SerialNumber, request.BatchNumber);

        unitOfWork.RfidTags.Update(tag);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
