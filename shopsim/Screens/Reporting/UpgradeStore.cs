
using shopsim.Screens.Core;

namespace shopsim.Screens.Reporting
{
    internal class UpgradeStore : GameScreen
    {
        private string Message = "";

        public override void HandleInput(ConsoleKeyInfo keyInfo)
        {
            var shop = Game.State.Shop;
            switch (keyInfo.Key)
            {
                case ConsoleKey.G:
                    if (!shop.HasCustomerTracking)
                    {
                        if (shop.CashOnHand >= Game.CustomerTrackingUpgradeCost)
                        {
                            shop.CashOnHand -= Game.CustomerTrackingUpgradeCost;
                            shop.HasCustomerTracking = true;
                            Message = "Enjoy OUR software.";
                        }
                        else
                        {
                            Message = "You can't afford that right now!";
                        }
                    }
                    else
                    {
                        Message = "You already have that.";
                    }
                    break;
                case ConsoleKey.L:
                    if (!shop.HasSalesTracking)
                    {
                        if (shop.CashOnHand >= Game.SalesTrackingUpgradeCost)
                        {
                            shop.CashOnHand -= Game.SalesTrackingUpgradeCost;
                            shop.HasSalesTracking = true;
                            Message = "Enjoy OUR software.";
                        }
                        else
                        {
                            Message = "You can't afford that right now!";
                        }
                    }
                    else
                    {
                        Message = "You already have that.";
                    }
                    break;
            }
            base.HandleInput(keyInfo);
        }

        public override string Render()
        {
            string screen = Dashboard.Header() + Boxify("Microslop Office Products") + MakeHRule(),
                cowned = Game.State.Shop.HasCustomerTracking ? FG.BG + "OWNED" + FG.DEF : FG.BOLD + "NOT OWNED" + FG.RESET,
                sowned = Game.State.Shop.HasSalesTracking ? FG.BG + "OWNED" + FG.DEF : FG.BOLD + "NOT OWNED" + FG.RESET;
            List<string> clines = [
                $"{FG.BOLD}Microslop CPA{FG.RESET}",
                $" - The premiere highest quality CRM suite for extracting",
                $"   the most money possible from every last suc-I mean customer.",
                $" ",
                $"   Price: ${Game.CustomerTrackingUpgradeCost,10:N2}",
                $"   Status: [{cowned}]",
                ];
            if (!Game.State.Shop.HasCustomerTracking) clines.Add("      Press [G] to purchase and install.");
            List<string> ilines = [
                $"{FG.BOLD}Microslop Reports{FG.RESET}",
                $" - The premiere highest quality sales reporting software",
                $"   for generating reports about sales of items.",
                $" ",
                $"   Price: ${Game.SalesTrackingUpgradeCost,10:N2}",
                $"   Status: [{sowned}]",
                ];
            if (!Game.State.Shop.HasSalesTracking) ilines.Add("     Press [L] to purchase and install.");
            screen += Boxify([.. clines]) + MakeHRule() + Boxify([.. ilines]);
            if (Message.Length > 0)
            {
                screen += MakeHRule() + Boxify(Message);
            }
            screen += MakeHRule(HRuleOrientation.Up);
            return screen;
        }
    }
}
