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


		protected override void OnAppearing()
		{
			base.OnAppearing();
			var viewModel = BindingContext as OrderHistoryViewModel;
			viewModel?.RefreshCommand.Execute(null);
		}
	}
} 

