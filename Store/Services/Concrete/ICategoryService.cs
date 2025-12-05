using Entities.Models;
using Repositories.Abstarct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Concrete
{
    public interface ICategoryService 
    {
        
        IEnumerable<Category> GetAllCategories(bool trackchanges);
        Category? GetOneCategory(int id, bool trackchanges);
        void CreateCategory(Category category);
        void DeleteOneCategory(Category category);
        void UpdateCategory(Category category);
    }
}
