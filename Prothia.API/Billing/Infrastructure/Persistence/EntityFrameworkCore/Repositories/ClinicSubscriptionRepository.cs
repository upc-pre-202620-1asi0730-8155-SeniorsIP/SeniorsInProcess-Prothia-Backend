using Prothia.API.Billing.Domain.Model.Aggregates;
using Prothia.API.Billing.Domain.Repositories;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Prothia.API.Billing.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// Represents a repository for managing clinic subscriptions in the billing domain using Entity Framework Core.
/// </summary>
/// <param name="context"></param>

public class ClinicSubscriptionRepository(AppDbContext context)
    : BaseRepository<ClinicSubscription>(context), IClinicSubscriptionRepository;