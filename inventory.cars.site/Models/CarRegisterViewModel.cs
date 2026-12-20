// @ClaudeCode: touch here - car registration form model (vehicle intake)
using System.ComponentModel.DataAnnotations;
using inventory.cars.site.Models.Catalog;
using inventory.cars.site.Services;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace inventory.cars.site.Models
{
    public class CarRegisterViewModel : IValidatableObject
    {
        private const string RequiredMessage = "Este campo es obligatorio.";

        // ---------- Vehicle ----------
        // @ClaudeCode: touch here - make / model / version come from the catalogs
        [Required(ErrorMessage = RequiredMessage)]
        [Display(Name = "Marca")]
        public int? MakeId { get; set; }

        [Required(ErrorMessage = RequiredMessage)]
        [Display(Name = "Modelo")]
        public int? ModelId { get; set; }

        [Display(Name = "Versión")]
        public int? VersionId { get; set; }

        [ValidateNever]
        public IReadOnlyList<LookupItem> MakeOptions { get; set; } = [];

        [ValidateNever]
        public IReadOnlyList<LookupItem> ModelOptions { get; set; } = [];

        [ValidateNever]
        public IReadOnlyList<LookupItem> VersionOptions { get; set; } = [];

        [Required(ErrorMessage = RequiredMessage)]
        [Display(Name = "Año")]
        public int? Year { get; set; }

        [Required(ErrorMessage = RequiredMessage), StringLength(30)]
        [Display(Name = "Color")]
        public string Color { get; set; } = string.Empty;

        [Required(ErrorMessage = RequiredMessage)]
        [RegularExpression("^[A-HJ-NPR-Za-hj-npr-z0-9]{17}$", ErrorMessage = "El VIN debe tener 17 caracteres (sin I, O ni Q).")]
        [Display(Name = "VIN")]
        public string Vin { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name = "Número de placa")]
        public string? PlateNumber { get; set; }

        // ---------- Mechanics ----------
        [Required(ErrorMessage = RequiredMessage)]
        [Display(Name = "Tipo de transmisión")]
        public TransmissionType? Transmission { get; set; }

        [Required(ErrorMessage = RequiredMessage), Range(50, 10000, ErrorMessage = "Valor entre 50 y 10,000 cc.")]
        [Display(Name = "Cilindrada (cc)")]
        public int? EngineDisplacementCc { get; set; }

        [Required(ErrorMessage = RequiredMessage), Range(1, 16, ErrorMessage = "Valor entre 1 y 16.")]
        [Display(Name = "Cantidad de cilindros")]
        public int? CylinderCount { get; set; }

        [Required(ErrorMessage = RequiredMessage), Range(0, 2_000_000, ErrorMessage = "Valor no válido.")]
        [Display(Name = "Distancia recorrida")]
        public int? Mileage { get; set; }

        [Required(ErrorMessage = RequiredMessage)]
        [Display(Name = "Unidad")]
        public MileageUnit? MileageUnit { get; set; }

        // ---------- Condition ----------
        [Required(ErrorMessage = RequiredMessage)]
        [Display(Name = "Condición interior")]
        public CarCondition? InteriorCondition { get; set; }

        [Required(ErrorMessage = RequiredMessage)]
        [Display(Name = "Condición exterior")]
        public CarCondition? ExteriorCondition { get; set; }

        [Required(ErrorMessage = RequiredMessage)]
        [Display(Name = "Condición de neumáticos")]
        public CarCondition? TireCondition { get; set; }

        [Required(ErrorMessage = RequiredMessage)]
        [Display(Name = "Condición de aros")]
        public CarCondition? RimCondition { get; set; }

        // ---------- Origin ----------
        [Required(ErrorMessage = RequiredMessage), StringLength(60)]
        [Display(Name = "País de origen")]
        public string CountryOfOrigin { get; set; } = string.Empty;

        [Display(Name = "Importado")]
        public bool IsImported { get; set; } = true;

        [StringLength(100)]
        [Display(Name = "Importador original")]
        public string? OriginalImporter { get; set; }

        // ---------- Purchase ----------
        [Required(ErrorMessage = RequiredMessage), Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Monto no válido.")]
        [Display(Name = "Precio de compra")]
        public decimal? PurchasePrice { get; set; }

        [Display(Name = "Moneda")]
        public Currency PurchaseCurrency { get; set; } = Currency.Dop;

        [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Monto no válido.")]
        [Display(Name = "Precio de importación")]
        public decimal? ImportPrice { get; set; }

        [Display(Name = "Moneda")]
        public Currency ImportCurrency { get; set; } = Currency.Usd;

        [DataType(DataType.Date)]
        [Display(Name = "Último mantenimiento")]
        public DateOnly? LastMaintenanceDate { get; set; }

        // ---------- Intake ----------
        [Required(ErrorMessage = RequiredMessage), StringLength(100)]
        [Display(Name = "Nombre de quien lo trajo")]
        public string BroughtByName { get; set; } = string.Empty;

        [Required(ErrorMessage = RequiredMessage)]
        [Display(Name = "Tipo")]
        public BroughtByType? BroughtByType { get; set; }

        [Display(Name = "Recibido como parte de pago")]
        public bool IsTradeIn { get; set; }

        [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Monto no válido.")]
        [Display(Name = "Monto recibido")]
        public decimal? TradeInAmount { get; set; }

        [Display(Name = "Moneda")]
        public Currency TradeInCurrency { get; set; } = Currency.Dop;

        [StringLength(2000)]
        [Display(Name = "Comentarios / observaciones")]
        public string? Comments { get; set; }

        // ---------- Images (optional, max 5 per section) ----------
        public List<IFormFile> ExteriorImages { get; set; } = [];
        public List<IFormFile> InteriorImages { get; set; } = [];
        public List<IFormFile> EngineImages { get; set; } = [];
        public List<IFormFile> TiresAndRimsImages { get; set; } = [];
        public List<IFormFile> OtherImages { get; set; } = [];

        public IReadOnlyDictionary<ImageSection, List<IFormFile>> GetImagesBySection() => new Dictionary<ImageSection, List<IFormFile>>
        {
            [ImageSection.Exterior] = ExteriorImages,
            [ImageSection.Interior] = InteriorImages,
            [ImageSection.Engine] = EngineImages,
            [ImageSection.TiresAndRims] = TiresAndRimsImages,
            [ImageSection.Other] = OtherImages
        };

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var maxYear = DateTime.Today.Year + 1;
            if (Year is not null && (Year < 1950 || Year > maxYear))
            {
                yield return new ValidationResult($"El año debe estar entre 1950 y {maxYear}.", [nameof(Year)]);
            }

            if (IsTradeIn && TradeInAmount is null)
            {
                yield return new ValidationResult("Indica el monto recibido como parte de pago.", [nameof(TradeInAmount)]);
            }

            if (LastMaintenanceDate is not null && LastMaintenanceDate > DateOnly.FromDateTime(DateTime.Today))
            {
                yield return new ValidationResult("La fecha no puede ser futura.", [nameof(LastMaintenanceDate)]);
            }

            foreach (var (section, files) in GetImagesBySection())
            {
                var fieldName = $"{section}Images";

                if (files.Count > ImageFileRules.MaxImagesPerSection)
                {
                    yield return new ValidationResult($"Máximo {ImageFileRules.MaxImagesPerSection} imágenes por sección.", [fieldName]);
                    continue;
                }

                foreach (var file in files)
                {
                    if (file.Length == 0 || file.Length > ImageFileRules.MaxFileBytes)
                    {
                        yield return new ValidationResult($"\"{file.FileName}\" está vacía o pesa más de 5 MB.", [fieldName]);
                    }
                    else if (ImageFileRules.GetImageExtension(file) is null)
                    {
                        yield return new ValidationResult($"\"{file.FileName}\" no es JPG ni PNG.", [fieldName]);
                    }
                }
            }
        }
    }
}
