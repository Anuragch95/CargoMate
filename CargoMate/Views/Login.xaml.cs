namespace CargoMate.Views;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string username = UsernameEntry.Text?.Trim().ToLower();
        string password = PasswordEntry.Text;

        if (username == "admin" && password == "1234")
        {
            //await Shell.Current.GoToAsync(nameof(AdminPage));
            Application.Current.MainPage = new AppShell();
        }
        else if (username == "driver" && password == "1234")
        {
            //await Shell.Current.GoToAsync($"{nameof(DriverPage)}?username={username}");
            Application.Current.MainPage = new DriverAppShell();
        }
        else
        {
            await DisplayAlert("Error", "Invalid username or password", "OK");
        }
    }
}