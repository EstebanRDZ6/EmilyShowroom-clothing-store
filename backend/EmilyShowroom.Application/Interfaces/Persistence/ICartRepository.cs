using EmilyShowroom.Domain.Entities;

namespace EmilyShowroom.Application.Interfaces.Persistence;

public interface ICartRepository : IGenericRepository<Cart>
{
    Task<Cart?> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
}
