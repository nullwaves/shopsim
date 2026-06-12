namespace shopsim.Models
{
    public static class CustomerFactory
    {
        internal static List<string> firstNames = new();
        internal static List<string> lastNames = new();
        internal static int NumUniqueCustomers() { LoadNamesOnce(); return firstNames.Count * lastNames.Count; }

        /// <summary>
        /// Initialize a new customer with Budget, Needs, and Impulses. Hour will always be 0
        /// </summary>
        /// <returns>Customer</returns>
        public static Customer NewCustomer()
        {
            Customer c = new()
            {
                Name = GetRandomName(),
                Budget = Random.Between(10f, 200f + Game.State.Day * 10),
                BargainHunter = Random.BetweenF(0.05f, 0.5f),
                ImpulseBuyer = Random.BetweenF(0.01f, 0.25f),
                PriceSensitivity = Random.BetweenF(-0.10f, 0.40f),
            };
            for (var n = Random.Between(1, 3); n > 0; --n)
            {
                var i = Random.Item();
                while (c.Needs.Contains(i.ID))
                {
                    i = Random.Item();
                }
                c.Needs.Add(i.ID);
            }
            return c;
        }

        public static string GetRandomName()
        {
            LoadNamesOnce();
            if (firstNames.Count == 0 || lastNames.Count == 0)
            {
                return "Roberto Blackburno";
            }
            return firstNames[Random.Next(firstNames.Count)] + " " + lastNames[Random.Next(lastNames.Count)];
        }

        private static void LoadNamesOnce()
        {
            if (firstNames.Count == 0 || lastNames.Count == 0)
            {
                firstNames.AddRange(SplitEmbeddedArray(Properties.Resources.fname));
                lastNames.AddRange(SplitEmbeddedArray(Properties.Resources.lname));
            }
        }

        private static string[] SplitEmbeddedArray(string input)
        {
            string[] list = input.Split("\n");
            for (int i = 0; i < list.Length; ++i)
            {
                list[i] = list[i].Trim('\r', ' ');
            }
            return [.. list.Where(x => x.Length > 0)];
        }
    }
}