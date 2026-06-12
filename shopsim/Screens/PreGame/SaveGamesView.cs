using shopsim.Data;
using shopsim.Models;
using shopsim.Screens.Core;
using shopsim.Screens.Reporting;

namespace shopsim.Screens.PreGame
{
    internal record SaveGameItem
    {
        public string Name => Path.GetFileNameWithoutExtension(FullPath);
        public string FullPath { get; set; }
        public DateTime LastPlay => File.GetLastWriteTime(FullPath);

        public SaveGameItem(string fullPath)
        {
            FullPath = fullPath;
        }
    }

    internal class SaveGamesView : SelectionScreen<SaveGameItem>
    {
        private int colName, colLastPlay;

        public SaveGamesView()
        {
            Title = "Saved Games";
            Items = [.. SaveManager.GetSaveGames().Select(x => new SaveGameItem(x))];
        }

        public override string Foreword()
        {
            colName = GetColLength(x => x.Name);
            colLastPlay = GetColLength(x => $"{x.LastPlay:U}");
            return base.Foreword();
        }

        public override string FormatLine(SaveGameItem item)
        {
            string lastplay = item.LastPlay.ToString("U").PadRight(colLastPlay);
            return $"{item.Name.PadRight(colName)} | {lastplay}";
        }

        public override void HandleInput(ConsoleKeyInfo keyInfo)
        {
            if (keyInfo.Key == ConsoleKey.B)
            {
                Message = SaveManager.CreateSavesBackup();
            }
            base.HandleInput(keyInfo);
        }

        public override string Header()
        {
            return StatelessHeader;
        }

        public override void OnCancel()
        {
            Game.NextScreen = new MainMenu();
        }

        public override void OnItemSelected()
        {
            try
            {
                GameState? state = SaveManager.LoadStateFromFile(SelectedItem.FullPath);
                if (state != null)
                {
                    SaveManager.LastSave = SelectedItem.FullPath;
                    Config.SetLastSaveFile(SelectedItem.FullPath);
                    Game.State = state;
                    Game.NextScreen = new Dashboard();
                }
            }
            catch
            {
                Message = "There was an error loading the save. Submit it to an admin.";
            }
        }

        public override string RenderControls()
        {
            return base.RenderControls() + " - [B]ackup";
        }
    }
}