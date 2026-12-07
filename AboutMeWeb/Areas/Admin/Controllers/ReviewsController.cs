using AboutMeWeb.Common;
using AboutMeWeb.Services;
using AboutMeWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AboutMeWeb.Areas.Admin.Controllers
{
    public class ReviewsController : AdminBaseController
    {
        private readonly IReviewService _reviewService;
        private readonly PaginationSettings _pagination;

        public ReviewsController(IReviewService reviewService, IOptions<PaginationSettings> pagination)
        {
            _reviewService = reviewService;
            _pagination = pagination.Value;
        }

        public async Task<IActionResult> Index(string? search, int? rating, int page = 1)
        {
            if (rating < ValidationConstants.ReviewRatingMinValue || rating > ValidationConstants.ReviewRatingMaxValue)
            {
                rating = null;
            }

            var model = new ReviewsIndexViewModel
            {
                Search = search,
                Rating = rating,
                Reviews = await _reviewService.GetPagedAsync(search, rating, page, _pagination.AdminPageSize)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _reviewService.DeleteAsync(id);

            TempData["SuccessMessage"] = "Review was deleted.";

            return RedirectToAction(nameof(Index));
        }
    }
}
