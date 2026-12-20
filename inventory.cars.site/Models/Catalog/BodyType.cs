// @ClaudeCode: touch here - vehicle body types for car models
using System.ComponentModel.DataAnnotations;

namespace inventory.cars.site.Models.Catalog
{
    public enum BodyType
    {
        [Display(Name = "Sedán")] Sedan,
        [Display(Name = "Hatchback")] Hatchback,
        [Display(Name = "SUV")] Suv,
        [Display(Name = "Pickup")] Pickup,
        [Display(Name = "Coupé")] Coupe,
        [Display(Name = "Convertible")] Convertible,
        [Display(Name = "Station wagon")] Wagon,
        [Display(Name = "Minivan")] Minivan,
        [Display(Name = "Van")] Van
    }
}
