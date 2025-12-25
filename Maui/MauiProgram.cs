using CommunityToolkit.Maui;
using Maui.Services;
using Maui.ViewModels;
using Maui.ViewModels.Admin;
using Maui.Views;
using Maui.Views.Admin;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Debug; // ДОБАВЬТЕ ЭТОТ USING

namespace Maui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Регистрация сервисов
            builder.Services.AddSingleton<ApiService>();
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<CartService>();

            // Регистрация ViewModels
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<ItemsViewModel>();
            builder.Services.AddTransient<CategoriesViewModel>();
            builder.Services.AddTransient<OrdersViewModel>();
            builder.Services.AddTransient<CartViewModel>();
            builder.Services.AddTransient<AdminItemsViewModel>();
            builder.Services.AddTransient<AdminCategoriesViewModel>();
            builder.Services.AddTransient<AdminCouponsViewModel>();

            // Регистрация Pages
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<ItemsPage>();
            builder.Services.AddTransient<CategoriesPage>();
            builder.Services.AddTransient<OrdersPage>();
            builder.Services.AddTransient<CartPage>();
            builder.Services.AddTransient<AdminItemsPage>();
            builder.Services.AddTransient<AdminCategoriesPage>();
            builder.Services.AddTransient<AdminCouponsPage>();

            // Регистрация AppShell
            builder.Services.AddTransient<AppShell>();

#if DEBUG
            builder.Logging.AddDebug(); // Теперь это будет работать
#endif

            return builder.Build();
        }
    }
}