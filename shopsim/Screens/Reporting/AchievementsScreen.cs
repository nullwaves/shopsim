using shopsim.Data;
using shopsim.Screens.Core;

namespace shopsim.Screens.Reporting
{
    internal class AchievementsScreen : GameScreen
    {
        public override string Render()
        {
            string screen = Dashboard.Header() + Boxify("Achievements") + MakeHRule();
            string[] lines = [
                "",
                $"Current Progress: {Game.State.Shop.Achievements.Count}/{Achievement.All.Count}",
                "",
                "Achivement History:"
                ];
            screen += Boxify(lines);
            foreach (var pair in Game.State.Shop.Achievements)
            {
                var ach = Achievement.All.First(x => x.ID == pair.Key);
                if (ach != null)
                {
                    string[] alines = [
                        $"{pair.Value} - {ach.Name}",
                        $"    - {ach.Description}",
                        ];
                    screen += MakeHRule() + Boxify(alines);
                }
            }
            return screen + MakeHRule(HRuleOrientation.Up);
        }
    }
}