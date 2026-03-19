using EmilyShowroom.Application.DTOs.Crm;
using EmilyShowroom.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmilyShowroom.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = Authorization.AuthorizationPolicies.AdminOnly)]
public class CrmController : ControllerBase
{
    private readonly ICrmService _crmService;

    public CrmController(ICrmService crmService)
    {
        _crmService = crmService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<CrmDashboardDto>> GetDashboard(CancellationToken cancellationToken)
    {
        return Ok(await _crmService.GetDashboardAsync(cancellationToken));
    }

    [HttpGet("pipeline")]
    public async Task<ActionResult<IReadOnlyList<OpportunityDto>>> GetPipeline(CancellationToken cancellationToken)
    {
        return Ok(await _crmService.GetPipelineAsync(cancellationToken));
    }

    [HttpPatch("opportunities/{id:guid}/stage")]
    public async Task<ActionResult<OpportunityDto>> UpdateStage(Guid id, [FromBody] UpdateOpportunityStageDto request, CancellationToken cancellationToken)
    {
        return Ok(await _crmService.UpdateStageAsync(id, request, cancellationToken));
    }
}
