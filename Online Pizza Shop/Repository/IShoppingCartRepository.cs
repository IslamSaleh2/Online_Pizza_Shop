using Online_Pizza_Shop.DTOs;
using Online_Pizza_Shop.Models;

namespace Online_Pizza_Shop.Repository
{
    public interface IShoppingCartRepository
    {
        Task<ShoppingCart> GetCartAsync();
        Task<bool> AddToCartAsync(Pizza pizza, int amount);
        Task<int> RemoveFromCartAsync(Pizza pizza);
        Task<List<ShoppingCartItem>> GetShoppingCartItemsAsync();
        Task ClearCartAsync();
        Task<decimal> GetShoppingCartTotal();
    }
}
