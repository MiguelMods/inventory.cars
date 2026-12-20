// @ClaudeCode: touch here - car row shown on the dashboard
namespace inventory.cars.site.Models
{
    public enum CarCondition
    {
        Poor,
        Good,
        Excellent
    }

    public enum CarStatus
    {
        Available,
        Reserved,
        Sold
    }

    public enum MileageUnit
    {
        Kilometers,
        Miles
    }

    public class CarViewModel
    {
        public int Id { get; set; }
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Color { get; set; } = string.Empty;
        public int Mileage { get; set; }
        public MileageUnit MileageUnit { get; set; }
        public CarCondition Condition { get; set; }
        public CarStatus Status { get; set; }
        public decimal PriceUsd { get; set; }
        public decimal PriceDop { get; set; }
        public string Location { get; set; } = string.Empty;
        public string KeyLocation { get; set; } = string.Empty;
    }
}
