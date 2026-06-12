using shopsim.Data;
using shopsim.Models;
using shopsim.Screens.Core;

namespace shopsim.Screens.Reporting
{
    internal class ItemSalesReportView : GameScreen
    {
        private IShopItem Item;
        private string CompanionItem, FrequentBuyer;
        private int NumSold, NumSoldWeek, NumSoldBiweek, NumSoldMonth;
        private double ChangeWeek, ChangeBiWeek, ChangeMonth;

        public ItemSalesReportView(IShopItem item)
        {
            Item = item;
            CompanionItem = SalesReports.GetCompanionItemName(Item.ID);
            FrequentBuyer = SalesReports.GetMostFrequentBuyer(Item.ID);
            NumSold = SalesReports.GetNumSold(Item.ID);
            NumSoldWeek = SalesReports.GetNumSoldLastWeek(Item.ID);
            NumSoldBiweek = SalesReports.GetNumSoldLast2Weeks(Item.ID);
            NumSoldMonth = SalesReports.GetNumSoldLastMonth(Item.ID);
            ChangeWeek = SalesReports.GetNumSoldChange(Item.ID, 7);
            ChangeBiWeek = SalesReports.GetNumSoldChange(Item.ID, 14);
            ChangeMonth = SalesReports.GetNumSoldChange(Item.ID, 30);
        }

        public override string Render()
        {
            int pads = GetVisibleWidth($"{NumSold}");
            string[] lines = [
                "",
                $"    Num Sold:             "+$"{NumSold}".PadLeft(pads),
                $"    Num Sold (Last 7):    "+$"{NumSoldWeek}".PadLeft(pads) + "    " + $"{(ChangeWeek > 0 ? FG.BG : FG.R)}{ChangeWeek,10:N2}%{FG.DEF}",
                $"    Num Sold (Last 14):   "+$"{NumSoldBiweek}".PadLeft(pads) + "    " + $"{(ChangeBiWeek > 0 ? FG.BG : FG.R)}{ChangeBiWeek,10:N2}%{FG.DEF}",
                $"    Num Sold (Last 30):   "+$"{NumSoldMonth}".PadLeft(pads) + "    " + $"{(ChangeMonth > 0 ? FG.BG : FG.R)}{ChangeMonth,10:N2}%{FG.DEF}",
                "",
                $"    Frequently Bought with: {CompanionItem}",
                $"    Biggest Fan:            {FrequentBuyer}",
                "",
                ];
            return Dashboard.Header() +
                Boxify($"{Item.Name} - Sales Report") +
                MakeHRule() +
                Boxify(lines) +
                MakeHRule(HRuleOrientation.Up);
        }
    }
}
