namespace CalculatorApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Route kayıtları - Calculator
        Routing.RegisterRoute(nameof(Views.StandardCalculatorPage), typeof(Views.StandardCalculatorPage));
        Routing.RegisterRoute(nameof(Views.ScientificCalculatorPage), typeof(Views.ScientificCalculatorPage));
        Routing.RegisterRoute(nameof(Views.GraphingPage), typeof(Views.GraphingPage));
        Routing.RegisterRoute(nameof(Views.ProgrammerPage), typeof(Views.ProgrammerPage));
        Routing.RegisterRoute(nameof(Views.DateCalculationPage), typeof(Views.DateCalculationPage));

        // Route kayıtları - Converter
        Routing.RegisterRoute(nameof(Views.CurrencyConverterPage), typeof(Views.CurrencyConverterPage));
        Routing.RegisterRoute(nameof(Views.VolumeConverterPage), typeof(Views.VolumeConverterPage));
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Settings", "Ayarlar sayfası yakında eklenecek!", "Tamam");
    }
}