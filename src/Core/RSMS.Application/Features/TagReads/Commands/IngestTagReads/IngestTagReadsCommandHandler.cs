using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.TagReads.Commands.IngestTagReads;

public sealed class IngestTagReadsCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<IngestTagReadsCommand, IngestResult>
{
    public async Task<IngestResult> Handle(
        IngestTagReadsCommand request,
        CancellationToken cancellationToken)
    {
        var reader = await unitOfWork.RfidReaders.GetByIdAsync(request.ReaderId, cancellationToken)
            ?? throw new NotFoundException(nameof(RfidReader), request.ReaderId);

        // Record heartbeat for the reader
        reader.RecordHeartbeat();
        unitOfWork.RfidReaders.Update(reader);

        var tagReads = new List<TagRead>();

        foreach (var item in request.Reads)
        {
            var epc = item.EPC.Trim().ToUpperInvariant();

            // Try to find the tag to link it
            var tag = await unitOfWork.RfidTags.GetByEpcAsync(epc, cancellationToken);

            tagReads.Add(new TagRead(
                epc,
                reader.Id,
                tag?.Id,
                reader.SerialNumber,
                item.AntennaPort,
                item.RSSI,
                item.ScannedAt));
        }

        if (tagReads.Count > 0)
        {
            await unitOfWork.TagReads.AddRangeAsync(tagReads, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new IngestResult
        {
            AcceptedCount = tagReads.Count,
            TotalCount = request.Reads.Count,
        };
    }
}
