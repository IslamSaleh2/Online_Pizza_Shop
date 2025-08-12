using Online_Pizza_Shop.DTOs;
using Online_Pizza_Shop.Models;

namespace Online_Pizza_Shop.Repository
{
    public interface IPizzaRepository
    {
        Task<List<PizzaDataDto>> GetAllPizzasAsync();
        Task<PizzaDataDto?> GetPizzaByIdAsync(int id);
        Task<Pizza> GetPizzaModelByIdAsync(int id);
        Task<PizzaDataDto?> GetPizzaByNameAsync(string name);
        Task<PizzaDataDto> AddPizzaAsync(PizzaDataDto pizzaDto);
        Task<bool> UpdatePizzaAsync(int id, PizzaDataDto pizzaDto);
        Task<bool> DeletePizzaAsync(int id);
    }
}
