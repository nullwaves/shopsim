using shopsim.Data;
using shopsim.Models;
using shopsim.Screens.Core;
using shopsim.Screens.Reporting;

namespace shopsim.Screens.PreGame
{
    internal class MainMenu : SelectionScreen<SelectionItem>
    {
        string lastsavepath = Config.GetLastSaveFile();
        public MainMenu()
        {
            string file = Path.GetFileNameWithoutExtension(lastsavepath);
            
            Items = new()
            {
                new($"Play {file}", LoadSavedGame, FG.BG),
                new("View Saves", ViewSaves, FG.G),
                new("Delete Autosave", DeleteSavedGame, FG.BY),
                new("Quit", OnCancel, FG.BR),
            };
        }

        private void ViewSaves()
        {
            Game.NextScreen = new SaveGamesView();
        }

        private void DeleteSavedGame()
        {
            if (!File.Exists(SaveManager.DefaultSavePath))
            {
                Message = FG.BR + "No save found." + FG.DEF;
                return;
            }
            Console.Clear();
            Console.WriteLine(FG.BR + "You are about to delete your save file. Would you like to continue? Press Y to delete the file. Press any other key to return to the main menu." + FG.DEF);
            var i = Console.ReadKey();
            if (i.Key == ConsoleKey.Y)
            {
                try
                {
                    File.Delete(SaveManager.DefaultSavePath);
                }
                catch (Exception e)
                {
                    Message = "Error deleting save: " + FG.BR + e.Message + FG.DEF;
                }
                Message = "Save file deleted.";
            }
        }

        public override string FormatLine(SelectionItem item)
        {
            return $"{new(' ', 16)}{item.PreText}>>>  {item.Text}   <<<{FG.DEF + BG.DEF}{Environment.NewLine}";
        }

        public override string Header()
        {
            return StatelessHeader;
        }

        public override void OnCancel()
        {
            Game.Quitting = true;
        }

        public override void OnItemSelected()
        {
            SelectedItem.OnSelected.Invoke();
        }

        private void LoadSavedGame()
        {
            GameState? state = File.Exists(lastsavepath) ? SaveManager.LoadStateFromFile(lastsavepath) : null;

            if (state == null)
            {
                SaveManager.LastSave = lastsavepath;
                state = new GameState();
                Console.WriteLine("No save file found, starting new game.");
                Console.Write("Enter Shop Name: ");
                state.Shop.Name = Console.ReadLine() ?? "General Store";
            }
            Game.State = state;
            Game.CurrentScreen = new Dashboard();
        }
    }
}
