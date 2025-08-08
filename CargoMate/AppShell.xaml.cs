using CargoMate.Views;

namespace CargoMate
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            Routing.RegisterRoute(nameof(AdminPage), typeof(AdminPage));
            Routing.RegisterRoute(nameof(VehicleManagementPage), typeof(VehicleManagementPage));
            Routing.RegisterRoute(nameof(DriverPage), typeof(DriverPage));
            Routing.RegisterRoute(nameof(DriverManagementPage), typeof(DriverManagementPage));
            Routing.RegisterRoute(nameof(TripPage), typeof(TripPage));
            Routing.RegisterRoute(nameof(PaymentsPage), typeof(PaymentsPage));
            Routing.RegisterRoute(nameof(ReportsPage), typeof(ReportsPage));
            Routing.RegisterRoute(nameof(AdminPage), typeof(AdminPage));
            Routing.RegisterRoute(nameof(UserPage), typeof(UserPage));

        }
      

        private void OnLogoutClicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new NavigationPage(new Login());
        }
    }
}
