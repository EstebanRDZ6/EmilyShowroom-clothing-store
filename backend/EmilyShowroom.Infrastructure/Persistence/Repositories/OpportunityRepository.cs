using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmilyShowroom.Infrastructure.Persistence.Repositories;

public class OpportunityRepository : GenericRepository<Opportunity>, IOpportunityRepository
{
    public OpportunityRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Opportunity>> GetPipelineAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Opportunities
            .AsNoTracking()
            .Include(item => item.Customer)
            .OrderBy(item => item.Stage)
            .ToListAsync(cancellationToken);
    }
}
