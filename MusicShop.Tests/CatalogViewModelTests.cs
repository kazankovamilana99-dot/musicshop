using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MusicShop.Models;
using MusicShop.Services;
using MusicShop.ViewModels;
using Xunit;

namespace MusicShop.Tests;

public class CatalogViewModelTests
{
    private static async Task<(TestDbContextFactory factory, MusicShop.Data.AppDbContext db)> Setup()
    {
        var factory = new TestDbContextFactory();
        var db = factory.CreateContext();

        db.Instruments.AddRange(
            new Instrument
            {
                Id = 1001,
                Name = "Гитара",
                Category = "Струнные",
                Price = 15000,
                Stock = 5,
                Description = "",
                ImagePath = "",
                AudioPath = ""
            },
        new Instrument
        {
            Id = 1002,
            Name = "Пианино",
            Category = "Клавишные",
            Price = 55000,
            Stock = 2,
            Description = "",
            ImagePath = "",
            AudioPath = ""
        },
        new Instrument
        {
            Id = 1003,
            Name = "Саксафон",
            Category = "Духовые",
            Price = 32000,
            Stock = 5,
            Description = "",
            ImagePath = "",
            AudioPath = ""
        });
        await db.SaveChangesAsync();
        return (factory, db);
    }

    [Fact]
    public async Task LoadAsync_NoFilter_ReturnsAllInstruments()
    {
        var (factory, db) = await Setup();
        using var _ = factory;

        var vm = new CatalogViewModel(db, new AudioService());
        await vm.LoadCommand.ExecuteAsync(null);

        Assert.Equal(8, vm.Instruments.Count);
    }

    [Fact]
    public async Task LoadAsync_CategoryFilter_ReturnsOnlyMatching()
    {
        var (factory, db) = await Setup();
        using var _ = factory;

        var vm = new CatalogViewModel(db, new AudioService());
        vm.SelectedCategory = "Струнные";
        await vm.LoadCommand.ExecuteAsync(null);

        Assert.Equal(3, vm.Instruments.Count);
        Assert.Contains(vm.Instruments, i => i.Name == "Гитара");
    }

    [Fact]
    public async Task LoadAsync_SearchText_ReturnMatchingByName()
    {
        var (factory, db) = await Setup();
        using var _ = factory;

        var vm = new CatalogViewModel(db, new AudioService());
        vm.SearchText = "Пиан";
        await vm.LoadCommand.ExecuteAsync(null);

        Assert.Equal(2, vm.Instruments.Count);
        Assert.Contains(vm.Instruments, i => i.Name == "Пианино");
    }

    [Fact]
    public void Buy_StockGreaterThanZero_RaisesEvent()
    {
        var factory = new TestDbContextFactory();
        using var _ = factory;
        var db = factory.CreateContext();

        var instrument = new Instrument
        {
            Id = 1,
            Name = "Гитара",
            Category = "Струнные",
            Price = 15000,
            Stock = 3,
            Description = "",
            ImagePath = "",
            AudioPath = ""
        };

        var vm = new CatalogViewModel(db, new AudioService());
        Instrument? received = null;
        vm.BuyRequested += i => received = i;

        vm.BuyCommand.Execute(instrument);

        Assert.NotNull(received);
        Assert.Equal(1, received!.Id);
    }

    [Fact]
    public void Buy_StockZero_SetsErrorAndDoesNotRaisesEvent()
    {
        var factory = new TestDbContextFactory();
        using var _ = factory;
        var db = factory.CreateContext();

        var instrument = new Instrument
        {
            Id = 1,
            Name = "Гитара",
            Category = "Струнные",
            Price = 15000,
            Stock = 0,
            Description = "",
            ImagePath = "",
            AudioPath = ""
        };

        var vm = new CatalogViewModel(db, new AudioService());
        Instrument? received = null;
        vm.BuyRequested += i => received = i;

        vm.BuyCommand.Execute(instrument);

        Assert.Null(received);
        Assert.False(string.IsNullOrWhiteSpace(vm.Status));
        Assert.Contains("склад", vm.Status, StringComparison.OrdinalIgnoreCase);
    }

}
