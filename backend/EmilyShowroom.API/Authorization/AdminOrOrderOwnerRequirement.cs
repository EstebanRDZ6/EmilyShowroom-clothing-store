using Microsoft.AspNetCore.Authorization;

namespace EmilyShowroom.API.Authorization;

public class AdminOrOrderOwnerRequirement : IAuthorizationRequirement
{
}