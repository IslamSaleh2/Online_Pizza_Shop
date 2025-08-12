
using Microsoft.EntityFrameworkCore;
using Online_Pizza_Shop.Context;
using Online_Pizza_Shop.Repository;
using Online_Pizza_Shop.Services;
using Online_Pizza_Shop.Controllers;
using Online_Pizza_Shop.Profiles;
using Online_Pizza_Shop.Models;

namespace Online_Pizza_Shop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<PizzaShopContext>(op => op.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConnectionString")));
            builder.Services.AddScoped<IPizzaRepository, PizzaService>();
            builder.Services.AddScoped<ICategoryRepository, CategoryService>();
            builder.Services.AddScoped<IPizzaPriceCalculator, PizzaPriceCalculator>();
            builder.Services.AddScoped<IShoppingCartRepository, ShoppingCartService>();
            builder.Services.AddScoped<IOrderRepository, OrderService>();
            builder.Services.AddScoped<ShoppingCart, ShoppingCart>();
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            builder.Services.AddDistributedMemoryCache();
            //builder.Services.AddScoped(sp => ShoppingCart.GetCart(sp));
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); // session timeout
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true; // required for GDPR compliance
            });
            //builder.Services.AddAutoMapper(typeof(PizzaShopMappingProfile));
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseSession();

            app.MapControllers();


            app.Run();
        }
    }
}
