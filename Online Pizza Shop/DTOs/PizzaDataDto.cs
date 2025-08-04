using System.ComponentModel.DataAnnotations;

namespace Online_Pizza_Shop.DTOs
{
    public class PizzaDataDto
    {
        public int? Id { get; set; }
        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [Range(0, 1000)]
        public decimal PriceLargeSize { get; set; }

        public decimal SmallPrice { get; set; }
        public decimal MediumPrice { get; set; }
        public decimal ExtraLargePrice { get; set; }

        [Required, StringLength(255)]
        public string Description { get; set; }

        [Required]
        public string CategoryName { get; set; }

        public int CategoriesId { get; set; }
    }
}
