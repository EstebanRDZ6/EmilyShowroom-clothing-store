using AutoMapper;
using EmilyShowroom.Application.DTOs.Cart;
using EmilyShowroom.Application.DTOs.Crm;
using EmilyShowroom.Application.DTOs.Customers;
using EmilyShowroom.Application.DTOs.Orders;
using EmilyShowroom.Application.DTOs.Products;
using EmilyShowroom.Domain.Entities;

namespace EmilyShowroom.Application.Mappings;

public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        CreateMap<Category, CategoryDto>();

        CreateMap<Product, ProductDto>()
            .ForMember(destination => destination.CategoryName,
                options => options.MapFrom(source => source.Category != null ? source.Category.Name : string.Empty));

        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();

        CreateMap<Customer, CustomerDto>()
            .ForMember(destination => destination.FullName,
                options => options.MapFrom(source => $"{source.FirstName} {source.LastName}".Trim()))
            .ForMember(destination => destination.Status,
                options => options.MapFrom(source => source.Status.ToString()))
            .ForMember(destination => destination.OrderCount,
                options => options.MapFrom(source => source.Orders.Count));

        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<ContactMessage, ContactMessageDto>();
        CreateMap<CreateContactMessageDto, ContactMessage>();

        CreateMap<OrderItem, OrderItemDto>();
        CreateMap<Order, OrderDto>()
            .ForMember(destination => destination.CustomerName,
                options => options.MapFrom(source => source.Customer != null ? $"{source.Customer.FirstName} {source.Customer.LastName}".Trim() : string.Empty))
            .ForMember(destination => destination.Status,
                options => options.MapFrom(source => source.Status.ToString()));

        CreateMap<Opportunity, OpportunityDto>()
            .ForMember(destination => destination.CustomerName,
                options => options.MapFrom(source => source.Customer != null ? $"{source.Customer.FirstName} {source.Customer.LastName}".Trim() : string.Empty))
            .ForMember(destination => destination.Stage,
                options => options.MapFrom(source => source.Stage.ToString()));

        CreateMap<CartItem, CartItemDto>()
            .ForMember(destination => destination.ProductName,
                options => options.MapFrom(source => source.Product != null ? source.Product.Name : string.Empty))
            .ForMember(destination => destination.ImageUrl,
                options => options.MapFrom(source => source.Product != null ? source.Product.ImageUrl : string.Empty))
            .ForMember(destination => destination.UnitPrice,
                options => options.MapFrom(source => source.Product != null ? source.Product.Price : 0m));

        CreateMap<Cart, CartDto>()
            .ForMember(destination => destination.Total,
                options => options.MapFrom(source => source.Items.Sum(item => item.Quantity * (item.Product != null ? item.Product.Price : 0m))));
    }
}
