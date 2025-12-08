using Avalonia.Controls;

namespace CQF_CRMdeSuporte;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
	DataContext = new ClienteViewModel();

    }
}
