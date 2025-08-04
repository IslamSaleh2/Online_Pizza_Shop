namespace Online_Pizza_Shop.DTOs
{
    public class CategoryDataDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> Pizzaz { get; set; } = new List<string>();
    }
}
