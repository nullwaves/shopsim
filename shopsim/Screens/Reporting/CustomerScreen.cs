using shopsim.Data;
using shopsim.Models;
using shopsim.Screens.Core;

namespace shopsim.Screens.Reporting
{
    internal class CustomerScreen : GameScreen
    {
        private CustomerHistory customer;
        private IShopItem? favoriteItem;

        public CustomerScreen(CustomerHistory selectedItem)
        {
            customer = selectedItem;
            int favItemId = customer.PastCarts.Aggregate((x, y) => x.CombineItems(y)).
                Items.OrderByDescending(x => x.Value).
                FirstOrDefault(new KeyValuePair<int, int>(-1, -1)).Key;
            favoriteItem = favItemId != -1 ? ShopItems.ById(favItemId) : null;
        }

        public override string Render()
        {
            string B(string x) => Boxify(x);
            string HR() => MakeHRule();
            string screen = Dashboard.Header() + B("Customer Detail") + HR();
            string lastvisit = $"Day {customer.LastVisit,3} {FormatGameHour(customer.LastVisitHour)}";
            List<string> lines = [
                $"Name:          {customer.Name}",
                $"# Visits:       {customer.NumVisits,10}",
                $"Last Visit:     {lastvisit,10}",
                $"# Purchases:    {customer.NumPurchases,10}",
                $"Failed Visits:  {customer.FailedVisits,10}",
                $"Items Bought:   {customer.NumPurchasedItems ,10}",
                $"Total Spent:   ${customer.TotalSpent,10:N2}",
                $"Total Taxed:   ${customer.TotalTax,10:N2}",
                ];
            if (favoriteItem != null)
            {
                lines.Insert(3, $"Favorite Item:  {favoriteItem.Name}");
            }
            screen += Boxify([.. lines]) + MakeHRule(HRuleOrientation.Up);
            return screen;
        }
    }
}