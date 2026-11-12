namespace Apex.Catering.Data
{
    public class MenuFoodItems
    {
            // Columns
            public int MenuId { get; set; }
            public int FoodId { get; set; }

            public MenuFoodItems(int menuId, int foodId)
            {
                MenuId = menuId;
                FoodId = foodId;
            }
        }
    }