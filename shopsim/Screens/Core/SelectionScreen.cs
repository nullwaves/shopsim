using shopsim.Screens.Reporting;

namespace shopsim.Screens.Core
{
    internal abstract class SelectionScreen<T> : BaseScreen
    {
        internal string Title = "Select an Option:";
        internal string Message = "";
        internal string NoItemsMessage = "Nothing to see here!";
        internal string SelectOptionName = "Select";
        internal int SelectedIndex = 0;
        internal int SliceSize = 25;
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        internal List<T> Items;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        internal T SelectedItem => Items[SelectedIndex];

        public override void HandleInput(ConsoleKeyInfo keyInfo)
        {
            switch (keyInfo.Key)
            {
                case ConsoleKey.UpArrow:
                case ConsoleKey.W:
                    if (SelectedIndex > 0)
                    {
                        SelectedIndex--;
                    }
                    else
                    {
                        SelectedIndex = Items?.Count - 1 ?? 0;
                    }
                    break;
                case ConsoleKey.DownArrow:
                case ConsoleKey.S:
                    if (SelectedIndex < Items?.Count - 1)
                    {
                        SelectedIndex++;
                    }
                    else
                    {
                        SelectedIndex = 0;
                    }
                    break;
                case ConsoleKey.Spacebar:
                case ConsoleKey.Enter:
                    if (IsSelectionValid())
                    {
                        OnItemSelected();
                    }
                    break;
                default:
                    break;
            }
            base.HandleInput(keyInfo);
        }

        internal bool IsSelectionValid()
        {
            return Items?.Count > 0 && SelectedIndex >= 0 && SelectedIndex < Items?.Count;
        }

        public override void OnCancel()
        {
            Game.NextScreen = new Dashboard();
        }

        public virtual string Header()
        {
            return Dashboard.Header();
        }

        /// <summary>
        /// Render section between Header and main content. Default: Empty string.
        /// </summary>
        /// <returns>Foreword section rendered to string.</returns>
        public virtual string Foreword() 
        {
            return ""; 
        }

        public virtual string RenderControls()
        {
            return $"[W/S] Up/Down - [Spacebar/Enter] {SelectOptionName}";
        }

        public int GetColLength(Func<T, string> selector) => Items?.Count > 0 ? Items.Select(selector).OrderBy(x => -x.Length).First().Length : 0;

        public override string Render()
        {
            // List all items with a selected index
            // highlight row of selected index
            string hr = MakeHRule(),
                controls = $"│ {RenderControls()}",
                title = $"│ {Title}";
            string screen = $"{Header()}{controls}{"│".PadLeft(Console.WindowWidth - controls.Length)}{Environment.NewLine}{hr}" + 
                $"{title}{"│".PadLeft(Console.WindowWidth - title.Length)}{Environment.NewLine}{hr}{Foreword()}";

            if (Items?.Count > 0)
            {
                screen += RenderItems();
            }
            else
            {
                screen += Boxify(["",NoItemsMessage,""]);
            }

            if (Message.Length > 0)
            {
                screen += $"{hr}{Boxify(Message)}";
                Message = "";
            }
            screen += MakeHRule(HRuleOrientation.Up);
            return screen;

        }

        internal string RenderItems()
        {
            string screen = "";
            int start = 0, end = Math.Min(Items.Count, SliceSize);
            if (Items.Count > SliceSize)
            {
                int preferredOffset = SelectedIndex - (SliceSize / 2);
                start = Math.Clamp(preferredOffset, 0, Items.Count - SliceSize);
                end = start + SliceSize;
            }
            for (int i = start; i < end; i++)
            {
                var item = Items[i];
                if (i == SelectedIndex)
                {
                    screen += FG.B + BG.W;
                }
                string line = $"{FormatLine(item)}";
                line = line.EndsWith(Environment.NewLine) ? line.Remove(line.Length - Environment.NewLine.Length) : line;
                screen += Boxify(line);
                //screen += $"{line}{"│".PadLeft(Console.WindowWidth - line.Length)}{Environment.NewLine}";
                if (i == SelectedIndex)
                {
                    screen += FG.DEF + BG.DEF;
                }
            }
            return screen;
        }

        public abstract string FormatLine(T item);

        public abstract void OnItemSelected();
    }
}