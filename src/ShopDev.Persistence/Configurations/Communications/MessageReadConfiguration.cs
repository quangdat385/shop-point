using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class MessageReadConfiguration : IEntityTypeConfiguration<MessageRead>
    {
        public void Configure(EntityTypeBuilder<MessageRead> builder)
        {
            builder.ToTable("message_reads");
            builder.HasKey(mr => new { mr.MessageId, mr.UserId });

            builder.HasOne(mr => mr.Message)
                   .WithMany(m => m.MessageReads)
                   .HasForeignKey(mr => mr.MessageId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(mr => mr.UserBase)
                   .WithMany(ub => ub.MessageReads)
                   .HasForeignKey(mr => mr.UserId);

            builder.Property(e => e.ReadedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAdd();
        }
    }
}
