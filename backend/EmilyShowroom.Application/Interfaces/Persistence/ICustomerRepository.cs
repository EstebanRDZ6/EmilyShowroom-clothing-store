using EmilyShowroom.Domain.Entities;

namespace EmilyShowroom.Application.Interfaces.Persistence;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Customer>> GetCustomersWithDetailsAsync(CancellationToken cancellationToken = default);
}
