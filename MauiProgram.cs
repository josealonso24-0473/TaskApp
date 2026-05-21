using Microsoft.Extensions.Logging;
using TaskApp.Services;
using TaskApp.ViewModels;
using TaskApp.Views;

namespace TaskApp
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
                });

            // ── Services (Singleton) ─────────────────────────
            builder.Services.AddSingleton<DatabaseService>();

            // ── ViewModels (Transient = new instance per page) ─
            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<TaskDetailViewModel>();

            // ── Views (Transient) ────────────────────────────
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<TaskDetailPage>();

            // ── Shell ────────────────────────────────────────
            builder.Services.AddSingleton<AppShell>();

#if DEBUG
            // builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
