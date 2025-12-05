using AutoMapper;
using Entities.DTOs;
using Entities.Models;
using Entities.RequestParameters;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Repositories;
using Repositories.Abstarct;
using Repositories.Concrete;
using Services.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;

        public ProductService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
        }

        public void CreateProduct(ProductDtoForInsertion productDto)
        {
            Product product = _mapper.Map<Product>(productDto);
            _repositoryManager.Product.Create(product);
            _repositoryManager.Save();
        }

        public void DeleteOneProduct(Product product)
        {
            var entity = _repositoryManager.Product.GetOneProduct(product.ProductId, true);
            if (entity is null)
            {
                throw new Exception("Entitiy not found in DeleteOneProduct");
            }
            _repositoryManager.Product.Delete(entity);
            _repositoryManager.Save();

        }

        public IEnumerable<Product> GetAllProducts(bool trackchanges)
        {
            return _repositoryManager.Product.GetAllProducts(trackchanges);
        }

        public IEnumerable<Product> GetAllProductsWithDetails(ProductRequestParameters p)
        {
            return _repositoryManager.Product.GetAllProductsWithDetails(p);
        }

        public IEnumerable<Product> GetAllShowCaseProduct(bool trackChanges)
        {
           return _repositoryManager.Product.GetAllShowCaseProduct(trackChanges);
        }

        public IEnumerable<Product> GetLastestProduct(int n, bool trackChanges)
        {
            return _repositoryManager.Product
                .FindAll(trackChanges)
                .OrderByDescending(prd => prd.ProductId)
                .Take(n);
        }

        public Product? GetOneProduct(int id, bool trackchanges)
        {
            var prdouct = _repositoryManager.Product.GetOneProduct(id, trackchanges);
            if (prdouct is null)
            {
                return null;
            }

            return prdouct;
        }

        public ProductDtoForUpdate? GetOneProductForUpdate(int id, bool trackCahnges)
        {
            var product = GetOneProduct(id, trackCahnges);
            var productDto = _mapper.Map<ProductDtoForUpdate>(product);
            return productDto;
        }

        public void UpdateOneProduct(ProductDtoForUpdate productDto)
        {

            //var entity = _repositoryManager.Product.GetOneProduct(productDto.ProductId, true);
            //if (entity is null)
            //{
            //    throw new Exception("Entity is not found");
            //}
            //entity.ProductName = productDto.ProductName;
            //entity.Price = productDto.Price;
            //entity.CategoryId = productDto.CategoryId;
            var entity = _mapper.Map<Product>(productDto);
            _repositoryManager.Product.UpdateOneProduct(entity);
            _repositoryManager.Save();
        }

        
    }
}
