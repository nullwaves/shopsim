using shopsim.Models;
using shopsim.Screens.Core;

namespace shopsim.Screens.Stock
{
    internal class WarehouseView : SelectionScreen<ContainerSelectionItem>
    {
        private int colName;

        public WarehouseView()
        {
            Title = "Warehouse";
            SelectOptionName = "???";
            var pad = Game.State.Shop.GetTotalShelves();
            Items = [.. Game.State.Shop.ShelvesList.Select(x => new ContainerSelectionItem(x, () => { }))];
            while (Items.Count < pad)
            {
                Items.Add(new(null, () => { }));
            }
        }

        public override string Foreword()
        {
            colName = GetColLength(x => x.Container?.GetItem().Name ?? "");
            return base.Foreword();
        }

        private string FormatContainerLine(Container c)
        {
            var item = c.GetItem();
            int units = (int)Math.Round((c.Quantity / (float)item.UnitsPerRestock) * 10);
            string stock = new string('▓', units).PadRight(10);
            return $"{item.Name.PadRight(colName)} | ${item.SuggestedUnitPrice,8:N2} | [{stock}] | {c.Quantity,2} / {item.UnitsPerRestock,2}{Environment.NewLine}";
        }

        public override string FormatLine(ContainerSelectionItem shelf)
        {
            int d = Items.IndexOf(shelf);
            string screen = $"{d:D3} | ";
            screen += shelf.Container != null ?
                FormatContainerLine(shelf.Container) :
                $"--- EMPTY --- {Environment.NewLine}";
            return screen;
        }

        public override void OnItemSelected()
        {
            return;
        }
    }
}