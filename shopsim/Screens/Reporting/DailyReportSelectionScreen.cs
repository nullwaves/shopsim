using shopsim.Models;
using shopsim.Screens.Core;

namespace shopsim.Screens.Reporting
{
    internal class DailyReportSelectionScreen : SelectionScreen<EndOfDayReport>
    {
        private int colProfit;

        public DailyReportSelectionScreen()
        {
            Title = "Past Days Reports";
            Items = [.. Game.State.Shop.EndOfDayReports.OrderBy(x => -x.Day)];
        }

        public override string Foreword()
        {
            colProfit = Math.Max(10, GetColLength(x => $"{x.Profit:N2}"));
            return base.Foreword();
        }

        public override string FormatLine(EndOfDayReport item)
        {
            string pcolor = item.Profit > 0 ? FG.BG : FG.BR;
            string profit = $"{item.Profit:N2}";
            return $"Day {item.Day:D3}        {pcolor}${profit.PadLeft(colProfit)}{FG.DEF}";
        }

        public override void OnItemSelected()
        {
            Game.NextScreen = new EndOfDayReportView(SelectedItem);
        }
    }
}
