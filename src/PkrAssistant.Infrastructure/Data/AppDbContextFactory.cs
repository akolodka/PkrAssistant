using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;

namespace PkrAssistant.Infrastructure.Data;

internal sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string DefaultConnectionName = "DefaultConnection";

    public AppDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<AppDbContextFactory>(optional: true) // Без optional:true возникает исключение, если хранилище секретов отсутствует
            .AddEnvironmentVariables() // Переопределяет строку user-secrets
            .Build();

        var connectionString = configuration.GetConnectionString(DefaultConnectionName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string не найдена. " +
                $"Задайте её одним из способов. Каждый последующий способ переопределяет предыдущий:\n" +
                $"1. User Secrets (рекомендуется):\n" +
                $"   dotnet user-secrets set \"ConnectionStrings:{DefaultConnectionName}\" \"your_connection_string\" --project src/PkrAssistant.Infrastructure/PkrAssistant.Infrastructure.csproj\n" +
                $"2. Environment variable:\n" +
                $"   $env:ConnectionStrings__{DefaultConnectionName} = \"your_connection_string\"");
        }

        var builder = new DbContextOptionsBuilder<AppDbContext>();

        builder.UseNpgsql(connectionString);

        var context = new AppDbContext(builder.Options);

        return context;
    }
}
