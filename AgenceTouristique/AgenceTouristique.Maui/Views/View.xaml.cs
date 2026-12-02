using GestionVoyages.ViewModels;

namespace MauiApp4;

public partial class View : ContentPage
{
    public View(VoyagesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}