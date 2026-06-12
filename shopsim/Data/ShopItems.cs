using shopsim.Models;

namespace shopsim.Data
{
    internal class ShopItems
    {
        public static List<IShopItem> AllItems = new();
        public static readonly ShopItems instance = new();

        private ShopItems()
        {
            (string, int, int, decimal, decimal)[] raw =
            {
                ("Lace", 12, 36, 3m, 6m),
                ("Yarn", 6, 12, 4m, 7m),
                ("Bulky Yarn", 4, 8, 5m, 8m),
                ("Plastic Needles", 6, 24, 2m, 5m),
                ("Aluminum Needles", 6, 24, 4m, 6m),
                ("Bamboo Needles", 6, 12, 6m, 10m),
                ("Thread", 12, 48, 4m, 6m),
                ("Buttons VtyPk", 10, 50, 5m, 9m),
                ("Fabric Shears", 4, 12, 8m, 14m),
                ("Scrapbook", 5, 10, 15m, 25m),
                ("BugSnap Vinyl Cutter", 1, 2, 120m, 140m),
                ("Roll of Vinyl", 4, 8, 9m, 15m),
                ("XenoFila 3D Printer", 1, 1, 350m, 450m),
                ("PLA Filament", 4, 16, 20m, 30m),
                ("ABS Filament", 4, 16, 25m, 40m),
                ("Exotic Filament", 4, 16, 60m, 100m),
                ("BeadyEyed Bear Costume", 1, 4, 500m, 600m),
            };
            foreach (var t in raw)
            {
                _ = new BasicItem(t);
            }
        }

        /// <summary>
        /// Returns Item with matching ID or BadItem
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static IShopItem ById(int id) => AllItems.FirstOrDefault(x => x.ID == id, new BadItem());
    }

    internal class BadItem : IShopItem
    {
        public string Name => "BADBADNOTGOOD";

        public int UnitsPerDisplay => 0;

        public int UnitsPerRestock => 0;

        public decimal DistributorUnitPrice => 0m;

        public decimal SuggestedUnitPrice => 0m;
    }
}