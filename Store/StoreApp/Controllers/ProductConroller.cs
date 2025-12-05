using Entities.Models;
using Entities.RequestParameters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Repositories.Abstarct;
using Services;
using Services.Concrete;
using StoreApp.Models;



namespace StoreApp.Controllers
{
    public class ProductController: Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index(ProductRequestParameters p)
        {

            var products = _productService.GetAllProductsWithDetails(p);
            var pagination = new Pagination()
            {
                CurrentPage = p.PageNumber,
                ItemsPerPage = p.PageSize,
                TotalItems = _productService.GetAllProducts(false).Count()
            };
            return View(new ProductListViewModel()
            {
                Products = products,
                Pagination = pagination
            });
        }
        
        public IActionResult Get(int id)
        {
            var model = _productService.GetOneProduct( id, false);
            return View(model);
           
        }
       


    }
}