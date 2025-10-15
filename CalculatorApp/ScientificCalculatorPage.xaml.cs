using CalculatorApp.ViewModels;

namespace CalculatorApp.Views;

public partial class ScientificCalculatorPage : ContentPage
{
    public ScientificCalculatorPage(ScientificCalculatorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}