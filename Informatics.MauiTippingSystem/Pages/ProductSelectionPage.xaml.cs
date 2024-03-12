using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.ViewModels;

namespace Informatics.MauiTippingSystem.Pages;

public partial class ProductSelectionPage : ContentPage
{
    public ProductSelectionPage(ProductSelectionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private void OnProductSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedProduct = e.CurrentSelection.FirstOrDefault() as Product;
        if (selectedProduct != null)
        {
            var viewModel = BindingContext as ProductSelectionViewModel;
            viewModel?.ProductSelectedCommand.Execute(selectedProduct);
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
		
        var viewModel = BindingContext as ProductSelectionViewModel;
        viewModel?.RefreshCommand.Execute(null);
    }
}
