namespace RSMS.Infrastructure.Persistence.Models;

internal sealed class DocumentSequence
{
    public string Prefix { get; set; } = string.Empty;
    public string DateBucket { get; set; } = string.Empty;
    public int LastNumber { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
