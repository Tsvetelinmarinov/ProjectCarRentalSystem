using Microsoft.AspNetCore.Mvc;

namespace CarRentalSystem.WebMVC.Areas.Identity.Controllers
{
    /// <summary>
    /// Handles requests for the home page.
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// Displays the home page.
        /// </summary>
        /// <returns>A view result for the home page.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}