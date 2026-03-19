using Microsoft.AspNetCore.Authorization;

namespace EmilyShowroom.API.Authorization;

public class AdminOrCustomerOwnerRequirement : IAuthorizationRequirement
{
}