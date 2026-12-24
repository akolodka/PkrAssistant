using Microsoft.EntityFrameworkCore;
using PkrAssistant.Application.Repositories;
using PkrAssistant.Domain.Personnel;
using PkrAssistant.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PkrAssistant.Infrastructure.Repositories;

internal class VerifierRepository : IVerifierRepository
{
    private readonly AppDbContext _context;

    public VerifierRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Verifier verifier, CancellationToken cancellationToken = default)
    {
        // Cинхронно, потому что Id генерится в домене
        _context.Set<Verifier>()
            .Add(verifier);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Verifier>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.Set<Verifier>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var domains = entities
            .ToList()
            .AsReadOnly();

        return domains;
    }

    public async Task<Verifier?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Set<Verifier>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                entity => entity.Id == id,
                cancellationToken);

        if (entity is null)
        {
            return null;
        }

        return entity;
    }
}
