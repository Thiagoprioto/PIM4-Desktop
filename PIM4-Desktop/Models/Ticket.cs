using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PIM4_Desktop.Models
{
    public class Ticket : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Requester { get; set; }
        private string _title;
        public string Title { get => _title; set { _title = value; OnPropertyChanged(); } }
        private string _description;
        public string Description { get => _description; set { _description = value; OnPropertyChanged(); } }
        private string _status = "Aberto";
        public string Status { get => _status; set { _status = value; OnPropertyChanged(); } }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ObservableCollection<string> Suggestions { get; } = new ObservableCollection<string>();
        private int _progress = 0;
        public int Progress { get => _progress; set { _progress = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
