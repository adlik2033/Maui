using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Maui.Services;

namespace Maui.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private string _login = string.Empty;
        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        private bool _isRegisterMode;
        public bool IsRegisterMode
        {
            get => _isRegisterMode;
            set => SetProperty(ref _isRegisterMode, value);
        }

        public LoginViewModel(ApiService apiService, AuthService authService)
            : base(apiService, authService)
        {
            Title = "Вход в систему";
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(Login))
            {
                ShowError("Введите логин");
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ShowError("Введите пароль");
                return;
            }

            IsBusy = true;
            ClearError();

            try
            {
                var response = await _authService.LoginAsync(Login, Password);

                if (response.Success)
                {
                    await Shell.Current.GoToAsync($"//{nameof(Views.ItemsPage)}");
                }
                else
                {
                    ShowError(response.Message);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task RegisterAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(Login))
            {
                ShowError("Введите логин");
                return;
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                ShowError("Введите email");
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ShowError("Введите пароль");
                return;
            }

            IsBusy = true;
            ClearError();

            try
            {
                var response = await _authService.RegisterAsync(Login, Email, Password);

                if (response.Success)
                {
                    await Shell.Current.DisplayAlert("Успех", "Регистрация успешна", "OK");
                    IsRegisterMode = false;
                }
                else
                {
                    ShowError(response.Message);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void ToggleMode()
        {
            IsRegisterMode = !IsRegisterMode;
            Title = IsRegisterMode ? "Регистрация" : "Вход в систему";
            ClearError();
        }
    }
}