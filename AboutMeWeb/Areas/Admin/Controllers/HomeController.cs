using AboutMeWeb.Enums;
using AboutMeWeb.Services;
using AboutMeWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AboutMeWeb.Areas.Admin.Controllers
{
    public class HomeController : AdminBaseController
    {
        private readonly IServiceCatalogService _serviceCatalogService;
        private readonly IReviewService _reviewService;

        public HomeController(IServiceCatalogService serviceCatalogService, IReviewService reviewService)
        {
            _serviceCatalogService = serviceCatalogService;
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                OrdersCount = await _serviceCatalogService.GetCountAsync(),
                PendingOrdersCount = await _serviceCatalogService.GetCountByStatusAsync(OrderStatus.Pending),
                InProgressOrdersCount = await _serviceCatalogService.GetCountByStatusAsync(OrderStatus.InProgress),
                ReviewsCount = await _reviewService.GetCountAsync(),
                AverageRating = await _reviewService.GetAverageRatingAsync()
            };

            return View(model);
        }
    }
}
