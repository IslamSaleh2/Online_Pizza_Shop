using Online_Pizza_Shop.Models;

namespace Online_Pizza_Shop.Repository
{
    public interface IPizzaRepository
    {
        public List<Pizza> GetAllPizzas();
        public Pizza GetPizzaByID(int id);
        public Pizza GetPizzaByName(string name);
        public void InsertPizza(Pizza _pizza);
        public void UpdatePizza(Pizza _pizza);
        public void DeletePizza(int id);
    }
}
