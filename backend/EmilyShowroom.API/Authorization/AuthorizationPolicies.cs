namespace EmilyShowroom.API.Authorization;

public static class AuthorizationPolicies
{
    public const string AdminOnly = "AdminOnly";
    public const string AdminOrCustomerOwner = "AdminOrCustomerOwner";
    public const string AdminOrOrderOwner = "AdminOrOrderOwner";
}