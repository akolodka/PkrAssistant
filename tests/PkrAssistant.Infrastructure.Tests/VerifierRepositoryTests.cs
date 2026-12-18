using System;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PkrAssistant.Domain.Personnel;
using PkrAssistant.Infrastructure.Data;
using PkrAssistant.Infrastructure.Data.Entities;
using PkrAssistant.Infrastructure.Repositories;

namespace PkrAssistant.Infrastructure.Tests;

public class VerifierRepositoryTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!; // null! убирает предупреждение CS8618
    private AppDbContext _context = null!;

    public async Task InitializeAsync() // Выполняется перед каждым тестом
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);

        await _context.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync() // Выполняется после каждого теста
    {
        await _context.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsVerifiers()
    {
        // Arrange
        var verifier = new VerifierEntity
        {
            Id = Guid.NewGuid(),
            LastName = "Иванов",
            FirstName = "Иван",
            Patronymic = "Иванович",
            Position = "Инженер"
        };

        await _context.AddAsync(verifier);
        await _context.SaveChangesAsync();

        var repo = new VerifierRepository(_context);

        // Act
        var entities = await repo.GetAllAsync();

        // Assert
        Assert.Single(entities);

        var result = entities[0];

        Assert.Equal(verifier.Id, result.Id);
        Assert.Equal(verifier.FirstName, result.FirstName);

        Assert.Equal(verifier.LastName, result.LastName);
        Assert.Equal(verifier.Patronymic, result.Patronymic);

        Assert.Equal(verifier.Position, result.Position);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ReturnsVerifier()
    {
        // Arrange
        var verifier = new VerifierEntity
        {
            Id = Guid.NewGuid(),
            LastName = "Иванов",
            FirstName = "Иван",
            Patronymic = "Иванович",
            Position = "Инженер"
        };

        await _context.AddAsync(verifier);
        await _context.SaveChangesAsync();

        var repo = new VerifierRepository(_context);

        // Act
        var result = await repo.GetByIdAsync(verifier.Id);

        // Assert
        Assert.NotNull(result);

        Assert.Equal(verifier.Id, result.Id);
        Assert.Equal(verifier.FirstName, result.FirstName);

        Assert.Equal(verifier.LastName, result.LastName);
        Assert.Equal(verifier.Patronymic, result.Patronymic);

        Assert.Equal(verifier.Position, result.Position);
    }

    [Fact]
    public async Task GetByIdAsync_WithNotExistingId_ReturnsNull()
    {
        // Arrange
        var repo = new VerifierRepository(_context);

        // Act
        var result = await repo.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_Success()
    {
        // Arrange
        var verifier = new Verifier(
            lastName: "Иванов",
            firstName: "Иван",
            patronymic: "Иванович",
            position: "Инженер"
        );

        var repo = new VerifierRepository(_context);

        // Act
        await repo.AddAsync(verifier);

        // Assert
        var result = await _context.Set<VerifierEntity>()
            .AsNoTracking() // чтобы точно вернуть из БД, а не кеша
            .FirstOrDefaultAsync(entity => entity.Id == verifier.Id);

        Assert.NotNull(result);

        Assert.Equal(verifier.Id, result.Id);
        Assert.Equal(verifier.FirstName, result.FirstName);

        Assert.Equal(verifier.LastName, result.LastName);
        Assert.Equal(verifier.Patronymic, result.Patronymic);

        Assert.Equal(verifier.Position, result.Position);
    }
}
