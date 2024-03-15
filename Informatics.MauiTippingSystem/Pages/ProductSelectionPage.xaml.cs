using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.ViewModels;

namespace Informatics.MauiTippingSystem.Pages;

public partial class ProductSelectionPage : ContentPage
{
public ProductSelectionPage(ProductSelectionViewModel viewModel)
{
    InitializeComponent();
    BindingContext = viewModel;

    MessagingCenter.Subscribe<object, string>(this, "ShowErrorMessage", (sender, arg) =>
    {
        DisplayAlert("Error", arg, "OK");
    });
}
    protected override void OnAppearing()
    {
        base.OnAppearing();
		
        var viewModel = BindingContext as ProductSelectionViewModel;
        viewModel?.RefreshCommand.Execute(null);
    }
}
