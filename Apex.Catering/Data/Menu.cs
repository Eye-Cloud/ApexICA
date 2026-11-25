using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    public class Menu
    {
        // Columns
        [Key]
        public int MenuId { get; set; }

        [Required]
        [MaxLength(75)]
        public string MenuName { get; set; }

        }
    }