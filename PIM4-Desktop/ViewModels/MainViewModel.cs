using PIM4_Desktop.Helpers;
using PIM4_Desktop.Models;
using PIM4_Desktop.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PIM4_Desktop.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IAPIService _service;

        public ObservableCollection<Ticket> Tickets { get; } = new ObservableCollection<Ticket>();
        public ObservableCollection<string> Logs { get; } = new ObservableCollection<string>();

        private Ticket? _selectedTicket;
        public Ticket? SelectedTicket
        {
            get => _selectedTicket;
            set { _selectedTicket = value; OnPropertyChanged(nameof(SelectedTicket)); OnPropertyChanged(nameof(SelectedTicketNotNull)); UpdateCommandStates(); }
        }

        public bool SelectedTicketNotNull => SelectedTicket != null;

        private string _statusMessage = "Aguardando...";
        public string StatusMessage { get => _statusMessage; set { _statusMessage = value; OnPropertyChanged(nameof(StatusMessage)); } }

        private string _filterText = "";
        public string FilterText { get => _filterText; set { _filterText = value; OnPropertyChanged(nameof(FilterText)); RefreshFilter(); } }

        private string _selectedFilterStatus = "Todos";
        public string SelectedFilterStatus { get => _selectedFilterStatus; set { _selectedFilterStatus = value; OnPropertyChanged(nameof(SelectedFilterStatus)); RefreshFilter(); } }

        public ObservableCollection<Ticket> FilteredTickets { get; } = new ObservableCollection<Ticket>();

        public RelayCommand AskAiCommand { get; }
        public RelayCommand StartResolveCommand { get; }
        public RelayCommand MarkResolvedCommand { get; }
        public RelayCommand RefreshCommand { get; }
        public RelayCommand ExportReportCommand { get; }
        public RelayCommand CreateCollaboratorCommand { get; }
        public RelayCommand CreateUserCommand { get; }

        public MainViewModel(IAPIService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));

            AskAiCommand = new RelayCommand(async _ => await AskAiAsync(), _ => SelectedTicket != null);
            StartResolveCommand = new RelayCommand(async _ => await StartResolveAsync(), _ => CanStartResolve);
            MarkResolvedCommand = new RelayCommand(async _ => await MarkResolvedAsync(), _ => CanMarkResolved);
            RefreshCommand = new RelayCommand(async _ => await LoadAsync());
            ExportReportCommand = new RelayCommand(_ => ExportReport());

            CreateCollaboratorCommand = new RelayCommand(_ => OpenRegisterWindow("Colaborador"));
            CreateUserCommand = new RelayCommand(_ => OpenRegisterWindow("Tecnico"));

            _ = LoadAsync();
        }

        private void OpenRegisterWindow(string perfilPadrao)
        {
            if (_service is Services.APIService apiService)
            {
                var registerWindow = new RegisterUserWindow(apiService);
                registerWindow.SetDefaultProfile(perfilPadrao);
                registerWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Cadastro indisponível no modo simulado.");
            }
        }

        public bool CanStartResolve => SelectedTicket != null && SelectedTicket.Status != "Resolvido" && SelectedTicket.Status != "Em Progresso";
        public bool CanMarkResolved => SelectedTicket != null && SelectedTicket.Status != "Resolvido";

        private void UpdateCommandStates()
        {
            AskAiCommand.RaiseCanExecuteChanged();
            StartResolveCommand.RaiseCanExecuteChanged();
            MarkResolvedCommand.RaiseCanExecuteChanged();
        }

        public async Task LoadAsync()
        {
            StatusMessage = "Carregando chamados...";
            try
            {
                var list = await _service.GetAllAsync();
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Tickets.Clear();
                    foreach (var t in list) Tickets.Add(t);
                    RefreshFilter();
                });
                StatusMessage = $"Atualizado: {list.Count} chamados.";
                Logs.Add($"[{DateTime.Now:T}] Lista atualizada via API.");
            }
            catch (Exception ex)
            {
                StatusMessage = "Erro ao carregar.";
                Logs.Add($"[{DateTime.Now:T}] Erro ao carregar: {ex.Message}");
            }
        }

        private async Task AskAiAsync()
        {
            if (SelectedTicket == null) return;
            StatusMessage = "Consultando IA...";
            try
            {
                var sug = await _service.AskAiSuggestionsAsync(SelectedTicket);
                Application.Current.Dispatcher.Invoke(() =>
                {
                    SelectedTicket.Suggestions.Clear();
                    foreach (var s in sug) SelectedTicket.Suggestions.Add(s);
                });
                StatusMessage = "Sugestão recebida.";
                Logs.Add($"[{DateTime.Now:T}] IA sugeriu para ID {SelectedTicket.Id}");
            }
            catch
            {
                StatusMessage = "Erro na IA.";
            }
        }

        private async Task StartResolveAsync()
        {
            if (SelectedTicket == null) return;
            SelectedTicket.Status = "Em Progresso";
            SelectedTicket.Progress = 50;
            try
            {
                await _service.UpdateAsync(SelectedTicket);
                StatusMessage = "Chamado assumido.";
                Logs.Add($"[{DateTime.Now:T}] Iniciou atendimento ID {SelectedTicket.Id}");
            }
            catch
            {
                StatusMessage = "Erro ao atualizar status.";
            }
            RefreshFilter();
            UpdateCommandStates();
        }

        private async Task MarkResolvedAsync()
        {
            if (SelectedTicket == null) return;
            SelectedTicket.Status = "Resolvido";
            SelectedTicket.Progress = 100;
            try
            {
                await _service.UpdateAsync(SelectedTicket);
                StatusMessage = "Chamado finalizado.";
                Logs.Add($"[{DateTime.Now:T}] Finalizou ID {SelectedTicket.Id}");
            }
            catch
            {
                StatusMessage = "Erro ao finalizar.";
            }
            RefreshFilter();
            UpdateCommandStates();
        }

        private void RefreshFilter()
        {
            FilteredTickets.Clear();
            var q = Tickets.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(FilterText))
                q = q.Where(t => (t.Title ?? "").IndexOf(FilterText, StringComparison.OrdinalIgnoreCase) >= 0
                              || (t.Description ?? "").IndexOf(FilterText, StringComparison.OrdinalIgnoreCase) >= 0);
            if (SelectedFilterStatus != "Todos")
                q = q.Where(t => t.Status == SelectedFilterStatus);
            foreach (var t in q.OrderByDescending(x => x.CreatedAt))
                FilteredTickets.Add(t);
            OnPropertyChanged(nameof(ReportSummary));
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
            try
            {
                var pdfService = new Services.PdfReportService();
                var listaParaImprimir = FilteredTickets.ToList();
                if (listaParaImprimir.Count == 0)
                {
                    StatusMessage = "A lista está vazia. Nada para exportar.";
                    return;
                }
                StatusMessage = "Gerando PDF...";
                pdfService.GeneratePdf(listaParaImprimir, ReportSummary);
                StatusMessage = "Sucesso! PDF salvo na Área de Trabalho.";
                Logs.Add($"[{DateTime.Now:T}] Relatório PDF gerado com {listaParaImprimir.Count} itens.");
            }
            catch (Exception ex)
            {
                StatusMessage = "Erro ao gerar PDF.";
                MessageBox.Show($"Não foi possível gerar o relatório: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}