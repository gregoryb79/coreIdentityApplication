using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace coreIdentityApplication.Controllers
{
    
    public class DemoController : Controller
    {
        
        public IActionResult Index()
        {
            return View();
        }
        [Authorize]//Only authenticated user can acsess
        public IActionResult Details()
        {
            return View();
        }
        [Authorize]
        public IActionResult Policy()
        {
            return View();
        }
    }
}
