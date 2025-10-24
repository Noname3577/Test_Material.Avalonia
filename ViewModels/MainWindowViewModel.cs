namespace MyModernApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly CalculatorViewModel _calculatorViewModel = new();

    public CalculatorViewModel CalculatorViewModel => _calculatorViewModel;

    public string Greeting { get; } = "Modern Calculator Application";
    public string UserName { get; set; } = "User";
}
