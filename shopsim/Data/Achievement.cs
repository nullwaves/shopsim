using shopsim.Models;

namespace shopsim.Data
{
    internal class Achievement
    {
        public required string Name { get; set; }
        public int ID => Name.GetPortableHash();
        public required string Description { get; set; }
        public bool Secret { get; set; } = false;
        public required Func<bool> CheckFunc { get; set; }

        public static List<Achievement> All = [
            new() {
                Name = "I've seen it all",
                Description = "Complete the Customerdex.",
                CheckFunc = () => {
                    return Game.State.Shop.CustomerTracking.Count >= CustomerFactory.NumUniqueCustomers();
                }
            },
            new() {
                Name = "One of everything, please",
                Description = "Sell at least one of every item.",
                CheckFunc = () => {
                    return SalesReports.GetTrackedItems().Count() >= ShopItems.AllItems.Count;
                }
            },
            new() {
                Name = "Indentured Servitude",
                Description = "Have an employee use their employee discount",
                CheckFunc = () => {
                    var sdb = Game.State.Shop.CustomerTracking;
                    foreach (int emp in Game.State.Shop.Stockers.Select(x => x.Name.GetPortableHash())) {
                        if (sdb.TryGetValue(emp, out var ch) && ch.PastCarts.Where(p => p.Discounts > 0).Count() > 0) {
                            return true;
                        }
                    }
                    return false;
                }
            }
            ];
    }
}