using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class InventoryReservationConfiguration : IEntityTypeConfiguration<InvenReservation>
    {
        public void Configure(EntityTypeBuilder<InvenReservation> builder)
        {
            builder.ToTable("inventory_reservations");
            builder.HasKey(ir => ir.Id);
            builder.HasIndex(ir => ir.InventoryId);

            builder.HasOne(ir => ir.Inventory)
                   .WithMany(i => i.InventoryReservations)
                   .HasForeignKey(ir => ir.InventoryId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
