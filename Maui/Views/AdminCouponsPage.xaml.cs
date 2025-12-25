using Maui.ViewModels.Admin;

namespace Maui.Views.Admin
{
    public partial class AdminCouponsPage : ContentPage
    {
        public AdminCouponsPage(AdminCouponsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}