using Prothia.API.Workshop.Domain.Model.Aggregates;
using Prothia.API.Workshop.Domain.Model.Queries;

namespace Prothia.API.Workshop.Application.QueryServices;

/// <summary>
/// Represents the query service for handling prosthesis queries, including retrieval of all prostheses and retrieval of a specific prosthesis by its ID. This service interacts with the prosthesis repository to perform necessary operations.
/// </summary>

public interface IProsthesisQueryService
{
    Task<IEnumerable<Prosthesis>> Handle(GetAllProsthesesQuery query, CancellationToken cancellationToken = default);
    Task<Prosthesis?> Handle(GetProsthesisByIdQuery query, CancellationToken cancellationToken = default);
}