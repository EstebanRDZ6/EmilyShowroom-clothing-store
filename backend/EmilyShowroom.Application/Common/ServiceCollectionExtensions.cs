using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;

namespace EmilyShowroom.Application.Common;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);
        services.AddValidatorsFromAssembly(typeof(ServiceCollectionExtensions).Assembly);
        services.AddFluentValidationAutoValidation();

        services.AddScoped<Interfaces.Services.IAuthService, Services.AuthService>();
        services.AddScoped<Interfaces.Services.IProductService, Services.ProductService>();
        services.AddScoped<Interfaces.Services.IOrderService, Services.OrderService>();
        services.AddScoped<Interfaces.Services.ICustomerService, Services.CustomerService>();
        services.AddScoped<Interfaces.Services.ICartService, Services.CartService>();
        services.AddScoped<Interfaces.Services.ICrmService, Services.CrmService>();
        services.AddScoped<Interfaces.Services.IAnalyticsService, Services.AnalyticsService>();

        return services;
    }
}
