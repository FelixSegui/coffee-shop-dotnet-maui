using Informatics.MauiTippingSystem.ViewModels;

namespace Informatics.MauiTippingSystem.Pages;

public partial class HomePage : ContentPage
{
    public HomePage(HomeViewModel viewModel)
    { 
        InitializeComponent();
        BindingContext = viewModel;


    }
}