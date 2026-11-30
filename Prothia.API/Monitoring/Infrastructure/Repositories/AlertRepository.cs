using Microsoft.EntityFrameworkCore;
using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Monitoring.Domain.Repositories;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Prothia.API.Monitoring.Infrastructure.Repositories;

/// <summary>
/// Represents a repository for managing Alert entities in the monitoring domain, providing methods to retrieve alerts based on specific criteria such as patient ID and alert status. This class extends the BaseRepository class, inheriting basic CRUD operations while implementing the IAlertRepository interface to provide domain-specific query capabilities for alerts.
/// </summary>
/// <param name="context"></param>
public class AlertRepository(AppDbContext context) : BaseRepository<Alert>(context), IAlertRepository
{
    public async Task<IEnumerable<Alert>> FindAllAsync(PatientId? patientId, EAlertStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<Alert>().AsNoTracking();
        if (patientId is not null) query = query.Where(a => a.PatientId == patientId);
        if (status is not null)
        {
            var statusValue = status.Value;
            query = query.Where(a => a.Status == statusValue);
        }

        var results = await query.ToListAsync(cancellationToken);
        return results.OrderByDescending(a => a.OccurredAt).ToList();
    }
}