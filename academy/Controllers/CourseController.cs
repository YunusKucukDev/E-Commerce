using academy.Models;
using Microsoft.AspNetCore.Mvc;

namespace academy.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            var model = Reposityory.Applications;
            return View("Index", model);
        }


        public IActionResult Apply()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Apply([FromForm] Cancidate model)
        {
            if (Reposityory.Applications.Any(x => x.Email.Equals(model.Email)))
            {
                ModelState.AddModelError(" ", "Your E-mail Adrress is used for someone");
            }
            if (ModelState.IsValid)
            {
                Reposityory.Add(model);
                return View("feedback", model);
            }
            return View();


        }
    }
}