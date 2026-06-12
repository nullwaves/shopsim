namespace shopsim.Models
{
    public class Customer
    {
        public int Id => Name.GetPortableHash();
        public string Name { get; set; } = "Bob Blacburn";
        public decimal Budget { get; set; } = 20;
        public List<int> Needs { get; set; } = new();
        public float PriceSensitivity { get; set; } = 0.25f;
        public float BargainHunter { get; set; } = 0.1f;
        public float ImpulseBuyer { get; set; } = 0.05f;

        public CustomerHistory ToHistory() => new() { Name = Name, };
    }
}