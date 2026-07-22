using KitTaoBao.Domain.Common;
using KitTaoBao.Domain.Entities;
using KitTaoBao.Domain.Enums;

namespace KitTaoBao.Domain.Interfaces.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default);
    Task<Order?> GetByOrderNumberAndPhoneAsync(
        string orderNumber,
        string phoneNumber,
        CancellationToken cancellationToken = default);
    Task<PagedResult<Order>> GetPagedAsync(
        OrderStatus? status,
        string? searchTerm,
        DateTime? fromDate,
        DateTime? toDate,
        Guid? customerId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
