

namespace shopsim.Models
{
    public record Employee
    {
        public string Name { get; set; } = "Joseph Blow";
        public int TrainingLevel { get; set; } = 0;
        public decimal HiringBonus { get; set; } = 0m;

        internal decimal GetCostToTrain()
        {
            return (TrainingLevel + 1) * 1000m;
        }

        internal decimal GetDayWage()
        {
            return (TrainingLevel + 1) * 50m;
        }
    }
}