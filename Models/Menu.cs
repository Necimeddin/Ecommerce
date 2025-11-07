using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Yeni_Porto_Demo.Models
{
    public class Menu
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; }       // Məs: "All Sliders"

        [StringLength(200)]
        public string Url { get; set; }         // Məs: "/Admin/Slider/Index"

        [StringLength(100)]
        public string Icon { get; set; }        // FontAwesome icon optional: "fa fa-image"

        [StringLength(100)]
        public string PermissionKey { get; set; }  // Məs: "Slider.Index"

        public int? ParentId { get; set; }       // Alt menyular üçün
        public Menu Parent { get; set; }
        public ICollection<Menu> Children { get; set; }
    }
}