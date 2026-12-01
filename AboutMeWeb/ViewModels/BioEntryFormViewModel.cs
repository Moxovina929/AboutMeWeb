using AboutMeWeb.Common;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace AboutMeWeb.ViewModels
{
    public class BioEntryFormViewModel
    {
        public int Id { get; set; }

        [Range(
            ValidationConstants.BioYearMinValue,
            ValidationConstants.BioYearMaxValue)]
        public int Year { get; set; } = DateTime.Now.Year;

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
        [RegularExpression(ValidationConstants.ImageNameRegex, ErrorMessage = "Choose a valid image.")]
        public string Image { get; set; } = string.Empty;

        [BindNever]
        public List<string> AvailableImages { get; set; } = new();
    }
}
