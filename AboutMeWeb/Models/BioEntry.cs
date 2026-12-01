using AboutMeWeb.Common;
using System.ComponentModel.DataAnnotations;

namespace AboutMeWeb.Models
{
    public class BioEntry
    {
        public int Id { get; set; }

        [Range(
            ValidationConstants.BioYearMinValue,
            ValidationConstants.BioYearMaxValue)]
        public int Year { get; set; }

        [Required]
        [StringLength(
            ValidationConstants.BioTitleMaxLength,
            MinimumLength = ValidationConstants.BioTitleMinLength)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(
            ValidationConstants.BioTextMaxLength,
            MinimumLength = ValidationConstants.BioTextMinLength)]
        public string Text { get; set; } = string.Empty;

        [Required]
        [MaxLength(ValidationConstants.ImageNameMaxLength)]
        public string Image { get; set; } = string.Empty;
    }
}
