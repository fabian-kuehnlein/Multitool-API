using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multitool.Domain.Entities.Kanban;

namespace Multitool.Infrastructure.Data.Configurations.Kanban;

public sealed class BoardColumnConfiguration : IEntityTypeConfiguration<BoardColumn>
{
    public void Configure(EntityTypeBuilder<BoardColumn> builder)
    {
        builder.ToTable("columns", "kanban");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();
        builder.Property(c => c.BoardId).IsRequired();
        builder.Property(c => c.Name).IsRequired();
        builder.Property(c => c.Position).IsRequired();
        builder.HasOne(c => c.Board).WithMany(b => b.Columns)
            .HasForeignKey(c => c.BoardId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(c => new { c.BoardId, c.Position });
    }
}
