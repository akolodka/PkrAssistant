using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PkrAssistant.Domain.Templates;

namespace PkrAssistant.Infrastructure.Data.Configurations;

internal class TemplatePartConfiguration : IEntityTypeConfiguration<TemplatePart>
{
    public void Configure(EntityTypeBuilder<TemplatePart> builder)
    {
        // builder.ToTable() не требутся, потому что это абстрактная база без таблицы
        // table-per-concrete: каждая concrete-таблица содержит все колонки, включая унаследованные от базы
        builder.UseTpcMappingStrategy();

        // ключ иерархии задаётся здесь один раз и наследуется всеми template parts
        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.FileName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(entity => entity.FileContent)
            .IsRequired();

        builder.Property(entity => entity.Type);
    }
}
