namespace Apex.Catering.Data
{
    public class DbTestDataInitialiser
    {
        private readonly CateringDbContext _context;
        public DbTestDataInitialiser(CateringDbContext context)
        {
            _context = context;
        }

        public void Initialise()
        {
            _context.Database.EnsureCreated();

            if (_context.FoodItems.Any())
            {
                return;
            }

            var foodItemsList = new List<FoodItems>()
            {
                new FoodItems {FoodId = 001, Description="Prawn Cocktail", UnitPrice=8.50m},
                new FoodItems {FoodId = 002, Description="Soup of the Day", UnitPrice=5.50m},
                new FoodItems {FoodId = 003, Description="Garlic Mushrooms", UnitPrice=6.25m},
                new FoodItems {FoodId = 004, Description="Chicken Liver Pâté", UnitPrice=7.00m},
                new FoodItems {FoodId = 005, Description="Calamari", UnitPrice=7.75m},
                new FoodItems {FoodId = 006, Description="Caesar Salad", UnitPrice=6.95m},
                new FoodItems {FoodId = 007, Description="Sirloin Steak", UnitPrice=19.95m},
                new FoodItems {FoodId = 008, Description="Fish and Chips", UnitPrice=12.50m},
                new FoodItems {FoodId = 009, Description="Chicken Tikka Masala", UnitPrice=13.25m},
                new FoodItems {FoodId = 010, Description="Beef Lasagne", UnitPrice=11.95m},
                new FoodItems {FoodId = 011, Description="Vegetable Risotto", UnitPrice=10.95m},
                new FoodItems {FoodId = 012, Description="Sticky Toffee Pudding", UnitPrice=6.50m},
                new FoodItems {FoodId = 013, Description="Chocolate Fudge Cake", UnitPrice=6.75m},
                new FoodItems {FoodId = 014, Description="Apple Crumble with Custard", UnitPrice=6.25m},
                new FoodItems {FoodId = 015, Description="Cheesecake", UnitPrice=6.50m}
            };
            _context.FoodItems.AddRange(foodItemsList);
            _context.SaveChanges();

            var menuList = new List<Menu>()
            {
                //Weddings
                new Menu {MenuId = 001, MenuName="Bronze Wedding"},
                new Menu {MenuId = 002, MenuName="Silver Wedding"},
                new Menu {MenuId = 003, MenuName="Gold Wedding"},
                new Menu {MenuId = 004, MenuName="Platinum Wedding"},
                new Menu {MenuId = 005, MenuName="Wedding Evening Buffet"},

                // Birthdays
                new Menu {MenuId = 006, MenuName="Kids Birthday Party"},
                new Menu {MenuId = 007, MenuName="Teen Birthday Party"},
                new Menu {MenuId = 008, MenuName="Adult Birthday Dinner"},
                new Menu {MenuId = 009, MenuName="Milestone Birthday Celebration"},

                // Meetings
                new Menu {MenuId = 010, MenuName="Working Lunch"},
                new Menu {MenuId = 011, MenuName="Breakfast Meeting"},
                new Menu {MenuId = 012, MenuName="Boardroom Buffet"},
                new Menu {MenuId = 013, MenuName="Conference Day Package"},
                new Menu {MenuId = 014, MenuName="Afternoon Tea Meeting"}
            };
            _context.Menu.AddRange(menuList);
            _context.SaveChanges();

            var menuFoodItemsList = new List<MenuFoodItems>()
            {
                // Weddings
                // Bronze
                new MenuFoodItems {MenuId = 001, FoodId = 002},
                new MenuFoodItems {MenuId = 001, FoodId = 008},
                new MenuFoodItems {MenuId = 001, FoodId = 012},

                // Silver
                new MenuFoodItems {MenuId = 002, FoodId = 002},
                new MenuFoodItems {MenuId = 002, FoodId = 003},
                new MenuFoodItems {MenuId = 002, FoodId = 009},
                new MenuFoodItems {MenuId = 002, FoodId = 013},

                // Gold
                new MenuFoodItems {MenuId = 003, FoodId = 001},
                new MenuFoodItems {MenuId = 003, FoodId = 004},
                new MenuFoodItems {MenuId = 003, FoodId = 007},
                new MenuFoodItems {MenuId = 003, FoodId = 011},
                new MenuFoodItems {MenuId = 003, FoodId = 013},

                // Platinum
                new MenuFoodItems {MenuId = 004, FoodId = 001},
                new MenuFoodItems {MenuId = 004, FoodId = 004},
                new MenuFoodItems {MenuId = 004, FoodId = 005},
                new MenuFoodItems {MenuId = 004, FoodId = 007},
                new MenuFoodItems {MenuId = 004, FoodId = 011},
                new MenuFoodItems {MenuId = 004, FoodId = 012},
                new MenuFoodItems {MenuId = 004, FoodId = 015},

                // Evening Buffet
                new MenuFoodItems {MenuId = 005, FoodId = 003},
                new MenuFoodItems {MenuId = 005, FoodId = 008},
                new MenuFoodItems {MenuId = 005, FoodId = 009},
                new MenuFoodItems {MenuId = 005, FoodId = 010},
                new MenuFoodItems {MenuId = 005, FoodId = 014},

                // Birthdays
                // Kids
                new MenuFoodItems {MenuId = 006, FoodId = 008},
                new MenuFoodItems {MenuId = 006, FoodId = 010},
                new MenuFoodItems {MenuId = 006, FoodId = 013},

                // Teen
                new MenuFoodItems {MenuId = 007, FoodId = 005},
                new MenuFoodItems {MenuId = 007, FoodId = 008},
                new MenuFoodItems {MenuId = 007, FoodId = 009},
                new MenuFoodItems {MenuId = 007, FoodId = 013},

                // Adult Dinner
                new MenuFoodItems {MenuId = 008, FoodId = 001},
                new MenuFoodItems {MenuId = 008, FoodId = 007},
                new MenuFoodItems {MenuId = 008, FoodId = 011},
                new MenuFoodItems {MenuId = 008, FoodId = 015},

                // Milestone
                new MenuFoodItems {MenuId = 009, FoodId = 001},
                new MenuFoodItems {MenuId = 009, FoodId = 004},
                new MenuFoodItems {MenuId = 009, FoodId = 007},
                new MenuFoodItems {MenuId = 009, FoodId = 011},
                new MenuFoodItems {MenuId = 009, FoodId = 012},
                new MenuFoodItems {MenuId = 009, FoodId = 013},

                // Meetings
                // Working Lunch
                new MenuFoodItems {MenuId = 010, FoodId = 006},
                new MenuFoodItems {MenuId = 010, FoodId = 008},
                new MenuFoodItems {MenuId = 010, FoodId = 009},

                // Breakfast Meeting
                new MenuFoodItems {MenuId = 011, FoodId = 002},
                new MenuFoodItems {MenuId = 011, FoodId = 006},

                // Boardroom Buffet
                new MenuFoodItems {MenuId = 012, FoodId = 006},
                new MenuFoodItems {MenuId = 012, FoodId = 009},
                new MenuFoodItems {MenuId = 012, FoodId = 010},
                new MenuFoodItems {MenuId = 012, FoodId = 011},
                new MenuFoodItems {MenuId = 012, FoodId = 014},

                // Conference Day
                new MenuFoodItems {MenuId = 013, FoodId = 002},
                new MenuFoodItems {MenuId = 013, FoodId = 006},
                new MenuFoodItems {MenuId = 013, FoodId = 009},
                new MenuFoodItems {MenuId = 013, FoodId = 011},
                new MenuFoodItems {MenuId = 013, FoodId = 015},

                // Afternoon Tea
                new MenuFoodItems {MenuId = 014, FoodId = 002},
                new MenuFoodItems {MenuId = 014, FoodId = 006},
                new MenuFoodItems {MenuId = 014, FoodId = 014},
                new MenuFoodItems {MenuId = 014, FoodId = 015}
            };
            _context.MenuFoodItems.AddRange(menuFoodItemsList);
            _context.SaveChanges();

            var bookingList = new List<FoodBooking>()
                {
                new FoodBooking { FoodBookingId = 001, ClientReferenceId = 101, MenuId = 001, GuestCount = 80 },
                new FoodBooking { FoodBookingId = 002, ClientReferenceId = 102, MenuId = 002, GuestCount = 120 },
                new FoodBooking { FoodBookingId = 003, ClientReferenceId = 103, MenuId = 003, GuestCount = 150 },
                new FoodBooking { FoodBookingId = 004, ClientReferenceId = 104, MenuId = 004, GuestCount = 200 },
                new FoodBooking { FoodBookingId = 005, ClientReferenceId = 105, MenuId = 005, GuestCount = 60 },
                new FoodBooking { FoodBookingId = 006, ClientReferenceId = 106, MenuId = 006, GuestCount = 20 },
                new FoodBooking { FoodBookingId = 007, ClientReferenceId = 107, MenuId = 006, GuestCount = 25 },
                new FoodBooking { FoodBookingId = 008, ClientReferenceId = 108, MenuId = 007, GuestCount = 30 },
                new FoodBooking { FoodBookingId = 009, ClientReferenceId = 109, MenuId = 008, GuestCount = 40 },
                new FoodBooking { FoodBookingId = 010, ClientReferenceId = 110, MenuId = 009, GuestCount = 75 },
                new FoodBooking { FoodBookingId = 011, ClientReferenceId = 101, MenuId = 010, GuestCount = 12 },
                new FoodBooking { FoodBookingId = 012, ClientReferenceId = 102, MenuId = 011, GuestCount = 8 },
                new FoodBooking { FoodBookingId = 013, ClientReferenceId = 103, MenuId = 012, GuestCount = 25 },
                new FoodBooking { FoodBookingId = 014, ClientReferenceId = 104, MenuId = 013, GuestCount = 300 },
                new FoodBooking { FoodBookingId = 015, ClientReferenceId = 105, MenuId = 014, GuestCount = 15 },
                new FoodBooking { FoodBookingId = 016, ClientReferenceId = 106, MenuId = 001, GuestCount = 65 },
                new FoodBooking { FoodBookingId = 017, ClientReferenceId = 107, MenuId = 003, GuestCount = 110 },
                new FoodBooking { FoodBookingId = 018, ClientReferenceId = 108, MenuId = 008, GuestCount = 35 },
                new FoodBooking { FoodBookingId = 019, ClientReferenceId = 109, MenuId = 010, GuestCount = 18 },
                new FoodBooking { FoodBookingId = 020, ClientReferenceId = 110, MenuId = 012, GuestCount = 40 }
            };
            _context.FoodBooking.AddRange(bookingList);
            _context.SaveChanges();
        }
    }
}
