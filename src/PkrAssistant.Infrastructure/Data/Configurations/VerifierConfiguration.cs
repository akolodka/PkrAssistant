using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PkrAssistant.Domain.Personnel;

namespace PkrAssistant.Infrastructure.Data.Configurations;

/// <summary>
/// Конфигурация EF Core сущности Verifier
/// </summary>
internal class VerifierConfiguration : IEntityTypeConfiguration<Verifier>
{
    public void Configure(EntityTypeBuilder<Verifier> builder)
    {
        builder.ToTable("verifiers");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.LastName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(entity => entity.FirstName)
            .IsRequired()
            .HasMaxLength(200);

        // Отчество не обязательно
        builder.Property(entity => entity.Patronymic)
            .HasMaxLength(200);

        builder.Property(entity => entity.Position)
            .IsRequired()
            .HasMaxLength(200);
    }
}
