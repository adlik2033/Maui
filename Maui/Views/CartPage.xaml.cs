using Maui.ViewModels;

namespace Maui.Views
{
    public partial class CartPage : ContentPage
    {
        public CartPage(CartViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is CartViewModel viewModel)
            {
                // Обновляем корзину при появлении страницы
                viewModel.LoadCartItems();
            }
        }
    }
}