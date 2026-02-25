using System.Globalization;

namespace BMICalculatorMaui.Pages;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnCalculateClicked(object sender, EventArgs e)
    {
        // 1) Read inputs safely
        var heightText = HeightEntry.Text?.Trim();
        var weightText = WeightEntry.Text?.Trim();

        if (!double.TryParse(heightText, NumberStyles.Any, CultureInfo.InvariantCulture, out double height) ||
            !double.TryParse(weightText, NumberStyles.Any, CultureInfo.InvariantCulture, out double weight))
        {
            await DisplayAlert("Invalid Input", "Please enter valid numbers for height and weight.\nTip: Use decimals like 1.70 and 65.", "OK");
            return;
        }

        if (height <= 0 || weight <= 0)
        {
            await DisplayAlert("Invalid Input", "Height and weight must be greater than 0.", "OK");
            return;
        }

        // 2) Calculate BMI
        double bmi = weight / (height * height);

        // 3) Determine category
        string category = GetBmiCategory(bmi);

        // 4) Display results
        BmiResultLabel.Text = $"BMI: {bmi:F2}";
        BmiCategoryLabel.Text = $"Category: {category}";
    }

    private static string GetBmiCategory(double bmi)
    {
        // WHO classification (common standard)
        if (bmi < 18.5) return "Underweight";
        if (bmi < 25.0) return "Normal";
        if (bmi < 30.0) return "Overweight";
        return "Obese";
    }
}