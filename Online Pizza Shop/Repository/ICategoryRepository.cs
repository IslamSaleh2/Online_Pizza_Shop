using Online_Pizza_Shop.DTOs;

namespace Online_Pizza_Shop.Repository
{
    public interface ICategoryRepository
    {
        Task<List<CategoryDataDto>> GetAllCategoriesAsync();
        Task<CategoryDataDto?> GetCategoryByIdAsync(int id);
        Task<CategoryDataDto?> GetCategoryByNameAsync(string name);
        Task<CategoryDataDto> AddCategoryAsync(CategoryDataDto CategoryDto);
        Task<CategoryDataDto> UpdateCategoryAsync(int id, CategoryDataDto CategoryDto);
        Task<bool> DeleteCategoryAsync(int id);
    }
}
