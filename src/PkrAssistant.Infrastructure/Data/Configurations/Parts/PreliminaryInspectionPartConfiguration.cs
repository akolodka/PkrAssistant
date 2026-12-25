using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PkrAssistant.Domain.Templates.Parts;

namespace PkrAssistant.Infrastructure.Data.Configurations.Parts;

internal class PreliminaryInspectionPartConfiguration : IEntityTypeConfiguration<PreliminaryInspectionPart>
{
    public void Configure(EntityTypeBuilder<PreliminaryInspectionPart> builder)
    {
        builder.ToTable("preliminary_inspection_parts");
    }
}
