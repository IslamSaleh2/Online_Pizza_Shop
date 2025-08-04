using Online_Pizza_Shop.Repository;

namespace Online_Pizza_Shop.Services
{
    public class PizzaPriceCalculator : IPizzaPriceCalculator
    {
        public decimal CalculatePrice(decimal largePrice, string size)
        {
            return size.ToLower() switch
            {
                "small" => largePrice * 0.7m,
                "medium" => largePrice * 0.85m,
                "large" => largePrice,
                "extra-large" => largePrice * 1.25m,
                _ => throw new ArgumentException("Invalid pizza size")
            };
        }

        public Dictionary<string, decimal> GetAllPrices(decimal largePrice)
        {
            return new Dictionary<string, decimal>
        {
            { "Small", CalculatePrice(largePrice, "small") },
            { "Medium", CalculatePrice(largePrice, "medium") },
            { "Large", CalculatePrice(largePrice, "large") },
            { "Extra-Large", CalculatePrice(largePrice, "extra-large") }
        };
        }
    }
}
