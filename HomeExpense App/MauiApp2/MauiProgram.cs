using CommunityToolkit.Maui;
using MauiApp2.Common;
using MauiApp2.Interfaces;
using MauiApp2.ViewModels;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;

namespace MauiApp2
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                }).ConfigureSyncfusionCore();
            builder.UseMauiApp<App>().UseMauiCommunityToolkit();
            builder.Services.AddHttpClient<IFireStoreService, FireStoreService>();
            builder.Services.AddSingleton<IConnectivityService, ConnectivityService>();
            builder.Services.AddTransient<ExpenseGridVM>();
            builder.Services.AddTransient<ExpenseEntryVM>();
            builder.Services.AddTransient<CategoryVM>();
            builder.Services.AddTransient<DashboardVM>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<ExpensesGrid>();
            builder.Services.AddTransient<EntryPage>();
            builder.Services.AddTransient<CategoryPage>();
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Mzk0NzA4MUAzMzMwMmUzMDJlMzAzYjMzMzAzYmpMKytiTWpFMVpBRWV3emVBS3NERkp5d1VzSyt2V0NVa1BBdzFTWHFGWWM9");

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
