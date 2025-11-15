using PIM4_Desktop.Helpers;
using PIM4_Desktop.Models;
using PIM4_Desktop.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace PIM4_Desktop.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ISupportService _service = new SimulatedSupportService();

        public ObservableCollection<Ticket> Tickets { get; } = new ObservableCollection<Ticket>();
        public ObservableCollection<string> Logs { get; } = new ObservableCollection<string>();

        private Ticket? _selectedTicket;
        public Ticket? SelectedTicket
        {
            get => _selectedTicket;
            set { _selectedTicket = value; OnPropertyChanged(nameof(SelectedTicket)); OnPropertyChanged(nameof(SelectedTicketNotNull)); UpdateCommandStates(); }
        }

        public bool SelectedTicketNotNull => SelectedTicket != null;

        private string _statusMessage = "Pronto (simulado)";
        public string StatusMessage { get => _statusMessage; set { _statusMessage = value; OnPropertyChanged(nameof(StatusMessage)); } }

        private string _filterText = "";
        public string FilterText { get => _filterText; set { _filterText = value; OnPropertyChanged(nameof(FilterText)); RefreshFilter(); } }

        private string _selectedFilterStatus = "Todos";
        public string SelectedFilterStatus { get => _selectedFilterStatus; set { _selectedFilterStatus = value; OnPropertyChanged(nameof(SelectedFilterStatus)); RefreshFilter(); } }

        public ObservableCollection<Ticket> FilteredTickets { get; } = new ObservableCollection<Ticket>();

        // Commands
        public RelayCommand NewTicketCommand { get; }
        public RelayCommand SeedCommand { get; }
        public RelayCommand AskAiCommand { get; }
        public RelayCommand StartResolveCommand { get; }
        public RelayCommand MarkResolvedCommand { get; }
        public RelayCommand ExportReportCommand { get; }

        public MainViewModel()
        {
            NewTicketCommand = new RelayCommand(async _ => await CreateNewTicketAsync());
            SeedCommand = new RelayCommand(async _ => await SeedAsync());
            AskAiCommand = new RelayCommand(async _ => await AskAiAsync(), _ => SelectedTicket != null);
            StartResolveCommand = new RelayCommand(async _ => await StartResolveAsync(), _ => CanStartResolve);
            MarkResolvedCommand = new RelayCommand(async _ => await MarkResolvedAsync(), _ => CanMarkResolved);
            ExportReportCommand = new RelayCommand(_ => ExportReport());

            // load initial data
            _ = LoadAsync();
        }

        public bool CanStartResolve => SelectedTicket != null && SelectedTicket.Status != "Resolvido" && SelectedTicket.Progress < 100;
        public bool CanMarkResolved => SelectedTicket != null && SelectedTicket.Progress >= 100 && SelectedTicket.Status != "Resolvido";

        private void UpdateCommandStates()
        {
            AskAiCommand.RaiseCanExecuteChanged();
            StartResolveCommand.RaiseCanExecuteChanged();
            MarkResolvedCommand.RaiseCanExecuteChanged();
        }

        public async Task LoadAsync()
        {
            var list = await _service.GetAllAsync();
            Application.Current.Dispatcher.Invoke(() =>
            {
                Tickets.Clear();
                foreach (var t in list) Tickets.Add(t);
                RefreshFilter();
            });
            Logs.Add($"[{DateTime.Now:T}] Dados carregados (simulado).");
        }

        private async Task CreateNewTicketAsync()
        {
            var t = new Ticket
            {
                Requester = "UsuarioX",
                Title = "Novo chamado simulado",
                Description = "Descrição de exemplo - ajustar conforme necessário",
            };
            var created = await _service.CreateAsync(t);
            Tickets.Add(created);
            RefreshFilter();
            Logs.Add($"[{DateTime.Now:T}] Chamado criado Id={created.Id}");
        }

        private async Task SeedAsync()
        {
            StatusMessage = "Gerando 10 chamados simulados...";
            for (int i = 0; i < 10; i++)
            {
                var t = new Ticket
                {
                    Requester = $"SimUser{new Random().Next(1, 999)}",
                    Title = $"Chamado sim {DateTime.Now:HHmmss}-{i}",
                    Description = i % 2 == 0 ? "Não imprime" : "Aplicativo trava ao abrir"
                };
                var created = await _service.CreateAsync(t);
                Tickets.Add(created);
                Logs.Add($"[{DateTime.Now:T}] Chamado simulado criado Id={created.Id}");
                await Task.Delay(80);
            }
            RefreshFilter();
            StatusMessage = "Pronto (simulado)";
        }

        private async Task AskAiAsync()
        {
            if (SelectedTicket == null) return;
            StatusMessage = "Consultando IA (simulada)...";
            Logs.Add($"[{DateTime.Now:T}] Pedida sugestão IA para Id={SelectedTicket.Id}");
            var sug = await _service.AskAiSuggestionsAsync(SelectedTicket);
            Application.Current.Dispatcher.Invoke(() =>
            {
                foreach (var s in sug) SelectedTicket.Suggestions.Add(s);
            });
            StatusMessage = "Sugestões recebidas (simulado)";
            Logs.Add($"[{DateTime.Now:T}] Sugestões recebidas para Id={SelectedTicket.Id}");
            UpdateCommandStates();
        }

        private async Task StartResolveAsync()
        {
            if (SelectedTicket == null) return;
            StatusMessage = $"Iniciando resolução de Id={SelectedTicket.Id} (simulado)";
            Logs.Add($"[{DateTime.Now:T}] Início resolução Id={SelectedTicket.Id}");
            var progress = new Progress<int>(p =>
            {
                SelectedTicket!.Progress = p;
            });
            await _service.SimulateProgressAsync(SelectedTicket, progress);
            StatusMessage = $"Resolução em progresso para Id={SelectedTicket.Id}";
            Logs.Add($"[{DateTime.Now:T}] Progresso atingiu {SelectedTicket.Progress}% para Id={SelectedTicket.Id}");
            UpdateCommandStates();
        }

        private async Task MarkResolvedAsync()
        {
            if (SelectedTicket == null) return;
            SelectedTicket.Status = "Resolvido";
            SelectedTicket.Progress = 100;
            await _service.UpdateAsync(SelectedTicket);
            StatusMessage = $"Chamado {SelectedTicket.Id} marcado como resolvido (simulado)";
            Logs.Add($"[{DateTime.Now:T}] Id={SelectedTicket.Id} marcado como Resolvido");
            UpdateCommandStates();
            RefreshFilter();
        }

        public string ReportSummary
        {
            get
            {
                var total = Tickets.Count;
                var resolved = Tickets.Count(t => t.Status == "Resolvido");
                var open = total - resolved;
                return $"Total: {total} | Resolvidos: {resolved} | Abertos: {open}";
            }
        }

        private void ExportReport()
        {
            // Simulated export: just add a log and copy the report text to clipboard
            var rep = ReportSummary;
            try { System.Windows.Clipboard.SetText(rep); }
            catch { /* clipboard may fail in some contexts */ }
            Logs.Add($"[{DateTime.Now:T}] Relatório exportado (simulado): {rep}");
            StatusMessage = "Relatório copiado para área de transferência (simulado)";
            OnPropertyChanged(nameof(ReportSummary));
        }

        private void RefreshFilter()
        {
            FilteredTickets.Clear();
            var q = Tickets.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(FilterText))
                q = q.Where(t => (t.Title ?? "").IndexOf(FilterText, StringComparison.OrdinalIgnoreCase) >= 0
                              || (t.Description ?? "").IndexOf(FilterText, StringComparison.OrdinalIgnoreCase) >= 0);
            if (SelectedFilterStatus != null && SelectedFilterStatus != "Todos")
                q = q.Where(t => t.Status == SelectedFilterStatus);
            foreach (var t in q.OrderByDescending(x => x.CreatedAt))
                FilteredTickets.Add(t);
            OnPropertyChanged(nameof(ReportSummary));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
