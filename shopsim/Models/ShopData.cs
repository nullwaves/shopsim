namespace shopsim.Models
{
    /// <summary>
    /// Shop Data Class
    /// 
    /// This class holds all information related to and regarding the shops state, including
    /// but not limited to name, cash, inventory, assignments, prices, upgrades, and employees.
    /// 
    /// Shelves refer to warehousing space.
    /// Displays refer to displayable inventory.
    /// Max unique items customers can browse = number of displays
    /// Max total items on premesis = shelves + displays
    /// </summary>
    public class ShopData
    {

        public string Name { get; set; } = "General Store";
        public decimal SalesTaxRate { get; set; } = 0.055m;
        public decimal CashOnHand { get; set; } = 500;
        public int AdditionalShelves { get; set; } = 0;
        public List<Container> ShelvesList { get; set; } = new();
        public int AdditionalDisplays { get; set; } = 0;
        public List<Container> DisplaysList { get; set; } = new();
        public List<string> History { get; set; } = new(500);
        public List<EndOfDayReport> EndOfDayReports { get; set; } = new();
        public Dictionary<int, decimal> AssignedPrices { get; set; } = new();
        public List<Employee> Stockers { get; set; } = new();
        /// <summary>
        /// Customer and Sales tracking data stored by customer ID.
        /// </summary>
        public Dictionary<int, CustomerHistory> CustomerTracking { get; set; } = new();
        public bool HasCustomerTracking { get; set; } = false;
        public bool HasSalesTracking { get; set; } = false;
        /// <summary>
        /// Achievements Diary, keyed by ID containing the game date achieved.
        /// </summary>
        public Dictionary<int, string> Achievements { get; set; } = new();

        public int GetTotalShelves()
        {
            return 6 + AdditionalShelves;
        }

        public int GetTotalDisplays()
        {
            return 4 + AdditionalDisplays;
        }

        internal void CleanEmptyShelves()
        {
            for (int i = ShelvesList.Count - 1; i >= 0; i--)
            {
                if (ShelvesList[i].Quantity < 1)
                {
                    ShelvesList.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// Determine if shop can assign an item to a display.
        /// </summary>
        /// <returns>True if DisplaysList isn't full or any display has 0 quantity.</returns>
        internal bool CanAssignDisplay()
        {
            return DisplaysList.Count < GetTotalDisplays() || DisplaysList.Any(x => x.Quantity == 0);
        }

        internal int RefillDisplay(Container c)
        {
            var i = c.GetItem();
            int initial = c.Quantity;
            if (!(c.Quantity < i.UnitsPerDisplay))
            {
                return 0;
            }
            var shelves = ShelvesList.Where(x => x.ItemID == c.ItemID).ToList();
            foreach (var s in shelves)
            {
                int max = i.UnitsPerDisplay - c.Quantity;
                int rem = Math.Min(max, s.Quantity);
                s.Quantity -= rem;
                c.Quantity += rem;
            }
            CleanEmptyShelves();
            return c.Quantity - initial;
        }

        internal decimal NextDisplayPrice()
        {
            return 1000m + 200m * (GetTotalDisplays() - 3);
        }

        internal decimal NextShelfPrice()
        {
            return 1000m + 200m * (GetTotalShelves() - 5);
        }

        internal decimal CalculatePayroll()
        {
            return Math.Round(Stockers.Select(x => x.GetDayWage()).Sum(), 2);
        }

        internal void TrackCustomer(Customer c, CartHistory cart)
        {
            if (CustomerTracking.TryGetValue(c.Id, out CustomerHistory? history)) // Customer is already tracked.
            {
                history.LastVisit = Game.State.Day;
                history.LastVisitHour = Game.State.Hour;
                if (cart.TotalItems < 1)
                {
                    history.FailedVisits++;
                }
                else
                {
                    history.PastCarts.Add(cart);
                }
            }
            else if (cart.TotalItems > 0) // Not Already tracked, but needs to be.
            {
                var h = c.ToHistory();
                CustomerTracking.Add(h.ID, h);
                TrackCustomer(c, cart);
            }
            // No purchase, not already tracked, do not track.
        }
    }
}