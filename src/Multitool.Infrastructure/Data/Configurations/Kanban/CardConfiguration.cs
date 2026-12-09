using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multitool.Domain.Entities.Identity;
using Multitool.Domain.Entities.Kanban;
using Multitool.Domain.Entities.Shared;

namespace Multitool.Infrastructure.Data.Configurations.Kanban;

public sealed class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.ToTable("cards", "kanban");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();
        builder.Property(c => c.ColumnId).IsRequired();
        builder.Property(c => c.Title).IsRequired();
        builder.Property(c => c.Position).IsRequired();
        builder.Property(c => c.CreatedByUserId).IsRequired();
        builder.Property(c => c.CreatedAt).IsRequired();
        builder.HasOne(c => c.Column).WithMany(col => col.Cards)
            .HasForeignKey(c => c.ColumnId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<User>().WithMany().HasForeignKey(c => c.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(c => new { c.ColumnId, c.Position });

        // m:n Card <-> Category: technical join table, no domain entity
        builder.HasMany(c => c.Categories)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "card_categories",
                j => j.HasOne<Category>().WithMany().HasForeignKey("category_id")
                    .OnDelete(DeleteBehavior.Restrict),
                j => j.HasOne<Card>().WithMany().HasForeignKey("card_id")
                    .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("card_id", "category_id");
                    j.ToTable("card_categories", "kanban");
                });
    }
}
