using System;
using System.ComponentModel.DataAnnotations;

namespace Yeni_Porto_Demo.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(1000)]
        public string Comment { get; set; }

        [Range(0, 100)]
        public double Rating { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public string Image { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
