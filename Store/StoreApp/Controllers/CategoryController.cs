using Microsoft.AspNetCore.Mvc;
using Repositories.Abstarct;

namespace StoreApp.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IRepositoryManager _repositoryManager;

        public CategoryController(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        public IActionResult Index()
        {
            var model = _repositoryManager.Category.GetAllCategories(false);
            return View(model);
        }
    }

}
