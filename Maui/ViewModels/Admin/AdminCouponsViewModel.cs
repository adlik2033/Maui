using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Maui.Services;

namespace Maui.ViewModels.Admin
{
    public partial class AdminCouponsViewModel : BaseViewModel
    {
        public AdminCouponsViewModel(ApiService apiService, AuthService authService)
            : base(apiService, authService)
        {
            Title = "Управление купонами";
        }
    }
}