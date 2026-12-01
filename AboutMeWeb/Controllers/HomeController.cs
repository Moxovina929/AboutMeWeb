using AboutMeWeb.Services;
using AboutMeWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AboutMeWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBioService _bioService;

        public HomeController(IBioService bioService)
        {
            _bioService = bioService;
        }

        public async Task<IActionResult> Index()
        {
            var entries = await _bioService.GetAllAsync();

            var bio = entries
                .Select((entry, index) => new BioItemViewModel
                {
                    Year = entry.Year.ToString(),
                    Title = entry.Title,
                    Text = entry.Text,
                    Image = entry.Image,
                    IsLeft = index % 2 == 0
                })
                .ToList();

            return View(bio);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
