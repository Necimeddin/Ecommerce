using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Yeni_Porto_Demo.Models
{
    public class Permission
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }   // məsələn: "All Slider"
        [StringLength(100)]
        public string Key { get; set; }    // məsələn: "Slider.Index"
        public ICollection<RolePermission> RolePermissions { get; set; }
    }
}