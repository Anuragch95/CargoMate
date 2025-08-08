using CargoMate.Models;

namespace CargoMate.Views;

public partial class ReportsPage : ContentPage
{
    public ReportsPage()
    {
        InitializeComponent();
        LoadFilters();
        LoadLedgerAndSummary();
    }

    private async void LoadFilters()
    {
        // Month & Year dropdowns
        MonthPicker.ItemsSource = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.MonthNames.Take(12).ToList();
        YearPicker.ItemsSource = Enumerable.Range(2022, DateTime.Now.Year - 2021).Select(y => y.ToString()).ToList();

        // Vehicles
        var vehicles = await App.Database.GetVehiclesAsync();
        VehiclePicker.ItemsSource = vehicles.Select(v => v.VehicleNumber).ToList();

        // Drivers
        var drivers = await App.Database.GetDriverAsync();
        DriverPicker.ItemsSource = drivers.Select(d => d.Name).ToList();

        // Trips
        var trips = await App.Database.GetTripAsync();
        TripPicker.ItemsSource = trips.Select(t => $"{t.Id} - {t.Material}").ToList();
    }

    private async void LoadLedgerAndSummary(string selectedMonth = null, string selectedYear = null,
                                            string vehicle = null, string driver = null, string trip = null)
    {
        double totalIncome = 0;
        double totalExpense = 0;
        var ledgerEntries = new List<string>();

        var payments = await App.Database.GetPaymentsAsync();
        var expenses = await App.Database.GetExpensesAsync();

        // Apply filters
        if (!string.IsNullOrEmpty(selectedMonth))
        {
            int monthIndex = DateTime.ParseExact(selectedMonth, "MMMM", null).Month;
            payments = payments.Where(p => p.Date.Month == monthIndex).ToList();
            expenses = expenses.Where(e => e.Date.Month == monthIndex).ToList();
        }
        if (!string.IsNullOrEmpty(selectedYear))
        {
            int year = int.Parse(selectedYear);
            payments = payments.Where(p => p.Date.Year == year).ToList();
            expenses = expenses.Where(e => e.Date.Year == year).ToList();
        }
        if (!string.IsNullOrEmpty(vehicle))
        {
            expenses = expenses.Where(e => e.VehicleNumber == vehicle).ToList();
            payments = payments.Where(p => p.VehicleNumber == vehicle).ToList();
        }
        if (!string.IsNullOrEmpty(driver))
        {
            payments = payments.Where(p => p.DriverName == driver).ToList();
        }
        if (!string.IsNullOrEmpty(trip))
        {
            int tripId = int.Parse(trip.Split('-')[0].Trim());
            payments = payments.Where(p => p.TripId == tripId).ToList();
            expenses = expenses.Where(e => e.TripId == tripId).ToList();
        }

        // Add payments
        foreach (var p in payments)
        {
            ledgerEntries.Add($"Payment: {p.CustomerName} - ₹{p.Amount} - {p.Mode} ({p.Date:dd MMM yyyy})");
            totalIncome += p.Amount;
        }

        // Add expenses
        foreach (var e in expenses)
        {
            ledgerEntries.Add($"Expense: {e.Type} - ₹{e.Amount} ({e.Date:dd MMM yyyy})");
            totalExpense += e.Amount;
        }

        double netProfit = totalIncome - totalExpense;

        IncomeLabel.Text = $"₹{totalIncome:N2}";
        ExpenseLabel.Text = $"₹{totalExpense:N2}";
        ProfitLabel.Text = $"₹{netProfit:N2}";
        ProfitLabel.TextColor = netProfit >= 0 ? Colors.Green : Colors.Red;

        LedgerCollectionView.ItemsSource = ledgerEntries.OrderByDescending(x => x).ToList();
    }

    private void OnApplyFiltersClicked(object sender, EventArgs e)
    {
        string month = MonthPicker.SelectedItem?.ToString();
        string year = YearPicker.SelectedItem?.ToString();
        string vehicle = VehiclePicker.SelectedItem?.ToString();
        string driver = DriverPicker.SelectedItem?.ToString();
        string trip = TripPicker.SelectedItem?.ToString();

        LoadLedgerAndSummary(month, year, vehicle, driver, trip);
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
