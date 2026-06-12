namespace shopsim.Models
{
    public record EndOfDayReport
    {
        public int Day { get; set; }
        public int Purchases { get; set; }
        public int ItemsSold { get; set; }
        public decimal IncomeFromSales { get; set; }
        public decimal Discounts { get; set; }
        public decimal SalesTax { get; set; }
        public decimal StockExpense { get; set; }
        public decimal UpgradeExpense { get; set; }
        public decimal PayrollExpense { get; set; }

        public decimal Profit => IncomeFromSales - (Discounts + SalesTax + StockExpense + UpgradeExpense);
    }
}