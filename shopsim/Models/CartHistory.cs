using shopsim.Data;

namespace shopsim.Models
{
    public record CartHistory
    {
        // Properties
        public int Day { get; set; }
        public int Hour { get; set; }
        public Dictionary<int, int> Items { get; set; } = new();
        public decimal Discounts { get; set; }

        // Implicit Properties
        public int TotalItems => Items.Values.Sum();
        public decimal Subtotal => Items.Sum(x => ShopItems.ById(x.Key).GetAssignedPrice() * x.Value);
        public decimal Total => Subtotal - Discounts;
        public decimal SalesTax => Math.Round(Total * Game.State.Shop.SalesTaxRate, 2);

        internal CartHistory CombineItems(CartHistory y)
        {
            foreach(var pair in y.Items)
            {
                if (Items.ContainsKey(pair.Key))
                {
                    Items[pair.Key] += pair.Value;
                }
                else
                {
                    Items.Add(pair.Key, pair.Value);
                }
            }
            return this;
        }
    }
}