using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Online_Pizza_Shop.DTOs;

namespace Online_Pizza_Shop.Models
{
    public class OrderDetail : BaseEntity
    {
        public int OrderId { get; set; }
        public int PizzaId { get; set; }
        public int Amount { get; set; }
        [Precision(18, 2)]
        public decimal Price { get; set; }
        public virtual Pizza Pizza { get; set; }
        public virtual Order Order { get; set; }
    }
}
