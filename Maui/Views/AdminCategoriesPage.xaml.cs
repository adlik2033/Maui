using Maui.ViewModels.Admin;

namespace Maui.Views.Admin
{
    public partial class AdminCategoriesPage : ContentPage
    {
        public AdminCategoriesPage(AdminCategoriesViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}