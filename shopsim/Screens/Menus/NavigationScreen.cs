using shopsim.Screens.Core;

namespace shopsim.Screens.Menus
{
    internal record NavItem
    {
        public NavItem(string title, IScreen screen)
        {
            Title = title;
            Screen = screen;
        }

        public string Title { get; }
        public IScreen Screen { get; }
    }

    internal class NavigationScreen : SelectionScreen<NavItem>
    {
        public override string FormatLine(NavItem item)
        {
            return $"  > {item.Title}{Environment.NewLine}";
        }

        public override void OnItemSelected()
        {
            Game.NextScreen = SelectedItem.Screen;
        }
    }
}