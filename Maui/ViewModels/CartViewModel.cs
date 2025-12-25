using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Maui.Models;
using Maui.Services;

namespace Maui.ViewModels
{
    public partial class CartViewModel : BaseViewModel
    {
        private List<Item> _cartItems = new();
        public List<Item> CartItems
        {
            get => _cartItems;
            set => SetProperty(ref _cartItems, value);
        }

        private decimal _subtotal;
        public decimal Subtotal
        {
            get => _subtotal;
            set => SetProperty(ref _subtotal, value);
        }

        private decimal _total;
        public decimal Total
        {
            get => _total;
            set => SetProperty(ref _total, value);
        }

        private readonly CartService _cartService;

        public CartViewModel(ApiService apiService, AuthService authService, CartService cartService)
            : base(apiService, authService)
        {
            _cartService = cartService;
            Title = "Корзина";
            LoadCartItems();
        }

        [RelayCommand]
        private void RemoveItem(Item item)
        {
            _cartService.RemoveFromCart(item);
            LoadCartItems();
        }

        [RelayCommand]
        private async Task CreateOrder()
        {
            if (!CartItems.Any())
            {
                await Shell.Current.DisplayAlert("Ошибка", "Корзина пуста", "OK");
                return;
            }

            IsBusy = true;

            try
            {
                var request = new CreateOrderRequest
                {
                    ItemIds = CartItems.Select(i => i.Id).ToList(),
                    CouponIds = new List<int>()
                };

                var response = await _apiService.PostAsync<CreateOrderRequest, Order>("order", request);

                if (response.Success && response.Data != null)
                {
                    _cartService.ClearCart();
                    LoadCartItems();

                    await Shell.Current.DisplayAlert("Успех", $"Заказ #{response.Data.OrderNumber} создан", "OK");
                    await Shell.Current.GoToAsync($"//{nameof(Views.OrdersPage)}");
                }
                else
                {
                    ShowError(response.Message);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void LoadCartItems()
        {
            CartItems = _cartService.CartItems.ToList();
            Subtotal = _cartService.CartTotal;
            Total = Subtotal;
        }
    }
}