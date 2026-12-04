using AboutMeWeb.ViewModels;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AboutMeWeb.Controllers
{
    [Route("Error")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public class ErrorController : Controller
    {
        private readonly ILogger<ErrorController> _logger;

        public ErrorController(ILogger<ErrorController> logger)
        {
            _logger = logger;
        }

        [Route("")]
        public IActionResult ServerError()
        {
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            if (exceptionFeature != null)
            {
                _logger.LogError(exceptionFeature.Error, "Unhandled exception on {Path}", exceptionFeature.Path);
            }

            Response.StatusCode = StatusCodes.Status500InternalServerError;

            return View("ServerError", CreateModel(StatusCodes.Status500InternalServerError));
        }

        [Route("{statusCode:int}")]
        public IActionResult StatusCodePage(int statusCode)
        {
            var statusFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

            if (statusCode == StatusCodes.Status404NotFound)
            {
                _logger.LogWarning("Page not found: {Path}", statusFeature?.OriginalPath);

                return View("NotFound", CreateModel(statusCode));
            }

            return View("ServerError", CreateModel(statusCode));
        }

        private ErrorViewModel CreateModel(int statusCode)
        {
            return new ErrorViewModel
            {
                StatusCode = statusCode,
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            };
        }
    }
}
