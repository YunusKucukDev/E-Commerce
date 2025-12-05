using Microsoft.AspNetCore.Mvc;
using Services.Concrete;

namespace StoreApp.api
{
    [Route("api/products")]
    [ApiController]
    public class ProductController :ControllerBase
    {
        private readonly IServiceManager _servicemanager;

        public ProductController(IServiceManager servicemanager)
        {
            _servicemanager = servicemanager;
        }

        public IActionResult GetAllProducts()
        {
            return Ok(_servicemanager.ProductService.GetAllProducts(false));
        }
    }
}
