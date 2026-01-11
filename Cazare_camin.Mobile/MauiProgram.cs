using Cazare_camin.Mobile.Services;
using Cazare_camin.Mobile.ViewModels;
using Cazare_camin.Mobile.Views;
using Microsoft.Extensions.Logging;

namespace Cazare_camin.Mobile;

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

        // Register Services
        builder.Services.AddSingleton<ApiService>();

        // Register ViewModels
        builder.Services.AddSingleton<LoginViewModel>();
        builder.Services.AddSingleton<HomeViewModel>();
        builder.Services.AddSingleton<StudentiViewModel>();

        builder.Services.AddTransient<StudentDetailViewModel>();
        builder.Services.AddSingleton<CamineViewModel>();
        builder.Services.AddTransient<CaminDetailViewModel>();
        builder.Services.AddSingleton<CamereViewModel>();
        builder.Services.AddTransient<CameraDetailViewModel>();
        builder.Services.AddSingleton<AplicariViewModel>();
        builder.Services.AddTransient<AplicareDetailViewModel>();
        builder.Services.AddSingleton<AlocariViewModel>();
        builder.Services.AddTransient<AlocareDetailViewModel>();
        builder.Services.AddSingleton<PlatiViewModel>();
        builder.Services.AddTransient<PlataDetailViewModel>();

        // Register Pages
        builder.Services.AddSingleton<LoginPage>();
        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddSingleton<StudentiPage>();

        builder.Services.AddTransient<StudentDetailPage>();
        builder.Services.AddSingleton<CaminePage>();
        builder.Services.AddTransient<CaminDetailPage>();
        builder.Services.AddSingleton<CamerePage>();
        builder.Services.AddTransient<CameraDetailPage>();
        builder.Services.AddSingleton<AplicariPage>();
        builder.Services.AddTransient<AplicareDetailPage>();
        builder.Services.AddSingleton<AlocariPage>();
        builder.Services.AddTransient<AlocareDetailPage>();
        builder.Services.AddSingleton<PlatiPage>();
        builder.Services.AddTransient<PlataDetailPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
