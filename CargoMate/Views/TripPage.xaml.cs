using CargoMate.Models;

namespace CargoMate.Views;

public partial class TripPage : ContentPage
{
    public TripPage()
    {
        InitializeComponent();
        LoadData();
    }

    
    private async void LoadData()
    {
        var vehicles = await App.Database.GetVehiclesAsync();
        var drivers = await App.Database.GetDriverAsync();

        VehiclePicker.ItemsSource = vehicles.Select(v => v.VehicleNumber).ToList();
        DriverPicker.ItemsSource = drivers.Select(d => d.Name).ToList();
        ConductorPicker.ItemsSource = new List<string> { "None", "Alok Sharma", "Manoj Yadav" };
        MaterialPicker.ItemsSource = new List<string> { "Gitti", "Ret" };
    }

    
    private async void OnCreateTripClicked(object sender, EventArgs e)
    {
        if (VehiclePicker.SelectedItem == null ||
            DriverPicker.SelectedItem == null ||
            MaterialPicker.SelectedItem == null ||
            string.IsNullOrWhiteSpace(QuantityEntry.Text) ||
            string.IsNullOrWhiteSpace(SourceEntry.Text) ||
            string.IsNullOrWhiteSpace(DestinationEntry.Text))
        {
            await DisplayAlert("Error", "Please fill all required fields.", "OK");
            return;
        }

        var newTrip = new Trip
        {
            VehicleNumber = VehiclePicker.SelectedItem.ToString(),
            DriverName = DriverPicker.SelectedItem.ToString(),
            ConductorName = ConductorPicker.SelectedItem?.ToString() ?? "None",
            Material = MaterialPicker.SelectedItem.ToString(),
            Quantity = QuantityEntry.Text,
            Source = SourceEntry.Text,
            Destination = DestinationEntry.Text,
            Fuel = FuelEntry.Text,
            FuelCost = FuelCostEntry.Text,
            Toll = TollEntry.Text,
            PaymentStatus = "Pending",
            TripDate = DateTime.Now
        };

        await App.Database.SaveTripAsync(newTrip);
        await DisplayAlert("Success", "Trip created and saved successfully.", "OK");

        ClearFields();
    }

    private void ClearFields()
    {
        VehiclePicker.SelectedIndex = -1;
        DriverPicker.SelectedIndex = -1;
        ConductorPicker.SelectedIndex = -1;
        MaterialPicker.SelectedIndex = -1;
        QuantityEntry.Text = "";
        SourceEntry.Text = "";
        DestinationEntry.Text = "";
        FuelEntry.Text = "";
        FuelCostEntry.Text = "";
        TollEntry.Text = "";
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void OnViewTripsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ViewTripsPage());
    }

}
