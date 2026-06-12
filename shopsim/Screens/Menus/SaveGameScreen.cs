using shopsim.Data;
using shopsim.Screens.Core;
using shopsim.Screens.Reporting;

namespace shopsim.Screens.Menus
{
    internal class SaveGameScreen : SelectionScreen<(string Text, Action Method)>
    {
        public SaveGameScreen()
        {
            Items = [
                ("Save", DoSave),
                ("Save As...", DoSaveAs),
                ("Return", OnCancel),
                ];
        }

        public void DoSave()
        {
            SaveManager.Save();
            Game.NextScreen = new Dashboard() { Message = "Game Saved." };
        }

        public void DoSaveAs()
        {
            Console.Write("Enter new save name: ");
            string read = Console.ReadLine() ?? "";
            string fullpath = Path.Join(SaveManager.SaveDirectory, read + ".dat");
            if (read.Length > 0 && !File.Exists(fullpath))
            {
                SaveManager.SaveAs(fullpath);
            }
            Game.NextScreen = new Dashboard() { Message = "Game Saved." };
        }

        public override string FormatLine((string Text, Action Method) item)
        {
            return $"{item.Text}";
        }

        public override void OnItemSelected()
        {
            SelectedItem.Method.Invoke();
        }
    }
}