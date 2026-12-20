// @ClaudeCode: touch here - dashboard summary and car list
namespace inventory.cars.site.Models
{
    public class DashboardViewModel
    {
        public IReadOnlyList<CarViewModel> Cars { get; set; } = [];
        public string? Search { get; set; }
        public int TotalCars { get; set; }
        public int AvailableCars { get; set; }
        public int ReservedCars { get; set; }
        public decimal InventoryValueUsd { get; set; }
    }
}
