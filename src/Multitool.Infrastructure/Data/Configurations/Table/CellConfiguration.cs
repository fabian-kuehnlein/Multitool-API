using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multitool.Domain.Entities.Table;

namespace Multitool.Infrastructure.Data.Configurations.Table;

public sealed class CellConfiguration : IEntityTypeConfiguration<Cell>
{
    public void Configure(EntityTypeBuilder<Cell> builder)
    {
        builder.ToTable("cells", "table");
        builder.HasKey(c => new { c.RowId, c.ColumnId });

        builder.HasOne(c => c.Row)
            .WithMany(r => r.Cells)
            .HasForeignKey(c => c.RowId)
            .HasConstraintName("fk_table_cells_row_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Column)
            .WithMany()
            .HasForeignKey(c => c.ColumnId)
            .HasConstraintName("fk_table_cells_column_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => new { c.ColumnId, c.ValInt }).HasDatabaseName("idx_cell_int");
        builder.HasIndex(c => new { c.ColumnId, c.ValDec }).HasDatabaseName("idx_cell_dec");
        builder.HasIndex(c => new { c.ColumnId, c.ValDate }).HasDatabaseName("idx_cell_date");
    }
}
