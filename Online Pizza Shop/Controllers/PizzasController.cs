using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Online_Pizza_Shop.Context;
using Online_Pizza_Shop.DTOs;
using Online_Pizza_Shop.Models;
using Online_Pizza_Shop.Repository;
using Online_Pizza_Shop.Services;

namespace Online_Pizza_Shop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PizzasController : ControllerBase
    {
        private readonly IPizzaRepository<PizzaDataDto> _pizzaRepository;

        public PizzasController(IPizzaRepository<PizzaDataDto> pizzaRepository)
        {
            this._pizzaRepository = pizzaRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPizzas()
        {
            var pizzas = await _pizzaRepository.GetAllPizzasAsync();
            if (pizzas.Count == 0)
                return NotFound("No pizzas found.");

            return Ok(pizzas);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPizzaById(int id)
        {
            var pizza = await _pizzaRepository.GetPizzaByIdAsync(id);
            if (pizza == null)
                return NotFound();

            return Ok(pizza);
        }

        [HttpGet("search/{name:alpha}")]
        public async Task<IActionResult> GetPizzaByName(string name)
        {
            var pizza = await _pizzaRepository.GetPizzaByNameAsync(name);
            if (pizza == null)
                return NotFound();

            return Ok(pizza);
        }

        [HttpPost]
        public async Task<IActionResult> AddPizza([FromBody] PizzaDataDto pizzaDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdPizza = await _pizzaRepository.AddPizzaAsync(pizzaDto);
            return CreatedAtAction(nameof(GetPizzaById), new { id = createdPizza.Id }, createdPizza);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdatePizza(int id, [FromBody] PizzaDataDto pizzaDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _pizzaRepository.UpdatePizzaAsync(id, pizzaDto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePizza(int id)
        {
            var deleted = await _pizzaRepository.DeletePizzaAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
