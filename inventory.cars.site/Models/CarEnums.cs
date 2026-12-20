// @ClaudeCode: touch here - enums used by the car registration form
using System.ComponentModel.DataAnnotations;

namespace inventory.cars.site.Models
{
    public enum Currency
    {
        [Display(Name = "USD")] Usd,
        [Display(Name = "DOP")] Dop
    }

    public enum TransmissionType
    {
        [Display(Name = "Automática")] Automatic,
        [Display(Name = "Manual con clutch")] ManualClutch,
        [Display(Name = "Manual inteligente")] AutomatedManual,
        [Display(Name = "CVT")] Cvt,
        [Display(Name = "Doble clutch")] DualClutch
    }

    public enum BroughtByType
    {
        [Display(Name = "Cliente")] Customer,
        [Display(Name = "Personal del dealer")] DealerStaff
    }

    public enum ImageSection
    {
        [Display(Name = "Exterior")] Exterior,
        [Display(Name = "Interior")] Interior,
        [Display(Name = "Motor")] Engine,
        [Display(Name = "Neumáticos y aros")] TiresAndRims,
        [Display(Name = "Otros")] Other
    }
}
