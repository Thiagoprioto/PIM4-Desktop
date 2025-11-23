using PIM4_Desktop.Services;
using System.Windows;

namespace PIM4_Desktop
{
    public partial class MainWindow : Window
    {
        // Construtor modificado para receber o serviço
        public MainWindow(APIService service)
        {
            InitializeComponent();
            DataContext = new ViewModels.MainViewModel(service);
        }
    }
}