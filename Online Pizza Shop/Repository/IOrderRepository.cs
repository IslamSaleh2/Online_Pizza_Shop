using Online_Pizza_Shop.DTOs;
using Online_Pizza_Shop.Models;

namespace Online_Pizza_Shop.Repository
{
    public interface IOrderRepository
    {
        Task CreateOrderAsync(OrderDataDto order);
        Task<bool> DeleteOrderAsync(int orderId);
        Task<OrderDataDto> GetOrderByIdAsync(int orderId);
    }
}
