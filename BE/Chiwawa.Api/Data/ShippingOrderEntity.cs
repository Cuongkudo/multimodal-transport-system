namespace Chiwawa.Api.Data;

public sealed class ShippingOrderEntity
{
    public int Id { get; set; }
    public required string OrderCode { get; set; }
    public required string OrderType { get; set; }
    public required string SenderName { get; set; }
    public decimal WeightKg { get; set; }
    public decimal DistanceKm { get; set; }
    public decimal LengthCm { get; set; }
    public decimal WidthCm { get; set; }
    public decimal HeightCm { get; set; }
    public decimal TollFeeVnd { get; set; }
    public bool IsExpress { get; set; }
    public decimal TotalCost { get; set; }
    public DateTime CreatedAt { get; set; }
}
