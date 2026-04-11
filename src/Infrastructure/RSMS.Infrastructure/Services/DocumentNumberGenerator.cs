using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Interfaces;
using RSMS.Infrastructure.Persistence;
using RSMS.Infrastructure.Persistence.Models;

namespace RSMS.Infrastructure.Services;

/// <summary>
/// Produces document numbers of the form {PREFIX}-{YYYYMMDD}-{0000} using a
/// DocumentSequences row per (prefix, date) pair. Uses a serializable
/// transaction so concurrent generators cannot assign the same number.
/// </summary>
internal sealed class DocumentNumberGenerator : IDocumentNumberGenerator
{
    private const string BookInPrefix = "BIN";
    private const string BookOutPrefix = "BOUT";
    private const string TransferPrefix = "TRF";
    private const string AdjustmentPrefix = "ADJ";
    private const string CountPrefix = "CNT";
    private const string POPrefix = "PO";
    private const string SOPrefix = "SO";

    private readonly RSMSDbContext _context;

    public DocumentNumberGenerator(RSMSDbContext context)
    {
        _context = context;
    }

    public Task<string> GenerateBookInNumberAsync(CancellationToken cancellationToken = default)
        => GenerateAsync(BookInPrefix, cancellationToken);

    public Task<string> GenerateBookOutNumberAsync(CancellationToken cancellationToken = default)
        => GenerateAsync(BookOutPrefix, cancellationToken);

    public Task<string> GenerateTransferNumberAsync(CancellationToken cancellationToken = default)
        => GenerateAsync(TransferPrefix, cancellationToken);

    public Task<string> GenerateAdjustmentNumberAsync(CancellationToken cancellationToken = default)
        => GenerateAsync(AdjustmentPrefix, cancellationToken);

    public Task<string> GenerateCountNumberAsync(CancellationToken cancellationToken = default)
        => GenerateAsync(CountPrefix, cancellationToken);

    public Task<string> GeneratePONumberAsync(CancellationToken cancellationToken = default)
        => GenerateAsync(POPrefix, cancellationToken);

    public Task<string> GenerateSONumberAsync(CancellationToken cancellationToken = default)
        => GenerateAsync(SOPrefix, cancellationToken);

    private async Task<string> GenerateAsync(string prefix, CancellationToken cancellationToken)
    {
        var dateBucket = DateTime.UtcNow.ToString("yyyyMMdd");
        var strategy = _context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable, cancellationToken);

            var sequence = await _context.Set<DocumentSequence>()
                .FirstOrDefaultAsync(s => s.Prefix == prefix && s.DateBucket == dateBucket, cancellationToken);

            if (sequence is null)
            {
                sequence = new DocumentSequence
                {
                    Prefix = prefix,
                    DateBucket = dateBucket,
                    LastNumber = 1
                };
                _context.Set<DocumentSequence>().Add(sequence);
            }
            else
            {
                sequence.LastNumber += 1;
                _context.Set<DocumentSequence>().Update(sequence);
            }

            await _context.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);

            return $"{prefix}-{dateBucket}-{sequence.LastNumber:D4}";
        });
    }
}
