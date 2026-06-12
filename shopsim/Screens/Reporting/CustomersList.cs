using shopsim.Models;
using shopsim.Screens.Core;

namespace shopsim.Screens.Reporting
{
    internal class CustomersList : SelectionScreen<CustomerHistory>
    {
        int colLastVisit, colName, colTotal, sortByIndex = 0;
        List<(string, Func<CustomerHistory, object>)> SortByOptions = [
            ("Name", x => x.Name),
            ("Last Visit", x => -(x.LastVisit + x.LastVisitHour/12m)),
            ("Amt Spent", x => -x.TotalSpent),
            ("Purchases", x => -x.NumPurchases),
            ("Num. Visits", x => -x.NumVisits),
            ("Failed visits", x => -x.FailedVisits),
            ];

        public CustomersList()
        {
            Title = "Customer List";
            Items = [.. Game.State.Shop.CustomerTracking.Select(x => x.Value)];
            SortItems();
            SliceSize = 15;
            BiggestSpender = GetTop(x => x.TotalSpent);
            FrequentFlyer = GetTop(x => x.NumVisits);
            BiggestHoarder = GetTop(x => x.NumPurchasedItems);
            LeastHappy = GetTop(x => x.FailedVisits);
            Completion = Items.Count > 0 ? (decimal)Items.Count/CustomerFactory.NumUniqueCustomers()*100 : 0;
        }

        private void SortItems()
        {
            if (Items.Count > 0)
            {
                Items = [.. Items.OrderBy(SortByOptions[sortByIndex].Item2)];
            }
        }

        public string BiggestSpender { get; }
        public string FrequentFlyer { get; }
        public string BiggestHoarder { get; }
        public string LeastHappy { get; }
        public decimal Completion { get; }

        private string GetTop(Func<CustomerHistory, object> selector)
        {
            return Items?.Count > 0 ? Items.OrderByDescending(selector).Select(x => x.Name).First() : "None";
        }

        public override void HandleInput(ConsoleKeyInfo keyInfo)
        {
            switch (keyInfo.Key)
            {
                case ConsoleKey.E:
                    sortByIndex++;
                    if (sortByIndex >= SortByOptions.Count)
                        sortByIndex = 0;
                    SortItems();
                    break;
                case ConsoleKey.C:
                    sortByIndex--;
                    if (sortByIndex < 0) 
                        sortByIndex = SortByOptions.Count - 1;
                    SortItems();
                    break;
            }
            base.HandleInput(keyInfo);
        }

        public override string Foreword()
        {
            colName = GetColLength(x => x.Name);
            colTotal = GetColLength(x => $"{x.TotalSpent:N2}")+1;
            colLastVisit = GetColLength(x => $"D{x.LastVisit}:{FormatGameHour(x.LastVisitHour)}");

            string[] lines = [
                $"Top Visitor: {FrequentFlyer}",
                $"Top Spender: {BiggestSpender}",
                $"Top Hoarder: {BiggestHoarder}",
                $"Least Happy: {LeastHappy}",
                $"Customerdex: {Completion:N2}%",
                " ",
                $"Sorting By: {SortByOptions[sortByIndex].Item1}",
                ];
            string h = $"├─{new('─', colName)}─┬─────┬─{new('─', colTotal)}──┬─{new('─', colLastVisit)}─┬─" + new string('─', Console.WindowWidth-(colTotal+colName+colLastVisit+19)) + $"┤{Environment.NewLine}";
            return Boxify(lines) + h;
        }

        public override string FormatLine(CustomerHistory item)
        {
            string total = $"{item.TotalSpent:N2}";
            string lastvisit = $"D{item.LastVisit}:{FormatGameHour(item.LastVisitHour)}";
            return $"{item.Name.PadRight(colName)} │ {item.NumVisits,3} │ ${total.PadLeft(colTotal)} │ {lastvisit.PadLeft(colLastVisit)} │ ";
        }

        public override void OnItemSelected()
        {
            Message = $"{SelectedItem.Name} appears from the ether.";
            Game.NextScreen = new CustomerScreen(SelectedItem);
        }

        public override string RenderControls()
        {
            return base.RenderControls() + " - [E/C] Change Sort By";
        }
    }
}