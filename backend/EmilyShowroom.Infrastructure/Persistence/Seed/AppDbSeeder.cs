using EmilyShowroom.Domain.Entities;
using EmilyShowroom.Domain.Enums;
using EmilyShowroom.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmilyShowroom.Infrastructure.Persistence.Seed;

public static class AppDbSeeder
{
    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);

        if (await context.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var hasher = new BcryptPasswordHasher();

        var womenCategory = new Category
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Women",
            Slug = "women",
            Description = "Premium women collections"
        };

        var menCategory = new Category
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Men",
            Slug = "men",
            Description = "Contemporary men essentials"
        };

        var accessoriesCategory = new Category
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = "Accessories",
            Slug = "accessories",
            Description = "Curated accessories and complements"
        };

        var products = new List<Product>
        {
            new()
            {
                Name = "Ivory Tailored Blazer",
                ShortDescription = "Structured blazer with satin lapel.",
                Description = "Professional statement blazer crafted for editorial and showroom styling.",
                Price = 149.90m,
                Stock = 15,
                ImageUrl = "https://images.unsplash.com/photo-1529139574466-a303027c1d8b?auto=format&fit=crop&w=900&q=80",
                IsFeatured = true,
                CategoryId = womenCategory.Id,
                SalesCount = 32
            },
            new()
            {
                Name = "Urban Knit Polo",
                ShortDescription = "Fine knit polo with minimal silhouette.",
                Description = "Modern knit polo for premium casualwear collections.",
                Price = 79.50m,
                Stock = 25,
                ImageUrl = "https://images.unsplash.com/photo-1515886657613-9f3515b0c78f?auto=format&fit=crop&w=900&q=80",
                IsFeatured = true,
                CategoryId = menCategory.Id,
                SalesCount = 21
            },
            new()
            {
                Name = "Signature Leather Bag",
                ShortDescription = "Textured leather top-handle bag.",
                Description = "Luxury accessory designed for premium showroom campaigns and daily wear.",
                Price = 189.00m,
                Stock = 12,
                ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=900&q=80",
                IsFeatured = true,
                CategoryId = accessoriesCategory.Id,
                SalesCount = 18
            },
            new()
            {
                Name = "Essential Wide-Leg Trousers",
                ShortDescription = "Relaxed tailoring in draped fabric.",
                Description = "High-waist trousers designed for versatile premium looks.",
                Price = 96.00m,
                Stock = 20,
                ImageUrl = "https://images.unsplash.com/photo-1496747611176-843222e1e57c?auto=format&fit=crop&w=900&q=80",
                IsFeatured = false,
                CategoryId = womenCategory.Id,
                SalesCount = 14
            }
        };

        var adminUser = new AppUser
        {
            FullName = "Emily Admin",
            Email = "admin@emilyshowroom.com",
            PasswordHash = hasher.Hash("Admin123!"),
            Role = UserRole.Admin
        };

        var customerOne = new Customer
        {
            FirstName = "Lucia",
            LastName = "Martinez",
            Email = "lucia@client.com",
            Phone = "+34 600 111 222",
            Status = CustomerStatus.Active,
            LifetimeValue = 524.80m
        };

        var storefrontUser = new AppUser
        {
            FullName = "Lucia Martinez",
            Email = "lucia@client.com",
            PasswordHash = hasher.Hash("Client123!"),
            Role = UserRole.Customer,
            Customer = customerOne
        };

        var customerTwo = new Customer
        {
            FirstName = "Daniel",
            LastName = "Carter",
            Email = "daniel@client.com",
            Phone = "+1 555 111 2233",
            Status = CustomerStatus.Prospect,
            LifetimeValue = 0m
        };

        var paidOrder = new Order
        {
            Customer = customerOne,
            Status = OrderStatus.Paid,
            ShippingAddress = "Gran Via 45, Madrid",
            PaymentReference = "SIM-SEEDED-001",
            PlacedAtUtc = DateTime.UtcNow.AddDays(-10),
            Total = 229.40m,
            Items =
            [
                new OrderItem
                {
                    ProductName = products[0].Name,
                    Product = products[0],
                    Quantity = 1,
                    UnitPrice = products[0].Price
                },
                new OrderItem
                {
                    ProductName = products[1].Name,
                    Product = products[1],
                    Quantity = 1,
                    UnitPrice = products[1].Price
                }
            ]
        };

        var completedOrder = new Order
        {
            Customer = customerOne,
            Status = OrderStatus.Completed,
            ShippingAddress = "Gran Via 45, Madrid",
            PaymentReference = "SIM-SEEDED-002",
            PlacedAtUtc = DateTime.UtcNow.AddDays(-35),
            Total = 295.40m,
            Items =
            [
                new OrderItem
                {
                    ProductName = products[2].Name,
                    Product = products[2],
                    Quantity = 1,
                    UnitPrice = products[2].Price
                },
                new OrderItem
                {
                    ProductName = products[3].Name,
                    Product = products[3],
                    Quantity = 1,
                    UnitPrice = products[3].Price
                }
            ]
        };

        var opportunities = new List<Opportunity>
        {
            new()
            {
                Customer = customerTwo,
                Title = "Boutique reseller onboarding",
                EstimatedValue = 2500m,
                Stage = OpportunityStage.Contacted,
                ExpectedCloseDateUtc = DateTime.UtcNow.AddDays(18),
                Notes = "Interested in capsule collection for spring drop."
            },
            new()
            {
                Customer = customerOne,
                Title = "VIP private styling",
                EstimatedValue = 1200m,
                Stage = OpportunityStage.Proposal,
                ExpectedCloseDateUtc = DateTime.UtcNow.AddDays(12),
                Notes = "Proposal sent for premium wardrobe refresh."
            }
        };

        context.Categories.AddRange(womenCategory, menCategory, accessoriesCategory);
        context.Products.AddRange(products);
        context.Users.Add(adminUser);
        context.Users.Add(storefrontUser);
        context.Customers.AddRange(customerOne, customerTwo);
        context.Orders.AddRange(paidOrder, completedOrder);
        context.Opportunities.AddRange(opportunities);
        context.Carts.Add(new Cart { Customer = customerOne });
        context.ContactMessages.Add(new ContactMessage
        {
            Customer = customerOne,
            Name = "Lucia Martinez",
            Email = "lucia@client.com",
            Phone = "+34 600 111 222",
            Message = "Need assistance with showroom appointment options."
        });

        await context.SaveChangesAsync(cancellationToken);
    }
}
