using Maui.ViewModels;

namespace Maui.Views
{
    public partial class CategoriesPage : ContentPage
    {
        public CategoriesPage(CategoriesViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is CategoriesViewModel viewModel)
            {
                viewModel.LoadCategoriesCommand.Execute(null);  // ← LoadCategoriesCommand
            }
        }
    }
}