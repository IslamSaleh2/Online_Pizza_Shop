using Microsoft.EntityFrameworkCore;
using Online_Pizza_Shop.Models;

namespace Online_Pizza_Shop.Context
{
    public class PizzaShopContext :DbContext
    {
        public PizzaShopContext(DbContextOptions options):base(options) { }

        public DbSet<Pizza> pizzas { get; set; }
    }
}
