using Online_Pizza_Shop.DTOs;
using Online_Pizza_Shop.Models;

namespace Online_Pizza_Shop.Repository
{
    public interface IPizzaRepository<T> where T : class
    {
        Task<List<T>> GetAllPizzasAsync();
        Task<T?> GetPizzaByIdAsync(int id);
        Task<T?> GetPizzaByNameAsync(string name);
        Task<T> AddPizzaAsync(T pizzaDto);
        Task<bool> UpdatePizzaAsync(int id, T pizzaDto);
        Task<bool> DeletePizzaAsync(int id);
    }
}
