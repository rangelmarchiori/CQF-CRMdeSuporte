using Avalonia.Controls;
using Avalonia.Interactivity;
using CQF_CRMdeSuporte.ViewModels;

namespace CQF_CRMdeSuporte.Views
{
    public partial class JornadaCreateView : UserControl
    {
        private JornadaCreateViewModel ViewModel => DataContext as JornadaCreateViewModel;

        public JornadaCreateView()
        {
            InitializeComponent();
            DataContext = new JornadaCreateViewModel();
        }

        private void Salvar_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                ViewModel.Salvar();
                var mainWindow = (Window)Parent!;
                mainWindow.Close();
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }

        private void Voltar_Click(object? sender, RoutedEventArgs e)
        {
            var mainWindow = (Window)Parent!;
            mainWindow.Close();
        }
    }
}
