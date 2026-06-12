using shopsim.Data;

namespace shopsim.Models
{
    public record Container
    {
        public int ItemID { get; set; }
        public IShopItem GetItem() => ShopItems.ById(ItemID);
        public int Quantity { get; set; }
    }
}