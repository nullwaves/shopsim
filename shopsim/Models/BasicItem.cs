using shopsim.Data;

namespace shopsim.Models
{
    internal class BasicItem : IShopItem
    {
        public string Name { get; }
        public int UnitsPerDisplay { get; }
        public int UnitsPerRestock { get; }
        public decimal DistributorUnitPrice { get; }
        public decimal SuggestedUnitPrice { get; }

        public BasicItem(string name, int du, int ru, decimal dprice, decimal sprice)
        {
            Name = name;
            UnitsPerDisplay = du;
            UnitsPerRestock = ru;
            DistributorUnitPrice = dprice;

            SuggestedUnitPrice = sprice;
            ShopItems.AllItems.Add(this);
        }

        public BasicItem((string, int, int, decimal, decimal) t) : this(t.Item1, t.Item2, t.Item3, t.Item4, t.Item5) { }
    }
}