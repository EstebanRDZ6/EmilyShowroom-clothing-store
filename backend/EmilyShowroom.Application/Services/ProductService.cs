using AutoMapper;
using EmilyShowroom.Application.Common;
using EmilyShowroom.Application.DTOs.Products;
using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Application.Interfaces.Services;
using EmilyShowroom.Domain.Entities;

namespace EmilyShowroom.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ProductDto>> GetCatalogAsync(CancellationToken cancellationToken = default)
    {
        var products = await _unitOfWork.Products.GetCatalogAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<ProductDto>>(products);
    }

    public async Task<IReadOnlyList<ProductDto>> GetFeaturedAsync(CancellationToken cancellationToken = default)
    {
        var products = await _unitOfWork.Products.GetFeaturedAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<ProductDto>>(products);
    }

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _unitOfWork.Categories.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<CategoryDto>>(categories.OrderBy(item => item.Name).ToList());
    }

    public async Task<ProductDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var products = await _unitOfWork.Products.GetCatalogAsync(cancellationToken);
        var product = products.FirstOrDefault(item => item.Id == id) ?? throw new NotFoundException("Product not found.");
        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto request, CancellationToken cancellationToken = default)
    {
        await EnsureCategoryExists(request.CategoryId, cancellationToken);

        var product = _mapper.Map<Product>(request);
        await _unitOfWork.Products.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(product.Id, cancellationToken);
    }

    public async Task<ProductDto> UpdateAsync(Guid id, UpdateProductDto request, CancellationToken cancellationToken = default)
    {
        await EnsureCategoryExists(request.CategoryId, cancellationToken);

        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Product not found.");
        _mapper.Map(request, product);
        product.UpdatedAtUtc = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Product not found.");
        _unitOfWork.Products.Delete(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureCategoryExists(Guid categoryId, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(categoryId, cancellationToken);
        if (category is null)
        {
            throw new BadRequestException("Category not found.");
        }
    }
}
