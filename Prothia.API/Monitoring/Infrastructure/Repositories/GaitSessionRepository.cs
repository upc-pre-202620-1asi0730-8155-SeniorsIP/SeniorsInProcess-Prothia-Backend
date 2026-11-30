using Microsoft.EntityFrameworkCore;
using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Monitoring.Domain.Repositories;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Prothia.API.Monitoring.Infrastructure.Repositories;

/// <summary>
/// Represents a repository for managing GaitSession entities in the monitoring domain, providing methods to retrieve gait sessions based on specific criteria such as patient ID. This class extends the BaseRepository class, inheriting basic CRUD operations while adding domain-specific query capabilities for gait sessions. It utilizes Entity Framework Core for data access and supports asynchronous operations with cancellation tokens.
/// </summary>
/// <param name="context"></param>
public class GaitSessionRepository(AppDbContext context)
    : BaseRepository<GaitSession>(context), IGaitSessionRepository
{
    public async Task<IEnumerable<GaitSession>> FindAllAsync(PatientId? patientId,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<GaitSession>().AsNoTracking();
        if (patientId is not null) query = query.Where(s => s.PatientId == patientId);
        var results = await query.ToListAsync(cancellationToken);
        return results.OrderByDescending(s => s.RecordedAt).ToList();
    }
}