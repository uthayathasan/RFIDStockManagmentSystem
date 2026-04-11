using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class StockTransferLine : BaseEntity
{
    public int TransferId { get; private set; }
    public int ProductId { get; private set; }
    public int RequestedQuantity { get; private set; }
    public int TransferredQuantity { get; private set; }
    public int? FromLocationId { get; private set; }
    public int? ToLocationId { get; private set; }
    public string? BatchNumber { get; private set; }

    // Navigation
    public StockTransfer Transfer { get; private set; } = null!;
    public Product Product { get; private set; } = null!;
    public Location? FromLocation { get; private set; }
    public Location? ToLocation { get; private set; }
    public ICollection<StockTransferRfidScan> RfidScans { get; private set; } = [];

    private StockTransferLine() { }

    public StockTransferLine(
        int transferId,
        int productId,
        int requestedQuantity,
        int? fromLocationId,
        int? toLocationId,
        string? batchNumber)
    {
        if (requestedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(requestedQuantity));

        TransferId = transferId;
        ProductId = productId;
        RequestedQuantity = requestedQuantity;
        FromLocationId = fromLocationId;
        ToLocationId = toLocationId;
        BatchNumber = batchNumber;
    }

    public void RecordTransferred(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        TransferredQuantity += quantity;
    }

    public void Update(int requestedQuantity, int? fromLocationId, int? toLocationId, string? batchNumber)
    {
        if (requestedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(requestedQuantity));

        RequestedQuantity = requestedQuantity;
        FromLocationId = fromLocationId;
        ToLocationId = toLocationId;
        BatchNumber = batchNumber;
    }

    public bool IsFullyTransferred => TransferredQuantity >= RequestedQuantity;

    public int OutstandingQuantity => Math.Max(0, RequestedQuantity - TransferredQuantity);
}
