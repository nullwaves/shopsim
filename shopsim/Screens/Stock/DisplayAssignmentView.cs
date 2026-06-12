using shopsim.Data;
using shopsim.Models;
using shopsim.Screens.Core;

namespace shopsim.Screens.Stock
{
    internal class DisplayAssignmentView : SelectionScreen<IShopItem>
    {
        public DisplayAssignmentView()
        {
            Title = "Select Item To Stock";
            var has = Game.State.Shop.ShelvesList.Select(x => x.ItemID).Distinct();
            Items = [.. ShopItems.AllItems.Where(x => has.Contains(x.ID))];
        }

        public override void OnCancel()
        {
            Game.NextScreen = new DisplaysView();
        }

        public override void OnItemSelected()
        {
            var shop = Game.State.Shop;
            Container c;
            var item = Items[SelectedIndex];
            if (!(shop.DisplaysList.Count < shop.GetTotalDisplays()))
            {
                c = shop.DisplaysList.Where(x => x.Quantity < 1).First();
                shop.DisplaysList.Remove(c);
                c = new() { ItemID = item.ID, Quantity = 0 };
                shop.DisplaysList.Add(c);
            }
            else
            {
                c = new Container() { ItemID = item.ID, Quantity = 0 };
                shop.DisplaysList.Add(c);
            }
            shop.RefillDisplay(c);
            Game.NextScreen = new DisplaysView();
        }

        public override string FormatLine(IShopItem item)
        {
            int colName = Items.Select(x => x.Name).OrderBy(x => -x.Length).First().Length + 4;
            int assigned = Game.State.Shop.DisplaysList.Where(x=> x.ItemID == item.ID).Count();
            return $"{item.Name} ({assigned})".PadRight(colName) + $" | ${item.SuggestedUnitPrice:N2}{Environment.NewLine}";
        }
    }
}