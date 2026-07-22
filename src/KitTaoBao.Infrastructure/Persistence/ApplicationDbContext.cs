using System.Linq.Expressions;
using System.Reflection;
using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KitTaoBao.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<HomepageBanner> HomepageBanners => Set<HomepageBanner>();
    public DbSet<HomepageSection> HomepageSections => Set<HomepageSection>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
    public DbSet<SeoSetting> SeoSettings => Set<SeoSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        ApplyGlobalSoftDeleteFilter(modelBuilder);
    }

    /// <summary>
    /// Applies a global "WHERE IsDeleted = false" query filter to every entity implementing
    /// <see cref="ISoftDelete"/>, so soft-deleted rows never leak into normal LINQ queries.
    /// Use <c>IgnoreQueryFilters()</c> explicitly for admin "trash" views if ever needed.
    /// </summary>
    private static void ApplyGlobalSoftDeleteFilter(ModelBuilder modelBuilder)
    {
        var setFilterMethod = typeof(ApplicationDbContext)
            .GetMethod(nameof(SetSoftDeleteFilter), BindingFlags.NonPublic | BindingFlags.Static)!;

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
            {
                continue;
            }

            var genericMethod = setFilterMethod.MakeGenericMethod(entityType.ClrType);
            genericMethod.Invoke(null, new object[] { modelBuilder });
        }
    }

    private static void SetSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ISoftDelete
    {
        Expression<Func<TEntity, bool>> filter = entity => !entity.IsDeleted;
        modelBuilder.Entity<TEntity>().HasQueryFilter(filter);
    }
}
