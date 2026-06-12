using shopsim.Data;
using shopsim.Models;
using shopsim.Screens.Core;
using shopsim.Screens.Menus;
using shopsim.Screens.PreGame;
using shopsim.Screens.Stock;

namespace shopsim.Screens.Reporting
{
    internal class Dashboard : BaseScreen
    {
        internal string Message = "";

        public override void HandleInput(ConsoleKeyInfo keyInfo)
        {
            Message = "";
            switch (keyInfo.Key)
            {
                case ConsoleKey.F:
                    Game.NextScreen = new DisplaysView();
                    break;
                case ConsoleKey.W:
                    Game.NextScreen = new WarehouseView();
                    break;
                case ConsoleKey.F5:
                    SaveManager.Save();
                    Message = "Game Quick Saved.";
                    break;
                case ConsoleKey.F6:
                    Game.NextScreen = new SaveGameScreen();
                    break;
                case ConsoleKey.Spacebar:
                    Game.State.StepOneHour();
                    break;
                case ConsoleKey.OemPeriod:
                    Message = "Auto-completing Day...";
                    while (Game.State.CurrentState == GameState.DayState.Open)
                    {
                        Thread.Sleep(500);
                        Console.Clear();
                        Console.Write(Render());
                        Game.State.StepOneHour();
                    }
                    Message = "Done!";
                    break;
                case ConsoleKey.H:
                    Game.NextScreen = new HistoryView();
                    break;
                case ConsoleKey.P:
                    if (Game.State.Shop.HasSalesTracking || Game.State.Shop.HasCustomerTracking)
                    {
                        var next = new NavigationScreen()
                        {
                            Items = new()
                            {
                                new NavItem("End of Day Reports", new DailyReportSelectionScreen()),
                            }
                        };
                        if (Game.State.Shop.HasCustomerTracking)
                        {
                            next.Items.Add(new("Customers", new CustomersList()));
                        }
                        if (Game.State.Shop.HasSalesTracking)
                        {
                            next.Items.Add(new("Item Sales", new ItemReportsList()));
                        }
                        Game.NextScreen = next;
                    }
                    else 
                    {
                        Game.NextScreen = new DailyReportSelectionScreen();
                    }
                    break;
                case ConsoleKey.V:
                    Game.NextScreen = new NavigationScreen()
                    {
                        Items = new()
                        {
                            new NavItem("Distribution Co.", new RestockList()),
                            new NavItem("The Shelf Store (c)(tm)", new ShelfStoreScreen()),
                            new NavItem("Temp Agency", new TempAgency()),
                            new NavItem("Microslop Store", new UpgradeStore()),
                        }
                    };
                    break;
                case ConsoleKey.E:
                    Game.NextScreen = new EmployeesScreen();
                    break;
                case ConsoleKey.M:
                    Game.NextScreen = new AchievementsScreen();
                    break;
            }
            base.HandleInput(keyInfo);
        }

        public override string Render()
        {
            var shop = Game.State.Shop;
            int dh = shop.DisplaysList.Sum(x => x.Quantity),
                dt = shop.DisplaysList.Sum(x => x.GetItem().UnitsPerDisplay),
                dc = dt > 0 ? (int)((dh / (decimal)dt) * 10) : 0,
                wh = shop.ShelvesList.Sum(x => x.Quantity),
                wt = shop.ShelvesList.Sum(x => x.GetItem().UnitsPerRestock),
                wc = wt > 0 ? (int)((decimal)wh / wt * 10) : 0;
            string distatstr = $"{dh}/{dt}".PadLeft(10);
            string wastatstr = $"{wh}/{wt}".PadLeft(10);
            string[] lines = [
                $"[Q]uit - [F]loor - [W]arehouse - Lea[v]e - [F5] Save - [F6] Save Menu",
                $"[Spacebar] Step 1hr - [.] Auto-Run - [E]mployees - Re[p]orts",
                $"╒═══════════╕    ╒════════════════════════════╕  ╒════════════════════════════╕",
                $"│ [H]istory │    │ D: {distatstr} [{new string('▓', dc).PadRight(10)}] │  │ W: {wastatstr} [{new string('▓', wc).PadRight(10)}] │",
                ];
            var screen = Header() +
                Boxify(lines) +
                 "├─┴───────────┴────┴────────────────────────────┴──┴────────────────────────────┴" + new string('─', Console.WindowWidth - 82) + $"┤{Environment.NewLine}" +
                string.Concat(Game.State.Shop.History.TakeLast(15).Select(
                    x => Boxify(x.Replace(Environment.NewLine, ""))
                    ));
            if (Message.Length > 0) screen += $"{MakeHRule()}{Boxify(Message)}";
            screen += MakeHRule(HRuleOrientation.Up);
            return screen;
        }

        public static string Header()
        {
            var state = Game.State;
            string sign = state.CurrentState == GameState.DayState.Open ? FG.BR + "OPEN" + FG.DEF : "CLOSED";
            string[] lines = [
                $"Day {state.Day} - {FormatGameHour(state.Hour)} - [{sign}]",
                $"{state.Shop.Name}",
                $"Cash On Hand: $" + $"{state.Shop.CashOnHand:N2}",
                ];
            return MakeHRule(HRuleOrientation.Down) +
                Boxify(lines) +
                MakeHRule();
        }

        public override void OnCancel()
        {
            Console.WriteLine("Are you sure you want to quit? [ESC] Hard Quit - [S]ave - [M] - Main Menu");
            var k = Console.ReadKey(true);
            switch (k.Key)
            {
                case ConsoleKey.S:
                    SaveManager.Save();
                    Game.NextScreen = new MainMenu();
                    break;
                case ConsoleKey.Escape:
                    Game.Quitting = true;
                    break;
                case ConsoleKey.M:
                    Game.NextScreen = new MainMenu();
                    break;
                default:
                    break;
            }
        }
    }
}
