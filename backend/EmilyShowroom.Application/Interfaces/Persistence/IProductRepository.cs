using EmilyShowroom.Domain.Entities;

namespace EmilyShowroom.Application.Interfaces.Persistence;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IReadOnlyList<Product>> GetCatalogAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetFeaturedAsync(CancellationToken cancellationToken = default);
}
