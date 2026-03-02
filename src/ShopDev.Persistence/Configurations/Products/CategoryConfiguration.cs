using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("categories");
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => e.Name).IsUnique();
            builder.HasIndex(e => e.Slug).IsUnique();

            builder.HasOne<Category>()
                   .WithMany(c => c.ChildCategories)
                   .HasForeignKey(c => c.ParentId);

            // Note: EF migrations will emit this SQL for MySQL provider that supports it.
            builder.HasAnnotation("MySql:FullTextIndex", new[] { nameof(Category.Name) });

            // Cấu hình CreatedAt tự sinh bởi database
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
