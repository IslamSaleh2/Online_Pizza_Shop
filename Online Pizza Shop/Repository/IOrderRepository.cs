using Online_Pizza_Shop.Models;

namespace Online_Pizza_Shop.Repository
{
    public interface IOrderRepository
    {
        Task CreateOrderAsync(Order order);
    }
}
