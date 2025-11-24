using System;

namespace Yeni_Porto_Demo.ViewModels
{
    public class ReviewVM
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Comment { get; set; }
        public double Rating { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string Image { get; set; }
        public int ProductId { get; set; }
    }
}