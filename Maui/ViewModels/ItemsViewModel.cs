using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Maui.Models;
using Maui.Services;

namespace Maui.ViewModels
{
    public partial class ItemsViewModel : BaseViewModel  // ← добавьте partial
    {
        private List<Item> _itemsList = new();
        public List<Item> ItemsList
        {
            get => _itemsList;
            set => SetProperty(ref _itemsList, value);
        }

        private int _cartItemCount;
        public int CartItemCount
        {
            get => _cartItemCount;
            set => SetProperty(ref _cartItemCount, value);
        }

        private readonly CartService _cartService;

        public ItemsViewModel(ApiService apiService, AuthService authService, CartService cartService)
            : base(apiService, authService)
        {
            _cartService = cartService;
            Title = "Товары";
            UpdateCartInfo();
        }

        [RelayCommand]
        private async Task AddItemToCart(Item item)
        {
            if (item == null) return;

            _cartService.AddToCart(item);
            UpdateCartInfo();

            await Shell.Current.DisplayAlert("Успех", $"{item.Name} добавлен в корзину", "OK");
        }

        [RelayCommand]
        private async Task NavigateToCart()
        {
            if (_cartService.CartCount > 0)
            {
                await Shell.Current.GoToAsync(nameof(Views.CartPage));
            }
            else
            {
                await Shell.Current.DisplayAlert("Корзина пуста", "Добавьте товары в корзину", "OK");
            }
        }

        private void UpdateCartInfo()
        {
            CartItemCount = _cartService.CartCount;
        }

        [RelayCommand]
        private async Task LoadItems()  // ← Изменил название на LoadItems
        {
            if (IsBusy) return;

            IsBusy = true;
            ClearError();

            try
            {
                var response = await _apiService.GetAsync<List<Item>>("items");

                if (response.Success && response.Data != null)
                {
                    ItemsList = response.Data;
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
    }
}