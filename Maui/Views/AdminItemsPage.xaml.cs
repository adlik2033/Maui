using Maui.ViewModels.Admin;

namespace Maui.Views.Admin
{
    public partial class AdminItemsPage : ContentPage
    {
        public AdminItemsPage(AdminItemsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}