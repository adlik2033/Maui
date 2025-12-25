using Maui.ViewModels;

namespace Maui.Views
{
    public partial class ItemsPage : ContentPage
    {
        public ItemsPage(ItemsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is ItemsViewModel viewModel)
            {
                viewModel.LoadItemsCommand.Execute(null);  // ← LoadItemsCommand
            }
        }
    }
}