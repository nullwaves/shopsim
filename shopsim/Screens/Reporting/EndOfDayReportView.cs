using shopsim.Models;
using shopsim.Screens.Core;

namespace shopsim.Screens.Reporting
{
    internal class EndOfDayReportView : GameScreen
    {
        public EndOfDayReport Report { get; set; }

        public EndOfDayReportView(EndOfDayReport report)
        {
            Report = report;
        }

        public override void HandleInput(ConsoleKeyInfo keyInfo)
        {
            switch (keyInfo.Key)
            {
                case ConsoleKey.F1:
                    Game.NextScreen = new Dashboard();
                    break;
            }
            base.HandleInput(keyInfo);
        }

        public override void OnCancel()
        {
            Game.NextScreen = new DailyReportSelectionScreen();
        }

        public override string Render()
        {
            int colMoney = 10;
            var profited = Report.Profit > 0 ? FG.BG : FG.BR;
            string screen = Dashboard.Header();
            string[] controls = [
                "[Q] Back",
                ];
            string[] lines = [
                "------------ End of Day Report ------------",
                $" Day:                 {Report.Day:D3}",
                $" Total Sales:         {Report.Purchases:D3}",
                $" Total Items Sold:    {Report.ItemsSold:D3}",
                "",
                $" Total Revenue:     $ {Report.IncomeFromSales.ToString("N2").PadLeft(colMoney)}",
                $" - Sales Tax:       $ {Report.SalesTax.ToString("N2").PadLeft(colMoney)}",
                $" - Discounts:       $ {Report.Discounts.ToString("N2").PadLeft(colMoney)}",
                $" - Stock Expenses:  $ {Report.StockExpense.ToString("N2").PadLeft(colMoney)}",
                $" - Upgrade Costs:   $ {Report.UpgradeExpense.ToString("N2").PadLeft(colMoney)}",
                $" - Payroll:         $ {Report.PayrollExpense.ToString("N2").PadLeft(colMoney)}",
                $" = Net Profit:      $ {profited}{Report.Profit.ToString("N2").PadLeft(colMoney)}{FG.DEF}"
                ];
            screen += Boxify(controls) + 
                MakeHRule() +
                Boxify(lines) +
                MakeHRule(HRuleOrientation.Up);
            return screen;
        }
    }
}