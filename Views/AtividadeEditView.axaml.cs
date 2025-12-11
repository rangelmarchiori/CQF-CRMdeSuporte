using Avalonia.Controls;
using Avalonia.Interactivity;
using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.ViewModels;

namespace CQF_CRMdeSuporte.Views
{
    public partial class AtividadeEditView : UserControl
    {
        private AtividadeEditViewModel ViewModel => DataContext as AtividadeEditViewModel;

        public AtividadeEditView(Etapa etapa, Atividade atividade)
        {
            InitializeComponent();
            DataContext = new AtividadeEditViewModel(etapa, atividade);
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
