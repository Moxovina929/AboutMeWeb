using AboutMeWeb.Common;
using AboutMeWeb.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace AboutMeWeb.ViewModels
{
    public class CatalogItemFormViewModel
    {
        public int Id { get; set; }

        [BindNever]
        public ServiceType ServiceType { get; set; }

        [Required]
        [StringLength(
            ValidationConstants.CatalogTitleMaxLength,
            MinimumLength = ValidationConstants.CatalogTitleMinLength)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(
            ValidationConstants.CatalogDescriptionMaxLength,
            MinimumLength = ValidationConstants.CatalogDescriptionMinLength)]
        public string Description { get; set; } = string.Empty;

        [Range(
            ValidationConstants.CatalogPriceMinValue,
            ValidationConstants.CatalogPriceMaxValue)]
        [Display(Name = "Base price ($)")]
        public decimal BasePrice { get; set; }

        [Required]
        [MaxLength(ValidationConstants.CatalogIconMaxLength)]
        public string Icon { get; set; } = string.Empty;

        [Required]
        [RegularExpression(ValidationConstants.ImageNameRegex, ErrorMessage = "Choose a valid image.")]
        public string Image { get; set; } = string.Empty;

        [BindNever]
        public List<string> AvailableImages { get; set; } = new();
    }
}
