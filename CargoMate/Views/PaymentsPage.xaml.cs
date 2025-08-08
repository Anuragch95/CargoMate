using CargoMate.Models;
using System.Collections.ObjectModel;

namespace CargoMate.Views;

public partial class PaymentsPage : ContentPage
{
    ObservableCollection<LedgerEntry> Ledger = new();

    public PaymentsPage()
    {
        InitializeComponent();
        LoadDropdowns();
        LoadLedger();
    }

    private async void LoadDropdowns()
    {
        DriverPicker.ItemsSource = (await App.Database.GetDriverAsync()).Select(d => d.Name).ToList();
        TripPicker.ItemsSource = (await App.Database.GetTripAsync()).Select(t => $"Trip #{t.Id}").ToList();
        VehiclePicker.ItemsSource = (await App.Database.GetVehiclesAsync()).Select(v => v.VehicleNumber).ToList();
    }

    private async void LoadLedger()
    {
        Ledger.Clear();

        var payments = await App.Database.GetPaymentsAsync();
        foreach (var p in payments)
        {
            Ledger.Add(new LedgerEntry
            {
                Description = $"Payment: {p.CustomerName} - ₹{p.Amount} - {p.Mode} - Trip #{p.TripId} ({p.Date:dd MMM yyyy})",
                OriginalObject = p
            });
        }

        var expenses = await App.Database.GetExpensesAsync();
        foreach (var e in expenses)
        {
            Ledger.Add(new LedgerEntry
            {
                Description = $"Expense: {e.Type} - ₹{e.Amount} - Vehicle #{e.VehicleId} ({e.Date:dd MMM yyyy})",
                OriginalObject = e
            });
        }

        LedgerCollectionView.ItemsSource = Ledger;
    }

    private async void OnAddPaymentClicked(object sender, EventArgs e)
    {
        string customer = CustomerNameEntry.Text;
        if (!double.TryParse(PaymentAmountEntry.Text, out double amount) || amount <= 0)
        {
            await DisplayAlert("Error", "Invalid payment amount.", "OK");
            return;
        }
        string mode = PaymentModePicker.SelectedItem?.ToString();
        int tripId = TripPicker.SelectedIndex >= 0 ? TripPicker.SelectedIndex + 1 : 0;

        if (string.IsNullOrWhiteSpace(customer) || string.IsNullOrWhiteSpace(mode))
        {
            await DisplayAlert("Error", "Please fill all payment fields.", "OK");
            return;
        }

        var payment = new Payment
        {
            CustomerName = customer,
            Amount = amount,
            Mode = mode,
            TripId = tripId
        };

        await App.Database.SavePaymentAsync(payment);
        await DisplayAlert("Success", "Payment added.", "OK");

        CustomerNameEntry.Text = "";
        PaymentAmountEntry.Text = "";
        PaymentModePicker.SelectedIndex = -1;
        TripPicker.SelectedIndex = -1;

        LoadLedger();
    }

    private async void OnAddExpenseClicked(object sender, EventArgs e)
    {
        string type = ExpenseTypePicker.SelectedItem?.ToString();
        if (!double.TryParse(ExpenseAmountEntry.Text, out double amount) || amount <= 0)
        {
            await DisplayAlert("Error", "Invalid expense amount.", "OK");
            return;
        }
        int vehicleId = VehiclePicker.SelectedIndex >= 0 ? VehiclePicker.SelectedIndex + 1 : 0;

        if (string.IsNullOrWhiteSpace(type))
        {
            await DisplayAlert("Error", "Please select an expense type.", "OK");
            return;
        }

        var expense = new Expense
        {
            Type = type,
            Amount = amount,
            VehicleId = vehicleId
        };

        await App.Database.SaveExpenseAsync(expense);
        await DisplayAlert("Success", "Expense added.", "OK");

        ExpenseTypePicker.SelectedIndex = -1;
        ExpenseAmountEntry.Text = "";
        VehiclePicker.SelectedIndex = -1;

        LoadLedger();
    }

    private async void OnRemoveEntryClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var ledgerEntry = button?.BindingContext as LedgerEntry;

        if (ledgerEntry?.OriginalObject is Payment payment)
        {
            await App.Database.DeletePaymentAsync(payment);
        }
        else if (ledgerEntry?.OriginalObject is Expense expense)
        {
            await App.Database.DeleteExpenseAsync(expense);
        }

        await DisplayAlert("Deleted", "Entry removed successfully.", "OK");
        LoadLedger();
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
