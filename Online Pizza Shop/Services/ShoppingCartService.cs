using Microsoft.EntityFrameworkCore;
using Online_Pizza_Shop.Context;
using Online_Pizza_Shop.Models;
using Online_Pizza_Shop.Repository;

namespace Online_Pizza_Shop.Services
{
    public class ShoppingCartService : IShoppingCartRepository
    {
        private readonly PizzaShopContext _context;
        private readonly ShoppingCart shoppingCart;

        public ShoppingCartService(PizzaShopContext context, ShoppingCart shoppingCart)
        {
            _context = context;
            this.shoppingCart = shoppingCart;
        }
        public async Task AddToCartAsync(Pizza pizza, int amount)
        {
            var shoppingCartItem =
                    await _context.ShoppingCartItems.SingleOrDefaultAsync( x => x.Pizza.Id == pizza.Id && x.ShoppingCartId == shoppingCart.ShoppingCartId );
            if (shoppingCartItem == null)
            {
                shoppingCartItem = new ShoppingCartItem
                {
                    ShoppingCartId = shoppingCart.ShoppingCartId,
                    Pizza = pizza,
                    Amount = 1
                };

                _context.ShoppingCartItems.Add(shoppingCartItem);
            }
            else
            {
                shoppingCartItem.Amount++;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ClearCartAsync()
        {
            var cartItems = _context
                .ShoppingCartItems
                .Where(cart => cart.ShoppingCartId == shoppingCart.ShoppingCartId);

            _context.ShoppingCartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();
        }

        public async Task<List<ShoppingCartItem>> GetShoppingCartItemsAsync()
        {
            return shoppingCart.ShoppingCartItems ??
                   (shoppingCart.ShoppingCartItems = await
                       _context.ShoppingCartItems.Where(c => c.ShoppingCartId == shoppingCart.ShoppingCartId)
                           .Include(s => s.Pizza)
                           .ToListAsync());
        }

        public decimal GetShoppingCartTotal()
        {
            var total = _context.ShoppingCartItems.Where(c => c.ShoppingCartId == shoppingCart.ShoppingCartId)
                .Select(c => c.Pizza.Price * c.Amount).Sum();
            return total;
        }

        public async Task<int> RemoveFromCartAsync(Pizza pizza)
        {
            var shoppingCartItem =
                    await _context.ShoppingCartItems.SingleOrDefaultAsync(
                        s => s.Pizza.Id == pizza.Id && s.ShoppingCartId == shoppingCart.ShoppingCartId);

            var localAmount = 0;

            if (shoppingCartItem != null)
            {
                if (shoppingCartItem.Amount > 1)
                {
                    shoppingCartItem.Amount--;
                    localAmount = shoppingCartItem.Amount;
                }
                else
                {
                    _context.ShoppingCartItems.Remove(shoppingCartItem);
                }
            }

            await _context.SaveChangesAsync();

            return localAmount;
        }
    }
}
