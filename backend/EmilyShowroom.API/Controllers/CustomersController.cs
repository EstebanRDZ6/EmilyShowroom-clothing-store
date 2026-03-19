using EmilyShowroom.Application.DTOs.Customers;
using EmilyShowroom.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmilyShowroom.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = Authorization.AuthorizationPolicies.AdminOnly)]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _customerService.GetAllAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerDto request, CancellationToken cancellationToken)
    {
        return Ok(await _customerService.CreateAsync(request, cancellationToken));
    }
}
