using Chiwawa.Api.Contracts;
using Chiwawa.Api.Domain.Entities;
using Chiwawa.Api.Domain.Enums;
using Chiwawa.Api.Exceptions;

namespace Chiwawa.Api.Services;

public sealed class ShipmentFactory : IShipmentFactory
{
    public Shipment Create(ShipmentUpsertRequest request)
    {
        ValidateCommon(request);

        return request switch
        {
            {
                ShipmentType: ShipmentType.Road,
                DistanceKm: > 0
            } => new RoadShipment(
                Normalize(request.TrackingCode),
                Normalize(request.SenderName),
                request.WeightKg,
                request.LengthCm,
                request.WidthCm,
                request.HeightCm,
                request.DistanceKm,
                request.TollFee ?? 0m,
                request.IsExpress ?? false),

            {
                ShipmentType: ShipmentType.Air,
                DistanceKm: > 0
            } => new AirShipment(
                Normalize(request.TrackingCode),
                Normalize(request.SenderName),
                request.WeightKg,
                request.LengthCm,
                request.WidthCm,
                request.HeightCm,
                request.DistanceKm,
                request.SecuritySurcharge ?? 0m,
                request.IsDangerousGoods ?? false),

            _ => throw new DomainValidationException("Dá»¯ liá»‡u Ä‘áº§u vÃ o khÃ´ng há»£p lá»‡ cho loáº¡i váº­n Ä‘Æ¡n Ä‘Ã£ chá»n.")
        };
    }

    private static void ValidateCommon(ShipmentUpsertRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.TrackingCode))
        {
            throw new DomainValidationException("MÃ£ váº­n Ä‘Æ¡n lÃ  báº¯t buá»™c.");
        }

        if (string.IsNullOrWhiteSpace(request.SenderName))
        {
            throw new DomainValidationException("TÃªn ngÆ°á»i gá»­i lÃ  báº¯t buá»™c.");
        }

        var invalidDimension = request switch
        {
            { WeightKg: <= 0 } => "Trá»ng lÆ°á»£ng pháº£i lá»›n hÆ¡n 0.",
            { LengthCm: <= 0 } => "Chiá»u dÃ i pháº£i lá»›n hÆ¡n 0.",
            { WidthCm: <= 0 } => "Chiá»u rá»™ng pháº£i lá»›n hÆ¡n 0.",
            { HeightCm: <= 0 } => "Chiá»u cao pháº£i lá»›n hÆ¡n 0.",
            { DistanceKm: <= 0 } => "Khoáº£ng cÃ¡ch pháº£i lá»›n hÆ¡n 0.",
            { TollFee: < 0 } => "PhÃ­ cáº§u Ä‘Æ°á»ng khÃ´ng Ä‘Æ°á»£c Ã¢m.",
            { SecuritySurcharge: < 0 } => "Phá»¥ phÃ­ an ninh khÃ´ng Ä‘Æ°á»£c Ã¢m.",
            _ => string.Empty
        };

        if (!string.IsNullOrEmpty(invalidDimension))
        {
            throw new DomainValidationException(invalidDimension);
        }
    }

    private static string Normalize(string value) => value.Trim();
}
