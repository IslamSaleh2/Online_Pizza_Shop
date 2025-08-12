using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Online_Pizza_Shop.Context;
using Online_Pizza_Shop.DTOs;
using Online_Pizza_Shop.Models;
using Online_Pizza_Shop.Repository;

namespace Online_Pizza_Shop.Services
{
    public class PizzaService : IPizzaRepository
    {
        private readonly PizzaShopContext _context;
        private readonly IPizzaPriceCalculator _priceCalculator;

        public PizzaService(PizzaShopContext pizzaShopContext, IPizzaPriceCalculator priceCalculator)
        {
            _context = pizzaShopContext;
            _priceCalculator = priceCalculator;
        }

        public async Task<List<PizzaDataDto>> GetAllPizzasAsync()
        {
            var pizzas = await _context.Pizzas
                .Include(p => p.Category)
                .ToListAsync();

            return pizzas.Select(MapToDto).ToList();
        }

        public async Task<PizzaDataDto?> GetPizzaByIdAsync(int id)
        {
            var pizza = await _context.Pizzas
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            return pizza == null ? null : MapToDto(pizza);
        }
        public async Task<Pizza> GetPizzaModelByIdAsync(int id)
        {
            var pizza = await _context.Pizzas
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            return pizza;
        }

        public async Task<PizzaDataDto?> GetPizzaByNameAsync(string name)
        {
            var pizza = await _context.Pizzas
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Name == name);

            return pizza == null ? null : MapToDto(pizza);
        }

        public async Task<PizzaDataDto> AddPizzaAsync(PizzaDataDto pizzaDto)
        {
            var pizza = new Pizza
            {
                Name = pizzaDto.Name,
                Price = pizzaDto.PriceLargeSize, // Large price
                Description = pizzaDto.Description,
                CategoriesId = pizzaDto.CategoriesId
            };

            _context.Pizzas.Add(pizza);
            await _context.SaveChangesAsync();

            return MapToDto(pizza);
        }

        public async Task<bool> UpdatePizzaAsync(int id, PizzaDataDto pizzaDto)
        {
            var pizza = await _context.Pizzas.FindAsync(id);
            if (pizza == null) return false;

            pizza.Name = pizzaDto.Name;
            pizza.Price = pizzaDto.PriceLargeSize; // Large price
            pizza.Description = pizzaDto.Description;
            pizza.CategoriesId = pizzaDto.CategoriesId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePizzaAsync(int id)
        {
            var pizza = await _context.Pizzas.FindAsync(id);
            if (pizza == null) return false;

            _context.Pizzas.Remove(pizza);
            await _context.SaveChangesAsync();
            return true;
        }

        private PizzaDataDto MapToDto(Pizza pizza)
        {
            var prices = _priceCalculator.GetAllPrices(pizza.Price);

            return new PizzaDataDto
            {
                Id = pizza.Id,
                Name = pizza.Name,
                SmallPrice = prices["Small"],
                MediumPrice = prices["Medium"],
                PriceLargeSize = prices["Large"],
                ExtraLargePrice = prices["Extra-Large"],
                Description = pizza.Description,
                CategoryName = pizza.Category?.Name,
                CategoriesId = pizza.CategoriesId
            };
        }
       


    }
}
