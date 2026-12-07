using AboutMeWeb.Common;
using AboutMeWeb.Enums;
using AboutMeWeb.Services;
using AboutMeWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AboutMeWeb.Areas.Admin.Controllers
{
    public class OrdersController : AdminBaseController
    {
        private readonly IServiceCatalogService _serviceCatalogService;
        private readonly PaginationSettings _pagination;

        public OrdersController(IServiceCatalogService serviceCatalogService, IOptions<PaginationSettings> pagination)
        {
            _serviceCatalogService = serviceCatalogService;
            _pagination = pagination.Value;
        }

        public async Task<IActionResult> Index(string? search, ServiceType? type, OrderStatus? status, int page = 1)
        {
            var model = new OrdersIndexViewModel
            {
                Search = search,
                Type = type,
                Status = status,
                Orders = await _serviceCatalogService.GetPagedAsync(search, type, status, page, _pagination.AdminPageSize)
            };

            return View(model);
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

            TempData["SuccessMessage"] = $"Order #{id} status was changed.";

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

            TempData["SuccessMessage"] = $"Order #{id} was deleted.";

            return RedirectToAction(nameof(Index));
        }
    }
}
