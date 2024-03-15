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
				viewModel?.OrderSelectedCommand.Execute(selectedOrder);
				
			}
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();
			var viewModel = BindingContext as OrderHistoryViewModel;
			viewModel?.RefreshCommand.Execute(null);
		}
	}
	
} 

