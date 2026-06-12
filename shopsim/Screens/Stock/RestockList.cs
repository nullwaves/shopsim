using shopsim.Data;
using shopsim.Models;
using shopsim.Screens.Core;

namespace shopsim.Screens.Stock
{
    internal class RestockList : SelectionScreen<IShopItem>
    {

        public RestockList()
        {
            Title = "Distribution Co. Ltd.";
            Items = [.. ShopItems.AllItems];
        }

        public override void OnItemSelected()
        {
            Message = "";
            var i = Items[SelectedIndex];
            bool succ = TryRestock(i);
            if (succ) Message = $"Bought 1x case of {i.Name} for ${i.DistributorCasePrice:N2}";
        }

        private bool TryRestock(IShopItem shopItem)
        {
            if (Game.State.Hour > 0 || Game.State.CurrentState != GameState.DayState.PreOpen)
            {
                Message = "Distributor is closed after 10AM.";
                return false;
            }
            var shop = Game.State.Shop;
            shop.CleanEmptyShelves();
            // Check if funds and shelving available
            if (shopItem.DistributorCasePrice > shop.CashOnHand ||
                shop.ShelvesList.Count >= shop.GetTotalShelves())
            {
                return false;
            }
            shop.CashOnHand -= shopItem.DistributorCasePrice;
            Game.State.TodaysStats.StockExpense += shopItem.DistributorCasePrice;
            shop.ShelvesList.Add(new() { ItemID = shopItem.ID, Quantity = shopItem.UnitsPerRestock });
            Game.State.AddHistory($"Ordered 1 Case of {shopItem.Name} ({shopItem.UnitsPerRestock}) for ${shopItem.DistributorCasePrice:N2}");
            return true;
        }

        private int colName, colPrice, colSRP, colUnits, colUnitCost;

        public override string Foreword()
        {
            colName = Math.Max("Name".Length, GetColLength(x => x.Name));
            colPrice = Math.Max("Price".Length, GetColLength(x => $"${x.DistributorCasePrice:N2}"));
            colSRP = Math.Max("MSRP".Length, GetColLength(x => $"${x.SuggestedUnitPrice:N2}"));
            colUnits = Math.Max("Units".Length, GetColLength(x => $"{x.UnitsPerRestock}"));
            colUnitCost = Math.Max("$/ea.".Length, GetColLength(x => $"${x.DistributorUnitPrice:N2}"));
            string[] lines = [
                $" Your Shelves: [{new string('▓', Game.State.Shop.ShelvesList.Count).PadRight(Game.State.Shop.GetTotalShelves())}]",
                "Name".PadRight(colName) + " │ O/H Qty. │ " + "Price".PadRight(colPrice) + "  │ " + "Units".PadRight(colUnits) + " │ " + "$/ea.".PadRight(colUnitCost) + "  │ " + "MSRP".PadRight(colSRP) + $"  │"
                ];
            int padding = Console.WindowWidth - (colName + colPrice + colSRP + colUnits + colUnitCost + 31);
            lines = [.. lines.Select(Boxify)];
            return lines[0] + 
                $"├─{new('─', colName)}─┬──────────┬─{new('─', colPrice)}──┬─{new('─', colUnits)}─┬─{new('─', colUnitCost)}──┬─{new('─', colSRP)}──┬" + new string('─', padding) + $"┤{Environment.NewLine}" +
                lines[1] +
                $"├─{new('─', colName)}─┼──────────┼─{new('─', colPrice)}──┼─{new('─', colUnits)}─┼─{new('─', colUnitCost)}──┼─{new('─', colSRP)}──┼" + new string('─', padding) + $"┤{Environment.NewLine}";

		}

        public override string FormatLine(IShopItem item)
        {
            int qoh = Game.State.Shop.DisplaysList.Where(x => x.ItemID == item.ID).Sum(x => x.Quantity) +
                Game.State.Shop.ShelvesList.Where(x => x.ItemID == item.ID).Sum(x => x.Quantity);
            string qtpre = qoh > 0 ? qoh > item.UnitsPerDisplay ? FG.BC : FG.BY : "";
            return $"{item.Name.PadRight(colName)} │ {qtpre}O/H: {qoh:D3}{FG.DEF} │ $" +$"{item.DistributorCasePrice:N2}".PadLeft(colPrice) + 
                " │ " + $"{item.UnitsPerRestock}".PadLeft(colUnits) + 
                " │ $" + $"{(item.DistributorUnitPrice):N2}".PadLeft(colUnitCost) + 
                " │ $" + $"{item.SuggestedUnitPrice:N2}".PadLeft(colSRP) + $" │";
        }
    }
}