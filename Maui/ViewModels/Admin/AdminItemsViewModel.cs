using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Maui.Services;

namespace Maui.ViewModels.Admin
{
    public partial class AdminItemsViewModel : BaseViewModel
    {
        public AdminItemsViewModel(ApiService apiService, AuthService authService)
            : base(apiService, authService)
        {
            Title = "Управление товарами";
        }
    }
}