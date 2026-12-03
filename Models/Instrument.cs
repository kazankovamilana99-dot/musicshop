using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace MusicShop.Models
{
    public class Instrument
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(50)]
        public string Category { get; set; } = string.Empty ;
        public decimal Price { get; set; }
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
        public int Stock {  get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string AudioPath { get; set; } = string.Empty;

    }
}
