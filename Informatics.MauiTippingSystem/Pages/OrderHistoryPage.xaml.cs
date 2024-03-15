using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.ViewModels;

namespace Informatics.MauiTippingSystem.Pages
{
	public partial class OrderHistoryPage : ContentPage
	{
		public OrderHistoryPage(OrderHistoryViewModel viewModel)
		{
			InitializeComponent();
			BindingContext = viewModel;
		}


protected override async void OnAppearing()
{
    base.OnAppearing();
    await ((OrderHistoryViewModel)BindingContext).InitializeAsync();
}

	}
} 

