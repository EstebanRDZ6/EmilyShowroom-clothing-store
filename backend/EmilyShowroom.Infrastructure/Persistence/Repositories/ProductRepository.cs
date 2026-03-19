using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmilyShowroom.Infrastructure.Persistence.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Product>> GetCatalogAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .OrderBy(item => item.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetFeaturedAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .Where(item => item.IsFeatured)
            .OrderBy(item => item.Name)
            .ToListAsync(cancellationToken);
    }
}
