using PIM4_Desktop.Services;
using System.Windows;
using System.Windows.Controls;

namespace PIM4_Desktop
{

    public partial class RegisterUserWindow : Window
    {
        private readonly APIService _service;

        public RegisterUserWindow(APIService service)
        {
            InitializeComponent();
            _service = service;
        }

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

            int depId = (perfil == "Tecnico") ? 1 : 2;

            var btn = sender as Button;
            if (btn != null)
            {
                btn.Content = "Enviando...";
                btn.IsEnabled = false;
            }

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
                MessageBox.Show("Erro ao cadastrar usuário.\nVerifique se o e-mail já existe ou se o servidor está online.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}