using AboutMeWeb.Common;
using AboutMeWeb.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace AboutMeWeb.ViewModels
{
    public class CreateServiceViewModel
    {
        [EnumDataType(typeof(ServiceType))]
        [Display(Name = "Service")]
        public ServiceType ServiceType { get; set; } = ServiceType.GmodServer;

        [EnumDataType(typeof(ServiceTier))]
        [Display(Name = "Tier")]
        public ServiceTier Tier { get; set; } = ServiceTier.Basic;

        [Required]
        [StringLength(ValidationConstants.ServiceDescriptionMaxLength, MinimumLength = ValidationConstants.ServiceDescriptionMinLength)]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [BindNever]
        public List<ServiceCatalogItemViewModel> Services { get; set; } = new();
    }
}