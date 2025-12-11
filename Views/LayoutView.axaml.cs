using Avalonia.Controls;

namespace CQF_CRMdeSuporte.Views;

public partial class LayoutView : UserControl
{
    public LayoutView()
    {
        InitializeComponent();
    }

    public void SetContent(Control content)
    {
        Body.Content = content;
    }
}
