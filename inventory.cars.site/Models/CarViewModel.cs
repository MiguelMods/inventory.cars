// @ClaudeCode: touch here - car row shown on the dashboard
using System.ComponentModel.DataAnnotations;

namespace inventory.cars.site.Models
{
    public enum CarCondition
    {
        [Display(Name = "Mala")] Poor,
        [Display(Name = "Buena")] Good,
        [Display(Name = "Excelente")] Excellent
    }

    public enum CarStatus
    {
        Available,
        Reserved,
        Sold
    }

    public enum MileageUnit
    {
        [Display(Name = "Kilómetros (km)")] Kilometers,
        [Display(Name = "Millas (mi)")] Miles
    }

    public class CarViewModel
    {
        public int Id { get; set; }
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string? Version { get; set; } // @ClaudeCode: touch here - catalog version name
        public int Year { get; set; }
        public string Color { get; set; } = string.Empty;
        public int Mileage { get; set; }
        public MileageUnit MileageUnit { get; set; }
        public CarCondition Condition { get; set; }
        public CarStatus Status { get; set; }
        // @ClaudeCode: touch here - sale price is optional (new cars have none yet)
        public decimal? PriceUsd { get; set; }
        public decimal? PriceDop { get; set; }
        public string Location { get; set; } = string.Empty;
        public string KeyLocation { get; set; } = string.Empty;
        public string Vin { get; set; } = string.Empty;
        public Dictionary<ImageSection, IReadOnlyList<string>> Images { get; set; } = [];
    }
}
