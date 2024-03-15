using Informatics.MauiTippingSystem.Pages;

namespace Informatics.MauiTippingSystem;


public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();


		Routing.RegisterRoute("Home", typeof(HomePage));
		Routing.RegisterRoute("Orders", typeof(OrderHistoryPage));
		Routing.RegisterRoute("Products", typeof(ProductSelectionPage));
	}
}
