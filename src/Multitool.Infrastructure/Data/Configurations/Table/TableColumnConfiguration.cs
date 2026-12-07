using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multitool.Domain.Entities.Table;

namespace Multitool.Infrastructure.Data.Configurations.Table;

public sealed class TableColumnConfiguration : IEntityTypeConfiguration<TableColumn>
{
    public void Configure(EntityTypeBuilder<TableColumn> builder)
    {
        builder.ToTable("columns", "table");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.HasOne(c => c.Table)
            .WithMany(t => t.Columns)
            .HasForeignKey(c => c.TableId)
            .HasConstraintName("fk_table_columns_table_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(c => c.Name).HasMaxLength(120).IsRequired();
        builder.Property(c => c.DataType).HasConversion<string>().IsRequired();
        builder.Property(c => c.ColOrder).IsRequired();
    }
}
