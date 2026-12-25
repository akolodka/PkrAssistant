using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PkrAssistant.Domain.Templates.Parts;

namespace PkrAssistant.Infrastructure.Data.Configurations.Parts;

internal class FooterTemplatePartConfiguration : IEntityTypeConfiguration<FooterTemplatePart>
{
    public void Configure(EntityTypeBuilder<FooterTemplatePart> builder)
    {
        builder.ToTable("footer_template_parts");
    }
}
