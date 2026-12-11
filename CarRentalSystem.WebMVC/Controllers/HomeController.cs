using Microsoft.AspNetCore.Mvc;

namespace CarRentalSystem.WebMVC.Controllers
{
    /// <summary>
    /// Handles requests for the application's home page.
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        ///  Loads the home page.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}