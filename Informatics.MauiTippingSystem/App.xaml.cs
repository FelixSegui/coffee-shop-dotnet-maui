namespace Informatics.MauiTippingSystem;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		MainPage = new AppShell();
	}
}

/*
namespace Informatics.MauiTippingSystem;

public partial class App : Application
{
	public App(MainPage mainPage )
	{
		InitializeComponent();

		MainPage = mainPage;
	}
}
*/