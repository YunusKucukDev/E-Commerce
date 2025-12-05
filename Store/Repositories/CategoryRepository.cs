using Entities.Models;
using Repositories.Abstarct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
    {
        public CategoryRepository(RepositoryContex contex) : base(contex)
        {
        }

        public void Createcategory(Category category) => Create(category);

        public void DeleteCategory(Category category) => Delete(category);

        public IQueryable<Category> GetAllCategories(bool trackChanges) => FindAll(trackChanges);

        public Category? GetOneCategory(int id, bool trackChanges) => FindByCondition(p => p.CategoryId.Equals(id), trackChanges);

        public void Updatecategory(Category category) => Update(category);
        
    }
}
