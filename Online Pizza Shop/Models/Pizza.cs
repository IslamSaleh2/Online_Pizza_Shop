namespace Online_Pizza_Shop.Models
{
    public class Pizza :BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int CategoriesId { get; set; }

        public virtual Categories Category { get; set; }
    }
}
