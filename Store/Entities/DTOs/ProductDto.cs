using Entities.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public record ProductDto
    {
        public int ProductId { get; init; }

        [Required(ErrorMessage = "Product Name is not Valid")]
        public string? ProductName { get; init; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; init; }

        public int? CategoryId { get; init; }

        public string? CategoryName {  get; init; }

        public string? Summary { get; init; } = string.Empty;

        public string? ImageUrl { get; set; }

        public int[]? MonthlySales { get; set; }
        public string[]? MonthLabels { get; set; }
    }
}


