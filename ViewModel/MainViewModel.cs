using Office_Expenses;
using System.ComponentModel;
using ViewModel;

namespace Office_Expenses.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DBFacade _db;
        private readonly int _employeeId;

        public string HeaderText { get; set; } = "История заявок";

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }

        public RelayCommand ShowNewClaimCommand { get; }
        public RelayCommand ShowMyClaimsCommand { get; }

        private readonly MyClaimsViewModel _myClaimsViewModel;

        public MainViewModel(DBFacade db, int employeeId)
        {
            _db = db;
            _employeeId = employeeId;

            _myClaimsViewModel = new MyClaimsViewModel(_db, _employeeId);

            ShowMyClaimsCommand = new RelayCommand(_ => ShowMyClaims());
            ShowNewClaimCommand = new RelayCommand(_ => ShowNewClaim());

            // По умолчанию показываем "Мои заявки"
            ShowNewClaim();
        }

        private void ShowMyClaims()
        {
            _myClaimsViewModel.RefreshClaims();

            CurrentView = _myClaimsViewModel;  // Только ViewModel — View подставится автоматически через DataTemplate

            HeaderText = "История заявок";
            OnPropertyChanged(nameof(HeaderText));
        }

        private void ShowNewClaim()
        {
            var newClaimVM = new NewClaimViewModel(_db, _employeeId, () =>
            {
                _myClaimsViewModel.RefreshClaims();
                ShowMyClaims();
            });

            CurrentView = newClaimVM;  // Только ViewModel — View подставится автоматически через DataTemplate

            HeaderText = "Новая заявка на возмещение";
            OnPropertyChanged(nameof(HeaderText));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}