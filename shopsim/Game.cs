using shopsim.Models;
using shopsim.Screens.Core;
using shopsim.Screens.PreGame;

static class Game
{
    public static bool Quitting { get; set; } = false;
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    public static GameState State;
    public static IScreen CurrentScreen;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    public static IScreen? NextScreen;
    internal static readonly decimal CustomerTrackingUpgradeCost = 5000m;
    internal static readonly decimal SalesTrackingUpgradeCost = 5000m;

    internal static void Run()
    {
        Console.Clear();
        Console.WriteLine(CurrentScreen.Render());
        CurrentScreen.HandleInput(Console.ReadKey(true));
        if (NextScreen != null)
        {
            CurrentScreen = NextScreen;
            NextScreen = null;
        }
    }

    internal static void Init()
    {
        Console.Title = "Shop Sim [ALPHA]";
        CurrentScreen = new MainMenu();
    }
}
