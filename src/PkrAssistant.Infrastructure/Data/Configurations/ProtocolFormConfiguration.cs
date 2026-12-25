using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PkrAssistant.Domain.Protocols;

namespace PkrAssistant.Infrastructure.Data.Configurations;

/// <summary>
/// Конфигурация EF Core сущности ProtocolForm
/// </summary>
internal class ProtocolFormConfiguration : IEntityTypeConfiguration<ProtocolForm>
{
    public void Configure(EntityTypeBuilder<ProtocolForm> builder)
    {
        builder.ToTable("protocol_forms");

        builder.HasKey(entity => entity.Id);

        // Для ускорения поиска по имени
        builder.HasIndex(entity => entity.Name);

        builder.Property(entity => entity.Name)
            .IsRequired() // Только для ссылочных (nullable) типов
            .HasMaxLength(200);

        builder.Property(entity => entity.TemplateFileId);

        // Новые формы активны по умолчанию.
        builder.Property(entity => entity.IsActive)
            .HasDefaultValue(true);

        // Использовать .HasDefaultValueSql("now()"), чтобы в базе была метка времени на момент создания сущности
        // если передать DateTime.Date, то фиксируется дата на момент миграции
        builder.Property(entity => entity.CreatedAt)
            .HasDefaultValueSql("now()");

        builder.Property(entity => entity.UpdatedAt)
            .HasDefaultValueSql("now()");
    }
}
