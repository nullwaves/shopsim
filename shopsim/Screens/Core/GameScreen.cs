using shopsim.Screens.Reporting;

namespace shopsim.Screens.Core
{
    public abstract class GameScreen : BaseScreen
    {
        public override void OnCancel()
        {
            Game.NextScreen = new Dashboard();
        }
    }
}
