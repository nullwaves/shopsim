using shopsim.Models;

namespace shopsim.Screens.Stock
{
    internal class ContainerSelectionItem
    {
        public Container? Container { get; set; }
        public Action Action { get; set; }

        public ContainerSelectionItem(Container? container, Action action)
        {
            Container = container;
            Action = action;
        }
    }
}