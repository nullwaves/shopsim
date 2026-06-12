using Newtonsoft.Json;
using shopsim.Data;
using shopsim.Screens.Core;

namespace shopsim.Models
{
    public class GameState
    {
        public enum DayState
        {
            PreOpen = 10,
            Open = 50,
            PostClose = 100,
        }

        private const string REASON_NEED = "Need", REASON_IMPULSE = "Impulse";

        public ShopData Shop { get; set; } = new();
        public int Day { get; set; } = 1;
        public int Hour { get; set; } = 0;
        public DayState CurrentState { get; set; } = DayState.PreOpen;
        public EndOfDayReport TodaysStats { get; set; } = new();
        public Queue<Customer[]> DaysCustomers { get; set; } = new();
        public List<Employee> HiringProspects { get; set; } = new();


        [JsonConstructor]
        public GameState() { }

        public string GetHour()
        {
            return BaseScreen.FormatGameHour(Hour);
        }

        public void AddHistory(string message)
        {
            Shop.History.Add($"Day {Day} | {GetHour()} | {message}");
        }

        private void IncDay()
        {
            Day++;
            Hour = 0;
            CurrentState = DayState.PreOpen;
            RefreshProspects();
        }

        public void RefreshProspects()
        {
            HiringProspects = new();
            for (int i = 0; i < 3; i++)
            {
                int lv = Random.Between(0, 2);
                var e = new Employee()
                {
                    Name = CustomerFactory.GetRandomName(),
                    TrainingLevel = lv,
                    HiringBonus = 300m * (decimal)Math.Pow(2, lv) + Random.Between(-100, 200)
                };
                HiringProspects.Add(e);
            }
        }

        public void StepOneHour()
        {
            // Step through 1 hour
            // Generate Customers w/ items looking for, budget, and chance to buy other items
            if (CurrentState < DayState.Open)
            {
                for (int i = 0; i < 12; ++i)
                {
                    var ca = new Customer[Random.Next(4 + Game.State.Day / 10)];
                    for (int c = 0; c < ca.Length; ++c)
                    {
                        ca[c] = CustomerFactory.NewCustomer();
                        //ca[c].Hour = c;
                    }
                    DaysCustomers.Enqueue(ca);
                }
                CurrentState = DayState.Open;
                AddHistory("Open for Business!");
            }
            // Process customers for current hour
            if (CurrentState == DayState.Open && Hour < 12)
            {
                ProcessCustomers();
                EmployeesRestock();
            }
            // Generate Closing report
            if (CurrentState == DayState.Open && Hour > 11)
            {
                EndOfDay();
                return;
            }
            if (CurrentState == DayState.PostClose)
            {
                IncDay();
                AddHistory("A fresh new day!");
            }
        }

        private void EmployeesRestock()
        {
            int max = Shop.Stockers.Count + Shop.Stockers.Sum(x => x.TrainingLevel);
            var available = Shop.DisplaysList.Where(x => x.Quantity < x.GetItem().UnitsPerDisplay).ToList();
            int did = 0;
            while (max > 0 && available.Count > 0)
            {
                var shelf = available.First();
                available.Remove(shelf);
                var diff = Shop.RefillDisplay(shelf);
                if (diff > 0)
                {
                    max--;
                    did++;
                }
            }
            if (did > 0)
            {
                AddHistory($"Employees restocked {did} shelves.");
            }
        }

        private void EndOfDay()
        {
            CurrentState = DayState.PostClose;
            var payroll = Shop.CalculatePayroll();
            Shop.CashOnHand -= payroll;
            TodaysStats.Day = Day;
            TodaysStats.PayrollExpense += payroll;
            var e = TodaysStats;
            TodaysStats = new();
            DaysCustomers.Clear();
            Game.State.Shop.EndOfDayReports.Add(e);
            AddHistory("------------ End of Day Report ------------");
            AddHistory($"          Total Sales: {e.Purchases}");
            AddHistory($"     Total Items Sold: {e.ItemsSold}");
            AddHistory($"      Total Revenue  : ${e.IncomeFromSales,10:N2}");
            AddHistory($"      - Sales Tax    : ${e.SalesTax,10:N2}");
            if (e.Discounts > 0) AddHistory($"      - Discounts    : ${e.Discounts,10:N2}");
            if (e.StockExpense > 0) AddHistory($"      - Stock Costs  : ${e.StockExpense,10:N2}");
            if (e.UpgradeExpense > 0) AddHistory($"      - Upgrade Costs: ${e.UpgradeExpense,10:N2}");
            if (e.PayrollExpense > 0) AddHistory($"      - Payroll      : ${e.PayrollExpense,10:N2}");
            AddHistory($"      = Net Profit   : ${e.Profit,10:N2}");
        }

        private void CheckAchievements()
        {
            foreach (Achievement a in Achievement.All)
            {
                if (!HasAchieved(a.ID))
                {
                     if (a.CheckFunc.Invoke())
                    {
                        SetAchieved(a.ID);
                        AddHistory($"Hooray! You achieved {a.Name}!");
                    }
                }
            }
        }

        private bool HasAchieved(int id)
        {
            return Shop.Achievements.ContainsKey(id);
        }

        private void SetAchieved(int id)
        {
            Shop.Achievements[id] = $"Day {Day} {GetHour()}";
        }

        private void ProcessCustomers()
        {
            Customer[] hc = DaysCustomers.Dequeue();
            int purchases = 0;
            foreach (var c in hc)
            {
                string reason = "";
                // Process customer
                Cart cart = new();
                // Walk the displays grabbing any items and adding to cart
                foreach (var d in Shop.DisplaysList)
                {
                    if (d.Quantity > 0)
                    {
                        IShopItem item = d.GetItem();
                        var assignedPrice = item.GetAssignedPrice();
                        if (assignedPrice <= c.Budget &&
                            assignedPrice <= item.SuggestedUnitPrice * (1m + (decimal)c.PriceSensitivity))
                        {
                            if (c.Needs.Contains(item.ID))
                            {
                                reason = REASON_NEED;
                                c.Needs.Remove(item.ID);
                            }
                            if (c.ImpulseBuyer > Random.NextF())
                            {
                                reason = REASON_IMPULSE;
                            }
                            if (reason.Length > 0)
                            {
                                cart.Add(item);
                                d.Quantity--;
                                c.Budget -= assignedPrice;
                            }
                        }
                    }
                }
                // Check for employee discount
                if (cart.Items.Count > 0 && Shop.Stockers.Select(x => x.Name.GetPortableHash()).Contains(c.Id))
                {
                    cart.Discounts = Math.Round(cart.Total * .1m, 2);
                }
                // Checkout
                if (cart.Items.Count > 0)
                {
                    TodaysStats.Purchases++;
                    TodaysStats.ItemsSold += cart.TotalItems;
                    TodaysStats.IncomeFromSales += cart.Total;
                    TodaysStats.Discounts += cart.Discounts;
                    TodaysStats.SalesTax += cart.SalesTax;
                    Shop.CashOnHand += cart.Total - cart.SalesTax;
                    purchases++;
                    AddHistory($"{c.Name} bought {cart.TotalItems} items for ${cart.Total:N2}!");
                }
                // Tracking
                if (Shop.HasCustomerTracking || Shop.HasSalesTracking)
                {
                    Shop.TrackCustomer(c, cart.ToHistory());
                }
            }
            if (purchases < 1)
            {
                if (hc.Length > 0)
                    AddHistory($"Just {hc.Length} window shoppers...");
                else
                    AddHistory("No shoppers");
            }
            CheckAchievements();
            Hour++;
        }
    }
}
