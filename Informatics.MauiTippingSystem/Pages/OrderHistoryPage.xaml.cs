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


		private void OnOrderSelected(object sender, SelectionChangedEventArgs e)
		{
			var selectedOrder = e.CurrentSelection.FirstOrDefault() as Order;
			if (selectedOrder != null)
			{
				var viewModel = BindingContext as OrderHistoryViewModel;
				viewModel?.OpenOrderDetailsCommand.Execute(selectedOrder.OrderId);
			
			}
	}

	private async void OnAddTipClicked(object sender, EventArgs e)
{
    // Handle the add tip button click event
    await DisplayAlert("Button Clicked", "You clicked the Add Tip button!", "OK");
}

protected override void OnAppearing()
{
	base.OnAppearing();
	var viewModel = BindingContext as OrderHistoryViewModel;
	viewModel?.RefreshCommand.Execute(null);
}
	}
}
