using KitTaoBao.Application.DTOs.Orders;

namespace KitTaoBao.Application.DTOs.Customers;

public class CustomerDetailDto : CustomerDto
{
    public List<OrderListDto> Orders { get; set; } = new();
}
