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

	
} 

}
