using Maui.Services;
using Maui.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Maui
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            InitializeComponent();

            // Устанавливаем базовый URL API
            if (string.IsNullOrEmpty(Services.PreferencesService.ApiBaseUrl))
            {
                Services.PreferencesService.ApiBaseUrl = "https://localhost:7243/api";
            }

            // Проверяем авторизацию
            if (Services.PreferencesService.IsLoggedIn)
            {
                MainPage = _serviceProvider.GetRequiredService<AppShell>();
            }
            else
            {
                MainPage = _serviceProvider.GetRequiredService<LoginPage>();
            }
        }
    }
}