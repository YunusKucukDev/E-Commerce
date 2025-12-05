using Microsoft.AspNetCore.Mvc;
using Services.Concrete;

namespace StoreApp.Components
{
    public class CategoryListViewComponent :ViewComponent
    {
        private readonly IServiceManager _serviceManager;

        public CategoryListViewComponent(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        public IViewComponentResult Invoke()
        {
            var category = _serviceManager.CategoryService.GetAllCategories(false);
            return View(category);
        }

        
    }
}
