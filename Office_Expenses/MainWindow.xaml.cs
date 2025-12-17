using System.Windows;
using Office_Expenses;
using Office_Expenses.ViewModel;

namespace Office_Expenses.View
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            string connectionString = "Host=localhost;Port=5432;Database=office_expenses;Username=postgres;Password=your_password;";

            DBFacade db = new DBFacade(connectionString);

            int currentEmployeeId = 1;

            DataContext = new MainViewModel(db, currentEmployeeId);
        }
    }
}