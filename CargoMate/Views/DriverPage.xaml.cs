namespace CargoMate.Views;

public partial class DriverPage : ContentPage
{
    public DriverPage()
    {
        InitializeComponent();
    }

    private async void OnMyTripsTapped(object sender, EventArgs e)
    {
        await DisplayAlert("My Trips", "Showing your assigned trips.", "OK");
        // await Navigation.PushAsync(new DriverTripsPage());
    }

    private async void OnAddPaymentTapped(object sender, EventArgs e)
    {
        await DisplayAlert("Add Payment", "Add payment collected from customer.", "OK");
        // await Navigation.PushAsync(new DriverPaymentsPage());
    }

    private async void OnViewEarningsTapped(object sender, EventArgs e)
    {
        await DisplayAlert("Earnings", "Today's Bhatta: ₹1200\nThis Month: ₹15000", "OK");
        // await Navigation.PushAsync(new DriverEarningsPage());
    }

    private async void OnProfileTapped(object sender, EventArgs e)
    {
        await DisplayAlert("Profile", "View your profile details.", "OK");
        // await Navigation.PushAsync(new DriverProfilePage());
    }
}
