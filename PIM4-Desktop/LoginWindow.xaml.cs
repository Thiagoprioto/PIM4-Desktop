using PIM4_Desktop.Services;
using System.Windows;

namespace PIM4_Desktop
{
    public partial class LoginWindow : Window
    {
        private readonly APIService _service;

        public LoginWindow()
        {
            InitializeComponent();
            _service = new APIService();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            btnLogin.IsEnabled = false;
            txtStatus.Text = "Conectando...";

            bool sucesso = await _service.LoginAsync(txtEmail.Text, txtSenha.Password);

            if (sucesso)
            {
                MainWindow main = new MainWindow(_service);
                main.Show();
                this.Close();
            }
            else
            {
                txtStatus.Text = "Login falhou. Verifique credenciais ou permissão de Técnico.";
                btnLogin.IsEnabled = true;
            }
        }
    }
}