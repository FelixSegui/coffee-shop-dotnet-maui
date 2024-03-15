using System.Reflection;
using Informatics.MauiTippingSystem.Contexts;
using Informatics.MauiTippingSystem.Pages;
using Informatics.MauiTippingSystem.Services;
using Informatics.MauiTippingSystem.Services.Contracts;
using Informatics.MauiTippingSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Informatics.MauiTippingSystem;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// Add appsettings.json to configuration
		var assembly = Assembly.GetExecutingAssembly();
		string appsettingsFileName = "Informatics.MauiTippingSystem.appsettings.json";  // Is this right
		using (var stream = assembly.GetManifestResourceStream(appsettingsFileName))
		{
			if (stream != null)
			{
				builder.Configuration.AddJsonStream(stream);
			}
		}

		// Add DbContext to services
		builder.Services.AddDbContext<TippingSystemContext>(options =>
		options.UseSqlServer(
		builder.Configuration.GetConnectionString("TippingSystemDatabase")

		)

		);

		// Add services
		builder.Services.AddTransient<ICustomerService, CustomerService>();
		builder.Services.AddTransient<IFarmService, FarmService>();
		builder.Services.AddTransient<IOrderService, OrderService>();
		builder.Services.AddTransient<IProductService, ProductService>();
		builder.Services.AddTransient<IResellerService, ResellerService>();
		builder.Services.AddTransient<OrderHistoryViewModel>();
		builder.Services.AddTransient<ProductSelectionViewModel>();
		builder.Services.AddTransient<IOrderProductService, OrderProductService>();

		builder.Services.AddSingleton<OrderHistoryPage>();
		builder.Services.AddSingleton<ProductSelectionPage>();
		builder.Services.AddSingleton<HomePage>();
		builder.Services.AddSingleton<AppShell>();
		builder.Services.AddSingleton<ViewModelBase>();
		builder.Services.AddSingleton<CustomerService>(); 
		builder.Services.AddTransient<HomeViewModel>();


#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
