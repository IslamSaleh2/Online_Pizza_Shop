namespace Online_Pizza_Shop.Models
{
    public class ShoppingCart : BaseEntity
    {
        public List<ShoppingCartItem> ShoppingCartItems { get; set; }

    }
}
