using Microsoft.EntityFrameworkCore;
using Online_Pizza_Shop.Context;
using Online_Pizza_Shop.DTOs;
using Online_Pizza_Shop.Models;
using Online_Pizza_Shop.Repository;

namespace Online_Pizza_Shop.Services
{
    public class ShoppingCartService : IShoppingCartRepository
    {
        private readonly PizzaShopContext _context;
        private readonly ShoppingCart _shoppingCart;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ShoppingCartService(PizzaShopContext context, ShoppingCart shoppingCart ,IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _shoppingCart = shoppingCart;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ShoppingCart> GetCartAsync()
        {
            ISession session = _httpContextAccessor.HttpContext.Session;

            int? cartId = session.GetInt32("CartId");
            ShoppingCart cart;

            if (cartId.HasValue)
            {
                cart = await _context.ShoppingCart
                    .Include(c => c.ShoppingCartItems)
                    .ThenInclude(i => i.Pizza)
                    .FirstOrDefaultAsync(c => c.Id == cartId.Value);
                _shoppingCart.Id = cartId.Value;
            }
            else
            {
                cart = new ShoppingCart
                {
                    ShoppingCartItems = new List<ShoppingCartItem>()
                };

                _context.ShoppingCart.Add(cart);
                await _context.SaveChangesAsync();
                _shoppingCart.Id = cart.Id;
                session.SetInt32("CartId", cart.Id);
            }

            return cart;
        }

        public async Task<bool> AddToCartAsync(Pizza pizza, int amount)
        {
            var cart = await GetCartAsync();
            var shoppingCartItem =
                    await _context.ShoppingCartItems.SingleOrDefaultAsync( x => x.Pizza.Id == pizza.Id && x.ShoppingCartId == cart.Id );
            if (shoppingCartItem == null)
            {
                shoppingCartItem = new ShoppingCartItem
                {
                    ShoppingCartId = cart.Id,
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
            return true;
        }

        public async Task ClearCartAsync()
        {
            var cart = await GetCartAsync();
            var cartItems = await
                       _context.ShoppingCartItems.Where(c => c.ShoppingCartId == cart.Id)
                           .Include(s => s.Pizza)
                           .ToListAsync();

            
            _context.ShoppingCartItems.RemoveRange(cartItems);
            

            await _context.SaveChangesAsync();
        }

        public async Task<List<ShoppingCartItem>> GetShoppingCartItemsAsync()
        {
            var cart = await GetCartAsync();
            return cart.ShoppingCartItems ??
                   (cart.ShoppingCartItems = await
                       _context.ShoppingCartItems.Where(c => c.ShoppingCartId == cart.Id)
                           .Include(s => s.Pizza)
                           .ToListAsync());
        }

        public async Task<decimal> GetShoppingCartTotal()
        {
            var cart = await GetCartAsync();
            var total = _context.ShoppingCartItems.Where(c => c.ShoppingCartId == cart.Id)
                .Select(c => c.Pizza.Price * c.Amount).Sum();
            return total;
        }

        public async Task<int> RemoveFromCartAsync(Pizza pizza)
        {
            var cart = await GetCartAsync();
            var shoppingCartItem =
                    await _context.ShoppingCartItems.SingleOrDefaultAsync(
                        s => s.Pizza.Id == pizza.Id && s.ShoppingCartId == cart.Id);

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
