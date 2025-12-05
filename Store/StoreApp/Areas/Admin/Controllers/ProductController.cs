using Entities.DTOs;
using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Services.Concrete;

namespace StoreApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly IServiceManager _serviceManager;

        public ProductController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        private SelectList GetAllCategoriesFromSelectList() 
        {
           return new SelectList(_serviceManager.CategoryService.GetAllCategories(false),"CategoryId","CategoryName","1");
        }



        // --------------------------------------- Home Section ----------------------------------------------//

        public IActionResult Index()
        {
            ViewBag.Categories = GetAllCategoriesFromSelectList();
            var products = _serviceManager.ProductService.GetAllProducts(false);

            foreach (var p in products)
            {
                if (p.Category != null)
                {
                    p.Category.CategoryName = p.Category.CategoryName
                                                ?.Replace("\"", "")   // tırnak temizleme
                                                ?.Replace("??", "")   // bozuk karakter temizleme
                                                ?.Trim();
                }
            }

            return View(products);
        }




        // --------------------------------------- Create Method ----------------------------------------------//

        public IActionResult Create()
        {
            ViewBag.Categories = GetAllCategoriesFromSelectList();
            return View();

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>  Create([FromForm] ProductDtoForInsertion productDto, IFormFile file)
        {
            if (ModelState.IsValid) // Validation 
            {
                //file operation
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", file.FileName);
                using (var stream = new FileStream(path,FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                productDto.ImageUrl = String.Concat("/images/",file.FileName);
                _serviceManager.ProductService.CreateProduct(productDto);
                TempData["Success"] = "Products succesfully Created.";
                return RedirectToAction("Index");
            }
            ViewBag.Categories = GetAllCategoriesFromSelectList();
            TempData["Error"] = "Products was not Created";
            return View();

        }

        //--------------------------------------------Update Method---------------------------------------------//


        public IActionResult Update([FromRoute(Name ="id")]int id)
        {
            ViewBag.Categories = GetAllCategoriesFromSelectList();
            var model = _serviceManager.ProductService.GetOneProductForUpdate(id,false);
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ProductDtoForUpdate productDto, IFormFile file)
        {
            if (ModelState.IsValid)
            {
                //file operation
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", file.FileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                productDto.ImageUrl = String.Concat("/images/", file.FileName);

                _serviceManager.ProductService.UpdateOneProduct(productDto);
                TempData["Success"] = "Product updated succesfully";
                return RedirectToAction("Index");
            }
            ViewBag.Categories = GetAllCategoriesFromSelectList();
            TempData["Error"] = "Product was not update. ";
            return View();
            
        }

        //--------------------------------------------Delete Method---------------------------------------------//


        public IActionResult Delete([FromRoute(Name = "id")] int id)
        {
            var model = _serviceManager.ProductService.GetOneProduct(id, false);
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Product product)
        {
            if (ModelState.IsValid)
            {
                _serviceManager.ProductService.DeleteOneProduct(product);
                TempData["Success"] = "Product Deleted succesfully";
                return RedirectToAction("Index");
            }
            TempData["Error"] = "Product was not delete. ";
            return View();

        }


    }
}
