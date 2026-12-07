using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multitool.Domain.Entities.Identity;
using Multitool.Domain.Entities.Kanban;
using Multitool.Domain.Entities.Shared;

namespace Multitool.Infrastructure.Data.Configurations.Kanban;

public sealed class BoardConfiguration : IEntityTypeConfiguration<Board>
{
    public void Configure(EntityTypeBuilder<Board> builder)
    {
        builder.ToTable("boards", "kanban");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedOnAdd();
        builder.Property(b => b.Name).IsRequired();
        builder.Property(b => b.OwnerId).IsRequired();
        builder.Property(b => b.CreatedAt).IsRequired();
        builder.HasIndex(b => b.OwnerId).HasDatabaseName("ix_boards_owner_id");
        builder.HasOne<User>().WithMany().HasForeignKey(b => b.OwnerId)
            .HasConstraintName("fk_boards_owner_id").OnDelete(DeleteBehavior.Restrict);
        // No HasQueryFilter

        // m:n Board <-> User: technical join table, no domain entity
        builder.HasMany(b => b.Members)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "board_members",
                j => j.HasOne<User>().WithMany().HasForeignKey("user_id")
                    .OnDelete(DeleteBehavior.Restrict),
                j => j.HasOne<Board>().WithMany().HasForeignKey("board_id")
                    .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("board_id", "user_id");
                    j.ToTable("board_members", "kanban");
                    j.HasIndex("user_id").HasDatabaseName("ix_board_members_user_id");
                });

        // m:n Board <-> Category: per-board tag whitelist, no domain entity
        builder.HasMany(b => b.Categories)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "board_categories",
                j => j.HasOne<Category>().WithMany().HasForeignKey("category_id")
                    .OnDelete(DeleteBehavior.Restrict),
                j => j.HasOne<Board>().WithMany().HasForeignKey("board_id")
                    .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("board_id", "category_id");
                    j.ToTable("board_categories", "kanban");
                    j.HasIndex("category_id").HasDatabaseName("ix_board_categories_category_id");
                });
    }
}
