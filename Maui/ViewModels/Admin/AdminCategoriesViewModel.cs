using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Maui.Services;

namespace Maui.ViewModels.Admin
{
    public partial class AdminCategoriesViewModel : BaseViewModel
    {
        public AdminCategoriesViewModel(ApiService apiService, AuthService authService)
            : base(apiService, authService)
        {
            Title = "Управление категориями";
        }
    }
}