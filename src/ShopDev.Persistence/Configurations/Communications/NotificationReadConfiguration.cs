using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Domain.Entities.Communication.Configurations
{
    public class NotificationReadConfiguration : IEntityTypeConfiguration<NotificationRead>
    {
        public void Configure(EntityTypeBuilder<NotificationRead> builder)
        {
            builder.ToTable("notification_reads");
            builder.HasKey(nr => new { nr.UserId, nr.NotificationId });

            builder.HasOne(nr => nr.Notification)
                   .WithMany(n => n.NotificationReads)
                   .HasForeignKey(nr => nr.NotificationId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(nr => nr.UserBase)
                   .WithMany(u => u.NotificationReads)
                   .HasForeignKey(nr => nr.UserId);
            builder.Property(e => e.ReadedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAdd();

        }
    }
}
