using ConsumoCombustible.ViewModels;

namespace ConsumoCombustible.Views;

public partial class CombustiblePage : ContentPage
{
    public CombustiblePage()
    {
        InitializeComponent();
        BindingContext = new CombustibleViewModel();
    }
}
