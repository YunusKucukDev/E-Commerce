using Entities.Models;
using Entities.RequestParameters;
using Microsoft.EntityFrameworkCore;
using Repositories.Concrete;
using Repositories.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class ProductRepository : RepositoryBase<Product>, IProductRepository
    {
        public ProductRepository(RepositoryContex contex) : base(contex)
        {

        }

        public void CreateProduct(Product product) => Create(product);

        public void DeleteProduct(Product product) => Delete(product);


        public IQueryable<Product> GetAllProducts(bool trackChanges)
        {
            return trackChanges
                ? FindAll(true).Include(p => p.Category)
                : FindAll(false).Include(p => p.Category).AsNoTracking();
        }

        public IQueryable<Product> GetAllProductsWithDetails(ProductRequestParameters p)
        {
            return _contex
                .Products
                .FilteredByCategoriId(p.CategoryId)
                .FilteredBySearchTerm(p.SearchTerm)
                .FilteredByPrice(p.MinPrice, p.MaxPrice)
                .ToPaginate(p.PageNumber, p.PageSize);



        }

        public IQueryable<Product> GetAllShowCaseProduct(bool trackChanges) // ProductRepositoryextensions
        {
            return FindAll(trackChanges)
                 .Where(p => p.ShowCase.Equals(true));
        }

        public Product? GetOneProduct(int id, bool trackChanges)
        {
            return FindByCondition(p => p.ProductId.Equals(id), trackChanges);
        }

        public void UpdateOneProduct(Product entity) => Update(entity);

    }
}
