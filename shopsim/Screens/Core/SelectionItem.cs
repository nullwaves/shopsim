namespace shopsim.Screens.Core
{
    internal class SelectionItem
    {
        public string Text { get; set; }
        public Action OnSelected { get; } 
        public string PreText { get; set; }

        public SelectionItem(string text, Action onSelected, string preText)
        {
            Text = text;
            OnSelected = onSelected;
            PreText = preText;
        }
    }
}
