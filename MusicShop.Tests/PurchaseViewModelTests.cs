using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicShop.Models;
using MusicShop.ViewModels;
using Xunit;


namespace MusicShop.Tests;

public class PurchaseViewModelTests
{
    private static async Task<(TestDbContextFactory factory, MusicShop.Data.AppDbContext db, Instrument instrument)> SetupWithStock(int stock = 5)
    {
        var factory = new TestDbContextFactory();
        var db = factory.CreateContext();

        var user = new User
        {
            Id = 1001,
            Login = "test",
            PasswordHash = "x",
            FullName = "Тест",
            Email = "t@t.t"
        };

        var instrument = new Instrument
        {
            Id = 1001,
            Name = "Гитара",
            Category = "Струнные",
            Price = 1500,
            Stock = stock,
            Description = "Тест",
            ImagePath = "",
            AudioPath = ""
        };

        db.Users.Add(user);
        db.Instruments.Add(instrument);
        await db.SaveChangesAsync();    
         return (factory, db, instrument);
    }

    [Fact]
    public async Task ConfirmAsync_AmountLessThanPrice_SetsInsufficientStatus()
    {
        var (factory, db, instrument) = await SetupWithStock();
        using var _ = factory;

        var vm = new PurchaseViewModel(db, userId: 1001);
        vm.SetInstrument(instrument);
        vm.PaymentAmount = "1000";

        await vm.ConfirmCommand.ExecuteAsync(null);

        Assert.Contains("Недостаточно средств", vm.Status);
        Assert.Empty(db.Purchases);
    }

    [Fact]
    public async Task ConfirmAsync_NonNumericAmount_SetsErrorStatus()
    {
        var (factory, db, instrument) = await SetupWithStock();
        using var _ = factory;

        var vm = new PurchaseViewModel(db, userId: 1001);
        vm.SetInstrument(instrument);
        vm.PaymentAmount = "abc";

        await vm.ConfirmCommand.ExecuteAsync(null);

        Assert.Contains("корректную", vm.Status);
        Assert.Empty(db.Purchases);
    }

    [Fact]
    public async Task ConfirmAsync_ZeroStock_SetErrorStatus()
    {
        var (factory, db, instrument) = await SetupWithStock(stock: 0);
        using var _ = factory;

        var vm = new PurchaseViewModel(db, userId: 1001);
        vm.SetInstrument(instrument);
        vm.PaymentAmount = "15000";

        await vm.ConfirmCommand.ExecuteAsync(null);

        Assert.Contains("складе",vm.Status);
        Assert.Empty(db.Purchases);
    }

    [Fact]
    public async Task ConfirmAsync_ValidPurchaseAndReducesStock()
    {
        var (factory, db, instrument) = await SetupWithStock(stock: 5);
        using var _ = factory;

        var vm = new PurchaseViewModel(db, userId: 1001);
        vm.SetInstrument(instrument);
        vm.PaymentAmount = "20000";

        await vm.ConfirmCommand.ExecuteAsync(null);

        Assert.Equal(4, instrument.Stock);
        Assert.Single(db.Purchases);
        Assert.Contains("CHK-", vm.ReceiptText);
        Assert.Equal("Покупка совершена", vm.Status);
    }
}
