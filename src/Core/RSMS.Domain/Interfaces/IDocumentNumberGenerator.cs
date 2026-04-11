namespace RSMS.Domain.Interfaces;

public interface IDocumentNumberGenerator
{
    Task<string> GenerateBookInNumberAsync(CancellationToken cancellationToken = default);
    Task<string> GenerateBookOutNumberAsync(CancellationToken cancellationToken = default);
    Task<string> GenerateTransferNumberAsync(CancellationToken cancellationToken = default);
    Task<string> GenerateAdjustmentNumberAsync(CancellationToken cancellationToken = default);
    Task<string> GenerateCountNumberAsync(CancellationToken cancellationToken = default);
    Task<string> GeneratePONumberAsync(CancellationToken cancellationToken = default);
    Task<string> GenerateSONumberAsync(CancellationToken cancellationToken = default);
}
