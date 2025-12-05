using Microsoft.AspNetCore.Mvc;

namespace StoreApp.Components
{
    public class ProductFilteredMenuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
