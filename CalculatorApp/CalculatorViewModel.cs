using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CalculatorApp.ViewModels;

public class CalculatorViewModel : INotifyPropertyChanged
{
    private string _display = "0";
    private double _firstNumber = 0;
    private string _operation = "";
    private bool _isNewEntry = true;

    public string Display
    {
        get => _display;
        set
        {
            _display = value;
            OnPropertyChanged();
        }
    }

    public ICommand NumberCommand { get; }
    public ICommand OperatorCommand { get; }
    public ICommand EqualsCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand ClearEntryCommand { get; }
    public ICommand BackspaceCommand { get; }
    public ICommand DecimalCommand { get; }
    public ICommand PlusMinusCommand { get; }

    public CalculatorViewModel()
    {
        NumberCommand = new Command<string>(NumberPressed);
        OperatorCommand = new Command<string>(OperatorPressed);
        EqualsCommand = new Command(CalculateResult);
        ClearCommand = new Command(Clear);
        ClearEntryCommand = new Command(ClearEntry);
        BackspaceCommand = new Command(Backspace);
        DecimalCommand = new Command(AddDecimal);
        PlusMinusCommand = new Command(PlusMinus);
    }

    private void NumberPressed(string number)
    {
        if (_isNewEntry)
        {
            Display = number;
            _isNewEntry = false;
        }
        else
        {
            if (Display == "0")
                Display = number;
            else
                Display += number;
        }
    }

    private void OperatorPressed(string op)
    {
        if (!string.IsNullOrEmpty(_operation) && !_isNewEntry)
        {
            CalculateResult();
        }

        _firstNumber = ParseDisplay(Display);
        _operation = op;
        _isNewEntry = true;
    }

    private void CalculateResult()
    {
        if (string.IsNullOrEmpty(_operation)) return;

        try
        {
            double secondNumber = ParseDisplay(Display);
            double result = 0;

            switch (_operation)
            {
                case "+":
                    result = _firstNumber + secondNumber;
                    break;
                case "-":
                case "−":
                    result = _firstNumber - secondNumber;
                    break;
                case "×":
                case "*":
                    result = _firstNumber * secondNumber;
                    break;
                case "÷":
                case "/":
                    if (secondNumber == 0)
                    {
                        Display = "Sıfıra bölünemez";
                        _operation = "";
                        _isNewEntry = true;
                        return;
                    }
                    result = _firstNumber / secondNumber;
                    break;
            }

            Display = FormatResult(result);
            _operation = "";
            _isNewEntry = true;
        }
        catch (Exception)
        {
            Display = "Hata";
            _operation = "";
            _isNewEntry = true;
        }
    }

    private void Clear()
    {
        Display = "0";
        _firstNumber = 0;
        _operation = "";
        _isNewEntry = true;
    }

    private void ClearEntry()
    {
        Display = "0";
        _isNewEntry = true;
    }

    private void Backspace()
    {
        if (Display.Length > 1 && Display != "0")
            Display = Display.Substring(0, Display.Length - 1);
        else
            Display = "0";
    }

    private void AddDecimal()
    {
        if (_isNewEntry)
        {
            Display = "0,";
            _isNewEntry = false;
        }
        else if (!Display.Contains(","))
        {
            Display += ",";
        }
    }

    private void PlusMinus()
    {
        if (Display != "0")
        {
            if (Display.StartsWith("-"))
                Display = Display.Substring(1);
            else
                Display = "-" + Display;
        }
    }

    private double ParseDisplay(string display)
    {
        string cleaned = display.Replace(",", ".");
        if (double.TryParse(cleaned, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out double result))
            return result;
        return 0;
    }

    private string FormatResult(double value)
    {
        if (double.IsInfinity(value) || double.IsNaN(value))
            return "Hata";

        string result = value.ToString("G15", System.Globalization.CultureInfo.InvariantCulture);
        result = result.Replace(".", ",");
        return result;
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}