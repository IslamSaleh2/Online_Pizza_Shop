

using System.ComponentModel.DataAnnotations.Schema;

namespace Online_Pizza_Shop.Models
{
    [Table("ShoppingCartItems")]
    public class ShoppingCartItem : BaseEntity
    {
        public Pizza Pizza { get; set; }
        public int Amount { get; set; }
        public int ShoppingCartId { get; set; }
    }
}
