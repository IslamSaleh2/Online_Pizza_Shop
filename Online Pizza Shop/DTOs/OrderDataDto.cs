using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Online_Pizza_Shop.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Online_Pizza_Shop.DTOs
{
    public class OrderDataDto
    {
       

        public List<OrderDetailDataDto> OrderLines { get; set; }

        public string FirstName { get; set; }

        public decimal OrderTotal { get; set; }

        public DateTime OrderPlaced { get; set; }
    }
}
