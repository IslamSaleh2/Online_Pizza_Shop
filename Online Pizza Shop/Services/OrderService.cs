using Microsoft.EntityFrameworkCore;
using Online_Pizza_Shop.Context;
using Online_Pizza_Shop.Models;
using Online_Pizza_Shop.Repository;
using Online_Pizza_Shop.DTOs;
using Humanizer;

namespace Online_Pizza_Shop.Services
{
    public class OrderService : IOrderRepository

    {
        private readonly PizzaShopContext _context;
        private readonly ShoppingCart _shoppingCart;
        private readonly IShoppingCartRepository _shoppingCartRepo;

        public OrderService(PizzaShopContext context, ShoppingCart shoppingCart, IShoppingCartRepository shoppingCartRepo) 
        {
            _context = context;
            _shoppingCart = shoppingCart;
            _shoppingCartRepo = shoppingCartRepo;
        }
        public async Task CreateOrderAsync(OrderDataDto orderDto)
        {
            var _order = await MapToOrderModel(orderDto);
            
            _order.OrderPlaced = DateTime.Now;
            decimal totalPrice = 0M;

            var shoppingCartItems = _shoppingCart.ShoppingCartItems;

            foreach (var shoppingCartItem in shoppingCartItems)
            {
                var orderDetail = new OrderDetail()
                {
                    Amount = shoppingCartItem.Amount,
                    PizzaId = shoppingCartItem.Pizza.Id,
                    Order = _order,
                    Price = shoppingCartItem.Pizza.Price,

                };
                totalPrice += orderDetail.Price * orderDetail.Amount;
                _context.OrderDetails.Add(orderDetail);
            }

            _order.OrderTotal = totalPrice;
            _context.Orders.Add(_order);

            await _context.SaveChangesAsync();
        }

       public async Task<bool> DeleteOrderAsync(int orderId)
        {
            var order = await _context.Orders.SingleOrDefaultAsync(m => m.Id == orderId);
            if (order == null)
            {
                return false;
            }
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<OrderDataDto> GetOrderByIdAsync(int orderId)
        {
            var order = await _context.Orders
                             .Include(o => o.OrderLines)
                             .ThenInclude(ol => ol.Pizza) // if you need Pizza data
                             .SingleOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return new OrderDataDto();

            return await MapToOrderDto(order);
        }
        private async Task<Order> MapToOrderModel(OrderDataDto orderDto)
        {
            var items = await _shoppingCartRepo.GetShoppingCartItemsAsync();
            var order = new Order
            {
                FirstName = orderDto.FirstName,
                OrderPlaced = DateTime.Now,
                OrderLines = orderDto.OrderLines.Select(l => new OrderDetail
                {
                    PizzaId = l.PizzaId,
                    Amount = l.Amount,
                    Price = items.FirstOrDefault(i => i.Pizza.Id == l.PizzaId)?.Pizza.Price ?? 0M
                }).ToList()
            };

            return order;
        }

        private async Task<OrderDataDto> MapToOrderDto(Order order)
        {
            var items = await _shoppingCartRepo.GetShoppingCartItemsAsync();
            var orderDto = new OrderDataDto
            {
                FirstName = order.FirstName,
                OrderPlaced = DateTime.Now,
                OrderTotal = order.OrderTotal,
                OrderLines = order.OrderLines.Select(l => new OrderDetailDataDto
                {
                    PizzaId = l.PizzaId,
                    Amount = l.Amount,
                    Price = order.OrderLines.FirstOrDefault(i => i.Pizza.Id == l.PizzaId)?.Pizza.Price ?? 0M
                }).ToList()
            };

            return orderDto;
        }
    }
}
