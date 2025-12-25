using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Maui.Models;
using Maui.Services;

namespace Maui.ViewModels
{
    public partial class OrdersViewModel : BaseViewModel  // ← добавьте partial
    {
        private List<Order> _ordersList = new();
        public List<Order> OrdersList
        {
            get => _ordersList;
            set => SetProperty(ref _ordersList, value);
        }

        private bool _showCanceledOrdersFlag;
        public bool ShowCanceledOrdersFlag
        {
            get => _showCanceledOrdersFlag;
            set
            {
                if (SetProperty(ref _showCanceledOrdersFlag, value))
                {
                    LoadOrdersCommand.Execute(null);  // ← Исправлено
                }
            }
        }

        public OrdersViewModel(ApiService apiService, AuthService authService)
            : base(apiService, authService)
        {
            Title = "Мои заказы";
        }

        [RelayCommand]
        private async Task LoadOrders()  // ← Изменил название на LoadOrders
        {
            if (IsBusy) return;

            IsBusy = true;
            ClearError();

            try
            {
                var response = await _apiService.GetAsync<List<Order>>("order/user/my-orders");

                if (response.Success && response.Data != null)
                {
                    var orders = response.Data;

                    if (!ShowCanceledOrdersFlag)
                    {
                        orders = orders.Where(o => o.Status != "Отменен").ToList();
                    }

                    OrdersList = orders;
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