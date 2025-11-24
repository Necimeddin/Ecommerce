using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Yeni_Porto_Demo.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; }
        [StringLength(255)]
        //public string Description { get; set; }
        [JsonIgnore]
        public ICollection<Product> Products { get; set; }
    }
}