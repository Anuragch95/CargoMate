namespace CargoMate.Views;

public partial class FuelTollPage : ContentPage
{
    List<string> Logs = new();

    public FuelTollPage()
    {
        InitializeComponent();

        // Sample Data
        Logs.Add("Fuel: Vehicle MH04AB1234 - 40L @ ₹95 = ₹3800");
        Logs.Add("Toll: Vehicle MH04CD5678 - ₹500");

        LogCollectionView.ItemsSource = Logs;
    }

    private void OnAddFuelClicked(object sender, EventArgs e)
    {
        string vehicle = VehicleEntry.Text;
        string litres = LitresEntry.Text;
        string price = PricePerLitreEntry.Text;

        if (string.IsNullOrWhiteSpace(vehicle) ||
            string.IsNullOrWhiteSpace(litres) ||
            string.IsNullOrWhiteSpace(price))
        {
            DisplayAlert("Error", "Please fill all fuel fields.", "OK");
            return;
        }

        double totalCost = Convert.ToDouble(litres) * Convert.ToDouble(price);
        string fuelLog = $"Fuel: Vehicle {vehicle} - {litres}L @ ₹{price} = ₹{totalCost}";
        Logs.Add(fuelLog);
        RefreshLog();

        // Clear
        VehicleEntry.Text = "";
        LitresEntry.Text = "";
        PricePerLitreEntry.Text = "";
    }

    private void OnAddTollClicked(object sender, EventArgs e)
    {
        string vehicle = TollVehicleEntry.Text;
        string toll = TollAmountEntry.Text;

        if (string.IsNullOrWhiteSpace(vehicle) || string.IsNullOrWhiteSpace(toll))
        {
            DisplayAlert("Error", "Please fill all toll fields.", "OK");
            return;
        }

        string tollLog = $"Toll: Vehicle {vehicle} - ₹{toll}";
        Logs.Add(tollLog);
        RefreshLog();

        // Clear
        TollVehicleEntry.Text = "";
        TollAmountEntry.Text = "";
    }

    private void OnRemoveLogClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var log = button?.BindingContext as string;
        if (log != null)
        {
            Logs.Remove(log);
            RefreshLog();
        }
    }

    private void RefreshLog()
    {
        LogCollectionView.ItemsSource = null;
        LogCollectionView.ItemsSource = Logs;
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
