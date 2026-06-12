using shopsim.Screens.Core;

namespace shopsim.Screens.Reporting
{
    internal class HistoryView : SelectionScreen<string>
    {
        public HistoryView() 
        {
            Title = "Journal";
            Items = Game.State.Shop.History;
            SelectedIndex = Items.Count - 1;
        }

        public override string FormatLine(string item)
        {
            return item + Environment.NewLine;
        }

        public override void OnItemSelected()
        {
        }
    }
}
