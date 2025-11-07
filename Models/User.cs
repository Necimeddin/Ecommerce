using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Yeni_Porto_Demo.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Username { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required, StringLength(100)]
        public string Password { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<UserRole> UserRoles { get; set; }
    }
}