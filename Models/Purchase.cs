using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicShop.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public User? User { get; set; }

        public int InstrumentId { get; set; }
        public Instrument? Instrument { get; set; }
        public decimal Amount { get; set; }
        public DateTime PurchaseAt { get; set; } = DateTime.Now;
        public string ReceiptNumber { get; set; } = string.Empty;
    }
}
