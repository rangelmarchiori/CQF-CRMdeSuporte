using Avalonia.Controls;
using Avalonia.Interactivity;
using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.ViewModels;

namespace CQF_CRMdeSuporte.Views
{
    public partial class JornadaEditView : UserControl
    {
        private JornadaEditViewModel ViewModel => DataContext as JornadaEditViewModel;

        public JornadaEditView(Jornada jornada)
        {
            InitializeComponent();
            DataContext = new JornadaEditViewModel(jornada);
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
