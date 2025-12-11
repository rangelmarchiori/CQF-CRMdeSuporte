using Avalonia.Controls;
using Avalonia.Interactivity;
using CQF_CRMdeSuporte.ViewModels;
using CQF_CRMdeSuporte.Models;

namespace CQF_CRMdeSuporte.Views
{
    public partial class EtapaEditView : UserControl
    {
        private EtapaEditViewModel ViewModel => DataContext as EtapaEditViewModel;

        public EtapaEditView(Jornada jornada, Etapa etapa)
        {
            InitializeComponent();
            DataContext = new EtapaEditViewModel(jornada, etapa);
        }

        private void Salvar_Click(object? sender, RoutedEventArgs e)
        {
            ViewModel.Save();

        }

        private void Voltar_Click(object? sender, RoutedEventArgs e)
        {
	    
        }
    }
}
