using Microsoft.EntityFrameworkCore;
using Prothia.API.Prescriptions.Domain.Model.Aggregates;
using Prothia.API.Prescriptions.Domain.Model.ValueObjects;
using Prothia.API.Prescriptions.Domain.Repositories;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Prothia.API.Prescriptions.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     EF Core repository implementation for <see cref="Prescription" /> aggregates.
///     Overrides base lookups to eagerly load <c>Exercises</c> (using split queries on no-tracking reads to avoid Cartesian explosion).
/// </summary>
public class PrescriptionRepository(AppDbContext context)
    : BaseRepository<Prescription>(context), IPrescriptionRepository
{
    /// <summary>Loads a tracked prescription together with its child exercises for update operations.</summary>
    public override async Task<Prescription?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var prescriptionId = new PrescriptionId(id);
        return await Context.Set<Prescription>()
            .Include(p => p.Exercises)
            .FirstOrDefaultAsync(p => p.Id == prescriptionId, cancellationToken);
    }

    /// <inheritdoc />
    public override async Task<Prescription?> FindByIdAsNoTrackingAsync(int id,
        CancellationToken cancellationToken = default)
    {
        return await FindByIdAsNoTrackingAsync(new PrescriptionId(id), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Prescription?> FindByIdAsNoTrackingAsync(PrescriptionId id,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Prescription>()
            .AsNoTracking()
            .AsSplitQuery()
            .Include(p => p.Exercises)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public override async Task<IEnumerable<Prescription>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<Prescription>()
            .Include(p => p.Exercises)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public override async Task<IEnumerable<Prescription>> ListAsNoTrackingAsync(
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Prescription>()
            .AsNoTracking()
            .AsSplitQuery()
            .Include(p => p.Exercises)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Prescription>> ListByPatientIdAsync(PatientId patientId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Prescription>()
            .AsNoTracking()
            .AsSplitQuery()
            .Include(p => p.Exercises)
            .Where(p => p.PatientId == patientId)
            .ToListAsync(cancellationToken);
    }
}
