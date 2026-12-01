using AboutMeWeb.Common;
using AboutMeWeb.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AboutMeWeb.Models
{
    public class CatalogItem
    {
        public int Id { get; set; }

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
        [Precision(18, 2)]
        public decimal BasePrice { get; set; }

        [Required]
        [MaxLength(ValidationConstants.CatalogIconMaxLength)]
        public string Icon { get; set; } = string.Empty;

        [Required]
        [MaxLength(ValidationConstants.ImageNameMaxLength)]
        public string Image { get; set; } = string.Empty;
    }
}
