// Created on 31/08/2026 22:15 by Laserson

using Lidemia.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Lidemia.DataAccess.Context;

public partial class LidemiaDbContext : DbContext
{
    public LidemiaDbContext(DbContextOptions<LidemiaDbContext> options) : base(options)
    {
    }

    public DbSet<CustomerEntity> Customers => Set<CustomerEntity>();

    public DbSet<SupplierEntity> Suppliers => Set<SupplierEntity>();

    public DbSet<UserEntity> Users => Set<UserEntity>();

    public DbSet<ProductEntity> Products => Set<ProductEntity>();

    public DbSet<ProductPhotoEntity> ProductPhotos => Set<ProductPhotoEntity>();

    public DbSet<PhotoEntity> Photos => Set<PhotoEntity>();

    public DbSet<PromoCodeEntity> PromoCodes => Set<PromoCodeEntity>();

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();

    public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();

    public DbSet<WishListItemEntity> WishListItems => Set<WishListItemEntity>();

    public DbSet<ShoppingCartEntity> ShoppingCarts => Set<ShoppingCartEntity>();

    public DbSet<ProductReviewEntity> ProductReviews => Set<ProductReviewEntity>();

    public DbSet<AuthTokenEntity> AuthTokens => Set<AuthTokenEntity>();

    public DbSet<ProductCategoryEntity> ProductCategories => Set<ProductCategoryEntity>();

    public DbSet<SupplierStatsEntity> SupplierStats => Set<SupplierStatsEntity>();

    public DbSet<AddressEntity> Addresses => Set<AddressEntity>();

    public DbSet<CustomerAddressEntity> CustomerAddresses => Set<CustomerAddressEntity>();

    public DbSet<SupplierAddressEntity> SupplierAddresses => Set<SupplierAddressEntity>();

    public DbSet<PasswordResetEntity> PasswordResets => Set<PasswordResetEntity>();

    public DbSet<CountryEntity> Countries => Set<CountryEntity>();

    public DbSet<RegionEntity> Regions => Set<RegionEntity>();

    public DbSet<CityEntity> Cities => Set<CityEntity>();

    public DbSet<SupplierOrderEntity> SupplierOrders => Set<SupplierOrderEntity>();

    public DbSet<ProductReviewStatsEntity> ProductReviewStats => Set<ProductReviewStatsEntity>();

    public DbSet<ChatEntity> Chats => Set<ChatEntity>();

    public DbSet<ChatMessageEntity> ChatMessages => Set<ChatMessageEntity>();

    public DbSet<SupplierBlogEntity> SupplierBlogs => Set<SupplierBlogEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        modelBuilder.HasPostgresExtension("ltree");

        OnModelCreatingPartial(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}