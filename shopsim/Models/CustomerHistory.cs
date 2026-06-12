namespace shopsim.Models
{
    public record CustomerHistory
    {
        // Properties
        public string Name { get; set; } = string.Empty;
        public int LastVisit { get; set; }
        public int LastVisitHour { get; set; }
        public List<CartHistory> PastCarts { get; set; } = new();
        public int FailedVisits { get; set; }

        // Implicit Properties
        public int ID => Name.GetPortableHash();
        public int NumPurchases => PastCarts.Count;
        public int NumPurchasedItems => PastCarts.Sum(x => x.TotalItems);
        public int NumVisits => NumPurchases + FailedVisits;
        public decimal TotalSpent => PastCarts.Sum(x => x.Total);
        public decimal TotalTax => PastCarts.Sum(x => x.SalesTax);
    }
}