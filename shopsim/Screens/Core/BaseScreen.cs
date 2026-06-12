using System.Text.RegularExpressions;

namespace shopsim.Screens.Core
{
    public abstract class BaseScreen : IScreen
    {
        public enum HRuleOrientation
        {
            Both,
            Up,
            Down,
            None
        }

        public static readonly Dictionary<HRuleOrientation, char>
            HRuleStarts = new()
            {
                { HRuleOrientation.Both, '├' },
                { HRuleOrientation.Up, '└' },
                { HRuleOrientation.Down, '┌' },
                {HRuleOrientation.None, '─' },
            },
            HRuleEnds = new()
            {
                { HRuleOrientation.Both, '┤' },
                { HRuleOrientation.Up, '┘' },
                { HRuleOrientation.Down, '┐' },
                { HRuleOrientation.None, '─' },
            };
        public static readonly Regex AnsiRegex = new Regex(@"\x1B\[[0-9;]*[A-Za-z]", RegexOptions.Compiled);
        public static string StatelessHeader => MakeHRule(HRuleOrientation.Down)
                + Boxify("Shop Sim [ALPHA] by nullwaves")
                + MakeHRule();

        public static string MakeHRule(HRuleOrientation orientation = HRuleOrientation.Both) => $"{HRuleStarts[orientation]}{new string('─', Console.WindowWidth - 2)}{HRuleEnds[orientation]}{Environment.NewLine}";

        public static string Boxify(string line)
        {
            if (line.Length > Console.WindowWidth - 4)
            {
                string[] lines = [line[..(Console.WindowWidth - 4)], line[(Console.WindowWidth - 4)..]];
                return Boxify(lines);
            }
            string pre = $"│ {line}";
            return $"{pre}{"│".PadLeft(Console.WindowWidth - GetVisibleWidth(pre))}{Environment.NewLine}";
        }

        public static string Boxify(string[] lines)
        {
            return string.Concat(lines.Select(Boxify));
        }

        public static string StripAnsi(string input)
        {
            if (input == null) return string.Empty;
            return AnsiRegex.Replace(input, string.Empty);
        }

        public static int GetVisibleWidth(string input)
        {
            return StripAnsi(input).Length;
        }

        public static string FormatGameHour(int hour)
        {
            var disph = (hour + 10) % 12;
            disph = disph == 0 ? 12 : disph;
            return disph.ToString("00") + (hour < 2 ? " AM" : " PM");
        }

        public virtual void HandleInput(ConsoleKeyInfo keyInfo)
        {
            switch (keyInfo.Key)
            {
                case ConsoleKey.Escape:
                case ConsoleKey.Q:
                    OnCancel();
                    break;
            }
        }

        public abstract void OnCancel();

        public abstract string Render();
    }
}
