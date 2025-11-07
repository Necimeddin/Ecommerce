using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Yeni_Porto_Demo.Models
{
    public class Slider
    {
        public int Id { get; set; }
        [Required]
        public string TrendWord { get; set; }
        [Required]
        public string DisCount { get; set; }
        [Required]
        public int Price { get; set; }
        public string Image { get; set; }
        [NotMapped]
        public IFormFile Photo { get; set; }
    }
}