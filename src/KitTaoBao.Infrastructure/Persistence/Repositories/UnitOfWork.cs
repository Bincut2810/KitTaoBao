using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace KitTaoBao.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(
        ApplicationDbContext context,
        ICategoryRepository categories,
        IProductRepository products,
        IOrderRepository orders,
        IRepository<Customer> customers,
        IRepository<Payment> payments,
        IRepository<Faq> faqs,
        IRepository<HomepageBanner> banners,
        IRepository<HomepageSection> homepageSections,
        IRepository<SystemSetting> systemSettings,
        IRepository<SeoSetting> seoSettings,
        IRepository<AdminUser> adminUsers,
        IRepository<AuditLog> auditLogs,
        IRepository<ContactMessage> contactMessages,
        IRepository<OrderStatusHistory> orderStatusHistories,
        IRepository<ProductImage> productImages)
    {
        _context = context;
        Categories = categories;
        Products = products;
        Orders = orders;
        Customers = customers;
        Payments = payments;
        Faqs = faqs;
        Banners = banners;
        HomepageSections = homepageSections;
        SystemSettings = systemSettings;
        SeoSettings = seoSettings;
        AdminUsers = adminUsers;
        AuditLogs = auditLogs;
        ContactMessages = contactMessages;
        OrderStatusHistories = orderStatusHistories;
        ProductImages = productImages;
    }

    public ICategoryRepository Categories { get; }
    public IProductRepository Products { get; }
    public IOrderRepository Orders { get; }
    public IRepository<Customer> Customers { get; }
    public IRepository<Payment> Payments { get; }
    public IRepository<Faq> Faqs { get; }
    public IRepository<HomepageBanner> Banners { get; }
    public IRepository<HomepageSection> HomepageSections { get; }
    public IRepository<SystemSetting> SystemSettings { get; }
    public IRepository<SeoSetting> SeoSettings { get; }
    public IRepository<AdminUser> AdminUsers { get; }
    public IRepository<AuditLog> AuditLogs { get; }
    public IRepository<ContactMessage> ContactMessages { get; }
    public IRepository<OrderStatusHistory> OrderStatusHistories { get; }
    public IRepository<ProductImage> ProductImages { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        // Callers that need an explicit transaction with EnableRetryOnFailure must wrap
        // the full unit of work in Database.CreateExecutionStrategy().ExecuteAsync(...).
        // Prefer a single SaveChangesAsync (already transactional) when possible.
        _transaction ??= await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            return;
        }

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await _transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            return;
        }

        try
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        // Do not dispose the scoped DbContext — the DI container owns its lifetime.
        GC.SuppressFinalize(this);
    }
}
