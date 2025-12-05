using Entities.Models;
using Repositories.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Abstarct
{
    public interface ICategoryRepository :IRepositoryBase<Category>
    {
        IQueryable<Category> GetAllCategories(bool trackChanges);
        public Category? GetOneCategory(int id, bool trackChanges);
        void Createcategory(Category category);
        void DeleteCategory(Category category);
        void Updatecategory(Category category); 
    }
}
