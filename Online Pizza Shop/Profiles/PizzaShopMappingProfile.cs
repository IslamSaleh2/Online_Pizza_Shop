using AutoMapper;
using Online_Pizza_Shop.DTOs;
using Online_Pizza_Shop.Models;

namespace Online_Pizza_Shop.Profiles
{
    public class PizzaShopMappingProfile : Profile
    {

        public PizzaShopMappingProfile() 
        {
            // -------------------
            // Pizza ↔ PizzaDto
            // -------------------
            CreateMap<Pizza, PizzaDataDto>()
                .ForMember(dest => dest.CategoryName,
                           opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.SmallPrice, opt => opt.MapFrom(src => CalculatePrice(src.Price, "small")))
                .ForMember(dest => dest.MediumPrice, opt => opt.MapFrom(src => CalculatePrice(src.Price, "medium")))
                .ForMember(dest => dest.PriceLargeSize, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.ExtraLargePrice, opt => opt.MapFrom(src => CalculatePrice(src.Price, "extra-large")));

            CreateMap<PizzaDataDto, Pizza>()
                .ForMember(dest => dest.Category, opt => opt.Ignore()); // We'll attach category manually

            // -------------------
            // Categories ↔ CategoryDataDto
            // -------------------
            CreateMap<Categories, CategoryDataDto>()
                .ForMember(dest => dest.Pizzaz,
                           opt => opt.MapFrom(src => src.Pizzas.Select(p => p.Name).ToList()));

            CreateMap<CategoryDataDto, Categories>()
                .ForMember(dest => dest.Pizzas, opt => opt.Ignore()); // Attach pizzas manually if needed
        }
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
