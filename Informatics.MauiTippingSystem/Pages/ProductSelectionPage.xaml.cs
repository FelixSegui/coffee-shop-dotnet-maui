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
			viewModel?.OpenProductDetailsCommand.Execute(selectedProduct.ProductId);
		
		}
	}

	private async void ExecuteOrderButton_Clicked(object sender, EventArgs e)
{
    // Handle the execute order button click event
    await DisplayAlert("Button Clicked", "You clicked the Execute Order button!", "OK");
}


	private void ProductListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
{
    // Handle the product list view selection changed event
}

protected override void OnAppearing()
{
	base.OnAppearing();
	var viewModel = BindingContext as ProductSelectionViewModel;
	viewModel?.RefreshCommand.Execute(null);
}

}