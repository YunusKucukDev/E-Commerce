using Entities.Models;
using Repositories.Abstarct;
using Services.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class CategroyService : ICategoryService
    {
        private readonly IRepositoryManager _repositoryManager;

        public CategroyService(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        public void CreateCategory(Category category)
        {
           _repositoryManager.Category.Create(category);
            _repositoryManager.Save();
        }

        public void DeleteOneCategory(Category category)
        {
            _repositoryManager.Category.Delete(category);   
            _repositoryManager.Save();
        }

        public IEnumerable<Category> GetAllCategories(bool trackchanges)
        {
           return _repositoryManager.Category.GetAllCategories(trackchanges);
        }

        public Category? GetOneCategory(int id, bool trackchanges)
        {
            return _repositoryManager.Category.GetOneCategory(id, trackchanges);
        }

        public void UpdateCategory(Category category)
        {
            _repositoryManager.Category.Update(category);
            _repositoryManager.Save();
        }
    }
}
