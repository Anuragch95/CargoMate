using CargoMate.Services;
using CargoMate.Views;

namespace CargoMate
{
    public partial class App : Application
    {
        public static DatabaseService Database;
        public App()
        {
            InitializeComponent();
            //MainPage = new NavigationPage(new Login());
            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CargoMate.db3");
            Database = new DatabaseService(dbPath);
           // MainPage = new MainPage();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new Login()));
        }
    }
}