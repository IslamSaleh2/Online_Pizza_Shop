using Microsoft.EntityFrameworkCore;
using Online_Pizza_Shop.Models;

namespace Online_Pizza_Shop.Context
{
    public class PizzaShopContext :DbContext
    {
        public PizzaShopContext(DbContextOptions options):base(options) { }

        public DbSet<Pizza> Pizzas { get; set; }
        public DbSet<Categories> Categories { get; set; }

        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<ShoppingCart> ShoppingCart { get; set; } 
    }
}
