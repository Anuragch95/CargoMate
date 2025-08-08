using CargoMate.Models;

namespace CargoMate.Views;

public partial class ViewTripsPage : ContentPage
{
    public ViewTripsPage()
    {
        InitializeComponent();
        LoadTrips();
    }

    
    private async void LoadTrips()
    {
        var trips = await App.Database.GetTripAsync();
        TripCollectionView.ItemsSource = trips;
    }

    
    private async void OnRemoveTripClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var trip = button?.BindingContext as Trip;
        if (trip != null)
        {
            bool confirm = await DisplayAlert("Confirm Delete", $"Delete Trip for {trip.VehicleNumber}?", "Yes", "No");
            if (confirm)
            {
                await App.Database.DeleteTripAsync(trip);
                await DisplayAlert("Deleted", "Trip removed successfully.", "OK");
                LoadTrips();
            }
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
