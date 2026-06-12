using shopsim.Models;
using shopsim.Screens.Core;

namespace shopsim.Screens.Stock
{
    internal class DisplaysView : SelectionScreen<ContainerSelectionItem>
    {
        private int colName;

        public DisplaysView()
        {
            Title = "Display Floor";
            SelectOptionName = "Restock";
            var pad = Game.State.Shop.GetTotalDisplays();
            Items = [.. Game.State.Shop.DisplaysList.Select(x => new ContainerSelectionItem(x, () => Game.State.Shop.RefillDisplay(x)))];
            if (Items.Count < pad)
            {
                while (Items.Count < pad)
                {
                    Items.Add(new(null, () => Game.NextScreen = new DisplayAssignmentView()));
                }
            }
        }

        private string FormatContainerLine(Container c)
        {
            var item = c.GetItem();
            int units = (int)Math.Round((c.Quantity / (float)item.UnitsPerDisplay) * 10);
            string stock = new string('▓', units).PadRight(10);
            return $"{item.Name.PadRight(colName)} | ${item.GetAssignedPrice(),8:N2} | [{stock}] | {c.Quantity,2} / {item.UnitsPerDisplay,2}{Environment.NewLine}";
        }

        public override string FormatLine(ContainerSelectionItem shelf)
        {
            int d = Items.IndexOf(shelf);
            string screen = $"{d:D3} | ";
            screen += shelf.Container != null ? 
                FormatContainerLine(shelf.Container) : 
                $"─── EMPTY ─── {Environment.NewLine}";
            return screen;
        }

        public override string Foreword()
        {
            var disps = Items.Where(x => x.Container != null).Select(x => x.Container).ToList();
            colName = disps.Count > 0 ? disps.Select(x => x.GetItem().Name).OrderBy(x => -x.Length).First().Length : 5;
            return base.Foreword();
        }

        public override void HandleInput(ConsoleKeyInfo keyInfo)
        {
            switch (keyInfo.Key)
            {
                case ConsoleKey.A:
                    if (SelectedItem.Container != null)
                    {
                        Game.NextScreen = new PriceAssignmentView(SelectedItem.Container.GetItem());
                    }
                    break;
                case ConsoleKey.C:
                    if (SelectedItem.Container == null || (SelectedItem.Container.Quantity < 1))
                    {
                        Game.NextScreen = new DisplayAssignmentView();
                    }
                    break;
            }
            base.HandleInput(keyInfo);
        }

        public override void OnItemSelected()
        {
            SelectedItem.Action.Invoke();
        }

        public override string RenderControls()
        {
            return base.RenderControls() + " - [A] Set Price - [C] Assign To Empty Display";
        }
    }
}