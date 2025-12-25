using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Maui.Services;

namespace Maui.ViewModels
{
    public partial class BaseViewModel : ObservableObject  // ← добавьте partial
    {
        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private string _title = string.Empty;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        private bool _hasError;
        public bool HasError
        {
            get => _hasError;
            set => SetProperty(ref _hasError, value);
        }

        public bool IsNotBusy => !IsBusy;

        protected readonly ApiService _apiService;
        protected readonly AuthService _authService;

        public BaseViewModel(ApiService apiService, AuthService authService)
        {
            _apiService = apiService;
            _authService = authService;
        }

        // Убрал команду Refresh, так как она не используется
        protected void ShowError(string message)
        {
            ErrorMessage = message;
            HasError = true;
        }

        protected void ClearError()
        {
            ErrorMessage = string.Empty;
            HasError = false;
        }
    }
}