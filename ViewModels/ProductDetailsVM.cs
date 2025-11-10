using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.ViewModels
{
    public class ProductDetailsVM
    {
        public int Id { get; set; }
        [Required, StringLength(150)]
        public string Name { get; set; }
        [StringLength(500)]
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int StockCount { get; set; }

        // Main image and additional images
        public string Image { get; set; } // main image
        public List<string> Images { get; set; } = new List<string>(); // all images for carousel
        public List<string> Thumbnails { get; set; } = new List<string>(); // thumbnails for dots
        public IFormFile Photo { get; set; } // for upload, NotMapped

        // Flags
        public bool IsHot { get; set; }
        public bool IsSale { get; set; }
        public int DiscountPercent { get; set; }
        public bool IsFeatured { get; set; } = false;
        public bool IsTopRated { get; set; } = false;
        public bool IsBestSelling { get; set; }

        // Ratings & Reviews
        public double Rating { get; set; } = 0; // 0-100% width for UI
        public List<ReviewVM> Reviews { get; set; } = new List<ReviewVM>();

        // Category
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        // UI Filters
        public List<string> Colors { get; set; } = new List<string>();
        public List<string> Sizes { get; set; } = new List<string>();

        public List<Product> RelatedProducts { get; set; }

    }
}