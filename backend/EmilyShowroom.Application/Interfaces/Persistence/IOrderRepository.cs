using EmilyShowroom.Domain.Entities;

namespace EmilyShowroom.Application.Interfaces.Persistence;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<IReadOnlyList<Order>> GetOrdersWithDetailsAsync(CancellationToken cancellationToken = default);
}
