namespace RSMS.Domain.ValueObjects;

public sealed record Dimensions
{
    public decimal Length { get; }
    public decimal Width { get; }
    public decimal Height { get; }
    public string Unit { get; }

    public Dimensions(decimal length, decimal width, decimal height, string unit)
    {
        if (length < 0) throw new ArgumentOutOfRangeException(nameof(length), "Length cannot be negative.");
        if (width < 0) throw new ArgumentOutOfRangeException(nameof(width), "Width cannot be negative.");
        if (height < 0) throw new ArgumentOutOfRangeException(nameof(height), "Height cannot be negative.");
        ArgumentException.ThrowIfNullOrWhiteSpace(unit);

        Length = length;
        Width = width;
        Height = height;
        Unit = unit;
    }

    public decimal Volume => Length * Width * Height;

    public override string ToString() => $"{Length} x {Width} x {Height} {Unit}";
}
