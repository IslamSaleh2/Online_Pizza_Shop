using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Pizza_Shop.Context;
using Online_Pizza_Shop.Models;
using Online_Pizza_Shop.Repository;

namespace Online_Pizza_Shop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShoppingCartsController : ControllerBase
    {
        private readonly IPizzaRepository _pizzaRepository;
        private readonly ShoppingCart _shoppingCart;
        private readonly IShoppingCartRepository _shoppingCartRepo;

        public ShoppingCartsController(IPizzaRepository pizzaRepository, ShoppingCart shoppingCart, IShoppingCartRepository shoppingCartRepo)
        {
            _pizzaRepository = pizzaRepository;
            _shoppingCart = shoppingCart;
            _shoppingCartRepo = shoppingCartRepo;
        }

        

        // GET: api/ShoppingCarts/5
        [HttpGet]
        public async Task<IActionResult> GetShoppingCart()
        {
            var shoppingCartItems = await _shoppingCartRepo.GetShoppingCartItemsAsync();
            _shoppingCart.ShoppingCartItems = shoppingCartItems;
            //_shoppingCart.Id = shoppingCartItems.FirstOrDefault()

            return Ok(_shoppingCart);
        }

        // POST: api/ShoppingCarts
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<IActionResult> PostShoppingCart(int pizzaId)
        {
            var selectedPizza = await _pizzaRepository.GetPizzaModelByIdAsync(pizzaId);

            if (selectedPizza != null)
            {
                await _shoppingCartRepo.AddToCartAsync(selectedPizza, 1);
            }

            return CreatedAtAction("GetShoppingCart", new {Message = "Successfully added to your shopping cart." });
            }

        // DELETE: api/ShoppingCarts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveFromShoppingCart(int id)
        {
            var selectedPizza = await _pizzaRepository.GetPizzaModelByIdAsync(id);

            if (selectedPizza != null)
            {
                await _shoppingCartRepo.RemoveFromCartAsync(selectedPizza);
            }

            return NoContent();
        }
        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            await _shoppingCartRepo.ClearCartAsync();

            return Ok();
        }


    }
}
