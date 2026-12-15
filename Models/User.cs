using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace MusicShop.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Login { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty ;
        [Required, MaxLength(100)]
        public string Email {  get; set; } = string.Empty;
        public DateTime RegisteredAt { get; set; } = DateTime.Now;
        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    }
}
