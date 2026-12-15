using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicShop.Models;
using System.IO;
using System.Globalization;

namespace MusicShop.Services
{
    public class CsvExportService
    {
        public void ExportPurchases(string filePath, IEnumerable<Purchase> purchases)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Дата;Инструмент;Категория;Сумма;Чек");

            foreach (var p in purchases)
            {
                sb.AppendLine(string.Join(';',
                    p.PurchaseAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    p.Instrument?.Name ?? "-",
                    p.Instrument?.Category ?? "-",
                    p.Amount.ToString(CultureInfo.InvariantCulture),
                    p.ReceiptNumber));
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }
    }
}
