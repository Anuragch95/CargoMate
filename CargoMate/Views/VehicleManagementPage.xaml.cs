using CargoMate.Models;

namespace CargoMate.Views;

public partial class VehicleManagementPage : ContentPage
{
    public VehicleManagementPage()
    {
        InitializeComponent();
        LoadVehicles();
    }

   
    private async void LoadVehicles()
    {
        var vehicles = await App.Database.GetVehiclesAsync();
        VehicleCollectionView.ItemsSource = vehicles;
    }

    
    private async void OnAddVehicleClicked(object sender, EventArgs e)
    {
        string number = VehicleNumberEntry.Text;
        string type = VehicleTypePicker.SelectedItem?.ToString();
        string mileage = MileageEntry.Text;
        string emi = EmiEntry.Text;

        if (string.IsNullOrWhiteSpace(number) ||
            string.IsNullOrWhiteSpace(type) ||
            string.IsNullOrWhiteSpace(mileage) ||
            string.IsNullOrWhiteSpace(emi))
        {
            await DisplayAlert("Error", "Please fill all the fields.", "OK");
            return;
        }

        var newVehicle = new Vehicle
        {
            VehicleNumber = number,
            VehicleType = type,
            Mileage = mileage,
            EMI = emi
        };

        await App.Database.SaveVehicleAsync(newVehicle);
        await DisplayAlert("Success", "Vehicle added successfully.", "OK");

        ClearFields();
        LoadVehicles();
    }


    private async void OnRemoveVehicleClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var vehicle = button?.BindingContext as Vehicle;

        if (vehicle != null)
        {
            Console.WriteLine($"Deleting Vehicle - ID: {vehicle.Id}, Number: {vehicle.VehicleNumber}");
            bool confirm = await DisplayAlert("Confirm Delete", $"Delete {vehicle.VehicleNumber}?", "Yes", "No");
            if (confirm)
            {
                int rowsDeleted = await App.Database.DeleteVehicleAsync(vehicle);

                if (rowsDeleted > 0)
                {
                    await DisplayAlert("Deleted", "Vehicle removed successfully.", "OK");
                }
                else
                {
                    await DisplayAlert("Error", "Failed to delete vehicle.", "OK");
                }

                LoadVehicles();
            }
        }
    }


    private void ClearFields()
    {
        VehicleNumberEntry.Text = "";
        VehicleTypePicker.SelectedIndex = -1;
        MileageEntry.Text = "";
        EmiEntry.Text = "";
    }
}
