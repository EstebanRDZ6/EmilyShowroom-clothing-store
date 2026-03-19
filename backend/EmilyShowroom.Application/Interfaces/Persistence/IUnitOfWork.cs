using EmilyShowroom.Domain.Entities;

namespace EmilyShowroom.Application.Interfaces.Persistence;

public interface IUnitOfWork
{
    IProductRepository Products { get; }
    IOrderRepository Orders { get; }
    ICustomerRepository Customers { get; }
    ICartRepository Carts { get; }
    IOpportunityRepository Opportunities { get; }
    IRefreshTokenRepository RefreshTokens { get; }
    IGenericRepository<Category> Categories { get; }
    IGenericRepository<AppUser> Users { get; }
    IGenericRepository<ContactMessage> ContactMessages { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
