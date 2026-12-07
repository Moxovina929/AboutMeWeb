using AboutMeWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace AboutMeWeb.ViewComponents
{
    public class LatestReviewsViewComponent : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public LatestReviewsViewComponent(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int count = 3)
        {
            var reviews = await _reviewService.GetLatestAsync(count);

            return View(reviews);
        }
    }
}
