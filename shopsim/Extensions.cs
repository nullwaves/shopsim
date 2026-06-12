namespace shopsim
{
    public static class Extensions
    {
        public static int GetPortableHash(this string text)
        {
            // Documented hashing for consitency across network
            // REF: https://stackoverflow.com/a/5155015/21429966
            unchecked
            {
                int hash = 23;
                foreach (char c in text)
                {
                    hash = hash * 31 + c;
                }
                return hash;
            }
        }
    }
}
