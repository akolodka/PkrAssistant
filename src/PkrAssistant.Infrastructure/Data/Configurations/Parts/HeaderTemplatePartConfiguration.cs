using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PkrAssistant.Domain.Templates.Parts;

namespace PkrAssistant.Infrastructure.Data.Configurations.Parts;

internal class HeaderTemplatePartConfiguration : IEntityTypeConfiguration<HeaderTemplatePart>
{
    public void Configure(EntityTypeBuilder<HeaderTemplatePart> builder)
    {
        builder.ToTable("header_template_parts");
    }
}
