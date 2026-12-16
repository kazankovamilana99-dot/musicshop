using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MusicShop.Models;
using MusicShop.Services;

namespace MusicShop.ViewModels
{
    public partial class RegistrationViewModel : BaseViewModel
    {
        private readonly AuthService _auth;

        [ObservableProperty] private string _login = string.Empty;
        [ObservableProperty] private string _password = string.Empty;
        [ObservableProperty] private string _fullName = string.Empty;
        [ObservableProperty] private string _email = string.Empty;

        public event Action<User>? Registered;


        public RegistrationViewModel(AuthService auth)
        {
            _auth = auth;
        }

        [RelayCommand]
        private async Task RegisterAsync()
        {
            var (ok, msg, user) = await _auth.RegisterAsync(Login, Password, FullName, Email);
            Status = msg;

            if (ok && user != null)
            {
                Login = string.Empty;
                Password = string.Empty;
                FullName = string.Empty;
                Email = string.Empty;

                Registered?.Invoke(user);
            }
        }
    }
}
