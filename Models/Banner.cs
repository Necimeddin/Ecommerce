using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Yeni_Porto_Demo.Models
{
    public class Banner
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        [StringLength(150)]
        public string SubTitle { get; set; }

        [StringLength(100)]
        public string Discount { get; set; }

        public string Image { get; set; }

        public string ButtonText { get; set; }
        public string ButtonLink { get; set; }

        [NotMapped]
        public IFormFile Photo { get; set; }
    }
}