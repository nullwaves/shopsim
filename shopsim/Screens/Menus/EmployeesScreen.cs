using shopsim.Models;
using shopsim.Screens.Core;

namespace shopsim.Screens.Menus
{
    internal class EmployeesScreen : SelectionScreen<Employee>
    {
        private int colName;
        private bool confirmFireFlag;
        private bool confirmTrainFlag;

        public EmployeesScreen()
        {
            Title = "Employee Roster";
            Items = Game.State.Shop.Stockers;
        }

        public override void HandleInput(ConsoleKeyInfo keyInfo)
        {
            base.HandleInput(keyInfo);
            if (IsSelectionValid())
            {
                var state = Game.State;
                var shop = state.Shop;
                switch (keyInfo.Key)
                {
                    case ConsoleKey.F:
                        confirmFireFlag = true;
                        Message = $"Are you sure? Press Y to fire {SelectedItem.Name}.";
                        return;
                    case ConsoleKey.T:
                        confirmTrainFlag = true;
                        Message = $"Are you sure? Press Y to spend ${SelectedItem.GetCostToTrain():N2} to train {SelectedItem.Name}.";
                        return;
                    case ConsoleKey.Y:
                        if (confirmFireFlag)
                        {
                            Employee toFire = SelectedItem;
                            shop.Stockers.Remove(toFire);
                            if (state.CurrentState != GameState.DayState.PostClose)
                            {
                                decimal wage = toFire.GetDayWage();
                                state.TodaysStats.PayrollExpense += wage;
                                shop.CashOnHand -= wage;
                            }
                            Message = $"Farewell {toFire.Name}";
                        }
                        if (confirmTrainFlag)
                        {
                            Employee trainee = SelectedItem;
                            var cost = trainee.GetCostToTrain();
                            if (shop.CashOnHand >= cost)
                            {
                                shop.CashOnHand -= cost;
                                state.TodaysStats.UpgradeExpense += cost;
                                trainee.TrainingLevel++;
                                Message = $"Trained up {trainee.Name}. Their new pay is ${trainee.GetDayWage():N2}.";
                            }
                            else
                            {
                                Message = "You can't afford the training course.";
                            }
                        }
                        break;
                }
                confirmFireFlag = false;
                confirmTrainFlag = false;
            }
        }

        public override string Foreword()
        {
            colName = Items.Count > 0 ? GetColLength(x => x.Name) : 0;
            return "";
        }

        public override string FormatLine(Employee item)
        {
            return $"{item.Name.PadRight(colName)} | Lvl {item.TrainingLevel} | Wage: ${(item.TrainingLevel+1) * 50m,8:N2}{Environment.NewLine}";
        }

        public override void OnItemSelected()
        {
            Message = $"{SelectedItem.Name} looks at you with a dead blank stare.";
        }

        public override string RenderControls()
        {
            return base.RenderControls() + " - [T]rain - [F]ire"
            ;
        }
    }
}