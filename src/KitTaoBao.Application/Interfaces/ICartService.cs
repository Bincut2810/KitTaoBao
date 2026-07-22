using KitTaoBao.Application.DTOs.Cart;

namespace KitTaoBao.Application.Interfaces;

public interface ICartService
{
    Task<CartDto> GetCartAsync(CancellationToken cancellationToken = default);

    Task<CartDto> AddItemAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);

    Task<CartDto> UpdateQuantityAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);

    Task<CartDto> RemoveItemAsync(Guid productId, CancellationToken cancellationToken = default);

    Task ClearAsync(CancellationToken cancellationToken = default);
}
