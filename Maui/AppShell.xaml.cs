using Maui.Services;

namespace Maui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            UpdateMenuVisibility();
        }

        private void UpdateMenuVisibility()
        {
            // Скрываем админские страницы если пользователь не админ/менеджер
            var adminItems = this.FindByName<ShellContent>("AdminItemsPage");
            var adminCategories = this.FindByName<ShellContent>("AdminCategoriesPage");
            var adminCoupons = this.FindByName<ShellContent>("AdminCouponsPage");

            if (adminItems != null) adminItems.IsVisible = PreferencesService.IsManager;
            if (adminCategories != null) adminCategories.IsVisible = PreferencesService.IsManager;
            if (adminCoupons != null) adminCoupons.IsVisible = PreferencesService.IsAdmin;
        }
    }
}