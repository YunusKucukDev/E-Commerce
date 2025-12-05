using Entities.DTOs;
using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Extensions
{
    public static class ProductRepositoryExtensions
    {
        public static IQueryable<Product> FilteredByCategoriId(this IQueryable<Product> products, int? CategoryId)
        {
            if (CategoryId is null)
            {
                return products;
            }
            else
            {
                return products.Where(p => p.CategoryId.Equals(CategoryId));
            }
        }

        public static IQueryable<Product> FilteredBySearchTerm(this IQueryable<Product> products, string? SearchTerms)
        {
            if (string.IsNullOrWhiteSpace(SearchTerms))
            {
                return products;
            }
            else
            {
                return products.Where(p => p.ProductName.ToLower().Contains(SearchTerms.ToLower()));
            }
        }

        public static IQueryable<Product> FilteredByPrice(this IQueryable<Product> products, decimal? minPrice, decimal? maxPrice)
        {
            
            {
                if (minPrice.HasValue)
                    return products.Where(p => p.Price >= minPrice.Value);

                if (maxPrice.HasValue)
                    return products.Where(p => p.Price <= maxPrice.Value);
              
            }
            return products;
        }

        public static IQueryable<Product> ToPaginate(this IQueryable<Product> products, int pageNumber, int pageSize)
        {
            return products
                .Skip(((pageNumber - 1) * pageSize))
                .Take(pageSize);




        }

    }
}
