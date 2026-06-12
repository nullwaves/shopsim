using shopsim.Models;
using shopsim.Screens.Core;
using shopsim.Screens.Reporting;

namespace shopsim.Screens.Stock
{
    internal class PriceAssignmentView : GameScreen
    {
        private List<int> inputs = new();
        private IShopItem Item;

        public decimal Input 
        {
            get
            {
                string np = string.Join(string.Empty, inputs).PadLeft(3, '0');
                np = np.Insert(np.Length - 2, ".");
                return decimal.TryParse(np, out decimal r) ? r : Item.SuggestedUnitPrice;
            }
        }

        public PriceAssignmentView(IShopItem item)
        {
            Item = item;
            var price = Item.GetAssignedPrice().ToString("F2").ToCharArray().ToList();
            price.Remove('.');
            inputs = [.. price.Select(x => int.Parse($"{x}"))];
        }

        public override void HandleInput(ConsoleKeyInfo keyInfo)
        {
            switch(keyInfo.Key)
            {
                case ConsoleKey.Backspace:
                    if (inputs.Count > 0)
                    {
                        inputs.RemoveAt(inputs.Count - 1);
                    }
                    return;
                case ConsoleKey.Enter:
                case ConsoleKey.Spacebar:
                    Game.State.Shop.AssignedPrices[Item.ID] = Input;
                    Game.NextScreen = new DisplaysView();
                    return;
            }
            for (int i = 0; i < 10; i++)
            {
                var s = $"{i}";
                if (keyInfo.KeyChar.ToString() == s)
                {
                    inputs.Add(i);
                }
            }
            base.HandleInput(keyInfo);
        }

        public override void OnCancel()
        {
            Game.NextScreen = new DisplaysView();
        }

        public override string Render()
        {
            string price = string.Join("", inputs).PadLeft(3, '0');
            price = price.Insert(price.Length-2, ".").PadLeft(10);
            var profit = Input - (Item.DistributorUnitPrice + (Game.State.Shop.SalesTaxRate*Input));
            var color = profit > 0 ? FG.BG : FG.BR;
            return Dashboard.Header() + $"Set Price for {Item.Name}{Environment.NewLine}{MakeHRule()}{Environment.NewLine}" +
                $" Cost:        $ {Item.DistributorUnitPrice,10:N2}{Environment.NewLine}" +
                $" MSRP:        $ {Item.SuggestedUnitPrice,10:N2}{Environment.NewLine}" +
                $" Your Price:  $ {BG.W + FG.K}{price}{Environment.NewLine + BG.DEF + FG.DEF}" +
                $" Profit:      $ {color}{profit,10:N2}{FG.DEF}";
        }
    }
}