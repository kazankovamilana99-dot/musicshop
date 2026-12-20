using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusicShop.Data;
using MusicShop.Models;
using MusicShop.Services;

namespace MusicShop.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly AppDbContext _db;
    private readonly AuthService _auth;
    private readonly AudioService _audio;
    private readonly CsvExportService _csv;

    [ObservableProperty] private ObservableObject? _currentViewModel;
    [ObservableProperty] private User? _currentUser;

    public MainViewModel(AppDbContext db, AuthService auth, AudioService audio, CsvExportService csv)
    {
        _db = db;
        _auth = auth;
        _audio = audio;
        _csv = csv;

        ShowLogin();
    }

    [RelayCommand]
     private void ShowLogin()
    {
        var vm = new LoginViewModel(_auth);
        vm.LoggedIn += OnUserLoggedIn;
        CurrentViewModel = vm;
    }

    [RelayCommand]
    private void ShowRegistration()
    {
        var vm = new RegistrationViewModel(_auth);
        vm.Registered += OnUserLoggedIn;
        CurrentViewModel = vm;
    }

    private void OnUserLoggedIn(User user)
    {
        CurrentUser = user;
        ShowCatalog();
    }

    [RelayCommand]
    private void ShowCatalog()
    {
        var vm = new CatalogViewModel(_db, _audio);
        vm.BuyRequested += OnBuyRequested;
        _ = vm.LoadAsync();
        CurrentViewModel = vm;
    }

    private void OnBuyRequested(Instrument instrument)
    {
        if (CurrentUser == null) return;
        var vm = new PurchaseViewModel(_db, CurrentUser.Id);
        vm.SetInstrument(instrument);
        vm.PurchaseCompleted += () =>
        {
            ShowHistory();
        };
        CurrentViewModel = vm;
    }

    [RelayCommand]
    private void ShowHistory()
    {
        if (CurrentUser == null) return;    
        var vm = new HistoryViewModel(_db, _csv, CurrentUser.Id);
        _ = vm.LoadAsync();
        CurrentViewModel = vm;
    }

    [RelayCommand]
    private void ShowProfile()
    {
        if (CurrentViewModel == null) return;
        var vm = new ProfileViewModel();
        vm.SetUser(CurrentUser);
        CurrentViewModel = vm;
    }

    [RelayCommand]
    private void Logout()
    {
        CurrentUser = null;
        ShowLogin();
    }

}
