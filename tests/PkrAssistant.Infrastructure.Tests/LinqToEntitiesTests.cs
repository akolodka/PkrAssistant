using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PkrAssistant.Infrastructure.Data;
using PkrAssistant.Infrastructure.Data.Entities;

namespace PkrAssistant.Infrastructure.Tests;

/// <summary>
/// Тесты поведения EFCore (не контракты PkrAssistant): отложенные выполнение и материализация
/// </summary>
public class LinqToEntitiesTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    private AppDbContext _context = null!;

    private readonly List<string> _sqlLog = new();

    public async Task InitializeAsync()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .LogTo(
                message => _sqlLog.Add(message),
                LogLevel.Information)
            .Options;

        _context = new AppDbContext(options);
        await _context.Database.EnsureCreatedAsync();

    }
    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task IQueryable_WithoutMaterialization_HasEmptyLog()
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

        // SaveChangesAsync отправляет SQL запрос INSERT => лог заполняется
        _sqlLog.Clear();

        // Act
        var result = _context.Set<VerifierEntity>()
            .Where(entity => entity.Id == verifier.Id);

        // Assert
        Assert.Empty(_sqlLog);
    }

    [Fact]
    public async Task IQueryable_WithToListMaterialization_HasDataLog()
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

        // SaveChangesAsync отправляет SQL запрос INSERT => лог заполняется
        _sqlLog.Clear();

        // Act
        var result = _context.Set<VerifierEntity>()
            .Where(entity => entity.Id == verifier.Id)
            .ToList();

        // Assert
        Assert.Contains(
            _sqlLog,
            message => message.Contains("SELECT"));
    }
}
