using AboutMeWeb.Common;
using AboutMeWeb.Enums;
using AboutMeWeb.Models;

namespace AboutMeWeb.ViewModels
{
    public class OrdersIndexViewModel
    {
        public PaginatedList<Service> Orders { get; set; } = null!;

        public string? Search { get; set; }

        public ServiceType? Type { get; set; }

        public OrderStatus? Status { get; set; }

        public PagerViewModel Pager => new()
        {
            PageIndex = Orders.PageIndex,
            TotalPages = Orders.TotalPages,
            RouteValues = new Dictionary<string, string>
            {
                ["search"] = Search ?? string.Empty,
                ["type"] = Type?.ToString() ?? string.Empty,
                ["status"] = Status?.ToString() ?? string.Empty
            }
        };
    }
}
