namespace shopsim.Models
{
    internal record Cart
    {
        public Dictionary<IShopItem, int> Items = new();
        public decimal Discounts = 0m;

        public void Add(IShopItem item, int qty = 1)
        {
            if (qty < 1) return;
            if (Items.ContainsKey(item))
            {
                Items[item] += qty;
            }
            else
            {
                Items[item] = qty;
            }
        }

        public int TotalItems => Items.Values.Sum();
        public decimal Subtotal => Items.Sum(x => x.Key.GetAssignedPrice() * x.Value);
        public decimal Total => Subtotal - Discounts;
        public decimal SalesTax => Math.Round(Total * Game.State.Shop.SalesTaxRate, 2);

        public CartHistory ToHistory() => new CartHistory() 
        { 
            Day = Game.State.Day,
            Hour = Game.State.Hour,
            Items = Items.ToDictionary(x => x.Key.ID, x => x.Value), 
            Discounts = Discounts };

    }
}

