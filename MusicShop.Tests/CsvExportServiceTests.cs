using System;
using System.Collections.Generic;
using MusicShop.Models;
using MusicShop.Services;
using Xunit;
using System.IO;

namespace MusicShop.Tests;

public class CsvExportServiceTests
{
    [Fact]
    public void ExportPurchases_CreatesFileWithHeaderAndData()
    {
        var tempFile = Path.Combine(Path.GetTempFileName(), $"test_{Guid.NewGuid()}.csv");
        var service = new CsvExportService();
        var purchases = new List<Purchase>
        {
            new Purchase
            {
                PurchaseAt = new DateTime(2025, 1, 15, 10, 30, 0),
                Amount = 15000,
                ReceiptNumber = "CHK-001",
                Instrument = new Instrument
                {
                    Name = "Гитара",
                    Category = "Струнные"
                }
            }

        };

        try
        {
            service.ExportPurchases(tempFile, purchases);

            Assert.True(File.Exists(tempFile));
            var content = File.ReadAllText(tempFile);
            Assert.Contains("Дата;Инструмент;Категория;Сумма;Чек", content);
            Assert.Contains("Гитара", content);
            Assert.Contains("CHK-001", content);
            Assert.Contains("15000", content);
        }

        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile); 
        }
    }
}
