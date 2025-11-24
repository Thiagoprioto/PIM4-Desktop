using PIM4_Desktop.Services;
using System.Windows;
using System.Windows.Controls;

namespace PIM4_Desktop
{
    public partial class RegisterUserWindow : Window
    {
        private readonly IAPIService _service;

        // Construtor recebe a interface IAPIService
        public RegisterUserWindow(IAPIService service)
        {
            InitializeComponent();
            _service = service;
        }

        // --- ESTE É O MÉTODO QUE ESTAVA FALTANDO ---
        public void SetDefaultProfile(string perfil)
        {
            // Procura no ComboBox o item que tem o texto igual ao perfil ("Tecnico" ou "Colaborador")
            foreach (ComboBoxItem item in cmbPerfil.Items)
            {
                if (item.Content.ToString() == perfil)
                {
                    cmbPerfil.SelectedItem = item;
                    break;
                }
            }
        }
        // --------------------------------------------

        private async void BtnCadastrar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Password))
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Campos Obrigatórios", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string perfil = "Colaborador";
            if (cmbPerfil.SelectedItem is ComboBoxItem selectedItem && selectedItem.Content != null)
            {
                perfil = selectedItem.Content.ToString();
            }

            // Regra: Tecnico = 1, Colaborador = 2
            int depId = (perfil == "Tecnico") ? 1 : 2;

            var btn = sender as Button;
            if (btn != null)
            {
                btn.Content = "Enviando...";
                btn.IsEnabled = false;
            }

            // Chama o serviço de registro
            bool sucesso = await _service.RegisterUserAsync(txtNome.Text, txtEmail.Text, txtSenha.Password, perfil, depId);

            if (btn != null)
            {
                btn.Content = "Cadastrar";
                btn.IsEnabled = true;
            }

            if (sucesso)
            {
                MessageBox.Show($"Usuário '{txtNome.Text}' cadastrado com sucesso!\nPerfil: {perfil}", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Erro ao cadastrar usuário.\nVerifique se o e-mail já existe.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}