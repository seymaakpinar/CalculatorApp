using Microsoft.Extensions.Logging;
using CalculatorApp.ViewModels;
using CalculatorApp.Views;

namespace CalculatorApp;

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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // ViewModels kayıt
        builder.Services.AddSingleton<CalculatorViewModel>();
        builder.Services.AddSingleton<ScientificCalculatorViewModel>();

        // Calculator Pages kayıt
        builder.Services.AddSingleton<StandardCalculatorPage>();
        builder.Services.AddSingleton<ScientificCalculatorPage>();
        builder.Services.AddTransient<GraphingPage>();
        builder.Services.AddTransient<ProgrammerPage>();
        builder.Services.AddTransient<DateCalculationPage>();

        // Converter Pages kayıt
        builder.Services.AddTransient<CurrencyConverterPage>();
        builder.Services.AddTransient<VolumeConverterPage>();

        return builder.Build();
    }
}