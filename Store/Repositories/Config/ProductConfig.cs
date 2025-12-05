using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Config
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasData(
                new Product() { ProductId = 1,ShowCase= true, CategoryId = 2,ImageUrl="/images/1.jpeg", ProductName = "Telefon", Price = 25005 },
                new Product() { ProductId = 2,ShowCase= true, CategoryId = 2,ImageUrl="/images/2.jpeg", ProductName = "Bigisayar", Price = 25400 },
                new Product() { ProductId = 3,ShowCase=false,CategoryId = 2,ImageUrl="/images/3.jpeg", ProductName = "beyaz eşya", Price = 32500 },
                new Product() { ProductId = 4,ShowCase=false,CategoryId = 2,ImageUrl="/images/4.jpeg", ProductName = "Tablet", Price = 25020 },
                new Product() { ProductId = 5,ShowCase= true, CategoryId = 2,ImageUrl="/images/5.jpeg", ProductName = "kulaklık", Price = 12500 },
                new Product() { ProductId = 6,ShowCase=false,CategoryId = 1,ImageUrl="/images/6.jpeg", ProductName = "History", Price = 25020 },
                new Product() { ProductId = 7,ShowCase=false,CategoryId = 1,ImageUrl="/images/7.jpeg", ProductName = "Hamlet", Price = 12500 },
                new Product() { ProductId = 8,ShowCase= false, CategoryId = 2, ImageUrl = "/images/8.jpeg", ProductName = "xp-pen", Price = 12500 },
                new Product() { ProductId = 9,ShowCase= false, CategoryId = 1, ImageUrl = "/images/9.jpeg", ProductName = "xrt-car", Price = 25020 },
                new Product() { ProductId = 10,ShowCase= false, CategoryId = 1, ImageUrl = "/images/10.jpeg", ProductName = "CCT-Phone", Price = 12500 },
                 new Product() { ProductId = 11, ShowCase = false, CategoryId = 1, ImageUrl = "/images/10.jpeg", ProductName = "CCT", Price = 12500 }
                );                                                    
        }                                                   
    }
}
