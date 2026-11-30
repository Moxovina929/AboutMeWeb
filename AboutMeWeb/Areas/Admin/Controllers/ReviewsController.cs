using AboutMeWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace AboutMeWeb.Areas.Admin.Controllers
{
    public class ReviewsController : AdminBaseController
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _reviewService.GetAllAsync();

            return View(reviews);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _reviewService.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}
