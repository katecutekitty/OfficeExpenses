using Microsoft.Win32;
using Office_Expenses;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;

namespace ViewModel
{
    public class NewClaimViewModel : INotifyPropertyChanged
    {
        private readonly DBFacade _db;
        private readonly int _employeeId;
        private readonly Action _onClaimSubmitted; // чтобы обновить список после подачи

        public ObservableCollection<ExpenseType> ExpenseTypes { get; private set; } = new ObservableCollection<ExpenseType>();

        public string Title { get; set; } = "";
        public DateTime? ExpenseDate { get; set; } = DateTime.Today;
        public string AmountText { get; set; } = "";
        public ExpenseType SelectedExpenseType { get; set; }
        public string Description { get; set; } = "";

        private string _attachedFilePath;
        public string AttachedFilePath
        {
            get { return _attachedFilePath; }
            set
            {
                _attachedFilePath = value;
                OnPropertyChanged("AttachedFilePath");
                OnPropertyChanged("AttachedFileName");
                OnPropertyChanged("HasAttachment");
            }
        }

        public string AttachedFileName
        {
            get
            {
                if (string.IsNullOrEmpty(AttachedFilePath))
                    return "Файл не выбран";
                return Path.GetFileName(AttachedFilePath);
            }
        }

        public bool HasAttachment
        {
            get { return !string.IsNullOrEmpty(AttachedFilePath); }
        }

        public RelayCommand AttachFileCommand { get; private set; }
        public RelayCommand RemoveAttachmentCommand { get; private set; }
        public RelayCommand SubmitClaimCommand { get; private set; }
        public RelayCommand ClearFormCommand { get; private set; }

        public NewClaimViewModel(DBFacade db, int employeeId, Action onClaimSubmitted)
        {
            _db = db;
            _employeeId = employeeId;
            _onClaimSubmitted = onClaimSubmitted;

            LoadExpenseTypes();

            AttachFileCommand = new RelayCommand(param => AttachFile());
            RemoveAttachmentCommand = new RelayCommand(param => AttachedFilePath = null);
            SubmitClaimCommand = new RelayCommand(param => SubmitClaim(), param => CanSubmit());
            ClearFormCommand = new RelayCommand(param => ClearForm());
            SubmitClaimCommand = new RelayCommand(_ => SubmitClaim(), _ => CanSubmitClaim());
        }

        private bool CanSubmitClaim()
        {
            return 
                   ExpenseDate.HasValue &&
                   !string.IsNullOrWhiteSpace(AmountText) &&
                   decimal.TryParse(AmountText, out decimal amount) &&
                   amount > 0 &&
                   SelectedExpenseType != null;
        }

        private void LoadExpenseTypes()
        {
            var types = _db.GetAllExpenseTypes();
            ExpenseTypes.Clear();
            foreach (var type in types)
            {
                ExpenseTypes.Add(type);
            }
        }

        private void AttachFile()
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Документы и изображения|*.pdf;*.jpg;*.jpeg;*.png;*.docx|Все файлы|*.*"
            };

            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                AttachedFilePath = dialog.FileName;
            }
        }

        private bool CanSubmit()
        {
            //if (string.IsNullOrWhiteSpace(Title)) return false;
            if (string.IsNullOrWhiteSpace(AmountText)) return false;
            if (!decimal.TryParse(AmountText, out decimal amount) || amount <= 0) return false;
            if (SelectedExpenseType == null) return false;
            if (!ExpenseDate.HasValue) return false;

            return true;
        }

        private void SubmitClaim()
        {
            if (!decimal.TryParse(AmountText, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Некорректная сумма.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (amount > SelectedExpenseType.MaxAmount)
            {
                MessageBox.Show(
                    $"Сумма превышает лимит для категории \"{SelectedExpenseType.Name}\" ({SelectedExpenseType.MaxAmount} ₽).",
                    "Превышен лимит",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            int claimId = _db.AddClaim(_employeeId, SelectedExpenseType.Id, amount);

            if (!string.IsNullOrEmpty(AttachedFilePath))
            {
                byte[] fileBytes = File.ReadAllBytes(AttachedFilePath);
                string fileName = Path.GetFileName(AttachedFilePath);

                _db.AddClaimAttachment(claimId, fileName, fileBytes);
            }

            MessageBox.Show("Заявка успешно подана!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            ClearForm();
            if (_onClaimSubmitted != null)
                _onClaimSubmitted();
        }

        private void ClearForm()
        {
            //Title = "";
            ExpenseDate = DateTime.Today;
            AmountText = "";
            Description = "";
            SelectedExpenseType = null;
            AttachedFilePath = null;

            //OnPropertyChanged("Title");
            OnPropertyChanged("ExpenseDate");
            OnPropertyChanged("AmountText");
            OnPropertyChanged("Description");
            OnPropertyChanged("SelectedExpenseType");
            OnPropertyChanged("AttachedFileName");
            OnPropertyChanged("HasAttachment");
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