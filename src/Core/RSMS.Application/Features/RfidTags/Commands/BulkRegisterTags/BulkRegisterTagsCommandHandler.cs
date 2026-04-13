using MediatR;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidTags.Commands.BulkRegisterTags;

public sealed class BulkRegisterTagsCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<BulkRegisterTagsCommand, BulkRegisterResult>
{
    public async Task<BulkRegisterResult> Handle(
        BulkRegisterTagsCommand request,
        CancellationToken cancellationToken)
    {
        var newTags = new List<RfidTag>();
        var skipped = new List<string>();

        foreach (var item in request.Tags)
        {
            var epc = item.EPC.Trim().ToUpperInvariant();

            if (await unitOfWork.RfidTags.EpcExistsAsync(epc, cancellationToken))
            {
                skipped.Add(epc);
                continue;
            }

            newTags.Add(new RfidTag(epc, item.TagType));
        }

        if (newTags.Count > 0)
        {
            await unitOfWork.RfidTags.AddRangeAsync(newTags, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return new BulkRegisterResult
        {
            RegisteredCount = newTags.Count,
            SkippedCount = skipped.Count,
            SkippedEPCs = skipped,
        };
    }
}
