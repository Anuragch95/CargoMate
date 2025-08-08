using CargoMate.Models;

namespace CargoMate.Views;

public partial class DriverManagementPage : ContentPage
{
    public DriverManagementPage()
    {
        InitializeComponent();
        LoadDrivers();
    }

    
    private async void LoadDrivers()
    {
        var drivers = await App.Database.GetDriverAsync();
        DriverCollectionView.ItemsSource = drivers;
    }

    
    private async void OnAddDriverClicked(object sender, EventArgs e)
    {
        string name = DriverNameEntry.Text;
        string mobile = DriverMobileEntry.Text;
        string shift = ShiftPicker.SelectedItem?.ToString();
        string salaryType = SalaryTypePicker.SelectedItem?.ToString();
        string salary = SalaryEntry.Text;
        string bhatta = BhattaEntry.Text;
        string ConductorName = ConductorNameEntry.Text;
        string ConductorSalary = ConductorSalaryEntry.Text;


        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(mobile) ||
            string.IsNullOrWhiteSpace(shift) ||
            string.IsNullOrWhiteSpace(salaryType) ||
            string.IsNullOrWhiteSpace(salary) ||
            string.IsNullOrWhiteSpace(bhatta) ||
            string.IsNullOrWhiteSpace(ConductorName) ||
            string.IsNullOrWhiteSpace(ConductorSalary))
        {
            await DisplayAlert("Error", "Please fill all fields.", "OK");
            return;
        }

        var newDriver = new Driver
        {
            Name = name,
            Number = mobile,
            Shift = shift,
            SalaryType = salaryType,
            SalaryAmount = salary,
            Bhatta = bhatta,
            ConductorName = ConductorName,
            ConductorSalary = ConductorSalary
        };

        await App.Database.SaveDriverAsync(newDriver);
        await DisplayAlert("Success", "Driver added successfully.", "OK");

        ClearFields();
        LoadDrivers();
    }

    
    private async void OnRemoveDriverClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var driver = button?.BindingContext as Driver;
        if (driver != null)
        {
            bool confirm = await DisplayAlert("Confirm Delete", $"Delete {driver.Name}?", "Yes", "No");
            if (confirm)
            {
                await App.Database.DeleteDriverAsync(driver);
                await DisplayAlert("Deleted", "Driver removed successfully.", "OK");
                LoadDrivers();
            }
        }
    }

    private void ClearFields()
    {
        DriverNameEntry.Text = "";
        DriverMobileEntry.Text = "";
        ShiftPicker.SelectedIndex = -1;
        SalaryTypePicker.SelectedIndex = -1;
        SalaryEntry.Text = "";
        BhattaEntry.Text = "";
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
