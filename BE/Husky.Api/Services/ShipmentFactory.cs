using Husky.Api.Contracts;
using Husky.Api.Domain.Entities;
using Husky.Api.Domain.Enums;
using Husky.Api.Exceptions;

namespace Husky.Api.Services;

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

            _ => throw new DomainValidationException("Dữ liệu đầu vào không hợp lệ cho loại vận đơn đã chọn.")
        };
    }

    private static void ValidateCommon(ShipmentUpsertRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.TrackingCode))
        {
            throw new DomainValidationException("Mã vận đơn là bắt buộc.");
        }

        if (string.IsNullOrWhiteSpace(request.SenderName))
        {
            throw new DomainValidationException("Tên người gửi là bắt buộc.");
        }

        var invalidDimension = request switch
        {
            { WeightKg: <= 0 } => "Trọng lượng phải lớn hơn 0.",
            { LengthCm: <= 0 } => "Chiều dài phải lớn hơn 0.",
            { WidthCm: <= 0 } => "Chiều rộng phải lớn hơn 0.",
            { HeightCm: <= 0 } => "Chiều cao phải lớn hơn 0.",
            { DistanceKm: <= 0 } => "Khoảng cách phải lớn hơn 0.",
            { TollFee: < 0 } => "Phí cầu đường không được âm.",
            { SecuritySurcharge: < 0 } => "Phụ phí an ninh không được âm.",
            _ => string.Empty
        };

        if (!string.IsNullOrEmpty(invalidDimension))
        {
            throw new DomainValidationException(invalidDimension);
        }
    }

    private static string Normalize(string value) => value.Trim();
}
