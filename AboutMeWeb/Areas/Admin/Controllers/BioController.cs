using AboutMeWeb.Models;
using AboutMeWeb.Services;
using AboutMeWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AboutMeWeb.Areas.Admin.Controllers
{
    public class BioController : AdminBaseController
    {
        private readonly IBioService _bioService;
        private readonly IImageService _imageService;

        public BioController(IBioService bioService, IImageService imageService)
        {
            _bioService = bioService;
            _imageService = imageService;
        }

        public async Task<IActionResult> Index()
        {
            var entries = await _bioService.GetAllAsync();

            return View(entries);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new BioEntryFormViewModel
            {
                AvailableImages = _imageService.GetSiteImages()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BioEntryFormViewModel model)
        {
            if (!_imageService.Exists(model.Image))
            {
                ModelState.AddModelError(nameof(model.Image), "This image does not exist.");
            }

            if (!ModelState.IsValid)
            {
                model.AvailableImages = _imageService.GetSiteImages();
                return View(model);
            }

            await _bioService.CreateAsync(new BioEntry
            {
                Year = model.Year,
                Title = model.Title,
                Text = model.Text,
                Image = model.Image
            });

            TempData["SuccessMessage"] = "Biography entry was added.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entry = await _bioService.GetByIdAsync(id);

            if (entry == null)
            {
                return NotFound();
            }

            var model = new BioEntryFormViewModel
            {
                Id = entry.Id,
                Year = entry.Year,
                Title = entry.Title,
                Text = entry.Text,
                Image = entry.Image,
                AvailableImages = _imageService.GetSiteImages()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BioEntryFormViewModel model)
        {
            if (!_imageService.Exists(model.Image))
            {
                ModelState.AddModelError(nameof(model.Image), "This image does not exist.");
            }

            if (!ModelState.IsValid)
            {
                model.AvailableImages = _imageService.GetSiteImages();
                return View(model);
            }

            var updated = await _bioService.UpdateAsync(new BioEntry
            {
                Id = model.Id,
                Year = model.Year,
                Title = model.Title,
                Text = model.Text,
                Image = model.Image
            });

            if (!updated)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Biography entry was updated.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _bioService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Biography entry was deleted.";

            return RedirectToAction(nameof(Index));
        }
    }
}
