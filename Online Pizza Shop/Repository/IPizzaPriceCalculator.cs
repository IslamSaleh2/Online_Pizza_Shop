namespace Online_Pizza_Shop.Repository
{
    public interface IPizzaPriceCalculator
    {
        decimal CalculatePrice(decimal largePrice, string size);
        Dictionary<string, decimal> GetAllPrices(decimal largePrice);
    }
}
