using Humanizer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Online_Pizza_Shop.DTOs;
using Online_Pizza_Shop.Models;
using Online_Pizza_Shop.Repository;

namespace Online_Pizza_Shop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IShoppingCartRepository _cartRepository;
        private readonly ShoppingCart _shoppingCart;

        public OrdersController(IOrderRepository orderRepository, IShoppingCartRepository cartRepository, ShoppingCart shoppingCart)
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _shoppingCart = shoppingCart;
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(OrderDataDto orderDto)
        {

            var items = await _cartRepository.GetShoppingCartItemsAsync();
            _shoppingCart.ShoppingCartItems = items;

            if (_shoppingCart.ShoppingCartItems.Count == 0)
            {
                ModelState.AddModelError("", "Your cart is empty, add some pizzas first");
            }

            if (!ModelState.IsValid) return BadRequest(ModelState);

            await _orderRepository.CreateOrderAsync(orderDto);
            await _cartRepository.ClearCartAsync();
            
            return Ok("CheckoutComplete");
        }

        [HttpGet("{OrderId}")]
        public async Task<IActionResult> GetOrderById(int OrderId)
        {
            var order = await _orderRepository.GetOrderByIdAsync(OrderId);
            if (order == null)
                return NotFound();

            return Ok(order);
        }


    }
}
