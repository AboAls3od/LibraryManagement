using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
