namespace Online_Pizza_Shop.Models
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public  DateTime CreatedOn { get; private set; } = DateTime.Now;
        public string CreatedBy { get; set; } = "Islam";
        public DateTime? ModifiedOn { get; set; } = DateTime.Now;
        public string ModifiedBy { get; set; } = "Islam";

    }
}
