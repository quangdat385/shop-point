namespace ShopDev.Persistence.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using ShopDev.Domain.Entities;
    public class UserFriendConfiguration : IEntityTypeConfiguration<UserFriend>
    {
        public void Configure(EntityTypeBuilder<UserFriend> builder)
        {
            builder.ToTable("user_friends");
            builder.HasKey(uf => uf.Id);

            builder.HasIndex(uf => uf.UserId);
            builder.HasIndex(uf => uf.FriendId);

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
