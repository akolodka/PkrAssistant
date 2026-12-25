using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PkrAssistant.Domain.Templates.Parts;

namespace PkrAssistant.Infrastructure.Data.Configurations.Parts;

internal class MetrologicalInspectionPartConfiguration : IEntityTypeConfiguration<MetrologicalInspectionPart>
{
    public void Configure(EntityTypeBuilder<MetrologicalInspectionPart> builder)
    {
        builder.ToTable("metrological_inspection_parts");
    }
}
