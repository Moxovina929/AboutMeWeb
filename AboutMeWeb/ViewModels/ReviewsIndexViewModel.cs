using AboutMeWeb.Common;
using AboutMeWeb.Models;

namespace AboutMeWeb.ViewModels
{
    public class ReviewsIndexViewModel
    {
        public PaginatedList<Review> Reviews { get; set; } = null!;

        public string? Search { get; set; }

        public int? Rating { get; set; }

        public PagerViewModel Pager => new()
        {
            PageIndex = Reviews.PageIndex,
            TotalPages = Reviews.TotalPages,
            RouteValues = new Dictionary<string, string>
            {
                ["search"] = Search ?? string.Empty,
                ["rating"] = Rating?.ToString() ?? string.Empty
            }
        };
    }
}
