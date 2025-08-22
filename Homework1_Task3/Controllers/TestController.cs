using Microsoft.AspNetCore.Mvc;

namespace Homework1_Task3.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Message()
        {
            return View();
        }
    }
}
