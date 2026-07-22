using KitTaoBao.Domain.Entities;

namespace KitTaoBao.Domain.Interfaces.Repositories;

public interface IUnitOfWork : IAsyncDisposable
{
    ICategoryRepository Categories { get; }
    IProductRepository Products { get; }
    IOrderRepository Orders { get; }
    IRepository<Customer> Customers { get; }
    IRepository<Payment> Payments { get; }
    IRepository<Faq> Faqs { get; }
    IRepository<HomepageBanner> Banners { get; }
    IRepository<HomepageSection> HomepageSections { get; }
    IRepository<SystemSetting> SystemSettings { get; }
    IRepository<SeoSetting> SeoSettings { get; }
    IRepository<AdminUser> AdminUsers { get; }
    IRepository<AuditLog> AuditLogs { get; }
    IRepository<ContactMessage> ContactMessages { get; }
    IRepository<OrderStatusHistory> OrderStatusHistories { get; }
    IRepository<ProductImage> ProductImages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
