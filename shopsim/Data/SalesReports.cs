using shopsim.Models;
using shopsim.Screens.Reporting;

namespace shopsim.Data
{
    internal static class SalesReports
    {
        /// <summary>
        /// Calculate and return Name of item most commonly bought with the provided item
        /// </summary>
        /// <param name="id">ID of item to compare against</param>
        /// <returns>Name of item or string "None"</returns>
        internal static string GetCompanionItemName(int id)
        {
            int compId = Game.State.Shop.CustomerTracking.Values
                .SelectMany(x => x.PastCarts)
                .Where(x => x.Items.ContainsKey(id) && x.Items.Count > 1)
                .SelectMany(x => x.Items)
                .Where(x => x.Key != id)
                .GroupBy(x => x.Key)
                .OrderByDescending(g => g.Count())
                .Select(x => x.Key)
                .FirstOrDefault(-1);
            return compId != -1 ? ShopItems.ById(compId).Name : "None";
        }

        /// <summary>
        /// Get Name of customer that has purchased the most of an item.
        /// </summary>
        /// <param name="id">ID of item to compare against</param>
        /// <returns>Name of customer or string "None"</returns>
        internal static string GetMostFrequentBuyer(int id)
        {
            return Game.State.Shop.CustomerTracking.Values
                .Where(x => x.PastCarts.Select(i => i.Items.ContainsKey(id)).Contains(true))
                .Select(x => (x.Name, x.PastCarts.Sum(r => r.Items.GetValueOrDefault(id, 0))))
                .OrderByDescending(v => v.Item2)
                .FirstOrDefault(("None", 0)).Item1;
        }

        /// <summary>
        /// Get total number of an item sold since tracking started.
        /// </summary>
        /// <param name="id">ID of item to sum</param>
        /// <param name="range">Search depth in Days, default is 0, which will return all</param>
        /// <returns>Total sum of item sold.</returns>
        internal static int GetNumSold(int id, int range = 0)
        {
            int oldest = range > 0 ? Game.State.Day - range : 0;
            if (oldest < 0) oldest = 0;
            return Game.State.Shop.CustomerTracking.Values
                .SelectMany(x => x.PastCarts)
                .Where(x => x.Day >= oldest && x.Items.ContainsKey(id))
                .Select(x => x.Items[id])
                .Sum();
        }

        internal static int GetNumSoldLastWeek(int id) => GetNumSold(id, 7);
        internal static int GetNumSoldLast2Weeks(int id) => GetNumSold(id, 14);
        internal static int GetNumSoldLastMonth(int id) => GetNumSold(id, 30);

        /// <summary>
        /// Calculate the percentage change in number of a given item sold in the specified last number of days compared to the 
        /// same number of days before then. As an example, passing a range of 7 would return the change in sales for the last 
        /// week (days 8-14) compared to the week before that (days 1-7).
        /// </summary>
        /// <param name="id">ID of item to calculate for</param>
        /// <param name="range">Number of days in period.</param>
        /// <returns></returns>
        internal static double GetNumSoldChange(int id, int range)
        {
            double recent = GetNumSold(id, range),
                prev = GetNumSold(id, range * 2) - recent,
                res = (recent / prev - 1) * 100;
            return Math.Round(double.IsInfinity(res) ? 100 : double.IsNaN(res) ? 0 : res, 2);

        }

        internal static IEnumerable<IShopItem> GetTrackedItems()
        {
            return Game.State.Shop.CustomerTracking.Values
                .SelectMany(x => x.PastCarts)
                .SelectMany(x => x.Items)
                .Select(x => x.Key)
                .Distinct()
                .Select(ShopItems.ById);
        }
    }
}
