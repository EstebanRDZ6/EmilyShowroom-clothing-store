using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmilyShowroom.Infrastructure.Persistence.Repositories;

public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await Context.Customers.FirstOrDefaultAsync(item => item.Email == email, cancellationToken);
    }

    public async Task<IReadOnlyList<Customer>> GetCustomersWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Customers
            .AsNoTracking()
            .Include(item => item.Orders)
            .Include(item => item.Opportunities)
            .OrderBy(item => item.FirstName)
            .ThenBy(item => item.LastName)
            .ToListAsync(cancellationToken);
    }
}
