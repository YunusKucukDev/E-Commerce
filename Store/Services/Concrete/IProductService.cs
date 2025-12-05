using Entities.DTOs;
using Entities.Models;
using Entities.RequestParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Concrete
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProducts(bool trackchanges);
        IEnumerable<Product> GetAllShowCaseProduct(bool trackChanges);
        IEnumerable<Product> GetLastestProduct(int n,bool trackChanges);
        IEnumerable<Product> GetAllProductsWithDetails(ProductRequestParameters p);
        Product? GetOneProduct(int id , bool  trackchanges);
        void CreateProduct(ProductDtoForInsertion productDto);
        void DeleteOneProduct(Product product);
        void UpdateOneProduct(ProductDtoForUpdate productDto);
        ProductDtoForUpdate? GetOneProductForUpdate(int id, bool trackCahnges);
    }
}
