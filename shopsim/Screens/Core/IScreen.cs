namespace shopsim.Screens.Core
{
    public interface IScreen
    {
        public void HandleInput(ConsoleKeyInfo keyInfo);
        public string Render();
    }
}
