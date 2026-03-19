using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmilyShowroom.Infrastructure.Persistence.Repositories;

public class CartRepository : GenericRepository<Cart>, ICartRepository
{
    public CartRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Cart?> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await Context.Carts
            .Include(item => item.Items)
            .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(item => item.CustomerId == customerId, cancellationToken);
    }
}
