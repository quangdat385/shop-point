using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Domain.Entities.Communication.Configurations
{
    public class SocketInfoConfiguration : IEntityTypeConfiguration<SocketInfo>
    {
        public void Configure(EntityTypeBuilder<SocketInfo> builder)
        {
            builder.ToTable("socket_infos");
            builder.HasKey(s => s.Id);
            builder.HasIndex(s => s.Value).IsUnique();
            builder.HasIndex(s => s.UserId);
            builder.HasIndex(s => s.DeviceId).IsUnique();

            builder.HasOne<UserBase>()
                   .WithMany(u => u.SocketInfos)
                   .HasForeignKey(s => s.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.Property(e => e.CreatedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.UpdatedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAddOrUpdate();

        }
    }
}
