using System.ComponentModel.DataAnnotations;

namespace AboutMeWeb.Enums
{
    public enum OrderStatus
    {
        Pending = 0,

        [Display(Name = "In progress")]
        InProgress = 1,

        Completed = 2,

        Cancelled = 3
    }
}
