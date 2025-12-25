using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Maui.Models;
using Maui.Services;

namespace Maui.ViewModels
{
    public partial class CategoriesViewModel : BaseViewModel  // ← добавьте partial
    {
        private List<Category> _categoriesList = new();
        public List<Category> CategoriesList
        {
            get => _categoriesList;
            set => SetProperty(ref _categoriesList, value);
        }

        public CategoriesViewModel(ApiService apiService, AuthService authService)
            : base(apiService, authService)
        {
            Title = "Категории";
        }

        [RelayCommand]
        private async Task LoadCategories()  // ← Изменил название на LoadCategories
        {
            if (IsBusy) return;

            IsBusy = true;
            ClearError();

            try
            {
                var response = await _apiService.GetAsync<List<Category>>("categories");

                if (response.Success && response.Data != null)
                {
                    CategoriesList = response.Data;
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