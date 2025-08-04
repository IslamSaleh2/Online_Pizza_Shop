namespace Online_Pizza_Shop.Models
{
    public class Categories :BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public virtual ICollection<Pizza> Pizzas { get; set; }
    }
}
