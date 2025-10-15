using CalculatorApp.ViewModels;

namespace CalculatorApp.Views;

public partial class StandardCalculatorPage : ContentPage
{
    public StandardCalculatorPage(CalculatorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}