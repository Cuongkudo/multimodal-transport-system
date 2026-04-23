using Microsoft.EntityFrameworkCore;

namespace Chiwawa.Api.Data;

public sealed class ShipmentDbContext(DbContextOptions<ShipmentDbContext> options) : DbContext(options)
{
    public DbSet<ShippingOrderEntity> ShippingOrders => Set<ShippingOrderEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShippingOrderEntity>(builder =>
        {
            builder.ToTable("shipping_orders", "dbo");
            builder.HasKey(order => order.Id);

            builder.Property(order => order.Id).HasColumnName("id");
            builder.Property(order => order.OrderCode).HasColumnName("order_code").HasMaxLength(40);
            builder.Property(order => order.OrderType).HasColumnName("order_type").HasMaxLength(20);
            builder.Property(order => order.SenderName).HasColumnName("sender_name").HasMaxLength(120);
            builder.Property(order => order.WeightKg).HasColumnName("weight_kg").HasPrecision(10, 2);
            builder.Property(order => order.DistanceKm).HasColumnName("distance_km").HasPrecision(10, 2);
            builder.Property(order => order.LengthCm).HasColumnName("length_cm").HasPrecision(10, 2);
            builder.Property(order => order.WidthCm).HasColumnName("width_cm").HasPrecision(10, 2);
            builder.Property(order => order.HeightCm).HasColumnName("height_cm").HasPrecision(10, 2);
            builder.Property(order => order.TollFeeVnd).HasColumnName("toll_fee_vnd").HasPrecision(18, 2);
            builder.Property(order => order.IsExpress).HasColumnName("is_express");
            builder.Property(order => order.TotalCost).HasColumnName("total_cost").HasPrecision(18, 2);
            builder.Property(order => order.CreatedAt).HasColumnName("created_at");
        });
    }
}
