using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PkrAssistant.Domain.Templates.Parts;

namespace PkrAssistant.Infrastructure.Data.Configurations.Parts;

internal class NeckTemplatePartConfiguration : IEntityTypeConfiguration<NeckTemplatePart>
{
    public void Configure(EntityTypeBuilder<NeckTemplatePart> builder)
    {
        builder.ToTable("neck_template_parts");
    }
}
