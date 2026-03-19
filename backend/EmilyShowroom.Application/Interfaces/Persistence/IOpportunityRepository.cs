using EmilyShowroom.Domain.Entities;

namespace EmilyShowroom.Application.Interfaces.Persistence;

public interface IOpportunityRepository : IGenericRepository<Opportunity>
{
    Task<IReadOnlyList<Opportunity>> GetPipelineAsync(CancellationToken cancellationToken = default);
}
