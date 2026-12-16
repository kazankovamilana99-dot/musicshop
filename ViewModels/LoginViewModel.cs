using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusicShop.Models;
using MusicShop.Services;

namespace MusicShop.ViewModels;


public partial class LoginViewModel : BaseViewModel
{
    private readonly AuthService _auth;

    [ObservableProperty] private string _login = string.Empty;
    [ObservableProperty] private string _password = string.Empty;

    public event Action<User>? LoggedIn;

    public LoginViewModel(AuthService auth) 
    { 
        _auth = auth;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        var (ok, msg, user) = await _auth.LoginAsync(Login, Password);

        Status = msg;

        if (ok && user != null)
        {
            Login = string.Empty;
            Password = string.Empty;
            LoggedIn?.Invoke(user);
        }
    }
}
