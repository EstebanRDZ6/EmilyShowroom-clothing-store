using AutoMapper;
using EmilyShowroom.Application.Common;
using EmilyShowroom.Application.DTOs.Crm;
using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Application.Interfaces.Services;
using EmilyShowroom.Domain.Enums;

namespace EmilyShowroom.Application.Services;

public class CrmService : ICrmService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CrmService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CrmDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var customers = await _unitOfWork.Customers.GetCustomersWithDetailsAsync(cancellationToken);
        var opportunities = await _unitOfWork.Opportunities.GetPipelineAsync(cancellationToken);

        return new CrmDashboardDto
        {
            TotalCustomers = customers.Count,
            ActiveOpportunities = opportunities.Count(item => item.Stage != OpportunityStage.Closed),
            ProjectedSalesVolume = opportunities.Where(item => item.Stage != OpportunityStage.Closed).Sum(item => item.EstimatedValue),
            Pipeline = _mapper.Map<List<OpportunityDto>>(opportunities.OrderBy(item => item.Stage).ToList())
        };
    }

    public async Task<IReadOnlyList<OpportunityDto>> GetPipelineAsync(CancellationToken cancellationToken = default)
    {
        var opportunities = await _unitOfWork.Opportunities.GetPipelineAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<OpportunityDto>>(opportunities.OrderBy(item => item.Stage).ToList());
    }

    public async Task<OpportunityDto> UpdateStageAsync(Guid id, UpdateOpportunityStageDto request, CancellationToken cancellationToken = default)
    {
        var opportunity = await _unitOfWork.Opportunities.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Opportunity not found.");
        if (!Enum.TryParse<OpportunityStage>(request.Stage, true, out var stage))
        {
            throw new BadRequestException("Invalid opportunity stage.");
        }

        opportunity.Stage = stage;
        opportunity.UpdatedAtUtc = DateTime.UtcNow;
        _unitOfWork.Opportunities.Update(opportunity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var opportunities = await _unitOfWork.Opportunities.GetPipelineAsync(cancellationToken);
        return _mapper.Map<OpportunityDto>(opportunities.First(item => item.Id == id));
    }
}
