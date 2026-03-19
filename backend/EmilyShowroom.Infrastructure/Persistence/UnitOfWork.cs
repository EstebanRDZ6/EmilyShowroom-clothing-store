using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Domain.Entities;
using EmilyShowroom.Infrastructure.Persistence.Repositories;

namespace EmilyShowroom.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Products = new ProductRepository(context);
        Orders = new OrderRepository(context);
        Customers = new CustomerRepository(context);
        Carts = new CartRepository(context);
        Opportunities = new OpportunityRepository(context);
        RefreshTokens = new RefreshTokenRepository(context);
        Categories = new GenericRepository<Category>(context);
        Users = new GenericRepository<AppUser>(context);
        ContactMessages = new GenericRepository<ContactMessage>(context);
    }

    public IProductRepository Products { get; }
    public IOrderRepository Orders { get; }
    public ICustomerRepository Customers { get; }
    public ICartRepository Carts { get; }
    public IOpportunityRepository Opportunities { get; }
    public IRefreshTokenRepository RefreshTokens { get; }
    public IGenericRepository<Category> Categories { get; }
    public IGenericRepository<AppUser> Users { get; }
    public IGenericRepository<ContactMessage> ContactMessages { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
