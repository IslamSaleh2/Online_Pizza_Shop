using Microsoft.EntityFrameworkCore;

namespace Online_Pizza_Shop.DTOs
{
    public class OrderDetailDataDto
    {
        public int PizzaId { get; set; }
        public int Amount { get; set; }
        [Precision(18, 2)]
        public decimal Price { get; set; }
    }
}
