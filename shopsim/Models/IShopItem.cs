namespace shopsim.Models
{
    public interface IShopItem
    {
        public string Name { get; }
        public int ID => Name.GetPortableHash();
        public int UnitsPerDisplay { get; }
        public int UnitsPerRestock { get; }
        public decimal DistributorUnitPrice { get; }
        public decimal SuggestedUnitPrice { get; }

        public decimal DistributorCasePrice => DistributorUnitPrice * UnitsPerRestock;
        public decimal GetAssignedPrice() => Game.State.Shop.AssignedPrices.GetValueOrDefault(ID, SuggestedUnitPrice);
    }
}