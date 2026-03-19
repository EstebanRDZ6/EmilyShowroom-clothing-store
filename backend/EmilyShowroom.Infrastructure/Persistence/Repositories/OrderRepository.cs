using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmilyShowroom.Infrastructure.Persistence.Repositories;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Order>> GetOrdersWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Orders
            .AsNoTracking()
            .Include(item => item.Customer)
            .Include(item => item.Items)
            .OrderByDescending(item => item.PlacedAtUtc)
            .ToListAsync(cancellationToken);
    }
}
