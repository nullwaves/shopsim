using shopsim.Models;
using shopsim.Screens.Core;
using shopsim.Screens.Reporting;

namespace shopsim.Screens.Stock
{
    internal class ShelfStoreScreen : GameScreen
    {
        public override void HandleInput(ConsoleKeyInfo keyInfo)
        {
            switch (keyInfo.Key)
            {
                case ConsoleKey.G:
                    HandlePurchaseDisplay();
                    return;
                case ConsoleKey.H:
                    HandplePurchaseShelf();
                    return;
            }
            base.HandleInput(keyInfo);
        }

        private void HandplePurchaseShelf()
        {
            var shop = Game.State.Shop;
            var price = shop.NextShelfPrice();
            if (shop.CashOnHand >= price)
            {
                shop.CashOnHand -= price;
                Game.State.TodaysStats.UpgradeExpense += price;
                ++shop.AdditionalShelves;
            }
        }

        private void HandlePurchaseDisplay()
        {
            var shop = Game.State.Shop;
            var price = shop.NextDisplayPrice();
            if (shop.CashOnHand >= price)
            {
                shop.CashOnHand -= price;
                Game.State.TodaysStats.UpgradeExpense += price;
                ++shop.AdditionalDisplays;
            }
        }

        public override string Render()
        {
            ShopData shop = Game.State.Shop;
            string[] dlines = [
                " ",
                $"        Your Displays:        {shop.GetTotalDisplays()}",
                $"        New Display Price: $ {shop.NextDisplayPrice():N2}",
                $"            [G] - Purchase Display",
                " ",
            ],
            slines = [
                " ",
                $"        Your Shelves:         {shop.GetTotalShelves()}",
                $"        New Shelf Price:   $ {shop.NextShelfPrice():N2}",
                $"            [H] - Purchase Shelf",
                " ",
                ];
            return Dashboard.Header() +
                Boxify($"The Shelf Store (c)(tm)(Patent Pending)") +
                MakeHRule() +
                Boxify(dlines) +
                MakeHRule() +
                Boxify(slines) +
                MakeHRule(HRuleOrientation.Up);
        }
    }
}