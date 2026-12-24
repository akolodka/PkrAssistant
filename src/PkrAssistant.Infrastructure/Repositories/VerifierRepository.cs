using Microsoft.EntityFrameworkCore;
using PkrAssistant.Application.Repositories;
using PkrAssistant.Domain.Personnel;
using PkrAssistant.Infrastructure.Data;
using System;
using System.Collections.Generic;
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
        var verifiers = await _context.Set<Verifier>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return verifiers;
    }

    public async Task<Verifier?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var verifier = await _context.Set<Verifier>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                verifier => verifier.Id == id,
                cancellationToken);

        return verifier;
    }
}
