using Online_Pizza_Shop.Models;

namespace Online_Pizza_Shop.Repository
{
    public interface IShoppingCartRepository
    {
        Task AddToCartAsync(Pizza pizza, int amount);
        Task<int> RemoveFromCartAsync(Pizza pizza);
        Task<List<ShoppingCartItem>> GetShoppingCartItemsAsync();
        Task ClearCartAsync();
        decimal GetShoppingCartTotal();
    }
}
