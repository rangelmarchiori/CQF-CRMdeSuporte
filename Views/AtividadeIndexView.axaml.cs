using Avalonia.Controls;
using Avalonia.Interactivity;
using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.ViewModels;

namespace CQF_CRMdeSuporte.Views
{
    public partial class AtividadeIndexView : UserControl
    {
        private AtividadeIndexViewModel ViewModel => DataContext as AtividadeIndexViewModel;

        public AtividadeIndexView(Etapa etapa)
        {
            InitializeComponent();
            DataContext = new AtividadeIndexViewModel(etapa);
        }

        private void Voltar_Click(object? sender, RoutedEventArgs e)
        {

        }

        private void Nova_Click(object? sender, RoutedEventArgs e)
        {

        }

        private void Editar_Click(object? sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var atividade = button?.DataContext as Atividade;
            if (atividade != null)
            {

            }
        }

        private void Deletar_Click(object? sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var atividade = button?.DataContext as Atividade;
            if (atividade != null)
            {
                ViewModel.DeleteAtividade(atividade);
            }
        }
    }
}
