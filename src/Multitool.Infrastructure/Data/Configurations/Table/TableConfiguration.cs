using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multitool.Domain.Entities.Table;

namespace Multitool.Infrastructure.Data.Configurations.Table;

public sealed class TableConfiguration : IEntityTypeConfiguration<Multitool.Domain.Entities.Table.Table>
{
    public void Configure(EntityTypeBuilder<Multitool.Domain.Entities.Table.Table> builder)
    {
        builder.ToTable("tables", "table");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).ValueGeneratedOnAdd();
        builder.Property(t => t.UserId).IsRequired();
        builder.Property(t => t.Name).HasMaxLength(120).IsRequired();
        builder.Property(t => t.CreatedAt).IsRequired();
    }
}
