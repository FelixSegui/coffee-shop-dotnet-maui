using Informatics.MauiTippingSystem.ViewModels;

namespace Informatics.MauiTippingSystem.Pages;

public partial class HomePage : ContentPage
{
    HomeViewModel context;


    public HomePage(HomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

        context = viewModel;

    }

    // ---- ADDED BOTH METHODS BELOW TO RESPOND TO EVENT DEFINED IN HomePage.xaml TextChanged EVENT ----
    public void OnEntryNameChanged(object sender, TextChangedEventArgs e)
    {
        context.CustomerName = e.NewTextValue;
    }

    public void OnEntryEmailChanged(object sender, TextChangedEventArgs e)
    {
        context.CustomerEmail = e.NewTextValue;
    }




}