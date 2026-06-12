using shopsim.Data;
using shopsim.Models;
using shopsim.Screens.Core;

namespace shopsim.Screens.Reporting
{
    internal class ItemReportsList : SelectionScreen<ItemReportListItem>
    {
        public ItemReportsList()
        {
            Items = GetRecords();
        }

        private List<ItemReportListItem> GetRecords()
        {
            return [.. SalesReports.GetTrackedItems().Select(x => new ItemReportListItem(x))];
        }

        public override string FormatLine(ItemReportListItem item)
        {
            return $"{item.Item.Name}";
        }

        public override void OnItemSelected()
        {
            Game.NextScreen = new ItemSalesReportView(SelectedItem.Item);
        }
    }

    internal class ItemReportListItem
    {
        public IShopItem Item { get; set; }
        public int TotalSold => SalesReports.GetNumSold(Item.ID);

        public ItemReportListItem(IShopItem item)
        {
            Item = item;
        }
    }
}