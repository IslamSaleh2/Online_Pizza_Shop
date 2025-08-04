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
    public class PizzaService<T> : IPizzaRepository<T> where T : class
    {
        private readonly PizzaShopContext _context;
        private readonly IPizzaPriceCalculator _priceCalculator;
        private readonly IMapper _mapper;
        public PizzaService(PizzaShopContext pizzaShopContext, IPizzaPriceCalculator priceCalculator, IMapper mapper)
        {
            _context = pizzaShopContext;
            _priceCalculator = priceCalculator;
            _mapper = mapper;
        }

        public async Task<List<T>> GetAllPizzasAsync()
        {
            var pizzas = await _context.Pizzas
                .Include(p => p.Category)
                .ToListAsync();

            return pizzas.Select(MapToDto).ToList();
        }

        public async Task<T?> GetPizzaByIdAsync(int id)
        {
            var pizza = await _context.Pizzas
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            return pizza == null ? null : MapToDto(pizza);
        }

        public async Task<T?> GetPizzaByNameAsync(string name)
        {
            var pizza = await _context.Pizzas
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Name == name);

            return pizza == null ? null : MapToDto(pizza);
        }

        public async Task<T> AddPizzaAsync(T pizzaDto)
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

        public async Task<bool> UpdatePizzaAsync(int id, T pizzaDto)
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
                Category = pizza.Category?.Name,
                CategoriesId = pizza.CategoriesId
            };
        }

        
    }
}
