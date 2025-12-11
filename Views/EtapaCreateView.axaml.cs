using Avalonia.Controls;
using Avalonia.Interactivity;
using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.ViewModels;

namespace CQF_CRMdeSuporte.Views
{
    public partial class EtapaCreateView : UserControl
    {
        private EtapaCreateViewModel ViewModel => DataContext as EtapaCreateViewModel;

        public EtapaCreateView(Jornada jornada)
        {
            InitializeComponent();
            DataContext = new EtapaCreateViewModel(jornada);
        }

        private void Cadastrar_Click(object? sender, RoutedEventArgs e)
        {
            ViewModel.Save();

        }

        private void Voltar_Click(object? sender, RoutedEventArgs e)
        {

        }
    }
}
