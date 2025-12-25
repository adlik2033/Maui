using Maui.ViewModels;

namespace Maui.Views
{
    public partial class OrdersPage : ContentPage
    {
        public OrdersPage(OrdersViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is OrdersViewModel viewModel)
            {
                viewModel.LoadOrdersCommand.Execute(null);  // ← LoadOrdersCommand
            }
        }
    }
}