// @ClaudeCode: touch here - catalog create/edit form models
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace inventory.cars.site.Models.Catalog
{
    public class MakeFormViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio."), StringLength(50)]
        [Display(Name = "Nombre")]
        public string Name { get; set; } = string.Empty;

        [StringLength(60)]
        [Display(Name = "País de origen")]
        public string? CountryOfOrigin { get; set; }
    }

    public class CarModelFormViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio.")]
        [Display(Name = "Marca")]
        public int? MakeId { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio."), StringLength(50)]
        [Display(Name = "Nombre")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Este campo es obligatorio.")]
        [Display(Name = "Carrocería")]
        public BodyType? BodyType { get; set; }

        [ValidateNever]
        public IReadOnlyList<LookupItem> MakeOptions { get; set; } = [];
    }

    public class CarVersionFormViewModel : IValidatableObject
    {
        public int? Id { get; set; }

        // Only used to filter the model dropdown
        [Required(ErrorMessage = "Este campo es obligatorio.")]
        [Display(Name = "Marca")]
        public int? MakeId { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio.")]
        [Display(Name = "Modelo")]
        public int? ModelId { get; set; }

        [Required(ErrorMessage = "Este campo es obligatorio."), StringLength(50)]
        [Display(Name = "Nombre")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Este campo es obligatorio.")]
        [Display(Name = "Año desde")]
        public int? YearFrom { get; set; }

        [Display(Name = "Año hasta")]
        public int? YearTo { get; set; }

        [ValidateNever]
        public IReadOnlyList<LookupItem> MakeOptions { get; set; } = [];

        [ValidateNever]
        public IReadOnlyList<LookupItem> ModelOptions { get; set; } = [];

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var maxYear = DateTime.Today.Year + 1;

            if (YearFrom is not null && (YearFrom < 1950 || YearFrom > maxYear))
            {
                yield return new ValidationResult($"El año debe estar entre 1950 y {maxYear}.", [nameof(YearFrom)]);
            }

            if (YearTo is not null && (YearTo < 1950 || YearTo > maxYear))
            {
                yield return new ValidationResult($"El año debe estar entre 1950 y {maxYear}.", [nameof(YearTo)]);
            }
            else if (YearFrom is not null && YearTo is not null && YearTo < YearFrom)
            {
                yield return new ValidationResult("\"Año hasta\" no puede ser menor que \"Año desde\".", [nameof(YearTo)]);
            }
        }
    }
}
