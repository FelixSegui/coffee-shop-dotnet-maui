using Informatics.MauiTippingSystem.ViewModels;
using Informatics.MauiTippingSystem.Models;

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
    public void OnEntryIdChanged(object sender, TextChangedEventArgs e)
    {
        if (int.TryParse(e.NewTextValue, out int result))
        {
            context.CustomerId = result;
        }
        else
        {
            // Handle invalid input, such as displaying an error message
            // For example:
            // await Application.Current.MainPage.DisplayAlert("Error", "Please enter a valid integer for Customer ID", "OK");
        }
    }
    public void OnEntryNameChanged(object sender, TextChangedEventArgs e)
    {
        context.CustomerName = e.NewTextValue;
    }

    public void OnEntryEmailChanged(object sender, TextChangedEventArgs e)
    {
        context.CustomerEmail = e.NewTextValue;
    }

    public void OnCustomerSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedCustomer = e.CurrentSelection.FirstOrDefault() as Customer;
        if (selectedCustomer != null)
        {
            var viewModel = BindingContext as HomeViewModel;
            viewModel?.DeleteCustomerCommand.Execute(selectedCustomer);
            ((CollectionView)sender).SelectedItem = null;
        }
    }


}