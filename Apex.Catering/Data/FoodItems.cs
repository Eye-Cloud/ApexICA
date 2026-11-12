using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    public class FoodItems
    {
        //Columns
        [Key]
        public int FoodId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal UnitPrice { get; set; }

        public FoodItems(int foodId, string description, decimal unitprice)
        {
            FoodId = foodId;
            Description = description;
            UnitPrice = unitprice;
        }

    }
}