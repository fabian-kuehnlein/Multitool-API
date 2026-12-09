using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multitool.Domain.Entities.Table;

namespace Multitool.Infrastructure.Data.Configurations.Table;

public sealed class RowConfiguration : IEntityTypeConfiguration<Row>
{
    public void Configure(EntityTypeBuilder<Row> builder)
    {
        builder.ToTable("rows", "table");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).ValueGeneratedOnAdd();

        builder.HasOne(r => r.Table)
            .WithMany(t => t.Rows)
            .HasForeignKey(r => r.TableId)
            .HasConstraintName("fk_table_rows_table_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(r => r.CreatedAt).IsRequired();
        builder.Property(r => r.RowOrder).IsRequired();
    }
}
