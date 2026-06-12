using shopsim.Data;
using shopsim.Models;

namespace shopsim
{
    internal static class Random
    {
        internal static System.Random r = new();
        private static Stack<IShopItem> ItemQueue = new();

        public static int Next(int max)
        {
            return r.Next(max);
        }

        public static float Next()
        {
            return r.NextSingle();
        }

        public static int Between(int begin, int end)
        {
            return end - Next(end - begin + 1);
        }

        public static float BetweenF(float begin, float end)
        {
            return end - Next()*(end-begin);
        }

        public static decimal Between(float begin, float end)
        {
            return new Decimal(begin + r.NextSingle() * (end - begin));
        }

        public static IShopItem Item()
        {
            if(ItemQueue.Count == 0)
            {
                var l = ShopItems.AllItems.ToArray();
                r.Shuffle(l);
                ItemQueue = new(l);
            }
            return ItemQueue.Pop();
        }

        public static float NextF()
        {
            return r.NextSingle();
        }
    }
}
