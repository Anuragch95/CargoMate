using CargoMate.Models;

namespace CargoMate.Views;

public partial class UserPage : ContentPage
{
    public UserPage()
    {
        InitializeComponent();
    }

    private void OnLogoutClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new Login());
    }
    private async void OnResetDatabaseClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Confirm Reset",
            "⚠️ This will delete ALL Vehicles, Drivers, and Trips.\nAre you sure?",
            "Yes, Reset", "Cancel");

        if (confirm)
        {
            try
            {
                // Drop all tables
                await App.Database.ExecuteAsync("DROP TABLE IF EXISTS Vehicle");
                await App.Database.ExecuteAsync("DROP TABLE IF EXISTS Driver");
                await App.Database.ExecuteAsync("DROP TABLE IF EXISTS Trip");

                // Recreate all tables
                await App.Database.CreateTableAsync<Vehicle>();
                await App.Database.CreateTableAsync<Driver>();
                await App.Database.CreateTableAsync<Trip>();

                await DisplayAlert("Reset Successful", "The database has been reset.", "OK");
                Console.WriteLine("✅ Database reset and recreated successfully.");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to reset database: {ex.Message}", "OK");
                Console.WriteLine($"❌ Reset failed: {ex}");
            }
        }
    }
}
