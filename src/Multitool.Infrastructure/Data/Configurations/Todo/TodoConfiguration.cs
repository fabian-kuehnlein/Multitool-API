using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multitool.Domain.Entities.Shared;
using TodoEntity = Multitool.Domain.Entities.Todo.Todo;

namespace Multitool.Infrastructure.Data.Configurations.Todo;

public sealed class TodoConfiguration : IEntityTypeConfiguration<TodoEntity>
{
    public void Configure(EntityTypeBuilder<TodoEntity> builder)
    {
        builder.ToTable("todos");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).ValueGeneratedOnAdd();
        builder.Property(t => t.UserId).IsRequired();
        builder.Property(t => t.Title).IsRequired();
        builder.Property(t => t.Description);
        builder.Property(t => t.CategoryId).IsRequired();
        builder.Property(t => t.IsDone).IsRequired();
        builder.Property(t => t.Priority).IsRequired();
        builder.Property(t => t.DueDate);
        builder.Property(t => t.CreationDateTime).IsRequired();
        builder.Property(t => t.CompletedDateTime);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(t => t.CategoryId)
            .HasConstraintName("fk_todos_category_id");
    }
}
