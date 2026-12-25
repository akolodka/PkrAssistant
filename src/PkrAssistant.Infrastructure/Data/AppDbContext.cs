using Microsoft.EntityFrameworkCore;
using PkrAssistant.Infrastructure.Data.Configurations;
using PkrAssistant.Infrastructure.Data.Configurations.Parts;
using PkrAssistant.Infrastructure.Data.Configurations.Specifications;

namespace PkrAssistant.Infrastructure.Data;

internal class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new VerifierConfiguration());
        modelBuilder.ApplyConfiguration(new ProtocolFormConfiguration());

        modelBuilder.ApplyConfiguration(new TemplatePartConfiguration());
        modelBuilder.ApplyConfiguration(new FooterTemplatePartConfiguration());

        modelBuilder.ApplyConfiguration(new HeaderTemplatePartConfiguration());
        modelBuilder.ApplyConfiguration(new MetrologicalInspectionPartConfiguration());

        modelBuilder.ApplyConfiguration(new NeckTemplatePartConfiguration());
        modelBuilder.ApplyConfiguration(new PreliminaryInspectionPartConfiguration());

        modelBuilder.ApplyConfiguration(new TemplateStandardSpecificationConfiguration());
    }
}
