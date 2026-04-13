using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidReaders.Commands.DeleteReader;

public sealed class DeleteReaderCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteReaderCommand>
{
    public async Task Handle(
        DeleteReaderCommand request,
        CancellationToken cancellationToken)
    {
        var reader = await unitOfWork.RfidReaders.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(RfidReader), request.Id);

        unitOfWork.RfidReaders.Remove(reader);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
