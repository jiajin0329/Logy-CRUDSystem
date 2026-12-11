using Logy.CRUDSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logy.CRUDSystem.Infrastructure.Persistence.Configurations;

internal sealed class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
{
    public void Configure(EntityTypeBuilder<TodoItem> builder)
    {
        builder.ToTable("TodoItems");
        builder.HasKey(todo => todo.Id);
        builder.Property(todo => todo.Id).HasColumnType("uniqueidentifier").ValueGeneratedNever();
        builder.Property(todo => todo.CreatedAt).HasColumnType("datetimeoffset").IsRequired();
        builder.Property(todo => todo.UpdatedAt).HasColumnType("datetimeoffset").IsRequired(false);
        builder.Property(todo => todo.Title).IsUnicode().HasMaxLength(TodoItem.MaxTitleLength).IsRequired();
        builder.Property(todo => todo.Description).IsUnicode().HasMaxLength(TodoItem.MaxDescriptionLength).IsRequired(false);
        builder.Property(todo => todo.Status).HasConversion<int>().HasColumnType("int").IsRequired();
    }
}
