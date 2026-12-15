using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PkrAssistant.Domain.Personnel;
using PkrAssistant.Infrastructure.Data;
using PkrAssistant.Infrastructure.Data.Entities;
using PkrAssistant.Infrastructure.Repositories;

namespace PkrAssistant.Infrastructure.Tests;

public class VerifierRepositoryTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!; // Чтобы убрать предупреждение CS8618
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

        Assert.Equal(result.Id, verifier.Id);
        Assert.Equal(result.FirstName, verifier.FirstName);

        Assert.Equal(result.LastName, verifier.LastName);
        Assert.Equal(result.Patronymic, verifier.Patronymic);

        Assert.Equal(result.Position, verifier.Position);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistsId_ReturnsVerifier()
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

        Assert.Equal(result.Id, verifier.Id);
        Assert.Equal(result.FirstName, verifier.FirstName);

        Assert.Equal(result.LastName, verifier.LastName);
        Assert.Equal(result.Patronymic, verifier.Patronymic);

        Assert.Equal(result.Position, verifier.Position);
    }

    [Fact]
    public async Task GetByIdAsync_WithNotExistId_ReturnNull()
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
        var entity = await _context.Set<VerifierEntity>()
            .FindAsync(verifier.Id);

        Assert.NotNull(entity);

        Assert.Equal(entity.Id, verifier.Id);
        Assert.Equal(entity.FirstName, verifier.FirstName);

        Assert.Equal(entity.LastName, verifier.LastName);
        Assert.Equal(entity.Patronymic, verifier.Patronymic);

        Assert.Equal(entity.Position, verifier.Position);
    }
}
