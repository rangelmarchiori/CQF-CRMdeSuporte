using Avalonia.Controls;
using Avalonia.Interactivity;
using CQF_CRMdeSuporte.Models;
using CQF_CRMdeSuporte.ViewModels;

namespace CQF_CRMdeSuporte.Views
{
    public partial class AtividadeCreateView : UserControl
    {
        private AtividadeCreateViewModel ViewModel => DataContext as AtividadeCreateViewModel;

        public AtividadeCreateView(Etapa etapa)
        {
            InitializeComponent();
            DataContext = new AtividadeCreateViewModel(etapa);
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
