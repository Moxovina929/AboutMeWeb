using AboutMeWeb.Enums;
using AboutMeWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace AboutMeWeb.Areas.Admin.Controllers
{
    public class OrdersController : AdminBaseController
    {
        private readonly IServiceCatalogService _serviceCatalogService;

        public OrdersController(IServiceCatalogService serviceCatalogService)
        {
            _serviceCatalogService = serviceCatalogService;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _serviceCatalogService.GetAllAsync();

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, OrderStatus status)
        {
            if (!Enum.IsDefined(typeof(OrderStatus), status))
            {
                return BadRequest();
            }

            var changed = await _serviceCatalogService.ChangeStatusAsync(id, status);

            if (!changed)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _serviceCatalogService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
