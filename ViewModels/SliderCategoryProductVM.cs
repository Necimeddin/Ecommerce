using System.Collections.Generic;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.ViewModels
{
    public class SliderCategoryProductVM
    {
        public List<Slider> Sliders { get; set; }
        public List<Category> Categories { get; set; }
        public List<Product> Products { get; set; }
        public List<Banner> Banners { get; set; }
        public List<Product> FeaturedProducts { get; set; }
        public List<Product> TopRatedProducts { get; set; }
        public List<Product> BestSellingProducts { get; set; }
        public List<Product> LatestProducts { get; set; }
    }
}