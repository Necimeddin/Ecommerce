using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Yeni_Porto_Demo.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required, StringLength(150)]
        public string Name { get; set; }
        [StringLength(500)]
        public string Description { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? OldPrice { get; set; }
        public int StockCount { get; set; }
        public string Image { get; set; }
        [NotMapped]
        [JsonIgnore]
        public IFormFile Photo { get; set; } //esas sekil ucun
        [NotMapped]
        [JsonIgnore]
        public List<IFormFile> Photos { get; set; }//altdaki sekiler ucun

        //public string HoverImage { get; set; }
        public bool IsHot { get; set; }
        public bool IsSale { get; set; }
        public int DiscountPercent { get; set; }
        public bool IsFeatured { get; set; } = false;
        public double Rating { get; set; } = 0;
        public bool IsTopRated { get; set; } = false;
        public bool IsBestSelling { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        // Yeni əlavə: Product-a aid olan bütün şəkillər
        public ICollection<ProductImage> ProductImages { get; set; }
    }
}