using Avalonia.Controls;
using CQF_CRMdeSuporte.Views;
using CQF_CRMdeSuporte.ViewModels;

namespace CQF_CRMdeSuporte;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Cria o layout padrão
        var layout = new LayoutView();

        // Cria a tela de cliente
        var clienteView = new ClienteView
        {
            DataContext = new ClienteViewModel()
        };

        // Injeta a tela de cliente dentro do layout
        layout.SetContent(clienteView);

        // Define o conteúdo da janela principal
        Content = layout;
    }
}
