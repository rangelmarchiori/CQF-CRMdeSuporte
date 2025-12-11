using Avalonia.Controls;
using Avalonia.Interactivity;
using CQF_CRMdeSuporte.ViewModels;
using CQF_CRMdeSuporte.Models;

namespace CQF_CRMdeSuporte.Views
{
    public partial class EtapaIndexView : UserControl
    {
        private EtapaIndexViewModel ViewModel => DataContext as EtapaIndexViewModel;

        public EtapaIndexView(Jornada jornada)
        {
            InitializeComponent();
            DataContext = new EtapaIndexViewModel(jornada);
        }

        private void Voltar_Click(object? sender, RoutedEventArgs e)
        {

        }

        private void NovaEtapa_Click(object? sender, RoutedEventArgs e)
        {

        }

        private void VerAtividades_Click(object? sender, RoutedEventArgs e)
        {
            var etapa = ((Button)sender).DataContext as Etapa;
            // abrir tela de atividades dessa etapa
        }

        private void Editar_Click(object? sender, RoutedEventArgs e)
        {
            var etapa = ((Button)sender).DataContext as Etapa;
            // abrir tela de edição da etapa
        }

        private void Deletar_Click(object? sender, RoutedEventArgs e)
        {
            var etapa = ((Button)sender).DataContext as Etapa;
            ViewModel.DeleteEtapa(etapa);
        }
    }
}
