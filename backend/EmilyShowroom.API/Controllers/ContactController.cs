using EmilyShowroom.Application.DTOs.Customers;
using EmilyShowroom.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmilyShowroom.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public ContactController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<ContactMessageDto>> Create([FromBody] CreateContactMessageDto request, CancellationToken cancellationToken)
    {
        return Ok(await _customerService.CreateContactMessageAsync(request, cancellationToken));
    }
}
