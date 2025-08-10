using Microsoft.EntityFrameworkCore;
using Online_Pizza_Shop.Context;
using Online_Pizza_Shop.DTOs;
using Online_Pizza_Shop.Models;
using Online_Pizza_Shop.Repository;

namespace Online_Pizza_Shop.Services
{
    public class CategoryService : ICategoryRepository
    {
        private readonly PizzaShopContext _context;

        public CategoryService(PizzaShopContext context)
        {
            _context = context;
        }

        public async Task<List<CategoryDataDto>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories
                .Include(c => c.Pizzas)
                .ToListAsync();

            return categories.Select(MapToDto).ToList();
        }

        public async Task<CategoryDataDto> GetCategoryByIdAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Pizzas)
                .FirstOrDefaultAsync(c => c.Id == id);

            return category == null ? null : MapToDto(category);
        }

        public async Task<CategoryDataDto> AddCategoryAsync(CategoryDataDto categoryDto)
        {
            var category = MapToEntity(categoryDto);
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return MapToDto(category);
        }

        public async Task<CategoryDataDto> UpdateCategoryAsync(int id,CategoryDataDto categoryDto)
        {
            var existing = await _context.Categories
                .Include(c => c.Pizzas)
                .FirstOrDefaultAsync(c => c.Id == categoryDto.Id);

            if (existing == null)
                return null;

            existing.Name = categoryDto.Name;
            existing.Description = categoryDto.Description;

            await _context.SaveChangesAsync();
            return MapToDto(existing);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return false;

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }

        // ===== Manual Mapping =====
        private CategoryDataDto MapToDto(Categories category)
        {
            return new CategoryDataDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Pizzaz = category.Pizzas?.Select(p => p.Name).ToList() ?? new List<string>()
            };
        }

        private Categories MapToEntity(CategoryDataDto dto)
        {
            return new Categories
            {
                Id = dto.Id ?? 0,
                Name = dto.Name,
                Description = dto.Description,
                Pizzas = new List<Pizza>() // We skip pizza mapping for create/update here
            };
        }

        public async Task<CategoryDataDto?> GetCategoryByNameAsync(string name)
        {
            var category = await _context.Categories
                .Include(c => c.Pizzas)
                .FirstOrDefaultAsync(c => c.Name == name);

            return category == null ? null : MapToDto(category);
        }
    }
}
