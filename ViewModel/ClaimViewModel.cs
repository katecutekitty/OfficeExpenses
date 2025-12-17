using System;
using System.ComponentModel;
using System.IO;

namespace ViewModel
{
    public class ClaimViewModel : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime FilingDate { get; set; }
        public string ExpenseTypeName { get; set; } = "";
        //private string _attachmentPath = "";

        public byte[] AttachmentBytes { get; set; }
        public string AttachmentFileName { get; set; } = "";
        public bool HasAttachment { get; set; }
        /*public string AttachmentPath
        {
            get => _attachmentPath;
            set
            {
                _attachmentPath = value;
                OnPropertyChanged(nameof(AttachmentPath));
                OnPropertyChanged(nameof(HasAttachment));
                OnPropertyChanged(nameof(AttachmentFileName));
            }
        }

        public bool HasAttachment => !string.IsNullOrEmpty(AttachmentPath);

        public string AttachmentFileName => HasAttachment
            ? Path.GetFileName(AttachmentPath)
            : "";
        */
        public string FormattedAmount
        {
            get { return string.Format("{0:0.00} ₽", Amount); }
        }

        public string FormattedDate
        {
            get { return FilingDate.ToString("dd.MM.yyyy"); }
        }

        public string StatusDisplay
        {
            get
            {
                if (Status == "Pending")
                    return "На рассмотрении";
                if (Status == "Approved")
                    return "Одобрено";
                if (Status == "Rejected")
                    return "Отклонено";

                return Status; // на всякий случай
            }
        }

        public string StatusColor
        {
            get
            {
                if (Status == "Pending")
                    return "#F39C12";   // оранжевый
                if (Status == "Approved")
                    return "#27AE60";   // зелёный
                if (Status == "Rejected")
                    return "#E74C3C";   // красный

                return "#95A5A6";       // серый по умолчанию
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}