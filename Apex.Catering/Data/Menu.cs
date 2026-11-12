using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    public class Menu
    {
        public class Menus
        {
            // Columns
            [Key]
            public int MenuId { get; set; }

            [Required]
            [MaxLength(75)]
            public string MenuName { get; set; }

            public Menus(int menuId, string menuName)
            {
                MenuId = menuId;
                MenuName = menuName;
            }

        }
    }