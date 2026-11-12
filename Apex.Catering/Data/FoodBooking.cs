using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    public class FoodBooking
    {
        // Columns
        [Key]
        public int FoodBookingId { get; set; }
        public int ClientReferenceId { get; set; }
        public int MenuId { get; set; }

        [Required]
        [Range(1, 500)]
        public int GuestCount { get; set; }

        public FoodBooking(int foodBookingId, int clientReferenceId, int guestCount, int menuId)
        {
            FoodBookingId = foodBookingId;
            ClientReferenceId = clientReferenceId;
            GuestCount = guestCount;
            MenuId = menuId;
        }
    }
}