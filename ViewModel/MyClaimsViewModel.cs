using Office_Expenses; 
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;

namespace ViewModel
{
    public class MyClaimsViewModel : INotifyPropertyChanged
    {
        private readonly DBFacade _db;
        private readonly int _employeeId;

        public ObservableCollection<ClaimViewModel> AllClaims { get; private set; } = new ObservableCollection<ClaimViewModel>();
        public ObservableCollection<ClaimViewModel> FilteredClaims { get; private set; } = new ObservableCollection<ClaimViewModel>();

        public RelayCommand OpenAttachmentCommand { get; }

        private string _searchText = "";
        public string SearchText
        {
            get { return _searchText; }
            set
            {
                _searchText = value ?? "";
                OnPropertyChanged("SearchText");
                ApplyFilters();
            }
        }

        public ObservableCollection<string> StatusFilters { get; private set; } = new ObservableCollection<string>
        {
            "Все статусы",
            "На рассмотрении",
            "Одобрено",
            "Отклонено"
        };

        private string _selectedStatusFilter = "Все статусы";
        public string SelectedStatusFilter
        {
            get { return _selectedStatusFilter; }
            set
            {
                _selectedStatusFilter = value;
                OnPropertyChanged("SelectedStatusFilter");
                ApplyFilters();
            }
        }

        private DateTime? _dateFromFilter;
        public DateTime? DateFromFilter
        {
            get { return _dateFromFilter; }
            set
            {
                _dateFromFilter = value;
                OnPropertyChanged("DateFromFilter");
                ApplyFilters();
            }
        }

        private DateTime? _dateToFilter;
        public DateTime? DateToFilter
        {
            get { return _dateToFilter; }
            set
            {
                _dateToFilter = value;
                OnPropertyChanged("DateToFilter");
                ApplyFilters();
            }
        }

        public RelayCommand RefreshClaimsCommand { get; private set; }
        public RelayCommand ResetFiltersCommand { get; private set; }

        public bool HasNoClaims
        {
            get { return FilteredClaims.Count == 0; }
        }

        public MyClaimsViewModel(DBFacade db, int employeeId)
        {
            _db = db;
            _employeeId = employeeId;

            RefreshClaimsCommand = new RelayCommand(param => RefreshClaims());
            ResetFiltersCommand = new RelayCommand(param => ResetFilters());
            OpenAttachmentCommand = new RelayCommand(OpenAttachment, CanOpenAttachment);

            RefreshClaims(); // загрузка при создании
        }

        private bool CanOpenAttachment(object parameter)
        {
            return parameter is ClaimViewModel vm && vm.HasAttachment;
        }

        private void OpenAttachment(object parameter)
        {
            if (parameter is ClaimViewModel vm && vm.HasAttachment && vm.AttachmentBytes != null)
            {
                try
                {
                    string tempPath = Path.Combine(Path.GetTempPath(), vm.AttachmentFileName);
                    File.WriteAllBytes(tempPath, vm.AttachmentBytes);

                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = tempPath,
                        UseShellExecute = true
                    };
                    Process.Start(psi);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось открыть вложение:\n{ex.Message}");
                }
            }
        }

        public void RefreshClaims()
        {

            var claims = _db.GetClaimsByEmployee(_employeeId);

            //MessageBox.Show($"Загружено заявок: {claims.Count()}");
            AllClaims.Clear();
            foreach (var claim in claims)
            {
                var expenseType = _db.GetExpenseTypeById(claim.ExpTypeId);

                var vm = new ClaimViewModel
                {
                    Id = claim.Id,
                    Title = $"Заявка #{claim.Id}",
                    Amount = claim.Amount,
                    Status = claim.Status ?? "Pending",
                    FilingDate = claim.FilingDate,
                    ExpenseTypeName = expenseType?.Name ?? "Неизвестно"
                };

                var attachments = _db.GetAttachmentsByClaimId(claim.Id);
                if (attachments.Count > 0)
                {
                    var (fileName, fileData) = attachments[0]; 
                    vm.AttachmentFileName = fileName;
                    vm.AttachmentBytes = fileData;  
                    vm.HasAttachment = true;
                }
                AllClaims.Add(vm);
            }


            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = AllClaims.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string searchLower = SearchText.ToLower();
                filtered = filtered.Where(c =>
                    c.Id.ToString().Contains(searchLower) ||
                    c.FormattedAmount.Contains(searchLower) ||
                    c.ExpenseTypeName.ToLower().Contains(searchLower));
            }

            if (SelectedStatusFilter != "Все статусы")
            {
                string targetStatus = "";
                if (SelectedStatusFilter == "На рассмотрении") targetStatus = "Pending";
                else if (SelectedStatusFilter == "Одобрено") targetStatus = "Approved";
                else if (SelectedStatusFilter == "Отклонено") targetStatus = "Rejected";

                if (!string.IsNullOrEmpty(targetStatus))
                {
                    filtered = filtered.Where(c => c.Status == targetStatus);
                }
            }

            if (DateFromFilter.HasValue)
            {
                DateTime from = DateFromFilter.Value.Date;
                filtered = filtered.Where(c => c.FilingDate.Date >= from);
            }

            if (DateToFilter.HasValue)
            {
                DateTime to = DateToFilter.Value.Date;
                filtered = filtered.Where(c => c.FilingDate.Date <= to);
            }

            FilteredClaims.Clear();
            foreach (var item in filtered.OrderByDescending(c => c.FilingDate))
            {
                FilteredClaims.Add(item);
            }

            OnPropertyChanged("HasNoClaims");
        }

        private void ResetFilters()
        {
            SearchText = "";
            SelectedStatusFilter = "Все статусы";
            DateFromFilter = null;
            DateToFilter = null;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}