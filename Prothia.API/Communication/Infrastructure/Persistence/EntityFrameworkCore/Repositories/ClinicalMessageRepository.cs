using Microsoft.EntityFrameworkCore;
using Prothia.API.Communication.Domain.Model.Aggregates;
using Prothia.API.Communication.Domain.Repositories;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Prothia.API.Communication.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class ClinicalMessageRepository(AppDbContext context)
    : BaseRepository<ClinicalMessage>(context), IClinicalMessageRepository
{
    public async Task<IEnumerable<ClinicalMessage>> ListByScopeAsync(
        int? patientId,
        int? clinicalProfessionalId,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<ClinicalMessage>().AsNoTracking();

        if (patientId.HasValue)
            query = query.Where(m => m.PatientId == patientId.Value);

        if (clinicalProfessionalId.HasValue)
            query = query.Where(m => m.ClinicalProfessionalId == clinicalProfessionalId.Value);

        return await query.OrderBy(m => m.Id).ToListAsync(cancellationToken);
    }
}