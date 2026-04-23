using Chiwawa.Api.Contracts;
using Chiwawa.Api.Data;
using Chiwawa.Api.Domain.Entities;
using Chiwawa.Api.Domain.Enums;

namespace Chiwawa.Api.Mapping;

public static class ShipmentMappings
{
    public static ShipmentResponse ToResponse(this Shipment shipment) =>
        shipment switch
        {
            RoadShipment roadShipment => new ShipmentResponse
            {
                Id = roadShipment.Id,
                ShipmentType = roadShipment.ShipmentType,
                TrackingCode = roadShipment.TrackingCode,
                SenderName = roadShipment.SenderName,
                WeightKg = roadShipment.WeightKg,
                LengthCm = roadShipment.LengthCm,
                WidthCm = roadShipment.WidthCm,
                HeightCm = roadShipment.HeightCm,
                DistanceKm = roadShipment.DistanceKm,
                CalculatedFee = roadShipment.CalculatedFee,
                CreatedAtUtc = roadShipment.CreatedAtUtc,
                BadgeColor = roadShipment.IsExpress ? "volcano" : "geekblue",
                IconKey = "road",
                Summary = roadShipment.IsExpress
                    ? "Duong bo hoa toc voi phu phi uu tien"
                    : "Duong bo tieu chuan toi uu chi phi",
                TollFee = roadShipment.TollFee,
                IsExpress = roadShipment.IsExpress
            },
            AirShipment airShipment => new ShipmentResponse
            {
                Id = airShipment.Id,
                ShipmentType = airShipment.ShipmentType,
                TrackingCode = airShipment.TrackingCode,
                SenderName = airShipment.SenderName,
                WeightKg = airShipment.WeightKg,
                LengthCm = airShipment.LengthCm,
                WidthCm = airShipment.WidthCm,
                HeightCm = airShipment.HeightCm,
                DistanceKm = airShipment.DistanceKm,
                CalculatedFee = airShipment.CalculatedFee,
                CreatedAtUtc = airShipment.CreatedAtUtc,
                BadgeColor = airShipment.IsDangerousGoods ? "magenta" : "cyan",
                IconKey = "air",
                Summary = airShipment.IsDangerousGoods
                    ? "Hang khong co kiem soat dac biet"
                    : "Hang khong tieu chuan toc do cao",
                SecuritySurcharge = airShipment.SecuritySurcharge,
                IsDangerousGoods = airShipment.IsDangerousGoods
            },
            _ => throw new InvalidOperationException($"Khong map duoc loai {shipment.GetType().Name}.")
        };

    public static ShippingOrderEntity ToEntity(this Shipment shipment) =>
        shipment switch
        {
            RoadShipment roadShipment => new ShippingOrderEntity
            {
                Id = roadShipment.Id,
                OrderCode = roadShipment.TrackingCode,
                OrderType = ShipmentType.Road.ToString(),
                SenderName = roadShipment.SenderName,
                WeightKg = roadShipment.WeightKg,
                DistanceKm = roadShipment.DistanceKm,
                LengthCm = roadShipment.LengthCm,
                WidthCm = roadShipment.WidthCm,
                HeightCm = roadShipment.HeightCm,
                TollFeeVnd = roadShipment.TollFee,
                IsExpress = roadShipment.IsExpress,
                TotalCost = roadShipment.CalculatedFee,
                CreatedAt = roadShipment.CreatedAtUtc
            },
            AirShipment airShipment => new ShippingOrderEntity
            {
                Id = airShipment.Id,
                OrderCode = airShipment.TrackingCode,
                OrderType = ShipmentType.Air.ToString(),
                SenderName = airShipment.SenderName,
                WeightKg = airShipment.WeightKg,
                DistanceKm = airShipment.DistanceKm,
                LengthCm = airShipment.LengthCm,
                WidthCm = airShipment.WidthCm,
                HeightCm = airShipment.HeightCm,
                TollFeeVnd = airShipment.SecuritySurcharge,
                IsExpress = airShipment.IsDangerousGoods,
                TotalCost = airShipment.CalculatedFee,
                CreatedAt = airShipment.CreatedAtUtc
            },
            _ => throw new InvalidOperationException($"Khong map duoc loai {shipment.GetType().Name}.")
        };

    public static Shipment ToDomain(this ShippingOrderEntity entity) =>
        entity.OrderType switch
        {
            nameof(ShipmentType.Road) => new RoadShipment(
                entity.OrderCode,
                entity.SenderName,
                entity.WeightKg,
                entity.LengthCm,
                entity.WidthCm,
                entity.HeightCm,
                entity.DistanceKm,
                entity.TollFeeVnd,
                entity.IsExpress)
            {
                Id = entity.Id,
                CreatedAtUtc = entity.CreatedAt,
                CalculatedFee = entity.TotalCost
            },
            nameof(ShipmentType.Air) => new AirShipment(
                entity.OrderCode,
                entity.SenderName,
                entity.WeightKg,
                entity.LengthCm,
                entity.WidthCm,
                entity.HeightCm,
                entity.DistanceKm,
                entity.TollFeeVnd,
                entity.IsExpress)
            {
                Id = entity.Id,
                CreatedAtUtc = entity.CreatedAt,
                CalculatedFee = entity.TotalCost
            },
            _ => throw new InvalidOperationException($"Loai van don {entity.OrderType} khong duoc ho tro.")
        };
}
