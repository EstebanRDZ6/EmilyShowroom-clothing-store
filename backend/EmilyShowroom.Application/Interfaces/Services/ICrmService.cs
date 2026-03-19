using EmilyShowroom.Application.DTOs.Crm;

namespace EmilyShowroom.Application.Interfaces.Services;

public interface ICrmService
{
    Task<CrmDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OpportunityDto>> GetPipelineAsync(CancellationToken cancellationToken = default);
    Task<OpportunityDto> UpdateStageAsync(Guid id, UpdateOpportunityStageDto request, CancellationToken cancellationToken = default);
}
