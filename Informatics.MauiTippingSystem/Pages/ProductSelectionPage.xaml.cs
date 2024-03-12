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


protected override void OnAppearing()
{
	base.OnAppearing();
	var viewModel = BindingContext as ProductSelectionViewModel;
	viewModel?.RefreshCommand.Execute(null);
}

}