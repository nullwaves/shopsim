using shopsim.Models;
using shopsim.Screens.Core;

namespace shopsim.Screens.Stock
{
    internal class TempAgency : SelectionScreen<Employee>
    {
        private int colName;
        private bool confirmationFlag;

        public TempAgency()
        {
            Items = Game.State.HiringProspects;
            colName = Items.Count > 0 ? GetColLength(x => x.Name) : 0;
            confirmationFlag = false;
        }

        public override void HandleInput(ConsoleKeyInfo keyInfo)
        {
            var state = Game.State;
            var shop = state.Shop;
            switch (keyInfo.Key)
            {
                //case ConsoleKey.F4:
                //    state.RefreshProspects();
                //    Game.NextScreen = new TempAgency();
                //    break;
                case ConsoleKey.Y:
                    if (confirmationFlag && shop.CashOnHand >= SelectedItem.HiringBonus)
                    {
                        var item = SelectedItem;
                        shop.CashOnHand -= item.HiringBonus;
                        state.TodaysStats.PayrollExpense += item.HiringBonus;
                        shop.Stockers.Add(item);
                        state.HiringProspects.Remove(item);
                        SelectedIndex = 0;
                    }
                    break;
            }
            confirmationFlag = false;
            base.HandleInput(keyInfo);
        }

        public override string FormatLine(Employee item)
        {
            return $"{item.Name.PadRight(colName)} - Level: {item.TrainingLevel} - Wage: ${item.GetDayWage(),10:N2}/day - Hiring Bonus: ${item.HiringBonus,10:N2}{Environment.NewLine}";
        }

        public override void OnItemSelected()
        {
            Message = $"Press Y to confirm and Hire {SelectedItem.Name} for ${SelectedItem.HiringBonus:N2}.";
            confirmationFlag = true;
        }
    }
}
