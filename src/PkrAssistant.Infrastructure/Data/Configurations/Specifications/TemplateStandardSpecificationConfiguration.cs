using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PkrAssistant.Domain.Templates.Specifications;

namespace PkrAssistant.Infrastructure.Data.Configurations.Specifications;

internal class TemplateStandardSpecificationConfiguration : IEntityTypeConfiguration<TemplateStandardSpecification>
{
    public void Configure(EntityTypeBuilder<TemplateStandardSpecification> builder)
    {
        builder.ToTable("template_standard_specifications");

        builder.HasKey(entity => entity.Id);
    }
}
