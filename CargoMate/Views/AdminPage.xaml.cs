using CargoMate.Models;
using SQLite;


namespace CargoMate.Views;



public partial class AdminPage : ContentPage
{
    public AdminPage()
    {
        InitializeComponent();
    }

    // Sidebar Open
    private void OnSidebarClicked(object sender, EventArgs e)
    {
        Shell.Current.FlyoutIsPresented = true;
    }

    // Logout
    private void OnLogoutClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new Login());
    }

    // ----- Main Grid Navigation -----
    private async void OnManageVehiclesClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("VehicleManagementPage");
    }

    private async void OnManageDriversClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("DriverManagementPage");
    }

    private async void OnCreateTripClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("TripPage");
    }

    private async void OnPaymentsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("PaymentsPage");
    }

    private async void OnReportsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ReportsPage");
    }

    // ----- Bottom Navigation -----
    private async void OnDashboardTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("AdminPage");
    }

    private async void OnVehiclesTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("VehicleManagementPage");
    }

    private async void OnTripsTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("TripPage");
    }

    private async void OnPaymentsTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("PaymentsPage");
    }

    private async void OnProfileTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("UserPage"); 
    }
    

}
