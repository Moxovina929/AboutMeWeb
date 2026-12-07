using AboutMeWeb.Models;
using AboutMeWeb.Services;
using AboutMeWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;
using AboutMeWeb.Enums;
using AboutMeWeb.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using AboutMeWeb.Common;

namespace AboutMeWeb.Controllers
{
    public class ServicesController : Controller
    {
        private readonly IServiceCatalogService _serviceCatalogService;
        private readonly ICatalogItemService _catalogItemService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ServicesController> _logger;
        private readonly PaginationSettings _pagination;
        public ServicesController(
            IServiceCatalogService serviceCatalogService,
            ICatalogItemService catalogItemService,
            UserManager<ApplicationUser> userManager,
            ILogger<ServicesController> logger,
            IOptions<PaginationSettings> pagination)
        {
            _pagination = pagination.Value;
            _serviceCatalogService = serviceCatalogService;
            _catalogItemService = catalogItemService;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string? search, ServiceType? type, OrderStatus? status, int page = 1)
        {
            var model = new OrdersIndexViewModel
            {
                Search = search,
                Type = type,
                Status = status,
                Orders = await _serviceCatalogService.GetPagedAsync(search, type, status, page, _pagination.OrdersPageSize)
            };

            return View(model);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Create(ServiceType? serviceType)
        {
            var model = new CreateServiceViewModel
            {
                Services = await GetCatalogAsync()
            };

            if (serviceType.HasValue && model.Services.Any(s => s.ServiceType == serviceType.Value))
            {
                model.ServiceType = serviceType.Value;
            }

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateServiceViewModel model)
        {
            var catalogItem = await _catalogItemService.GetByTypeAsync(model.ServiceType);

            if (catalogItem == null)
            {
                ModelState.AddModelError(nameof(model.ServiceType), "Choose a valid service type.");
            }

            if (!Enum.IsDefined(typeof(ServiceTier), model.Tier))
            {
                ModelState.AddModelError(nameof(model.Tier), "Choose a valid tier.");
            }

            if (!ModelState.IsValid || catalogItem == null)
            {
                model.Services = await GetCatalogAsync();
                return View(model);
            }

            var service = new Service
            {
                ServiceType = model.ServiceType,
                Tier = model.Tier,

                Title = catalogItem.Title,
                Description = model.Description,

                Price = ServicePricing.CalculatePrice(catalogItem.BasePrice, model.Tier),

                UserId = _userManager.GetUserId(User)
            };

            try
            {
                await _serviceCatalogService.CreateAsync(service);

                TempData["SuccessMessage"] = "Your order was created. You can leave a review now.";

                return RedirectToAction("Create", "Reviews", new { serviceId = service.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Order for {ServiceType} could not be saved", model.ServiceType);
                ModelState.AddModelError(string.Empty, "Your order could not be saved. Please try again later.");

                model.Services = await GetCatalogAsync();
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Catalog()
        {
            var catalog = await GetCatalogAsync();

            return View(catalog);
        }

        private async Task<List<ServiceCatalogItemViewModel>> GetCatalogAsync()
        {
            var items = await _catalogItemService.GetAllAsync();

            return items
                .Select(c => new ServiceCatalogItemViewModel
                {
                    ServiceType = c.ServiceType,
                    Title = c.Title,
                    Description = c.Description,
                    BasePrice = c.BasePrice,
                    Icon = c.Icon,
                    Image = c.Image
                })
                .ToList();
        }
    }
}
