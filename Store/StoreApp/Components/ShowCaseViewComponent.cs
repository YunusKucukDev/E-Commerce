using Microsoft.AspNetCore.Mvc;
using Services.Concrete;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StoreApp.Components
{
    public class ShowCaseViewComponent :ViewComponent
    {
        private readonly IServiceManager _manager;

        public ShowCaseViewComponent(IServiceManager manager)
        {
            _manager = manager;
        }

        public IViewComponentResult Invoke()
        {
            var product = _manager.ProductService.GetAllShowCaseProduct(false).ToList(); // GEÇİCİ TEST
            foreach (var item in product)
            {
                Console.WriteLine($"ID: {item.ProductId} --- {item.ProductName} --- ShowCase:{item.ShowCase}");
            }
            return View(product);

        }
    }
}
