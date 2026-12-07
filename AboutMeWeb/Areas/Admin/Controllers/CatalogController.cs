using AboutMeWeb.Models;
using AboutMeWeb.Services;
using AboutMeWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AboutMeWeb.Areas.Admin.Controllers
{
    public class CatalogController : AdminBaseController
    {
        private readonly ICatalogItemService _catalogItemService;
        private readonly IImageService _imageService;

        public CatalogController(ICatalogItemService catalogItemService, IImageService imageService)
        {
            _catalogItemService = catalogItemService;
            _imageService = imageService;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _catalogItemService.GetAllAsync();

            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _catalogItemService.GetByIdAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            var model = new CatalogItemFormViewModel
            {
                Id = item.Id,
                ServiceType = item.ServiceType,
                Title = item.Title,
                Description = item.Description,
                BasePrice = item.BasePrice,
                Icon = item.Icon,
                Image = item.Image,
                AvailableImages = _imageService.GetSiteImages()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CatalogItemFormViewModel model)
        {
            var item = await _catalogItemService.GetByIdAsync(model.Id);

            if (item == null)
            {
                return NotFound();
            }

            if (!_imageService.Exists(model.Image))
            {
                ModelState.AddModelError(nameof(model.Image), "This image does not exist.");
            }

            if (!ModelState.IsValid)
            {
                model.ServiceType = item.ServiceType;
                model.AvailableImages = _imageService.GetSiteImages();
                return View(model);
            }

            await _catalogItemService.UpdateAsync(new CatalogItem
            {
                Id = model.Id,
                Title = model.Title,
                Description = model.Description,
                BasePrice = model.BasePrice,
                Icon = model.Icon,
                Image = model.Image
            });

            TempData["SuccessMessage"] = "Catalog item was updated.";

            return RedirectToAction(nameof(Index));
        }
    }
}
