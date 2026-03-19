using EmilyShowroom.Domain.Common;
using EmilyShowroom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmilyShowroom.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Opportunity> Opportunities => Set<Opportunity>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasIndex(item => item.Email).IsUnique();
            entity.Property(item => item.FullName).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Email).HasMaxLength(180).IsRequired();
            entity.Property(item => item.PasswordHash).HasMaxLength(500).IsRequired();
            entity.HasOne(item => item.Customer)
                .WithOne(item => item.User)
                .HasForeignKey<AppUser>(item => item.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasMany(item => item.RefreshTokens)
                .WithOne(item => item.AppUser)
                .HasForeignKey(item => item.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasIndex(item => item.TokenHash).IsUnique();
            entity.Property(item => item.TokenHash).HasMaxLength(256).IsRequired();
            entity.Property(item => item.CreatedByIp).HasMaxLength(64).IsRequired();
            entity.Property(item => item.ReplacedByTokenHash).HasMaxLength(256);
            entity.Property(item => item.RevokedReason).HasMaxLength(200);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(item => item.Slug).IsUnique();
            entity.Property(item => item.Name).HasMaxLength(100).IsRequired();
            entity.Property(item => item.Slug).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(150).IsRequired();
            entity.Property(item => item.ShortDescription).HasMaxLength(280).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(2000).IsRequired();
            entity.Property(item => item.Price).HasPrecision(18, 2);
            entity.Property(item => item.ImageUrl).HasMaxLength(600).IsRequired();
            entity.HasOne(item => item.Category)
                .WithMany(item => item.Products)
                .HasForeignKey(item => item.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasIndex(item => item.Email).IsUnique();
            entity.Property(item => item.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(item => item.LastName).HasMaxLength(100).IsRequired();
            entity.Property(item => item.Email).HasMaxLength(180).IsRequired();
            entity.Property(item => item.Phone).HasMaxLength(40).IsRequired();
            entity.Property(item => item.LifetimeValue).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(item => item.Total).HasPrecision(18, 2);
            entity.Property(item => item.ShippingAddress).HasMaxLength(250).IsRequired();
            entity.Property(item => item.PaymentReference).HasMaxLength(120).IsRequired();
            entity.HasOne(item => item.Customer)
                .WithMany(item => item.Orders)
                .HasForeignKey(item => item.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(item => item.ProductName).HasMaxLength(150).IsRequired();
            entity.Property(item => item.UnitPrice).HasPrecision(18, 2);
            entity.HasOne(item => item.Order)
                .WithMany(item => item.Items)
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(item => item.Product)
                .WithMany(item => item.OrderItems)
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasIndex(item => item.CustomerId).IsUnique();
            entity.HasOne(item => item.Customer)
                .WithOne(item => item.Cart)
                .HasForeignKey<Cart>(item => item.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasOne(item => item.Cart)
                .WithMany(item => item.Items)
                .HasForeignKey(item => item.CartId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(item => item.Product)
                .WithMany(item => item.CartItems)
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Opportunity>(entity =>
        {
            entity.Property(item => item.Title).HasMaxLength(150).IsRequired();
            entity.Property(item => item.EstimatedValue).HasPrecision(18, 2);
            entity.Property(item => item.Notes).HasMaxLength(2000);
            entity.HasOne(item => item.Customer)
                .WithMany(item => item.Opportunities)
                .HasForeignKey(item => item.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ContactMessage>(entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Email).HasMaxLength(180).IsRequired();
            entity.Property(item => item.Phone).HasMaxLength(40).IsRequired();
            entity.Property(item => item.Message).HasMaxLength(2000).IsRequired();
            entity.HasOne(item => item.Customer)
                .WithMany(item => item.ContactMessages)
                .HasForeignKey(item => item.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
