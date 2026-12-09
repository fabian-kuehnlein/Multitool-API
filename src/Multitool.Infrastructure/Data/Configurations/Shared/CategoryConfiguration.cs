using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multitool.Domain.Entities.Shared;
using Multitool.Infrastructure.Data.Converters;

namespace Multitool.Infrastructure.Data.Configurations.Shared;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories", "shared");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).ValueGeneratedOnAdd();
        builder.Property(c => c.UserId).IsRequired();
        builder.Property(c => c.Name).IsRequired();
        builder.Property(c => c.Color).HasMaxLength(9).IsRequired();
        builder.Property(c => c.IsDeleted).IsRequired();
        builder.PrimitiveCollection(c => c.ApplicableModules)
            .IsRequired()
            .ElementType()
            .HasConversion<AppModuleToStringConverter>();
    }
}
