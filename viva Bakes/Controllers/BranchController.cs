using Microsoft.AspNetCore.Mvc;
using viva_Bakes.Data;

namespace viva_Bakes.Controllers
{
    public class BranchController : Controller
    {
        public IActionResult Index()
        {
            return View(BranchRegistry.All);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
