using Entities.DTOs;
using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Concrete;

namespace StoreApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class CategoryController : Controller
    {

        private readonly IServiceManager _serviceManager;

        public CategoryController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        //------------------------- Index ---------------------------------

        public IActionResult Index()
        {
            var model = _serviceManager.CategoryService.GetAllCategories(false);
            return View(model);
        }

        //-------------------------Create Method---------------------

        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] Category category)
        {
            if (ModelState.IsValid) // Validation 
            {
                _serviceManager.CategoryService.CreateCategory(category);
                TempData["Success"] = "The Creating was successful";
                return RedirectToAction("Index");
            }
            TempData["Danger"] = "The Creating was not successful";
            return View();

        }

        //--------------------------------------------Delete Method---------------------------------------------//


        public IActionResult Delete([FromRoute(Name = "id")] int id)
        {
            var model = _serviceManager.CategoryService.GetOneCategory(id, false);
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Category category)
        {
            if (ModelState.IsValid)
            {
                _serviceManager.CategoryService.DeleteOneCategory(category);
                TempData["Success"] = "The Deleting was successful";
                return RedirectToAction("Index");
            }

            TempData["Danger"] = "The Deleting was not successful";
            return View();

        }

        //-------------------------Update Method---------------------


        public IActionResult Update([FromRoute(Name = "id")] int id)
        {
           
            var model = _serviceManager.CategoryService.GetOneCategory(id, false);
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Category category)
        {
            if (ModelState.IsValid)
            {
                _serviceManager.CategoryService.UpdateCategory(category);
                TempData["Success"] = "The update was successful";
                return RedirectToAction("Index");
            }
            TempData["Danger"] = "The update was not successful";
            return View();

        }


    }
}
